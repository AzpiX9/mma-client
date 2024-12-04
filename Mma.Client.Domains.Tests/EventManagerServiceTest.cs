using NSubstitute;

namespace Mma.Client.Domains.Tests;

[TestFixture]
[TestOf(typeof(EventManagerService))]
public class EventManagerServiceTest
{
        private ICalendarRepo _repo;
        private Room _room;
        private EventManagerService _eventManagerService;

        [SetUp]
        public void SetUp()
        {
            // Créer une simulation de ICalendarRepo avec NSubstitute
            _repo = Substitute.For<ICalendarRepo>();

            // Créer une instance de Room
            _room = new Room("R01", "Salle de réunion", 20);

            // Initialiser EventManagerService
            _eventManagerService = new EventManagerService(_repo.RetrieveAll(), _room);
        }

        [Test]
        public void ShouldRetrieveEventsOnCurrentDay_WhenInitialized()
        {
            // Arrange
            var eventsList = new List<ILocalEvent>
            {
                new LocalEvent("Event 1", DateTime.Now.AddHours(1), DateTime.Now.AddHours(2)),
                new LocalEvent("Event 2", DateTime.Now.AddHours(3), DateTime.Now.AddHours(4))
            };
            _repo.RetrieveAll().Returns(eventsList);

            // Act
            _eventManagerService = new EventManagerService(_repo.RetrieveAll(), _room);
            var result = _eventManagerService.EventsDay;

            // Assert
            Assert.That(result, Is.EquivalentTo(eventsList.Where(ev => DateTime.Now < ev.EndT).OrderBy(ev => ev.StartT).ToList()));
        }

        [Test]
        public void ShouldReturnEventsOfSpecificDay_WhenGetEventFromDayIsCalled()
        {
            // Arrange
            var date = DateTime.Now.Date;
            var eventsList = new List<ILocalEvent>
            {
                new LocalEvent("Event 1", date.AddHours(1), date.AddHours(2)),
                new LocalEvent("Event 2", date.AddHours(3), date.AddHours(4))
            };
            _repo.RetrieveAll().Returns(eventsList);

            // Act
            var result = _eventManagerService.GetEventFromDay(date);

            // Assert
            Assert.That(result, Is.EquivalentTo(eventsList.Where(ev => ev.StartT.Date == date).ToList()));
        }

        [Test]
        public void ShouldReturnAvailableMessage_WhenNoEventsInCurrentSlot()
        {
            // Arrange
            _eventManagerService.GetEventFromDay(Arg.Any<DateTime>()).Returns(new List<ILocalEvent>());

            // Act
            var result = _eventManagerService.IsOnSlot();

            // Assert
            Assert.That(result, Is.EqualTo("Disponible pour le reste de la journée"));
        }

        [Test]
        public void ShouldReturnCurrentSlot_WhenThereIsAnEventInProgress()
        {
            // Arrange
            var now = DateTime.Now;
            var eventsList = new List<ILocalEvent>
            {
                new LocalEvent("Event 1", now.AddMinutes(-30), now.AddMinutes(30))
            };
            _eventManagerService.GetEventFromDay(Arg.Any<DateTime>()).Returns(eventsList);

            // Act
            var result = _eventManagerService.IsOnSlot();

            // Assert
            Assert.That(result, Is.EqualTo($"Créneau de {eventsList.First().StartT.ToShortTimeString()}"));
        }

        [Test]
        public void ShouldReturnNextSlot_WhenThereAreFutureEvents()
        {
            // Arrange
            var now = DateTime.Now;
            var eventsList = new List<ILocalEvent>
            {
                new LocalEvent("Event 1", now.AddHours(1), now.AddHours(2))
            };
            _eventManagerService.GetEventFromDay(Arg.Any<DateTime>()).Returns(eventsList);

            // Act
            var result = _eventManagerService.IsOnSlot();

            // Assert
            Assert.That(result, Is.EqualTo($"Prochain à {eventsList.First().StartT.ToShortTimeString()}"));
        }

        [Test]
        public void ShouldReturnSecondNextSlot_WhenMultipleFutureEventsExist()
        {
            // Arrange
            var now = DateTime.Now;
            var eventsList = new List<ILocalEvent>
            {
                new LocalEvent("Event 1", now.AddHours(1), now.AddHours(2)),
                new LocalEvent("Event 2", now.AddHours(3), now.AddHours(4))
            };
            _eventManagerService.GetEventFromDay(Arg.Any<DateTime>()).Returns(eventsList);

            // Act
            var result = _eventManagerService.IsOnSlot();

            // Assert
            Assert.That(result, Is.EqualTo($"Prochain à {eventsList.Skip(1).First().EndT.ToShortTimeString()}"));
        }

        [Test]
        public void ShouldThrowRoomSizeException_WhenNumberOfPeopleExceedsCapacity()
        {
            // Arrange
            var localEvent = new LocalEvent("Event 1", DateTime.Now, DateTime.Now.AddHours(1));
            var users = new Users("1", "John Doe", "johndoe@example.com");

            // Act & Assert
            Assert.Throws<RoomSizeException>(() => _eventManagerService.TryAddEvent(localEvent, users, _room.Capacite + 1));
        }

        [Test]
        public void ShouldThrowUserException_WhenUserIsNull()
        {
            // Arrange
            var localEvent = new LocalEvent("Event 1", DateTime.Now, DateTime.Now.AddHours(1));

            // Act & Assert
            Assert.Throws<UserException>(() => _eventManagerService.TryAddEvent(localEvent, null, 5));
        }

        [Test]
        public void ShouldCallWriteTo_WhenValidDataIsProvided()
        {
            // Arrange
            var localEvent = new LocalEvent("Event 1", DateTime.Now, DateTime.Now.AddHours(1));
            var users = new Users("1", "John Doe", "johndoe@example.com");
            var nbrPeople = 5;

            // Act
            _eventManagerService.TryAddEvent(localEvent, users, nbrPeople);

            // Assert
            _repo.Received(1).WriteTo(localEvent, users);
        }

        [Test]
        public void ShouldReturnAvailableLineSlots_WhenMakeDayIsCalledOnWeekday()
        {
            // Arrange
            _eventManagerService.MakeDay(DateTime.Now.Date).Returns(new List<LineSlot>
            {
                new (){TimeKey = new TimeOnly(8,30), Status = "#08fca7"},
                new (){TimeKey = new TimeOnly(9,00), Status = "#e30b45"}
            });

            // Act
            var result = _eventManagerService.MakeDay();

            // Assert
            Assert.That(result.Count, Is.EqualTo(18));
        }

        [Test]
        public void ShouldReturnEmptyList_WhenMakeDayIsCalledOnWeekend()
        {
            // Arrange
            var weekendDate = new DateTime(2024, 11, 18); // Sunday
            _eventManagerService.MakeDay(weekendDate).Returns(new List<LineSlot>());

            // Act
            var result = _eventManagerService.MakeDay(weekendDate);

            // Assert
            Assert.That(result, Is.Empty);
        }
}
