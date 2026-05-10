using AnroveTeledoc.Application.Abstractions.Cache;
using AnroveTeledoc.Application.Abstractions.Core;
using AnroveTeledoc.Application.Abstractions.Database;
using AnroveTeledoc.Application.Abstractions.Database.Repositories;
using AnroveTeledoc.Application.Abstractions.Validation;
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

public record AddFounderToClientCommand(Guid ClientId, Guid FounderId) : ICommand;

public class AddFounderToClientCommandValidator : AbstractValidator<AddFounderToClientCommand>
{
    public AddFounderToClientCommandValidator()
    {
        RuleFor(x => x.ClientId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.FounderId)
            .NotNull()
            .NotEmpty();
    }
}

public sealed class AddFounderToClientHandler(
    IReadDbContext readDbContext,
    IClientFoundersRepository clientFoundersRepository,
    ITransactionManager transactionManager,
    ICache cache,
    IValidator<AddFounderToClientCommand> validator,
    ILogger<AddFounderToClientHandler> logger) : ICommandHandler<AddFounderToClientCommand>
{
    public async Task<UnitResult<Error>> Handle(AddFounderToClientCommand command, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        Client? client = await readDbContext.ClientsQueryable.FirstOrDefaultAsync(c => c.Id == command.ClientId, ct);
        if (client == null)
        {
            return ClientsErrors.NotFound(command.ClientId);
        }

        if (client.Type != ClientType.UL)
        {
            return ClientsErrors.IndividualClientCannotHaveFounders();
        }

        bool founderExists = await readDbContext.FoundersQueryable.AnyAsync(f => f.Id == command.FounderId, ct);
        if (!founderExists)
        {
            return FoundersErrors.NotFound(command.FounderId);
        }

        bool alreadyAdded = await readDbContext.ClientFoundersQueryable.AnyAsync(
            cf => cf.ClientId == command.ClientId && cf.FounderId == command.FounderId,
            ct);

        if (alreadyAdded)
        {
            return ClientsErrors.FounderAlreadyAdded();
        }

        Result<ClientFounder, Error> createClientFounder = ClientFounder.Create(command.ClientId, command.FounderId);
        if (createClientFounder.IsFailure)
        {
            return createClientFounder.Error;
        }

        UnitResult<Error> addClientFounder = await clientFoundersRepository.Add(createClientFounder.Value, ct);
        if (addClientFounder.IsFailure)
        {
            return addClientFounder.Error;
        }

        UnitResult<Error> saveChanges = await transactionManager.SaveChangesAsync(ct);
        if (saveChanges.IsFailure)
        {
            return saveChanges.Error;
        }

        await cache.RemoveAsync(CacheKeys.ClientById(command.ClientId), ct);
        await cache.RemoveAsync(CacheKeys.FounderById(command.FounderId), ct);
        return UnitResult.Success<Error>();
    }
}
