using Mma.Client.Domains;

namespace Mma.Client.Domains.Tests;

[TestFixture]
public class RoomTest
{
    [Test]
    public void ShouldSetDefaultValues_WhenNullParametersArePassedToConstructor()
    {
        // Act
        var room = new Room(null!, null!, 0);

        // Assert
        Assert.That(room.IdRoom, Is.EqualTo("R00"));
        Assert.That(room.Nom, Is.EqualTo("Backrooms"));
        Assert.That(room.Capacite, Is.EqualTo(0));
    }

    [Test]
    public void ShouldInitializeProperties_WhenValidParametersArePassedToConstructor()
    {
        // Arrange
        var id = "R01";
        var name = "Conference Room";
        var capacity = 50;

        // Act
        var room = new Room(id, name, capacity);

        // Assert
        Assert.That(room.IdRoom, Is.EqualTo(id));
        Assert.That(room.Nom, Is.EqualTo(name));
        Assert.That(room.Capacite, Is.EqualTo(capacity));
    }

    [Test]
    public void ShouldAllowModificationOfIdRoomProperty()
    {
        // Arrange
        var room = new Room("R01", "Meeting Room", 20);

        // Act
        room.IdRoom = "R02";

        // Assert
        Assert.That(room.IdRoom, Is.EqualTo("R02"));
    }

    [Test]
    public void ShouldAllowModificationOfNomProperty()
    {
        // Arrange
        var room = new Room("R01", "Meeting Room", 20);

        // Act
        room.Nom = "Updated Room Name";

        // Assert
        Assert.That(room.Nom, Is.EqualTo("Updated Room Name"));
    }

    [Test]
    public void ShouldAllowModificationOfCapaciteProperty()
    {
        // Arrange
        var room = new Room("R01", "Meeting Room", 20);

        // Act
        room.Capacite = 100;

        // Assert
        Assert.That(room.Capacite, Is.EqualTo(100));
    }

    [Test]
    public void ShouldHandleZeroCapacity_WhenSetInConstructor()
    {
        // Act
        var room = new Room("R01", "Empty Room", 0);

        // Assert
        Assert.That(room.Capacite, Is.EqualTo(0));
    }

    [Test]
    public void ShouldHandleNegativeCapacity_WhenSetInConstructor()
    {
        // Act
        var room = new Room("R01", "Negative Capacity Room", -10);

        // Assert
        Assert.That(room.Capacite, Is.EqualTo(-10)); // No validation means it accepts the negative value
    }

    [Test]
    public void ShouldReturnTrueWhenCapacityIsOverTheRoomSize()
    {
        var room = new Room("R01", "Meeting Room", 20);
        Assert.That(room.Oversized(21), Is.True);
    }

    [Test]
    public void ShouldReturnFalseWhenCapacityIsUnderTheRoomSize()
    {
        var room = new Room("R01", "Meeting Room", 20);
        Assert.That(room.Oversized(7), Is.False);
    }
}
