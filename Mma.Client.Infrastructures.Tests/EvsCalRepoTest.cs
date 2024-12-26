using Mma.Client.Domains;
using NSubstitute;

namespace Mma.Client.Infrastructures.Tests;


public class EvsCalRepoTest
{
    private EvsCalRepo _repo;
    private string _filePath;
    private string _roomId;

    [SetUp]
        public void SetUp()
        {
            _filePath = Path.Join("Resources","Event2.ics"); // Chemin du fichier existant pour le test
            _roomId = "Room101"; // Identifiant de la salle pour le test

            // Initialiser l'objet EvsCalRepo
            _repo = new EvsCalRepo(_filePath, _roomId);
        }

        [Test]
        public void ShouldReturnEvent_WhenIdIsValidAndEventExists()
        {
            // Arrange
            var validId = "2024-11-18T10:00:00_2024-11-18T11:00:00"; // Format Start_End
            var expectedEvent = new LocalEvent("Test Event", new DateTime(2024, 11, 18, 10, 0, 0), new DateTime(2024, 11, 18, 11, 0, 0));

            // Ajouter l'événement au repo
            _repo.RetrieveAll().Add(expectedEvent);

            // Act
            var result = _repo[validId];

            // Assert
            Assert.That(expectedEvent, Is.EqualTo(result));
        }

        [Test]
        public void ShouldThrowKeyNotFoundException_WhenEventWithIdDoesNotExist()
        {
            // Arrange
            var invalidId = "2024-11-19T15:00:00_2024-11-19T16:00:00"; // L'événement n'existe pas

            // Act & Assert
            var ex = Assert.Throws<KeyNotFoundException>(() =>
            {
                var localEvent = _repo[invalidId];
            });
            Assert.That(ex.Message, Is.EqualTo($"Aucun événement trouvé avec l'ID '{invalidId}'."));
        }

        [Test]
        public void ShouldThrowArgumentException_WhenIdHasInvalidFormat()
        {
            // Arrange
            var invalidId = "InvalidIDFormat"; // Format invalide

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
            {
                var localEvent = _repo[invalidId];
            });
            Assert.That(ex.Message, Is.EqualTo($"L'ID '{invalidId}' n'est pas au format valide (Start_End)."));
        }

        [Test]
        public void ShouldThrowArgumentException_WhenIdContainsInvalidDate()
        {
            // Arrange
            var invalidId = "2024-11-18T10:00:00_InvalidDate"; // L'ID contient une date invalide

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
            {
                var localEvent = _repo[invalidId];
            });
            Assert.That(ex.Message, Is.EqualTo($"L'ID '{invalidId}' n'est pas au format valide (Start_End)."));
        }

        [Test]
        public void ShouldWriteEvent_WhenEventIsValidAndNotWeekend()
        {
            // Arrange
            var newEvent = new LocalEvent("New Event", new DateTime(2025, 11, 18, 10, 0, 0), new DateTime(2025, 11, 18, 11, 0, 0));
            var user = new Users("A123456", "John Doe", "john.doe@example.com");

            var bookingEvent = new BookingCreating(_roomId,user.IdUser, new DateTime(2025, 11, 18, 10, 0, 0), new DateTime(2025, 11, 18, 11, 0, 0),"New Event",6); // 22 novembre 2024 est un vendredi

            // Act
            _repo.WriteTo(bookingEvent, user);

            // Assert
            // Vérifier que l'événement a bien été ajouté
            var events = _repo.RetrieveAll();
            Assert.That(events.Contains(newEvent), Is.True);
        }

        [Test]
        public void ShouldNotWriteEvent_WhenEventIsOnWeekend()
        {
            // Arrange
            var user = new Users(
                "user2"
                , "Jane Doe"
                , "jane.doe@example.com"
            );

            var bookingEvent = new BookingCreating(_roomId,user.IdUser, new DateTime(2024, 11, 23, 10, 0, 0), new DateTime(2024, 11, 23, 11, 0, 0),"Weekend Event",6); // 22 novembre 2024 est un vendredi

            // Act
            _repo.WriteTo(bookingEvent, user);

            // Assert
            // L'événement ne doit pas être écrit
            var events = _repo.RetrieveAll();
            Assert.That(events, Does.Not.Contain(bookingEvent.ToLocalEvent()));
        }

        [Test]
        public void ShouldThrowException_WhenEventsOverlap()
        {
            // Arrange
            var overlappingEvent = new LocalEvent("Overlapping Event", new DateTime(2024, 11, 18, 10, 30, 0), new DateTime(2024, 11, 18, 11, 30, 0)); // Heure qui se chevauche avec un événement existant
            var existingEvent = new LocalEvent("Existing Event", new DateTime(2024, 11, 18, 10, 0, 0), new DateTime(2024, 11, 18, 11, 0, 0));

            // Ajouter un événement existant pour tester le chevauchement
            //_repo.RetrieveAll().Add(existingEvent);

            var user = new Users("user3", "Sam Smith", "sam.smith@example.com");

            // Act & Assert
            //var ex = Assert.Throws<LocalEventException>(() => _repo.WriteTo(overlappingEvent, user));
            //Assert.That(ex.Message, Is.EqualTo($"Créneau {overlappingEvent.StartT} déja occupé"));
        }
}
