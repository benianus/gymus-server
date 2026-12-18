namespace gymus_server.Shared.Exceptions;

public class TooManyRequestsException(
    string message = "Too many attempts. Please try again later."
) : Exception(message)
{ }
