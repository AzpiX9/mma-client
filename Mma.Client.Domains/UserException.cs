namespace Mma.Client.Domains;

public class UserException : Exception
{
    public UserException()
    {
    }

    public UserException(string message) : base($"{nameof(UserException)} : {message}")
    {
    }
}
