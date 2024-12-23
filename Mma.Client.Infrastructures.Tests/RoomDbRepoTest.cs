using System.Data.Common;
using Microsoft.Data.Sqlite;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class RoomDbRepoTests
{
    private RoomDbRepo _repo;
    private string _connectionString;
    private string _provider = "Microsoft.Data.Sqlite";
    private string DatabaseFilePath => Path.Join("Resources", "dbTests.sqlite");


    [SetUp]
    public void Setup()
    {
        _connectionString = $"Data Source={DatabaseFilePath};";
        DbProviderFactories.RegisterFactory(_provider, SqliteFactory.Instance);
        InitializeDatabase();
        _repo = new RoomDbRepo(_connectionString, _provider);
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
                              DROP TABLE IF EXISTS Rooms;
                              CREATE TABLE Rooms (
                                idRoom TEXT PRIMARY KEY,
                                roomName TEXT,
                                roomSize INTEGER
                              );

                              INSERT INTO Rooms (idRoom, roomName, roomSize) VALUES ('1', 'Room A', 25);
                              INSERT INTO Rooms (idRoom, roomName, roomSize) VALUES ('2', 'Room B', 40);
                              INSERT INTO Rooms (idRoom, roomName, roomSize) VALUES ('3', 'Room C', 15);
                              """;
        command.ExecuteNonQuery();
    }

    [TearDown]
    public void Cleanup()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DROP TABLE Rooms;";
        command.ExecuteNonQuery();
    }

    [Test]
    public void RetrieveAll_ShouldReturnAllRooms()
    {
        // Act
        var rooms = _repo.RetrieveAll();

        // Assert
        Assert.That(rooms.Count, Is.EqualTo(3));
        Assert.That(rooms[0].Nom, Is.EqualTo("Room A"));
        Assert.That(rooms[1].Nom, Is.EqualTo("Room B"));
        Assert.That(rooms[1].Capacite, Is.EqualTo(40));
    }

    [Test]
    public void RetrieveRoomById_ShouldReturnCorrectRoom()
    {
        // Act
        var room = _repo["2"];

        // Assert
        Assert.That(room, Is.Not.Null);
        Assert.That(room.IdRoom, Is.EqualTo("2"));
        Assert.That(room.Nom, Is.EqualTo("Room B"));
    }

    [Test]
    public void RetrieveRoomById_ShouldThrowIfNotFound() =>
        // Act & Assert
        Assert.That(() => _repo["99"], Throws.InstanceOf<InvalidOperationException>());
}
