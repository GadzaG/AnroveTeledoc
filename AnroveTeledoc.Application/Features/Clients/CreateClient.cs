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

public record CreateClientCommand(
    string Title,
    string Inn,
    ClientType Type) : ICommand;

public class CreateClientCommandValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientCommandValidator()
    {
        RuleFor(x => x.Title)
            .MustBeValueObject(ClientTitle.Create);

        RuleFor(x => x.Inn)
            .MustBeValueObject(Inn.Create);
    }
}

public sealed class CreateClientHandler(
    IReadDbContext readDbContext,
    IClientsRepository clientsRepository,
    ITransactionManager transactionManager,
    IValidator<CreateClientCommand> validator,
    ILogger<CreateClientHandler> logger) : ICommandHandler<Guid, CreateClientCommand>
{
    public async Task<Result<Guid, Error>> Handle(CreateClientCommand command, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        ClientTitle? title = ClientTitle.Create(command.Title).Value;
        Inn? inn = Inn.Create(command.Inn).Value;

        Client? clientWithSameTitle = await readDbContext.ClientsQueryable
            .FirstOrDefaultAsync(c => c.Title.Value == title.Value, ct);
        if (clientWithSameTitle != null)
        {
            return ClientsErrors.TitleAlreadyExists();
        }

        Client? clientWithSameInn = await readDbContext.ClientsQueryable
            .FirstOrDefaultAsync(c => c.Inn.Value == inn.Value, ct);
        if (clientWithSameInn != null)
        {
            return ClientsErrors.InnAlreadyExists();
        }

        Result<Client, Error> createClient = Client.Create(title, inn, command.Type);
        if (createClient.IsFailure)
        {
            return createClient.Error;
        }

        Client? client = createClient.Value;
        Result<Guid, Error> addClient = await clientsRepository.Add(client, ct);
        if (addClient.IsFailure)
        {
            return addClient.Error;
        }

        UnitResult<Error> saveChanges = await transactionManager.SaveChangesAsync(ct);
        return saveChanges.IsFailure ? saveChanges.Error : client.Id;
    }
}
