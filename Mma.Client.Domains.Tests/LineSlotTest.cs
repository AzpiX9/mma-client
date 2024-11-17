using Mma.Client.Domains;

namespace Mma.Client.Domains.Tests;

[TestFixture]
public class LineSlotTest
{
    [Test]
    public void ShouldInitializeProperties_WhenValidValuesAreProvided()
    {
        // Arrange
        var timeKey = new TimeOnly(10, 30);
        var status = "Available";

        // Act
        var lineSlot = new LineSlot { TimeKey = timeKey, Status = status };

        // Assert
        Assert.That(lineSlot.TimeKey, Is.EqualTo(timeKey));
        Assert.That(lineSlot.Status, Is.EqualTo(status));
    }

    [Test]
    public void ShouldBeImmutable_WhenModifiedAfterInitialization()
    {
        // Arrange
        var timeKey = new TimeOnly(10, 30);
        var status = "Available";
        var lineSlot = new LineSlot { TimeKey = timeKey, Status = status };

        // Act
        var updatedLineSlot = lineSlot with { Status = "Occupied" };

        // Assert
        Assert.That(lineSlot.Status, Is.EqualTo("Available")); // Original remains unchanged
        Assert.That(updatedLineSlot.Status, Is.EqualTo("Occupied")); // New copy has updated value
    }

    [Test]
    public void ShouldHaveDefaultValues_WhenNoValuesAreProvided()
    {
        // Act
        var lineSlot = new LineSlot();

        // Assert
        Assert.That(lineSlot.TimeKey, Is.EqualTo(default(TimeOnly)));
        Assert.That(lineSlot.Status, Is.Null.Or.Empty);
    }

    [Test]
    public void ShouldAllowComparison_WhenTwoInstancesAreEqual()
    {
        // Arrange
        var timeKey = new TimeOnly(10, 30);
        var status = "Available";
        var lineSlot1 = new LineSlot { TimeKey = timeKey, Status = status };
        var lineSlot2 = new LineSlot { TimeKey = timeKey, Status = status };

        // Act & Assert
        Assert.That(lineSlot1, Is.EqualTo(lineSlot2));
    }

    [Test]
    public void ShouldAllowComparison_WhenTwoInstancesAreNotEqual()
    {
        // Arrange
        var lineSlot1 = new LineSlot { TimeKey = new TimeOnly(10, 30), Status = "Available" };
        var lineSlot2 = new LineSlot { TimeKey = new TimeOnly(11, 00), Status = "Occupied" };

        // Act & Assert
        Assert.That(lineSlot1, Is.Not.EqualTo(lineSlot2));
    }
}
