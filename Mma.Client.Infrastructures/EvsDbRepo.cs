using Mma.Client.Domains;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures;

public class EvsDbRepo : ICalendarRepo
{
    private string _connectionString;
    private IList<ILocalEvent> _events = new List<ILocalEvent>();
    private string _lastId = string.Empty;
    private readonly string _room;

    public EvsDbRepo(string connectionString, string roomId)
    {
        //_connectionString = $"Server={ip};Port={port};Database={database};User ID={user};Password={password}";
        _connectionString = connectionString;
        _room = roomId;
        Read();
    }

    public void Read()
    {
        _events.Clear();
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        var query = "SELECT * FROM Reservation WHERE salle = @salle";
        using var command = new MySqlCommand(query,connection);
        command.Parameters.AddWithValue("@salle", _room);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var temp = new LocalEvent(
                reader.GetString("description"),
                reader.GetDateTime("jourReservation").Add(reader.GetTimeSpan("debut")),
                reader.GetDateTime("jourReservation").Add(reader.GetTimeSpan("fin")));
            _events.Add(temp);
        }
    }

    public IList<ILocalEvent> RetrieveAll() => _events;

    public ILocalEvent this[string id] => throw new NotImplementedException();

    public void WriteTo(BookingCreating obj, IUsers usr)
    {
        const string query = "INSERT INTO Reservation(salle, matricule, jourReservation, debut, fin, description, nbPersonnes)"+
                             "VALUES(@idSalle, @userMatr, @jour, @debut, @fin, @description, @nbPersonnes); SELECT last_insert_id();";

        if (obj.IsWeekend())
        {
            return;
        }

        using(var connection = new MySqlConnection(_connectionString))
        {
            connection.Open();
            using (var command = new MySqlCommand(query,connection))
            {
                command.Parameters.AddWithValue("@idSalle",obj.SalleId);
                command.Parameters.AddWithValue("@userMatr",obj.UserMatr);
                command.Parameters.AddWithValue("@jour",obj.Debut.Date);
                command.Parameters.AddWithValue("@debut",obj.Debut);
                command.Parameters.AddWithValue("@fin",obj.Fin);
                command.Parameters.AddWithValue("@description",obj.Description);
                command.Parameters.AddWithValue("@nbPersonnes",obj.NbPeople);
                _lastId = command.ExecuteScalar().ToString();

                _events.Add(obj.ToLocalEvent());

            }
        }
    }

    public string LastId => _lastId;

    public string Connection => _connectionString;
}
