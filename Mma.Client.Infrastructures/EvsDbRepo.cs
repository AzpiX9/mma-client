using Mma.Client.Domains;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures;

public class EvsDbRepo : ICalendarRepo
{
    private string _connectionString;
    private IList<ILocalEvent> _events = new List<ILocalEvent>();

    public EvsDbRepo(string ip, int port, string database, string user, string password)
    {
        _connectionString = $"Server={ip};Port={port};Database={database};User ID={user};Password={password}";
        Read();
    }

    public void Read()
    {
        _events.Clear();
        using (var connection = new MySqlConnection(_connectionString))
        {
            connection.Open();
            var query = "SELECT * FROM Reservation";
            using (var command = new MySqlCommand(query,connection))
            {
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var temp = new LocalEvent(
                        reader.GetString("description"),
                        reader.GetDateTime("jourReservation").Add(reader.GetTimeSpan("debut")),
                        reader.GetDateTime("jourReservation").Add(reader.GetTimeSpan("fin")));
                    _events.Add(temp);
                }

                reader.Dispose();
            }
        }
    }

    public IList<ILocalEvent> RetrieveAll() => _events;

    public ILocalEvent this[string id] => throw new NotImplementedException();

    public void WriteTo(ILocalEvent obj, IUsers usr) => throw new NotImplementedException();
}
