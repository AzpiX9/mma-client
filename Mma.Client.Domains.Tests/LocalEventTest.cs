using Mma.Client.Domains;

namespace Mma.Client.Domains.Tests;

[TestFixture]
public class LocalEventTest
{
    [Test]
        public void ShouldInitializeProperties_WhenValidValuesAreProvided()
        {
            // Arrange
            var summary = "Team Meeting";
            var startTime = new DateTime(2024, 11, 17, 9, 0, 0);
            var endTime = new DateTime(2024, 11, 17, 10, 0, 0);

            // Act
            var localEvent = new LocalEvent(summary, startTime, endTime);

            // Assert
            Assert.That(localEvent.Summary, Is.EqualTo(summary));
            Assert.That(localEvent.StartT, Is.EqualTo(startTime));
            Assert.That(localEvent.EndT, Is.EqualTo(endTime));
        }

        [Test]
        public void ShouldAllowComparison_WhenTwoInstancesAreEqual()
        {
            // Arrange
            var summary = "Team Meeting";
            var startTime = new DateTime(2024, 11, 17, 9, 0, 0);
            var endTime = new DateTime(2024, 11, 17, 10, 0, 0);

            var localEvent1 = new LocalEvent(summary, startTime, endTime);
            var localEvent2 = new LocalEvent(summary, startTime, endTime);

            // Act & Assert
            Assert.That(localEvent1, Is.EqualTo(localEvent2));
        }

        [Test]
        public void ShouldNotBeEqual_WhenInstancesHaveDifferentValues()
        {
            // Arrange
            var localEvent1 = new LocalEvent("Event 1", new DateTime(2024, 11, 17, 9, 0, 0), new DateTime(2024, 11, 17, 10, 0, 0));
            var localEvent2 = new LocalEvent("Event 2", new DateTime(2024, 11, 17, 9, 0, 0), new DateTime(2024, 11, 17, 10, 0, 0));

            // Act & Assert
            Assert.That(localEvent1, Is.Not.EqualTo(localEvent2));
        }


}
