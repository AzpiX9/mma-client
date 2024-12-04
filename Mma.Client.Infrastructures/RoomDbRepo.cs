using Mma.Client.Domains;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures;

public class RoomDbRepo : IRepo<IRoom>
{
    private string _connectionString;
    private IList<IRoom> _rooms = new List<IRoom>();

    public RoomDbRepo(string ip, int port, string database,string user, string password)
    {
        _connectionString = $"Server={ip};Port={port};Database={database};User ID={user};Password={password}";
        Read();
    }

    public void Read()
    {
        _rooms.Clear();
        using (var connection = new MySqlConnection(_connectionString))
        {
            connection.Open();
            var query = "SELECT * FROM Rooms";
            using (var command = new MySqlCommand(query, connection))
            {
                var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var temp = new Room(
                        reader.GetString(0),
                        reader.GetString(1),
                        reader.GetInt32(2));
                    _rooms.Add(temp);
                }

                reader.Dispose();
            }
        }
    }

    public IList<IRoom> RetrieveAll() => _rooms;


    public IRoom this[string id] =>
        _rooms.FirstOrDefault(r => id.Equals(r.IdRoom)) ?? throw new InvalidOperationException();
}
