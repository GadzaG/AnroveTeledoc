using AnroveTeledoc.Application.Abstractions.Cache;
using AnroveTeledoc.Application.Abstractions.Core;
using AnroveTeledoc.Application.Abstractions.Database;
using AnroveTeledoc.Application.Abstractions.Database.Repositories;
using AnroveTeledoc.Application.Abstractions.Validation;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Application.Features.Clients;

public record RemoveFounderFromClientCommand(Guid ClientId, Guid FounderId) : ICommand;

public class RemoveFounderFromClientCommandValidator : AbstractValidator<RemoveFounderFromClientCommand>
{
    public RemoveFounderFromClientCommandValidator()
    {
        RuleFor(x => x.ClientId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.FounderId)
            .NotNull()
            .NotEmpty();
    }
}

public sealed class RemoveFounderFromClientHandler(
    ITransactionManager transactionManager,
    IClientFoundersRepository clientFoundersRepository,
    ICache cache,
    IValidator<RemoveFounderFromClientCommand> validator,
    ILogger<RemoveFounderFromClientHandler> logger) : ICommandHandler<RemoveFounderFromClientCommand>
{
    public async Task<UnitResult<Error>> Handle(RemoveFounderFromClientCommand command, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        Result<ClientFounder, Error> getClientFounder = await clientFoundersRepository.GetBy(
            cf => cf.ClientId == command.ClientId && cf.FounderId == command.FounderId,
            ct);

        if (getClientFounder.IsFailure)
        {
            return getClientFounder.Error.Type == ErrorType.NOT_FOUND
                ? ClientsErrors.FounderRelationNotFound(command.ClientId, command.FounderId)
                : getClientFounder.Error;
        }

        UnitResult<Error> deleteClientFounder = clientFoundersRepository.Delete(getClientFounder.Value, ct);
        if (deleteClientFounder.IsFailure)
        {
            return deleteClientFounder.Error;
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
