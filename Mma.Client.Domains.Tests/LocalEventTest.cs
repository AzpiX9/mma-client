using Mma.Client.Domains;
using NUnit.Framework.Legacy;

namespace Mma.Client.Domains.Tests;

[TestFixture]
public class LocalEventTest
{
    [Test]
        public void Constructor_ShouldInitializePropertiesCorrectly()
        {
            // Arrange
            string summary = "Test Event";
            DateTime startT = new DateTime(2024, 12, 14, 10, 0, 0); // Saturday
            DateTime endT = new DateTime(2024, 12, 14, 12, 0, 0); // Saturday

            // Act
            var localEvent = new LocalEvent(summary, startT, endT);

        Assert.Multiple(() =>
        {
            // Assert
            Assert.That(summary, Is.EqualTo(localEvent.Summary));
            Assert.That(startT, Is.EqualTo(localEvent.StartT));
            Assert.That(endT, Is.EqualTo(localEvent.EndT));
        });
    }

        [Test]
        public void IsWeekend_ShouldReturnTrue_WhenStartOrEndIsWeekend()
        {
            // Arrange
            var saturdayEvent = new LocalEvent("Saturday Event", new DateTime(2024, 12, 14), new DateTime(2024, 12, 14));
            var sundayEvent = new LocalEvent("Sunday Event", new DateTime(2024, 12, 15), new DateTime(2024, 12, 15));
            var spanningEvent = new LocalEvent("Spanning Event", new DateTime(2024, 12, 13), new DateTime(2024, 12, 15)); // Friday to Sunday

        Assert.Multiple(() =>
        {
            // Act & Assert
            Assert.That(saturdayEvent.IsWeekend());
            Assert.That(sundayEvent.IsWeekend());
            Assert.That(spanningEvent.IsWeekend());
        });
    }

        [Test]
        public void IsWeekend_ShouldReturnFalse_WhenNeitherStartNorEndIsWeekend()
        {
            // Arrange
            var weekdayEvent = new LocalEvent("Weekday Event", new DateTime(2024, 12, 13), new DateTime(2024, 12, 13)); // Friday

            // Act & Assert
            Assert.That(weekdayEvent.IsWeekend(), Is.EqualTo(false));
        }

        [Test]
        public void ServicesProperty_ShouldUpdateCorrectly()
        {
            // Arrange
            var localEvent = new LocalEvent("Test Event", DateTime.Now, DateTime.Now.AddHours(2));
            var services = new HashSet<string> { "Service1", "Service2" };

            // Act
            localEvent.Services = services;

        // Assert
        Assert.That(localEvent.Services, Is.EquivalentTo(services));
        }

        [Test]
        public void ServicesProperty_ShouldClearExistingValuesBeforeUpdating()
        {
            // Arrange
            var localEvent = new LocalEvent("Test Event", DateTime.Now, DateTime.Now.AddHours(2));
            localEvent.Services = new HashSet<string> { "OldService" };
            var newServices = new HashSet<string> { "NewService" };

            // Act
            localEvent.Services = newServices;

            // Assert
            Assert.That(localEvent.Services.Count, Is.EqualTo(1));
        }

        [Test]
        public void Equals_ShouldReturnTrue_ForIdenticalEvents()
        {
            // Arrange
            var event1 = new LocalEvent("Same Event", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));
            var event2 = new LocalEvent("Same Event", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));

        // Act & Assert
        Assert.That(event1 == event2, Is.EqualTo(true));
        Assert.That(event1 != event2, Is.EqualTo(false));
        }

        [Test]
        public void Equals_ShouldReturnFalse_ForDifferentEvents()
        {
            // Arrange
            var event1 = new LocalEvent("Event 1", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));
            var event2 = new LocalEvent("Event 2", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));

            // Act & Assert
            Assert.That(event1, Is.Not.EqualTo(event2));
            Assert.That(event1 == event2, Is.EqualTo(false));
            Assert.That(event1 != event2, Is.EqualTo(true));
        }

        [Test]
        public void EqualsOperator_ShouldReturnTrue_ForIdenticalEvents()
        {
            // Arrange
            var event1 = new LocalEvent("Same Event", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));
            var event2 = new LocalEvent("Same Event", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));

        // Act & Assert
        Assert.That(event1, Is.EqualTo(event2));
        }

        [Test]
        public void EqualsOperator_ShouldReturnFalse_ForDifferentEvents()
        {
            // Arrange
            var event1 = new LocalEvent("Event 1", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));
            var event2 = new LocalEvent("Event 2", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));

        // Act & Assert
        Assert.That(event1, Is.Not.EqualTo(event2));
        }

        [Test]
        public void GetHashCode_ShouldBeIdentical_ForIdenticalEvents()
        {
            // Arrange
            var event1 = new LocalEvent("Same Event", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));
            var event2 = new LocalEvent("Same Event", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));

            // Act & Assert
            Assert.That(event1.GetHashCode(), Is.EqualTo(event2.GetHashCode()));
        }

        [Test]
        public void GetHashCode_ShouldBeDifferent_ForDifferentEvents()
        {
            // Arrange
            var event1 = new LocalEvent("Event 1", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));
            var event2 = new LocalEvent("Event 2", new DateTime(2024, 12, 14), new DateTime(2024, 12, 15));

            // Act & Assert
            Assert.That(event1.GetHashCode(), Is.Not.EqualTo(event2.GetHashCode()));
        }

}
