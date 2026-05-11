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

public record DeleteClientCommand(Guid ClientId) : ICommand;

public class DeleteClientCommandValidator : AbstractValidator<DeleteClientCommand>
{
    public DeleteClientCommandValidator()
    {
        RuleFor(c => c.ClientId)
            .NotNull()
            .NotEmpty();
    }
}

public sealed class DeleteClientHandler(
    ITransactionManager transactionManager,
    IClientsRepository clientsRepository,
    ICache cache,
    IValidator<DeleteClientCommand> validator,
    ILogger<DeleteClientHandler> logger)
    : ICommandHandler<DeleteClientCommand>
{
    public async Task<UnitResult<Error>> Handle(DeleteClientCommand command, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        Result<Client, Error> getClientById = await clientsRepository.GetBy(c => c.Id == command.ClientId, ct);
        if (getClientById.IsFailure)
        {
            return getClientById.Error.Type == ErrorType.NOT_FOUND
                ? ClientsErrors.NotFound(command.ClientId)
                : getClientById.Error;
        }

        Client? client = getClientById.Value;
        UnitResult<Error> deleteClient = clientsRepository.Delete(client);
        if (deleteClient.IsFailure)
        {
            return deleteClient.Error;
        }

        UnitResult<Error> saveChanges = await transactionManager.SaveChangesAsync(ct);
        if (saveChanges.IsFailure)
        {
            return saveChanges.Error;
        }

        await cache.RemoveAsync(CacheKeys.ClientById(command.ClientId), ct);
        return UnitResult.Success<Error>();
    }
}
