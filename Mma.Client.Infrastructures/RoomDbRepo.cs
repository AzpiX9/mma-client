using System.Data;
using System.Data.Common;
using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class RoomDbRepo : IRepo<IRoom>
{
    private string _connectionString;
    private IList<IRoom> _rooms = new List<IRoom>();
    private string _provider;

    public RoomDbRepo(string connectionString, string provider)
    {
        _provider = provider;
        _connectionString = connectionString;
        //_connectionString = $"Server={ip};Port={port};Database={database};User ID={user};Password={password}";
        Read();
    }

    public void Read()
    {
        _rooms.Clear();
        var factory = DbProviderFactories.GetFactory(_provider);
        var query = "SELECT * FROM Rooms";

        using var connection = factory.CreateConnection();
        connection.ConnectionString = _connectionString;
        connection.Open();

        using var command = factory.CreateCommand();
        command.Connection = connection;
        command.CommandText = query;

        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            var temp = new Room(
                reader["idRoom"].ToString(),
                reader["roomName"].ToString(),
                reader.GetInt32(2));
            _rooms.Add(temp);
        }
    }

    public IList<IRoom> RetrieveAll() => _rooms;


    public IRoom this[string id] =>
        _rooms.FirstOrDefault(r => id.Equals(r.IdRoom)) ?? throw new InvalidOperationException();
}
