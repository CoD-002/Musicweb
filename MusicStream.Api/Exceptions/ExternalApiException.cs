namespace MusicStream.Api.Exceptions;

public class ExternalApiException : Exception
{
    public ExternalApiException(string message) : base(message) { }
}
