using Mma.Client.Domains;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures;

public class UserDbRepo : IRepo<Users>
{
    private readonly string _connectionString;
    private readonly IList<Users> _users = new List<Users>();


    public UserDbRepo(string ip, int port,string database, string user, string password)
    {
        _connectionString = $"Server={ip};Port={port};Database={database};User ID={user};Password={password}";
        Read();
    }

    public void Read()
    {
        _users.Clear();
        using (var connection = new MySqlConnection(_connectionString))
        {
            connection.Open();
            var query = "SELECT * FROM Member";
            using (var command = new MySqlCommand(query,connection))
            {
                var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var temp = new Users(
                        reader.GetString(0),
                        reader.GetString(1),
                        reader.GetString(2));
                    _users.Add(temp);
                }

                reader.Dispose();
            }
        }


    }

    public IList<Users> RetrieveAll() => _users;

    public Users this[string id]
        => _users.FirstOrDefault(u => id.Equals(u.IdUser))!;
}
