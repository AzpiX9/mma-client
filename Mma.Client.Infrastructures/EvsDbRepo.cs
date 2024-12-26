using System.Data;
using System.Data.Common;
using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class EvsDbRepo : ICalendarRepo
{
    private string _connectionString;
    private IList<ILocalEvent> _events = new List<ILocalEvent>();
    private string _lastId = string.Empty;
    private readonly string _room;
    private readonly string _provider;

    public EvsDbRepo(string connectionString, string provider, string roomId)
    {
        _provider = provider;
        //_connectionString = $"Server={ip};Port={port};Database={database};User ID={user};Password={password}";
        _connectionString = connectionString;
        _room = roomId;
        Read();
    }

    public void Read()
    {
        _events.Clear();
        var factory = DbProviderFactories.GetFactory(_provider);

        using var connection = factory.CreateConnection();
        connection.ConnectionString = _connectionString;
        connection.Open();
        var query = "SELECT * FROM Reservation WHERE salle = @salle";
        using var command = connection.CreateCommand();
        command.CommandText = query;
        var param = command.CreateParameter();
        param.ParameterName = "@salle";
        param.Value = _room;
        param.DbType = DbType.String;
        command.Parameters.Add(param);
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            var dateJour = reader.GetValue(reader.GetOrdinal("jourReservation")).ToString();
            var debutTime = reader.GetValue(reader.GetOrdinal("debut")).ToString();
            var finTime = reader.GetValue(reader.GetOrdinal("fin")).ToString();
            var temp = new LocalEvent(
                (string) reader["description"],
                DateTime.Parse(dateJour).Add(TimeSpan.Parse(debutTime)),
                DateTime.Parse(dateJour).Add(TimeSpan.Parse(finTime)));
            _events.Add(temp);
        }
    }

    public IList<ILocalEvent> RetrieveAll() => _events;

    public ILocalEvent this[string id] => throw new NotImplementedException();

    public void WriteTo(BookingCreating obj, IUsers usr)
    {
        var factory = DbProviderFactories.GetFactory(_provider);
        var query = "INSERT INTO Reservation(salle, matricule, jourReservation, debut, fin, description, nbPersonnes)"+
                             "VALUES(@idSalle, @userMatr, @jour, @debut, @fin, @description, @nbPersonnes);"+DialectInsertedID();

        if (obj.IsWeekend())
        {
            return;
        }

        using var connection = factory.CreateConnection();
        connection.ConnectionString = _connectionString;
        connection.Open();
        using var command = factory.CreateCommand();
        command.Connection = connection;
        command.CommandText = query;
        command.Parameters.Add(CreateParameter(command,"@idSalle",obj.SalleId,DbType.String));
        command.Parameters.Add(CreateParameter(command,"@userMatr",obj.UserMatr,DbType.String));
        command.Parameters.Add(CreateParameter(command,"@jour",obj.Debut.Date,DbType.String));
        command.Parameters.Add(CreateParameter(command,"@debut",obj.Debut,DbType.String));
        command.Parameters.Add(CreateParameter(command,"@fin",obj.Fin,DbType.String));
        command.Parameters.Add(CreateParameter(command,"@description",obj.Description,DbType.String));
        command.Parameters.Add(CreateParameter(command,"@nbPersonnes",obj.NbPeople,DbType.Int32));
        _lastId = command.ExecuteScalar().ToString();

        _events.Add(BookingDTO.ChangeToLE(obj));
    }

    private string DialectInsertedID() =>
        _provider switch
        {
            //INSERER D'AUTRES DB
            // UwU
            "Microsoft.Data.Sqlite" => "SELECT last_insert_rowid();",
            _ => "SELECT last_insert_id();"
        };

    private static DbParameter CreateParameter(DbCommand baseCommand,string parameterName, object value, DbType dbType)
    {
        var param = baseCommand.CreateParameter();
        param.ParameterName = parameterName;
        param.Value = value;
        param.DbType = dbType;
        return param;
    }

    public string LastId => _lastId;

    public string Connection => _connectionString;
}
