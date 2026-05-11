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

namespace AnroveTeledoc.Application.Features.Clients;

public record GetClientByIdQuery(Guid ClientId) : IQuery;

public class GetClientByIdQueryValidator : AbstractValidator<GetClientByIdQuery>
{
    public GetClientByIdQueryValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty()
            .WithError(GeneralErrors.ValueIsInvalid("clientId"));
    }
}

public sealed class GetClientByIdHandler(
    IReadDbContext readDbContext,
    ICache cache,
    IValidator<GetClientByIdQuery> validator,
    ILogger<GetClientByIdHandler> logger) : IQueryHandlerWithResult<ClientDto, GetClientByIdQuery>
{
    public async Task<Result<ClientDto, Error>> Handle(GetClientByIdQuery query, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(query, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        string cacheKey = CacheKeys.ClientById(query.ClientId);
        Result<ClientDto, Error> cachedClient = await cache.GetAsync<ClientDto>(cacheKey, ct);
        if (cachedClient.IsSuccess)
        {
            return cachedClient.Value;
        }

        ClientDto? client = await readDbContext.ClientsQueryable
            .Where(c => c.Id == query.ClientId)
            .Select(c => new ClientDto
            {
                Id = c.Id,
                Title = c.Title.Value,
                Inn = c.Inn.Value,
            })
            .FirstOrDefaultAsync(ct);

        if (client == null)
        {
            return ClientsErrors.NotFound(query.ClientId);
        }

        await cache.SetAsync(
            cacheKey,
            client,
            TimeSpan.FromMinutes(10),
            TimeSpan.FromMinutes(1),
            ct);

        return client;
    }
}
