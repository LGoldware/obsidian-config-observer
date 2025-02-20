namespace ObsidianConfigObserver.Application.Exceptions;

public class ApplicationValidationException : ApplicationException
{
    public IEnumerable<string> Messages { get; } = Enumerable.Empty<string>();

    public ApplicationValidationException(params string[] messages) : base(string.Join(Environment.NewLine, messages))
    {
        Messages = messages;
    }

    public ApplicationValidationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}