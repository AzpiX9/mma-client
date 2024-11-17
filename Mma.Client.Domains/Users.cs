namespace Mma.Client.Domains;

using System.Text.RegularExpressions;

public record Users : IUsers
{
    private string _email;

    public string IdUser { get; init; }
    public string NomFull { get; init; } = "John Doe";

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

    public Users(string idUser, string fullName = "John Doe", string email = "j.doe@helmo.be")
    {
        if (!IsValidName(fullName))
        {
            throw new UserException($"The name '{fullName}' is invalid.");
        }

        IdUser = idUser;
        NomFull = fullName;
        EMail = email;
    }

    public bool IsValidEmail(string email)
    {
        var regex = new Regex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$");
        return regex.IsMatch(email);
    }

    public bool IsValidName(string name)
    {
        var regex = new Regex(@"^[a-zA-Z\s-_]+$");
        return !string.IsNullOrWhiteSpace(name) && regex.IsMatch(name);
    }
}
