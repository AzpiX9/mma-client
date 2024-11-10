using Mma.Client.Domains.eventManager;

namespace Mma.Client.Presentations;

public class MainPresenter
{
    private readonly IMainView _view;
    private readonly IEventManager _manager;

    public MainPresenter(IMainView view, IEventManager manager)
    {
        _view = view;
        _manager = manager;
    }

    public void Launch(string name)
    {
        //Initalisation des données
        _view.RoomName = name;

        _manager.GetEventFromDay(DateTime.Now);
        _view.Items = _manager.EventsDay;

        var message = _view.Items.Count > 0 ? _manager.IsOnSlot() : "Disponible pour le reste de journée";
        _view.DateOf = $"{DateTime.Now.ToLongDateString()}, {message}";

        CheckOccupation();

        //Abonnement aux évenements
    }

    private void CheckOccupation()
    {
        _view.OccupationColor = _view.Items.Count switch
        {
            0 => "#00a000",
            > 0 => "#ffa500",
            _ => "#f0f0f0",
        };

        _view.WorkingDay = _manager.MakeDay();
    }
}
