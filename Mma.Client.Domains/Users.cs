using System.Text.RegularExpressions;

namespace Mma.Client.Domains;

public class Users
{
    private string _idUser;
    private string _fullName;
    private string _email;

    public Users(string idUser, string fullName="John Doe", string email="j.doe@helmo.be")
    {
        _idUser = idUser;
        _fullName = fullName ?? "John Doe";
        _email = email;
    }

    public string IdUser
    {
        get => _idUser;
        set => _idUser = value;
    }

    public string NomFull
    {
        get => _fullName;
        set => _fullName = value;
    }

    public string EMail
    {
        get => _email;
        set
        {
            var regex = new Regex(@"^((\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*))$");
            if (regex.IsMatch(value))
            {
                _email = value;
            }
        }
    }
}
