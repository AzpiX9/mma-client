namespace Mma.Client.Domains;

using System.Text.RegularExpressions;


public record Users : IUsers
{
    private string _email;

    public string IdUser { get; init; }
    public string NomFull { get; init; }

    public string EMail
    {
        get => _email;
        init
        {
            if (!IsValidEmail(value))
            {
                throw new UserException($"The email '{value}' is invalid.");
            }
            _email = value;
        }
    }

    public Users(string idUser, string? fullName, string? email)
    {
        IdUser = idUser;
        NomFull = fullName ?? "John Doe";

        if (!IsValidName(NomFull))
        {
            throw new UserException($"The name '{NomFull}' is invalid.");
        }

        _email = email ?? "j.doe@helmo.be";

        if (!IsValidEmail(_email))
        {
            throw new UserException($"The email '{_email}' is invalid.");
        }
    }

    public bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var regex = new Regex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$");
        return regex.IsMatch(email);
    }

    public bool IsValidName(string name)
    {
        var regex = new Regex(@"^[a-zA-Z\s-_]+$");
        return !string.IsNullOrWhiteSpace(name) && regex.IsMatch(name);
    }
}
