namespace Mma.Client.Domains;

public class LocalEventException : Exception
{
    public LocalEventException()
    {
    }

    public LocalEventException(string message) : base(message)
    {
    }
}
