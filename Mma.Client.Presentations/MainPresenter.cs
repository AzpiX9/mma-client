using System.Collections.ObjectModel;
using Mma.Client.Domains;

namespace Mma.Client.Presentations;

public class MainPresenter
{
    private readonly IMainView _view;
    private readonly IEventManagerService _managerService;
    private readonly IRepoManager _manager;

    public MainPresenter(IMainView view, IEventManagerService managerService, IRepoManager manager)
    {
        _view = view;
        _managerService = managerService;
        _manager = manager;
    }

    public void Launch(string name, DateTime dateLaunch)
    {
        //Initalisation des données
        _view.RoomName = name;
        _view.Items = _managerService.GetEventFromDay(DateTime.Now).Select(a => new LocalEventViewModel(a.Summary,TimeOnly.FromDateTime(a.StartT),TimeOnly.FromDateTime(a.EndT))).ToList();
        _view.PossibleServices = new ObservableCollection<string>(_manager.GetAllServices());

        var message = _managerService.IsOnSlot();
        _view.DateOf = $"{dateLaunch.ToLongDateString()}, {message}";
        CheckOccupation(message);

        //Abonnement aux évenements
        _view.DateChosenChanged += (_,_) => OnChangeDate();
        _view.EventCreated += (_,_) => OnEventCreated();
    }

    private void CheckOccupation(string message)
    {
        _view.OccupationColor = message.StartsWith("Créneau")? "#e30b45" : "#08fca7";
        _view.WorkingDay =
        _managerService.MakeDay().Select(lineslotVm => new LineSlotViewModel(lineslotVm.TimeKey,lineslotVm.Status)).ToList();
    }

    public void OnChangeDate()
    {
        var result = _managerService.MakeDay(_view.DateChosenFrom!.Value.DateTime).Select(lineslotVM => new LineSlotViewModel(lineslotVM.TimeKey,lineslotVM.Status)).ToList();
        _view.WorkingDay = result;

        if (result.Count==0)
        {
            _view.ErrorMessage = "Le weekend n'est pas disponible dans l'application";
        }
    }

    public void OnEventCreated()
    {
        //TODO: utiliser une classe qui gère les services et les reservations
        var services = _view.SelectedServices;
        Console.WriteLine(services.Count);
        try
        {
            var matricule = _view.UserMatricule.Item1;
            var user = _manager.RetriveAnyUserFromMatr(matricule);
            var sizeGiven = _view.UserMatricule.Item2;
            _managerService.TryAddEvent(_view.EventCreating.Transform(_view.RoomName).ToLocalEvent(), user, sizeGiven);
            _view.Items = _managerService.GetEventFromDay(DateTime.Now).Select(a => new LocalEventViewModel(a.Summary,TimeOnly.FromDateTime(a.StartT),TimeOnly.FromDateTime(a.EndT))).ToList();
            _manager.WriteNewEvent(_view.EventCreating.Transform(_view.RoomName), _view.SelectedServices);
            _view.WorkingDay = _managerService.MakeDay().Select(lineslotVM => new LineSlotViewModel(lineslotVM.TimeKey,lineslotVM.Status)).ToList();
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

public record LineSlotViewModel(TimeOnly TimeGiven, string Status);

public record LocalEventViewModel(string Description, TimeOnly Debut, TimeOnly Fin);
