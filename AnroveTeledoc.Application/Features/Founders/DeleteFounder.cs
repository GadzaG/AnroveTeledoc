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

namespace AnroveTeledoc.Application.Features.Founders;

public record DeleteFounderCommand(Guid FounderId) : ICommand;

public class DeleteFounderCommandValidator : AbstractValidator<DeleteFounderCommand>
{
    public DeleteFounderCommandValidator()
    {
        RuleFor(x => x.FounderId)
            .NotNull()
            .NotEmpty();
    }
}

public sealed class DeleteFounderHandler(
    ITransactionManager transactionManager,
    IFoundersRepository foundersRepository,
    ICache cache,
    IValidator<DeleteFounderCommand> validator,
    ILogger<DeleteFounderHandler> logger) : ICommandHandler<DeleteFounderCommand>
{
    public async Task<UnitResult<Error>> Handle(DeleteFounderCommand command, CancellationToken ct = default)
    {
        ValidationResult validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            logger.LogWarning("Validation Failed");
            return validationResult.ToError();
        }

        Result<Founder, Error> getFounder = await foundersRepository.GetBy(f => f.Id == command.FounderId, ct);
        if (getFounder.IsFailure)
        {
            return getFounder.Error.Type == ErrorType.NOT_FOUND
                ? FoundersErrors.NotFound(command.FounderId)
                : getFounder.Error;
        }

        UnitResult<Error> deleteFounder = foundersRepository.Delete(getFounder.Value);
        if (deleteFounder.IsFailure)
        {
            return deleteFounder.Error;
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
