using AnroveTeledoc.Application.Abstractions;
using AnroveTeledoc.Application.Abstractions.Core;
using AnroveTeledoc.Application.Abstractions.Database;
using AnroveTeledoc.Application.Abstractions.Validation;
using AnroveTeledoc.Contracts;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Models.Enums;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Application.Features.Clients;

public enum GetClientsOrderBy
{
    CREATED_AT,
    TITLE,
    INN
}

public record GetClientsQuery(
    int Page,
    int PageSize,
    GetClientsOrderBy OrderBy,
    bool Descending = true,
    string? Search = null,
    string? Title = null,
    string? Inn = null,
    ClientType? Type = null) : IQuery;

public class GetClientsQueryValidator : AbstractValidator<GetClientsQuery>
{
    public GetClientsQueryValidator()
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

        RuleFor(x => x.Type)
            .IsInEnum()
            .When(x => x.Type.HasValue)
            .WithError(GeneralErrors.ValueIsInvalid("type"));
    }
}

public sealed class GetClientsHandler(
    IReadDbContext readDbContext,
    IValidator<GetClientsQuery> validator,
    ILogger<GetClientsHandler> logger) : IQueryHandlerWithResult<PagedResult<ShortClientDto>, GetClientsQuery>
{
    public async Task<Result<PagedResult<ShortClientDto>, Error>> Handle(
        GetClientsQuery query,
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
            IQueryable<Client> clientsQuery = readDbContext.ClientsQueryable;

            clientsQuery = ApplyFilters(clientsQuery, query);

            int totalCount = await clientsQuery.CountAsync(ct);

            List<ShortClientDto> clients = await ApplyOrdering(clientsQuery, query.OrderBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(c => new ShortClientDto
                {
                    Id = c.Id,
                    Title = c.Title.Value,
                    Inn = c.Inn.Value,
                    Type = c.Type.ToString(),
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                })
                .ToListAsync(ct);

            return new PagedResult<ShortClientDto>(
                clients,
                query.Page,
                query.PageSize,
                totalCount);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "error while getting clients");
            return GeneralErrors.DatabaseError("error while getting clients");
        }
    }

    private static IQueryable<Client> ApplyFilters(IQueryable<Client> clientsQuery, GetClientsQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string search = query.Search.Trim();
            clientsQuery = clientsQuery.Where(c =>
                c.Title.Value.Contains(search)
                || c.Inn.Value.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(query.Title))
        {
            string title = query.Title.Trim();
            clientsQuery = clientsQuery.Where(c => c.Title.Value.Contains(title));
        }

        if (!string.IsNullOrWhiteSpace(query.Inn))
        {
            string inn = query.Inn.Trim();
            clientsQuery = clientsQuery.Where(c => c.Inn.Value.Contains(inn));
        }

        if (query.Type.HasValue)
        {
            clientsQuery = clientsQuery.Where(c => c.Type == query.Type.Value);
        }

        return clientsQuery;
    }

    private static IQueryable<Client> ApplyOrdering(
        IQueryable<Client> clientsQuery,
        GetClientsOrderBy orderBy,
        bool descending)
    {
        return (orderBy, descending) switch
        {
            (GetClientsOrderBy.TITLE, true) => clientsQuery.OrderByDescending(c => c.Title.Value),
            (GetClientsOrderBy.TITLE, false) => clientsQuery.OrderBy(c => c.Title.Value),
            (GetClientsOrderBy.INN, true) => clientsQuery.OrderByDescending(c => c.Inn.Value),
            (GetClientsOrderBy.INN, false) => clientsQuery.OrderBy(c => c.Inn.Value),
            (GetClientsOrderBy.CREATED_AT, true) => clientsQuery.OrderByDescending(c => c.CreatedAt),
            _ => clientsQuery.OrderBy(c => c.CreatedAt),
        };
    }
}