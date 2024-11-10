using Mma.Client.Infrastructures.filesManager;

namespace Mma.Client.Infrastructures.Tests;

public class RoomCsvRepoTest
{

    private string _filePath;

    [SetUp]
    public void Setup() => _filePath = "testRooms.csv";

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }

    [Test]
    public void ShouldLoadRoomsFromFile()
    {
        // Arrange
        File.WriteAllText(_filePath, "R01;Salle A;10\nR02;Salle B;20\n");

        var repo = new RoomCsvRepo(_filePath);

        // Act
        repo.Read();
        var rooms = repo.RetrieveAll();

        // Assert
        Assert.That(rooms.Count, Is.EqualTo(2));
        Assert.That(rooms[0].IdRoom, Is.EqualTo("R01"));
        Assert.That(rooms[1].IdRoom, Is.EqualTo("R02"));
        Assert.That(rooms[0].Nom, Is.EqualTo("Salle A"));
        Assert.That(rooms[0].Capacite, Is.EqualTo(10));
    }

    [Test]
    public void ShouldReturnAllRooms()
    {
        // Arrange
        File.WriteAllText(_filePath, "R01;Salle A;10\nR02;Salle B;20\n");

        var repo = new RoomCsvRepo(_filePath);
        repo.Read();

        // Act
        var rooms = repo.RetrieveAll();

        // Assert
        Assert.That(rooms.Count, Is.EqualTo(2));
    }

    [Test]
    public void ShouldReturnCorrectRoom()
    {
        // Arrange
        File.WriteAllText(_filePath, "R01;Salle A;10\nR02;Salle B;20\n");

        var repo = new RoomCsvRepo(_filePath);

        // Act
        var room = repo["R02"];

        // Assert
        Assert.That(room.IdRoom, Is.EqualTo("R02"));
        Assert.That(room.Nom, Is.EqualTo("Salle B"));
        Assert.That(room.Capacite, Is.EqualTo(20));
    }

    [Test]
    public void ShouldThrowException_WhenGivenFilepathNotExists()
    {
        // Arrange & Act & Assert
        Assert.That(() => new RoomCsvRepo("nonexistent.csv"), Throws.TypeOf<FileNotFoundException>());
    }


}
