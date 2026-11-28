namespace M08.LayeredDdd.Application.Cqrs;

public interface ICommandValidator<in TCommand>
{
    IReadOnlyList<string> Validate(TCommand command);
}

public sealed class CommandValidationException(IReadOnlyList<string> errors)
    : Exception("Komut doğrulaması başarısız: " + string.Join(" | ", errors))
{
    public IReadOnlyList<string> Errors { get; } = errors;
}

public sealed class ValidationBehavior<TCommand, TResult>(IEnumerable<ICommandValidator<TCommand>> validators)
    : ICommandPipelineBehavior<TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    public Task<TResult> HandleAsync(
        TCommand command, Func<Task<TResult>> next, CancellationToken cancellationToken = default)
    {
        var errors = validators
            .SelectMany(validator => validator.Validate(command))
            .ToList();

        if (errors.Count > 0)
        {
            throw new CommandValidationException(errors);
        }

        return next();
    }
}
