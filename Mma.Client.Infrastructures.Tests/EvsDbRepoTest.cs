using System.Data.Common;
using Microsoft.Data.Sqlite;
using Mma.Client.Domains;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class EvsDbRepoTest
{
    private EvsDbRepo _repo;
    private string DatabaseFilePath => Path.Join("Resources", "dbTests.sqlite");
    private string ConnectionString => $"Data Source={DatabaseFilePath};";
    private string _provider = "Microsoft.Data.Sqlite";
    private SqliteConnection _connection;
    private readonly IUsers _user = new Users("A123456","Jean Dupont","j.dupont@helmo.be");

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection(ConnectionString);
        _connection.Open();
        // Vérification que le fichier SQLite existe
        if (!File.Exists(DatabaseFilePath))
        {
            throw new FileNotFoundException($"Le fichier de base de données SQLite est introuvable : {DatabaseFilePath}");
        }

        DbProviderFactories.RegisterFactory(_provider, SqliteFactory.Instance);
        SeedData();
    }

    private void SeedData()
    {
        // Ajouter des données dans la table Reservation
        var factory = DbProviderFactories.GetFactory(_provider);
        using var connection = factory.CreateConnection();
        connection.ConnectionString = ConnectionString;
        connection.Open();

        using var command = connection.CreateCommand();
        command.Connection = connection;
        command.CommandText = """
                                          DROP TABLE IF EXISTS Reservation;
                                          CREATE TABLE Reservation (
                                              idReservation INTEGER PRIMARY KEY AUTOINCREMENT,
                                              salle VARCHAR(5),matricule VARCHAR(7),
                                              jourReservation VARCHAR(11),debut VARCHAR(11),fin VARCHAR(11),description VARCHAR(25),
                                              nbPersonnes INTEGER);

                                          INSERT INTO Reservation (salle, matricule, jourReservation, debut, fin, description, nbPersonnes)
                                          VALUES
                                              ('A101', '12345', '2024-12-13', '08:00:00', '10:00:00', 'Morning Meeting', 10),
                                              ('B202', '54321', '2024-12-14', '14:00:00', '16:00:00', 'Weekend Event', 20);

                              """;
        command.ExecuteNonQuery();
    }

    [TearDown]
    public void Cleanup()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DROP TABLE Reservation;";
        command.ExecuteNonQuery();
        _connection.Dispose();
    }

    [Test]
    public void Read_ShouldRetrieveAllEvents()
    {
        // Arrange
        var repo = new EvsDbRepo(ConnectionString, _provider, "A101");

        // Act
        var events = repo.RetrieveAll();

        // Assert
        Assert.That(events, Has.Count.EqualTo(1));
        Console.WriteLine(string.Join(',', events));
        var event1 = events[0];
        Assert.Multiple(() =>
        {
            Assert.That(event1.Summary, Is.EqualTo("Morning Meeting"));
            Assert.That(new DateTime(2024, 12, 13, 8, 0, 0), Is.EqualTo(event1.StartT));
            Assert.That(new DateTime(2024, 12, 13, 10, 0, 0), Is.EqualTo(event1.EndT));
        });
    }

    [Test]
    public void ShouldWriteToDatabaseOnWeekday()
    {
        var repo = new EvsDbRepo(ConnectionString, _provider, "A101");
        var booking = new BookingCreating
        (
            "A101",
            "A123456",
            new DateTime(2024, 12, 26),  // A Thursday
            new DateTime(2024, 12, 26, 14, 0, 0),
            "Meeting",
            10
        );

        repo.WriteTo(booking, _user);

        var count = GetReservationCount();
        Assert.That(count,Is.EqualTo(3));
    }

    [Test]
    public void Should_WriteOnDB_WithCorrectParameters()
    {
        var repo = new EvsDbRepo(ConnectionString, _provider, "A101");
        var booking = new BookingCreating
        (
             "A101",
             "A123456",
             new DateTime(2024, 12, 26, 9, 0, 0),
             new DateTime(2024, 12, 26, 11, 0, 0),
             "Training",
             20
        );

        repo.WriteTo(booking, _user);

        var count = GetReservationCount();
        Assert.That(count, Is.EqualTo(3));
    }

    private int GetReservationCount()
    {
        var command = _connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Reservation";
        return Convert.ToInt32(command.ExecuteScalar());
    }
}
