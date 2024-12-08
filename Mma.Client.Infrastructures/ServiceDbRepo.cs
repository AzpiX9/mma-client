using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures;

public class ServiceDbRepo : IServiceRepo
{
    private readonly string _connectionString;
    private IList<string> _possiblesServices = new List<string>();

    public ServiceDbRepo(string ip, int port, string database, string user, string password)
    {
        _connectionString = $"Server={ip};Port={port};Database={database};User ID={user};Password={password}";
        Read();
    }

    public void Read()
    {
        _possiblesServices.Clear();
        using (var connection = new MySqlConnection(_connectionString))
        {
            connection.Open();
            var query = "SELECT * FROM Services";
            using (var command = new MySqlCommand(query,connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var description = reader.GetString("Description");
                        _possiblesServices.Add(description);
                    }
                }
            }
        }
    }

    public IList<string> RetrieveAll() => _possiblesServices;

    public string this[string id] => throw new NotImplementedException();

    public void WriteServices(IList<string> services, string bookingId)
    {

    }
}
