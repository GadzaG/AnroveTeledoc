using AnroveTeledoc.Application.Abstractions.Cache;
using AnroveTeledoc.Application.Abstractions.Core;
using AnroveTeledoc.Application.Abstractions.Database;
using AnroveTeledoc.Application.Abstractions.Database.Repositories;
using AnroveTeledoc.Application.Abstractions.Validation;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Models.Enums;
using AnroveTeledoc.Domain.Models.ValueObjects;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Application.Features.Clients;

public record UpdateClientCommand(
    Guid ClientId,
    string Title,
    string Inn,
    ClientType Type) : ICommand;

public class UpdateClientCommandValidator : AbstractValidator<UpdateClientCommand>
{
    public UpdateClientCommandValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty()
            .WithError(GeneralErrors.ValueIsInvalid("clientId"));

        RuleFor(x => x.Title)
            .MustBeValueObject(ClientTitle.Create);

        RuleFor(x => x.Inn)
            .MustBeValueObject(Inn.Create);

        RuleFor(x => x.Type)
            .IsInEnum()
            .WithError(GeneralErrors.ValueIsInvalid("type"));
    }
}

public sealed class UpdateClientHandler(
    IReadDbContext readDbContext,
    IClientsRepository clientsRepository,
    ITransactionManager transactionManager,
    ICache cache,
    IValidator<UpdateClientCommand> validator,
    ILogger<UpdateClientHandler> logger) : ICommandHandler<UpdateClientCommand>
{
    public async Task<UnitResult<Error>> Handle(UpdateClientCommand command, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        ClientTitle? title = ClientTitle.Create(command.Title).Value;
        Inn? inn = Inn.Create(command.Inn).Value;

        Result<Client, Error> getClient = await clientsRepository.GetBy(c => c.Id == command.ClientId, ct);
        if (getClient.IsFailure)
        {
            return getClient.Error.Type == ErrorType.NOT_FOUND
                ? ClientsErrors.NotFound(command.ClientId)
                : getClient.Error;
        }

        bool titleAlreadyExists = await readDbContext.ClientsQueryable.AnyAsync(
            c => c.Id != command.ClientId && c.Title.Value == title.Value,
            ct);

        if (titleAlreadyExists)
        {
            return ClientsErrors.TitleAlreadyExists();
        }

        bool innAlreadyExists = await readDbContext.ClientsQueryable.AnyAsync(
            c => c.Id != command.ClientId && c.Inn.Value == inn.Value,
            ct);

        if (innAlreadyExists)
        {
            return ClientsErrors.InnAlreadyExists();
        }

        if (command.Type == ClientType.IP)
        {
            bool hasFounders = await readDbContext.ClientFoundersQueryable.AnyAsync(
                cf => cf.ClientId == command.ClientId,
                ct);

            if (hasFounders)
            {
                return ClientsErrors.CannotChangeTypeToIndividualWhileHasFounders();
            }
        }

        UnitResult<Error> updateClient = getClient.Value.Update(title, inn, command.Type);
        if (updateClient.IsFailure)
        {
            return updateClient.Error;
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
