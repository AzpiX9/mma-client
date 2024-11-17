namespace Mma.Client.Domains;

public interface IUsers
{
    string IdUser { get; }

    string NomFull { get; }

    string EMail { get; }

    bool IsValidName(string name);

    bool IsValidEmail(string email);
}
