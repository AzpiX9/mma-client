using Mma.Client.Domains;

namespace Mma.Client.Infrastructures.Tests;

public class RoomCsvRepoTest
{
    //Arrange
    private string _filePath = Path.Join("Resources","rooms.csv");


    [Test]
    public void ShouldLoadRoomsFromFile()
    {
        var repo = new RoomCsvRepo(_filePath);

        // Act
        var rooms = repo.RetrieveAll();

        // Assert
        Assert.That(rooms.Count, Is.EqualTo(4));
        Assert.Multiple(() =>
        {
            Assert.That(rooms[0].IdRoom, Is.EqualTo("LC1"));
            Assert.That(rooms[3].IdRoom, Is.EqualTo("LB2"));
            Assert.That(rooms[0].Nom, Is.EqualTo("Learning Center 1"));
            Assert.That(rooms[0].Capacite, Is.EqualTo(20));
        });
    }

    [Test]
    public void ShouldReturnAllRooms()
    {
        var repo = new RoomCsvRepo(_filePath);
        repo.Read();

        // Act
        var rooms = repo.RetrieveAll();

        // Assert
        Assert.That(rooms.Count, Is.EqualTo(4));
    }

    [Test]
    public void ShouldReturnCorrectRoom()
    {
        // Arrange
        var repo = new RoomCsvRepo(_filePath);

        // Act
        var room = repo["LB2"];

        // Assert
        Assert.That(room.IdRoom, Is.EqualTo("LB2"));
        Assert.That(room.Nom, Is.EqualTo("Learning Box 2"));
        Assert.That(room.Capacite, Is.EqualTo(5));
    }

    [Test]
    public void ShouldThrowException_WhenGivenFilepathNotExists() =>
        // Arrange & Act & Assert
        Assert.That(() => new RoomCsvRepo("nonexistent.csv"), Throws.TypeOf<CsvException>());
}
