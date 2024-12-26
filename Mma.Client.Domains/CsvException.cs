namespace Mma.Client.Domains;

public class CsvException : Exception
{
    public CsvException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
