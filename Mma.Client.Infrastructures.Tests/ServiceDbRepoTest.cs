using System.Data.Common;
using Microsoft.Data.Sqlite;
using Mma.Client.Infrastructures;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class ServiceDbRepoTest
{
    private string DatabaseFilePath => Path.Join("Resources", "dbTests.sqlite");
    private string ConnectionString => $"Data Source={DatabaseFilePath};";
    private string _provider = "Microsoft.Data.Sqlite";

    private ServiceDbRepo _serviceDbRepo;
    private SqliteConnection _connection;

    [SetUp]
    public void SetUp()
    {
        DbProviderFactories.RegisterFactory(_provider, SqliteFactory.Instance);
        _connection = new SqliteConnection(ConnectionString);
        _connection.Open();

        var command = _connection.CreateCommand();
        command.CommandText = @"CREATE TABLE IF NOT EXISTS Reservation (
            salle TEXT,
            matricule TEXT,
            jourReservation TEXT,
            debut TEXT,
            fin TEXT,
            description TEXT,
            nbPersonnes INTEGER
        );
        CREATE TABLE IF NOT EXISTS Services (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            description TEXT
        );
        INSERT INTO Services (description) VALUES ('Service1'), ('Service2');

        CREATE TABLE IF NOT EXISTS Reservation_Services (
            idReservation TEXT,
            idService TEXT
        );";
        command.ExecuteNonQuery();

        _serviceDbRepo = new ServiceDbRepo(_connection.ConnectionString, _provider);
    }

    [TearDown]
    public void TearDown()
    {
        var command = _connection.CreateCommand();
        command.CommandText = @"DROP TABLE Reservation;
                                DROP TABLE Services;
                                DROP TABLE Reservation_Services;";
        command.ExecuteNonQuery();
        _connection.Dispose();
    }

    [Test]
    public void Should_InsertsCorrectly()
    {
        var services = new List<string> { "1", "2" };
        _serviceDbRepo.WriteServices(services, "123");

        var command = _connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Reservation_Services";
        var count = Convert.ToInt32(command.ExecuteScalar());

        Assert.That(count, Is.EqualTo(2));
    }

    [Test]
    public void ShouldGetServices()
    {
        _serviceDbRepo.Read();

        var services = _serviceDbRepo.RetrieveAll();
        Assert.That(services.Count, Is.EqualTo(2));
        Assert.That(services.Contains("Service1"));
        Assert.That(services.Contains("Service2"));
    }
}
