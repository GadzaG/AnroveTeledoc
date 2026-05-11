using AnroveTeledoc.Application.Abstractions.Cache;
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

public record UpdateFounderCommand(
    Guid FounderId,
    string FirstName,
    string LastName,
    string? Patronymic,
    string Inn) : ICommand;

public class UpdateFounderCommandValidator : AbstractValidator<UpdateFounderCommand>
{
    public UpdateFounderCommandValidator()
    {
        RuleFor(x => x.FounderId)
            .NotEmpty()
            .WithError(GeneralErrors.ValueIsInvalid("founderId"));

        RuleFor(x => x)
            .MustBeValueObject(x => FullName.Create(x.FirstName, x.LastName, x.Patronymic));

        RuleFor(x => x.Inn)
            .MustBeValueObject(Inn.Create);
    }
}

public sealed class UpdateFounderHandler(
    IReadDbContext readDbContext,
    IFoundersRepository foundersRepository,
    ITransactionManager transactionManager,
    ICache cache,
    IValidator<UpdateFounderCommand> validator,
    ILogger<UpdateFounderHandler> logger) : ICommandHandler<UpdateFounderCommand>
{
    public async Task<UnitResult<Error>> Handle(UpdateFounderCommand command, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        FullName? fullName = FullName.Create(command.FirstName, command.LastName, command.Patronymic).Value;
        Inn? inn = Inn.Create(command.Inn).Value;

        Result<Founder, Error> getFounder = await foundersRepository.GetBy(f => f.Id == command.FounderId, ct);
        if (getFounder.IsFailure)
        {
            return getFounder.Error.Type == ErrorType.NOT_FOUND
                ? FoundersErrors.NotFound(command.FounderId)
                : getFounder.Error;
        }

        bool innAlreadyExists = await readDbContext.FoundersQueryable.AnyAsync(
            f => f.Id != command.FounderId && f.Inn.Value == inn.Value,
            ct);

        if (innAlreadyExists)
        {
            return FoundersErrors.InnAlreadyExists();
        }

        UnitResult<Error> updateFounder = getFounder.Value.Update(fullName, inn);
        if (updateFounder.IsFailure)
        {
            return updateFounder.Error;
        }

        UnitResult<Error> saveChanges = await transactionManager.SaveChangesAsync(ct);
        if (saveChanges.IsFailure)
        {
            return saveChanges.Error;
        }

        await cache.RemoveAsync(CacheKeys.FounderById(command.FounderId), ct);
        return UnitResult.Success<Error>();
    }
}
