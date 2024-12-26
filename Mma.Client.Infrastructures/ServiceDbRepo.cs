using System.Data;
using System.Data.Common;
using Mma.Client.Domains;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures;

public class ServiceDbRepo : IServiceRepo
{
    private readonly string _provider;
    private readonly string _connectionString;
    private IDictionary<string,string> _possiblesServices = new Dictionary<string,string>();

    public ServiceDbRepo(string connectionString, string provider)
    {
        _connectionString = connectionString;
        _provider = provider;
        //_connectionString = $"Server={ip};Port={port};Database={database};User ID={user};Password={password}";
        Read();
    }

    public void Read()
    {
        _possiblesServices.Clear();
        var factory = DbProviderFactories.GetFactory(_provider);
        using var connection = factory.CreateConnection();
        connection.ConnectionString = _connectionString;
        connection.Open();
        var query = "SELECT * FROM Services";
        using var command = connection.CreateCommand();
        command.CommandText = query;
        command.Connection = connection;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var description = reader.GetString(1);
            var idService = reader.GetInt32(0);
            _possiblesServices[idService.ToString()] = description;
        }
    }

    public IList<string> RetrieveAll() => _possiblesServices.Select(x => x.Value).ToList();

    public string this[string id] => throw new NotImplementedException();

    public void WriteServices(IList<string> services, string bookingId)
    {
        var factory = DbProviderFactories.GetFactory(_provider);
        using var connection = factory.CreateConnection();
        connection.ConnectionString = _connectionString;
        connection.Open();
        var query = "INSERT INTO Reservation_Services(idReservation, idService) VALUES (@idReservation, @idService)";

        using var command = connection.CreateCommand();
        command.CommandText = query;
        command.Connection = connection;

        if (services.Count == 0)
        {
            command.Parameters.Add(CreateParameter(command,"@idReservation", bookingId,DbType.String));
            command.Parameters.Add(CreateParameter(command,"@idService", DBNull.Value,DbType.String));

            command.ExecuteNonQuery();
        }
        else
        {
            foreach (var service in services)
            {
                command.Parameters.Add(CreateParameter(command,"@idReservation", bookingId,DbType.String));
                command.Parameters.Add(CreateParameter(command,"@idService", service,DbType.String));
                command.ExecuteNonQuery();
            }
        }
    }

    private static DbParameter CreateParameter(DbCommand baseCommand,string parameterName, object value, DbType dbType)
    {
        var param = baseCommand.CreateParameter();
        param.ParameterName = parameterName;
        param.Value = value;
        param.DbType = dbType;
        return param;
    }
}
