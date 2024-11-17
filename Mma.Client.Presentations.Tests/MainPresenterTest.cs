using NSubstitute;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Mma.Client.Domains;

namespace Mma.Client.Presentations.Tests;

[TestFixture]
public class MainPresenterTest
{
    // private IMainView _view;
    // private IEventManagerService _managerService;
    // private IRepo<Users> _usersRepo;
    // private MainPresenter _presenter;
    //
    // [SetUp]
    // public void SetUp()
    // {
    //     // Créer les substituts pour les dépendances
    //     _view = Substitute.For<IMainView>();
    //     _managerService = Substitute.For<IEventManagerService>();
    //     _usersRepo = Substitute.For<IRepo<Users>>();
    //
    //     // Créer l'instance du présentateur
    //     _presenter = new MainPresenter(_view, _managerService, _usersRepo);
    // }
    //
    // [Test]
    // public void ShouldInitializeView_WhenLaunchIsCalledWithDateLaunch()
    // {
    //     // Arrange
    //     var eventsList = new List<LocalEvent>
    //     {
    //         new LocalEvent("Event 1", new DateTime(2024, 11, 18, 10, 0, 0), new DateTime(2024, 11, 18, 11, 0, 0)) // Lundi
    //     };
    //     var launchDate = new DateTime(2024, 11, 18); // Lundi
    //     _managerService.GetEventFromDay(Arg.Any<DateTime>()).Returns(eventsList);
    //     _managerService.IsOnSlot().Returns("Disponible pour le reste de la journée");
    //     _managerService.MakeDay().Returns(new List<LineSlot>());
    //
    //     // Act
    //     _presenter.Launch("Salle A",launchDate);
    //
    //     // Assert
    //     Assert.That(_view.RoomName, Is.EqualTo("Salle A"));
    //     Assert.That(_view.Items, Is.EquivalentTo(eventsList));
    //     Assert.That(_view.DateOf, Is.EqualTo($"{launchDate.ToLongDateString()}, Disponible pour le reste de la journée"));
    //     Assert.That(_view.OccupationColor, Is.EqualTo("#08fca7"));
    //     Assert.That(_view.WorkingDay.Count, Is.EqualTo(18)); // Vérifie la création de créneaux horaires
    // }
    //
    // [Test]
    // public void ShouldUpdateWorkingDay_WhenDateChosenChangedWithDateLaunch()
    // {
    //     // Arrange
    //     var eventsList = new List<LocalEvent>
    //     {
    //         new LocalEvent("Event 1", new DateTime(2024, 11, 18, 10, 0, 0), new DateTime(2024, 11, 18, 11, 0, 0)) // Lundi
    //     };
    //     var launchDate = new DateTime(2024, 11, 18); // Lundi
    //     _managerService.GetEventFromDay(Arg.Any<DateTime>()).Returns(eventsList);
    //     _managerService.MakeDay(Arg.Any<DateTime>()).Returns(new List<LineSlot>());
    //
    //     // Act
    //     _presenter.Launch("Salle A", launchDate);
    //     _view.DateChosenFrom.Returns(new DateTime(2024, 11, 19)); // Mardi
    //     _view.DateChosenChanged += Raise.EventWith(this, EventArgs.Empty);
    //
    //     // Assert
    //     _managerService.Received(1).MakeDay(new DateTime(2024, 11, 19).Date);
    //     Assert.That(_view.WorkingDay.Count, Is.EqualTo(18));
    // }
    //
    // [Test]
    // public void ShouldShowErrorMessage_WhenDateChosenIsWeekendWithDateLaunch()
    // {
    //     // Arrange
    //     var weekendDate = new DateTime(2024, 11, 23); // Samedi
    //     var launchDate = new DateTime(2024, 11, 18); // Lundi
    //     _managerService.MakeDay(weekendDate).Returns(new List<LineSlot>());
    //     _view.DateChosenFrom.Returns(weekendDate); // Choisir une date du weekend
    //
    //     // Act
    //     _presenter.Launch("Salle A", launchDate);
    //     _view.DateChosenChanged += Raise.EventWith(this, EventArgs.Empty);
    //
    //     // Assert
    //     Assert.That(_view.ErrorMessage, Is.EqualTo("Le weekend n'est pas disponible dans l'application"));
    // }
    //
    // [Test]
    // public void ShouldCallAddEvent_WhenEventIsCreatedWithDateLaunch()
    // {
    //     // Arrange
    //     var user = new Users("1", "John Doe", "johndoe@example.com");
    //     var localEvent = new LocalEvent("Event 1", new DateTime(2024, 11, 18, 10, 0, 0), new DateTime(2024, 11, 18, 11, 0, 0)); // Lundi
    //     var sizeGiven = 5;
    //     var eventCreating = new LocalEvent("Event 1", new DateTime(2024, 11, 18, 10, 0, 0), new DateTime(2024, 11, 18, 11, 0, 0)); // Lundi
    //     var launchDate = new DateTime(2024, 11, 18); // Lundi
    //
    //     _view.UserMatricule.Returns(("1", sizeGiven));
    //     _view.EventCreating.Returns(eventCreating);
    //     _usersRepo["1"].Returns(user);
    //
    //     // Act
    //     _presenter.Launch("Salle A", launchDate);
    //     _view.EventCreated += Raise.EventWith(this, EventArgs.Empty);
    //
    //     // Assert
    //     _managerService.Received(1).AddEvent(eventCreating, user, sizeGiven);
    //     Assert.That(_view.Items.Count, Is.GreaterThan(0)); // La liste des événements doit être mise à jour
    // }
    //
    // [Test]
    // public void ShouldShowErrorMessage_WhenRoomSizeExceptionIsThrownWithDateLaunch()
    // {
    //     // Arrange
    //     var user = new Users("1", "John Doe", "johndoe@example.com");
    //     var localEvent = new LocalEvent("Event 1", new DateTime(2024, 11, 18, 10, 0, 0), new DateTime(2024, 11, 18, 11, 0, 0)); // Lundi
    //     var sizeGiven = 100; // Taille qui dépasse la capacité
    //     var launchDate = new DateTime(2024, 11, 18); // Lundi
    //     _view.UserMatricule.Returns(("1", sizeGiven));
    //     _view.EventCreating.Returns(localEvent);
    //     _usersRepo["1"].Returns(user);
    //
    //     _managerService.When(m => m.AddEvent(localEvent, user, sizeGiven))
    //         .Do(x => throw new RoomSizeException("Le nombre de personne est supérieur à celle de la salle"));
    //
    //     // Act
    //     _presenter.Launch("Salle A", launchDate);
    //     _view.EventCreated += Raise.EventWith(this, EventArgs.Empty);
    //
    //     // Assert
    //     Assert.That(_view.ErrorMessage, Is.EqualTo("Le nombre de personne est supérieur à celle de la salle"));
    // }
    //
    // [Test]
    // public void ShouldShowErrorMessage_WhenUserExceptionIsThrownWithDateLaunch()
    // {
    //     // Arrange
    //     var localEvent = new LocalEvent("Event 1", new DateTime(2024, 11, 18, 10, 0, 0), new DateTime(2024, 11, 18, 11, 0, 0)); // Lundi
    //     var sizeGiven = 5;
    //     var launchDate = new DateTime(2024, 11, 18); // Lundi
    //     _view.UserMatricule.Returns(("nonexistentMatricule", sizeGiven));
    //     _view.EventCreating.Returns(localEvent);
    //
    //     _managerService.When(m => m.AddEvent(localEvent, Arg.Any<Users>(), sizeGiven))
    //         .Do(x => throw new UserException("Cet utilisateur n'existe pas"));
    //
    //     // Act
    //     _presenter.Launch("Salle A", launchDate);
    //     _view.EventCreated += Raise.EventWith(this, EventArgs.Empty);
    //
    //     // Assert
    //     Assert.That(_view.ErrorMessage, Is.EqualTo("Cet utilisateur n'existe pas"));
    // }
}
