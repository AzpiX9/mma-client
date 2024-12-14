using Mma.Client.Domains;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures;

public class ServiceDbRepo : IServiceRepo
{
    private readonly string _connectionString;
    private IDictionary<string,string> _possiblesServices = new Dictionary<string,string>();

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
                        var description = reader.GetString("description");
                        var idService = reader.GetInt32("idService");
                        _possiblesServices[idService.ToString()] = description;
                    }
                }
            }
        }
    }

    public IList<string> RetrieveAll() => _possiblesServices.Select(x => x.Value).ToList();

    public string this[string id] => throw new NotImplementedException();

    public void WriteServices(IList<string> services, string bookingId)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        var query = "INSERT INTO Reservation_Services(idReservation, idService) VALUES (@idReservation, @idService)";

        using (var command = new MySqlCommand(query, connection))
        {
            command.Parameters.Add(new MySqlParameter("@idReservation", MySqlDbType.VarChar));
            command.Parameters.Add(new MySqlParameter("@idService", MySqlDbType.VarChar));

            if (services.Count == 0)
            {
                command.Parameters["@idReservation"].Value = bookingId;
                command.Parameters["@idService"].Value = DBNull.Value;

                command.ExecuteNonQuery();
            }
            else
            {
                foreach (var service in services)
                {
                    command.Parameters["@idReservation"].Value = bookingId;
                    command.Parameters["@idService"].Value = service;

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
