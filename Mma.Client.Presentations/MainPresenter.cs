using Mma.Client.Domains;

namespace Mma.Client.Presentations;

public class MainPresenter
{
    private readonly IMainView _view;
    private readonly IEventManagerService _managerService;
    private readonly IRepo<Users> _usersRepo;
    private readonly ICalendarRepo _calRepo;

    public MainPresenter(IMainView view, IEventManagerService managerService, IRepo<Users> userRepo, ICalendarRepo calendarRepo)
    {
        _view = view;
        _managerService = managerService;
        _usersRepo = userRepo;
        _calRepo = calendarRepo;
    }

    public void Launch(string name, DateTime dateLaunch)
    {
        //Initalisation des données
        _view.RoomName = name;
        _view.Items = _managerService.GetEventFromDay(DateTime.Now);

        var message = _managerService.IsOnSlot();
        _view.DateOf = $"{dateLaunch.ToLongDateString()}, {message}";
        CheckOccupation(message);

        //Abonnement aux évenements
        _view.DateChosenChanged += (sender, args) => OnChangeDate();
        _view.EventCreated += (sender, args) => OnEventCreated();
    }

    private void CheckOccupation(string message)
    {
        _view.OccupationColor = message.StartsWith("Créneau")? "#e30b45" : "#08fca7";
        _view.WorkingDay = _managerService.MakeDay();
    }

    public void OnChangeDate()
    {
        var result = _managerService.MakeDay(_view.DateChosenFrom!.Value.DateTime);
        _view.WorkingDay = result;

        if (result.Count==0)
        {
            _view.ErrorMessage = "Le weekend n'est pas disponible dans l'application";
        }
    }

    public void OnEventCreated()
    {
        try
        {
            var matricule = _view.UserMatricule.Item1;
            var user = _usersRepo[matricule];
            var sizeGiven = _view.UserMatricule.Item2;
            _managerService.TryAddEvent(_view.EventCreating, user, sizeGiven);
            _view.Items = _managerService.GetEventFromDay(DateTime.Now);
            _calRepo.WriteTo(_view.EventCreating,user);
            _view.WorkingDay = _managerService.MakeDay();
        }
        catch (RoomSizeException e)
        {
            _view.ErrorMessage = e.Message;
        }
        catch (LocalEventException e)
        {
            _view.ErrorMessage = e.Message;
        }
        catch (UserException e)
        {
            _view.ErrorMessage = e.Message;
        }
    }
}
