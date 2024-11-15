using Mma.Client.Domains;

namespace Mma.Client.Presentations;

public class MainPresenter
{
    private readonly IMainView _view;
    private readonly IEventManagerService _managerService;
    private readonly IRepo<Users> _usersRepo;

    public MainPresenter(IMainView view, IEventManagerService managerService, IRepo<Users> userRepo)
    {
        _view = view;
        _managerService = managerService;
        _usersRepo = userRepo;
    }

    public void Launch(string name)
    {
        //Initalisation des données
        _view.RoomName = name;
        _view.Items = _managerService.GetEventFromDay(DateTime.Now);

        var message = _managerService.IsOnSlot();
        _view.DateOf = $"{DateTime.Now.ToLongDateString()}, {message}";
        Console.WriteLine(_view.DateChosenFrom.Value.DateTime);
        CheckOccupation();

        //Abonnement aux évenements
        _view.DateChosenChanged += (sender, args) => OnChangeDate();
        _view.EventCreated += (sender, args) => OnEventCreated();
    }

    private void CheckOccupation()
    {
        _view.OccupationColor = _managerService.IsOnSlot().Equals("Libre pour le reste de la journée")? "#00FF00" : "#FF0000";

        _view.WorkingDay = _managerService.MakeDay();
    }

    public void OnChangeDate()
        => _view.WorkingDay = _managerService.MakeDay(_view.DateChosenFrom!.Value.DateTime);

    public void OnEventCreated()
    {
        Console.WriteLine("Event created called");
        var matricule = _view.UserMatricule.Item1;
        var user = _usersRepo[matricule];
        var sizeGiven = _view.UserMatricule.Item2;
        if (user == null)
        {
            return;
        }

        _managerService.AddEvent(_view.EventCreating,user,sizeGiven);
        _view.WorkingDay = _managerService.MakeDay();
    }
}
