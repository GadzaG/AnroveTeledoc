using AnroveTeledoc.Application.Abstractions.Cache;
using AnroveTeledoc.Application.Abstractions.Core;
using AnroveTeledoc.Application.Abstractions.Database;
using AnroveTeledoc.Application.Abstractions.Validation;
using AnroveTeledoc.Contracts;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Application.Features.Founders;

public record GetFounderByIdQuery(Guid FounderId) : IQuery;

public class GetFounderByIdQueryValidator : AbstractValidator<GetFounderByIdQuery>
{
    public GetFounderByIdQueryValidator()
    {
        RuleFor(x => x.FounderId)
            .NotEmpty()
            .WithError(GeneralErrors.ValueIsInvalid("founderId"));
    }
}

public sealed class GetFounderByIdHandler(
    IReadDbContext readDbContext,
    ICache cache,
    IValidator<GetFounderByIdQuery> validator,
    ILogger<GetFounderByIdHandler> logger) : IQueryHandlerWithResult<FounderDto, GetFounderByIdQuery>
{
    public async Task<Result<FounderDto, Error>> Handle(GetFounderByIdQuery query, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(query, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        string cacheKey = CacheKeys.FounderById(query.FounderId);
        Result<FounderDto, Error> cachedFounder = await cache.GetAsync<FounderDto>(cacheKey, ct);
        if (cachedFounder.IsSuccess)
        {
            return cachedFounder.Value;
        }

        FounderDto? founder = await readDbContext.FoundersQueryable
            .Where(f => f.Id == query.FounderId)
            .Select(f => new FounderDto
            {
                Id = f.Id,
                FirstName = f.FullName.FirstName,
                LastName = f.FullName.LastName,
                Patronymic = f.FullName.Patronymic,
                Inn = f.Inn.Value,
                CreatedAt = f.CreatedAt,
                UpdatedAt = f.UpdatedAt,
            })
            .FirstOrDefaultAsync(ct);

        if (founder == null)
        {
            return FoundersErrors.NotFound(query.FounderId);
        }

        await cache.SetAsync(
            cacheKey,
            founder,
            TimeSpan.FromMinutes(10),
            TimeSpan.FromMinutes(1),
            ct);

        return founder;
    }
}
