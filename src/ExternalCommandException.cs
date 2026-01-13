
namespace Codecrafters.Shell;

[Serializable]
internal class ExternalCommandException : Exception
{
    public ExternalCommandException()
    {
    }

    public ExternalCommandException(string? message) : base(message)
    {
    }

    public ExternalCommandException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}