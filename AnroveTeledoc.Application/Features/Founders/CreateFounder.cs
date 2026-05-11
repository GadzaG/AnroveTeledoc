using AnroveTeledoc.Application.Abstractions.Core;
using AnroveTeledoc.Application.Abstractions.Database;
using AnroveTeledoc.Application.Abstractions.Database.Repositories;
using AnroveTeledoc.Application.Abstractions.Validation;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Models.ValueObjects;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Application.Features.Founders;

public record CreateFounderCommand(
    string FirstName,
    string LastName,
    string? Patronymic,
    string Inn) : ICommand;

public class CreateFounderCommandValidator : AbstractValidator<CreateFounderCommand>
{
    public CreateFounderCommandValidator()
    {
        RuleFor(x => x)
            .MustBeValueObject(x => FullName.Create(x.FirstName, x.LastName, x.Patronymic));

        RuleFor(x => x.Inn)
            .MustBeValueObject(Inn.Create);
    }
}

public sealed class CreateFounderHandler(
    IReadDbContext readDbContext,
    IFoundersRepository foundersRepository,
    ITransactionManager transactionManager,
    IValidator<CreateFounderCommand> validator,
    ILogger<CreateFounderHandler> logger) : ICommandHandler<Guid, CreateFounderCommand>
{
    public async Task<Result<Guid, Error>> Handle(CreateFounderCommand command, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        FullName? fullName = FullName.Create(command.FirstName, command.LastName, command.Patronymic).Value;
        Inn? inn = Inn.Create(command.Inn).Value;

        Founder? founderWithSameInn = await readDbContext.FoundersQueryable
            .FirstOrDefaultAsync(f => f.Inn.Value == inn.Value, ct);
        if (founderWithSameInn != null)
        {
            return FoundersErrors.InnAlreadyExists();
        }

        Result<Founder, Error> createFounder = Founder.Create(fullName, inn);
        if (createFounder.IsFailure)
        {
            return createFounder.Error;
        }

        Founder? founder = createFounder.Value;
        Result<Guid, Error> addFounder = await foundersRepository.Add(founder, ct);
        if (addFounder.IsFailure)
        {
            return addFounder.Error;
        }

        UnitResult<Error> saveChanges = await transactionManager.SaveChangesAsync(ct);
        return saveChanges.IsFailure ? saveChanges.Error : founder.Id;
    }
}
