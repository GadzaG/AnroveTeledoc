using AnroveTeledoc.Application.Abstractions;
using AnroveTeledoc.Application.Abstractions.Core;
using AnroveTeledoc.Application.Abstractions.Database;
using AnroveTeledoc.Application.Abstractions.Validation;
using AnroveTeledoc.Contracts;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Application.Features.Founders;

public enum GetFoundersOrderBy
{
    CREATED_AT,
    LAST_NAME,
    INN
}

public record GetFoundersQuery(
    int Page,
    int PageSize,
    GetFoundersOrderBy OrderBy,
    bool Descending = true,
    string? Search = null,
    string? FirstName = null,
    string? LastName = null,
    string? Inn = null,
    Guid? ClientId = null) : IQuery;

public class GetFoundersQueryValidator : AbstractValidator<GetFoundersQuery>
{
    public GetFoundersQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithError(GeneralErrors.ValueIsInvalid("page"));

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .WithError(GeneralErrors.ValueIsInvalid("pageSize"));

        RuleFor(x => x.OrderBy)
            .IsInEnum()
            .WithError(GeneralErrors.ValueIsInvalid("orderBy"));

        RuleFor(x => x.ClientId)
            .NotEmpty()
            .When(x => x.ClientId.HasValue)
            .WithError(GeneralErrors.ValueIsInvalid("clientId"));
    }
}

public sealed class GetFoundersHandler(
    IReadDbContext readDbContext,
    IValidator<GetFoundersQuery> validator,
    ILogger<GetFoundersHandler> logger)
    : IQueryHandlerWithResult<PagedResult<ShortFounderDto>, GetFoundersQuery>
{
    public async Task<Result<PagedResult<ShortFounderDto>, Error>> Handle(
        GetFoundersQuery query,
        CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(query, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        try
        {
            IQueryable<Founder> foundersQuery = readDbContext.FoundersQueryable;

            foundersQuery = ApplyFilters(foundersQuery, query);

            if (query.ClientId.HasValue)
            {
                IQueryable<Guid> founderIds = readDbContext.ClientFoundersQueryable
                    .Where(cf => cf.ClientId == query.ClientId.Value)
                    .Select(cf => cf.FounderId);

                foundersQuery = foundersQuery.Where(f => founderIds.Contains(f.Id));
            }

            int totalCount = await foundersQuery.CountAsync(ct);

            List<ShortFounderDto> founders = await ApplyOrdering(foundersQuery, query.OrderBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(f => new ShortFounderDto
                {
                    Id = f.Id,
                    FirstName = f.FullName.FirstName,
                    LastName = f.FullName.LastName,
                    Patronymic = f.FullName.Patronymic,
                    Inn = f.Inn.Value,
                    CreatedAt = f.CreatedAt,
                    UpdatedAt = f.UpdatedAt,
                })
                .ToListAsync(ct);

            return new PagedResult<ShortFounderDto>(
                founders,
                query.Page,
                query.PageSize,
                totalCount);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "error while getting founders");
            return GeneralErrors.DatabaseError("error while getting founders");
        }
    }

    private static IQueryable<Founder> ApplyFilters(IQueryable<Founder> foundersQuery, GetFoundersQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string search = query.Search.Trim();
            foundersQuery = foundersQuery.Where(f =>
                f.FullName.FirstName.Contains(search)
                || f.FullName.LastName.Contains(search)
                || (f.FullName.Patronymic != null && f.FullName.Patronymic.Contains(search))
                || f.Inn.Value.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(query.FirstName))
        {
            string firstName = query.FirstName.Trim();
            foundersQuery = foundersQuery.Where(f => f.FullName.FirstName.Contains(firstName));
        }

        if (!string.IsNullOrWhiteSpace(query.LastName))
        {
            string lastName = query.LastName.Trim();
            foundersQuery = foundersQuery.Where(f => f.FullName.LastName.Contains(lastName));
        }

        if (!string.IsNullOrWhiteSpace(query.Inn))
        {
            string inn = query.Inn.Trim();
            foundersQuery = foundersQuery.Where(f => f.Inn.Value.Contains(inn));
        }

        return foundersQuery;
    }

    private static IQueryable<Founder> ApplyOrdering(
        IQueryable<Founder> foundersQuery,
        GetFoundersOrderBy orderBy,
        bool descending)
    {
        return (orderBy, descending) switch
        {
            (GetFoundersOrderBy.LAST_NAME, true) => foundersQuery.OrderByDescending(f => f.FullName.LastName),
            (GetFoundersOrderBy.LAST_NAME, false) => foundersQuery.OrderBy(f => f.FullName.LastName),
            (GetFoundersOrderBy.INN, true) => foundersQuery.OrderByDescending(f => f.Inn.Value),
            (GetFoundersOrderBy.INN, false) => foundersQuery.OrderBy(f => f.Inn.Value),
            (GetFoundersOrderBy.CREATED_AT, true) => foundersQuery.OrderByDescending(f => f.CreatedAt),
            _ => foundersQuery.OrderBy(f => f.CreatedAt),
        };
    }
}
