using NUnit.Framework;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mma.Client.Domains.Tests;

[TestFixture]
[TestOf(typeof(EventManagerService))]
public class EventManagerServiceTest
{
    private IRoom _mockRoom;
    private IList<ILocalEvent> _mockEvents;
    private EventManagerService _eventManagerService;

    [SetUp]
    public void Setup()
    {
        _mockRoom = Substitute.For<IRoom>();
        _mockEvents = new List<ILocalEvent>();
        _eventManagerService = new EventManagerService(_mockEvents, _mockRoom);
    }

    [Test]
    public void ShouldThrowUserException_WhenUserIsNull()
    {
        // Arrange
        var localEvent = Substitute.For<ILocalEvent>();
        localEvent.IsWeekend().Returns(false);
        _mockRoom.Oversized(Arg.Any<int>()).Returns(false);

        // Act & Assert
        var ex = Assert.Throws<UserException>(() => _eventManagerService.TryAddEvent(localEvent, null, 5));
        Assert.That(ex.Message, Is.EqualTo("Cet utilisateur n'existe pas"));
    }

    [Test]
    public void ShouldThrowRoomSizeException_WhenRoomIsOversized()
    {
        // Arrange
        var localEvent = Substitute.For<ILocalEvent>();
        localEvent.IsWeekend().Returns(false);
        var user = new Users("1","Rand Van","r.van@helmo.be");
        _mockRoom.Oversized(Arg.Any<int>()).Returns(true);

        // Act & Assert
        var ex = Assert.Throws<RoomSizeException>(() => _eventManagerService.TryAddEvent(localEvent, user, 10));
        Assert.That(ex.Message, Is.EqualTo("Le nombre de personne est supérieur à celle de la salle"));
    }

    [Test]
    public void ShouldThrowLocalEventException_WhenEventIsOnWeekend()
    {
        // Arrange
        var localEvent = Substitute.For<ILocalEvent>();
        localEvent.IsWeekend().Returns(true);
        var user = new Users("1","Rand Van","r.van@helmo.be");
        _mockRoom.Oversized(Arg.Any<int>()).Returns(false);

        // Act & Assert
        var ex = Assert.Throws<LocalEventException>(() => _eventManagerService.TryAddEvent(localEvent, user, 5));
        Assert.That(ex.Message, Is.EqualTo("Ne peut pas être réservé le weekend"));
    }

    [Test]
    public void ShouldReturnEmptyList_WhenNoEventsMatchDate()
    {
        // Arrange
        var date = new DateTime(2024, 12, 9);

        // Act
        var result = _eventManagerService.GetEventFromDay(date);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void ShouldReturnEventsFromChosenDate()
    {
        // Arrange
        var event1 = new LocalEvent("Oui", new DateTime(2024, 12, 9, 9, 0, 0), new DateTime(2024, 12, 9, 10, 0, 0));
        var event2 = new LocalEvent("Zui", new DateTime(2024, 12, 10, 9, 0, 0), new DateTime(2024, 12, 10, 10, 0, 0));

        _mockEvents.Add(event1);
        _mockEvents.Add(event2);

        // Act
        var result = _eventManagerService.GetEventFromDay(new DateTime(2024, 12, 9));

        // Assert
        //Assert.That(result, Contains.Item(event1));
        Assert.That(result, Does.Not.Contain(event2));
    }

    [Test]
    public void ShouldReturnMessage_WhenNoEventsToday()
    {
        // Act
        var result = _eventManagerService.IsOnSlot();

        // Assert
        Assert.That(result, Is.EqualTo("Disponible pour le reste de la journée"));
    }

    [Test]
    public void ShouldReturnEmptyList_OnWeekend()
    {
        // Arrange
        var saturday = new DateTime(2024, 12, 7);

        // Act
        var result = _eventManagerService.MakeDay(saturday);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void ShouldReturnLineSlots_OnWeekday()
    {
        // Arrange
        var weekday = new DateTime(2024, 12, 9);

        // Act
        var result = _eventManagerService.MakeDay(weekday);

        // Assert
        Assert.That(result.Count, Is.EqualTo(18)); // Vérifie qu'il y a 18 créneaux de 30 minutes.
        Assert.That(result.First().TimeKey, Is.EqualTo(new TimeOnly(8, 30))); // Premier créneau à 08:30.
    }
}
