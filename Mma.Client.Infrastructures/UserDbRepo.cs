using System.Data.Common;
using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class UserDbRepo : IRepo<Users>
{
    private readonly string _connectionString;
    private readonly IList<Users> _users = new List<Users>();
    private readonly string _provider = string.Empty;


    public UserDbRepo(string connectionString, string provider)
    {
        _provider = provider;
        //_connectionString = $"Server={ip};Port={port};Database={database};User ID={user};Password={password}";
        _connectionString = connectionString;
        Read();
    }

    public void Read()
    {
        _users.Clear();
        var factory = DbProviderFactories.GetFactory(_provider);
        using var connection = factory.CreateConnection();
        connection.ConnectionString = _connectionString;
        connection.Open();
        var query = "SELECT * FROM Member";
        using var command = connection.CreateCommand();
        command.CommandText = query;
        command.Connection = connection;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var temp = new Users(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2));
            _users.Add(temp);
        }
    }

    public IList<Users> RetrieveAll() => _users;

    public Users this[string id]
        => _users.FirstOrDefault(u => id.Equals(u.IdUser))!;
}
