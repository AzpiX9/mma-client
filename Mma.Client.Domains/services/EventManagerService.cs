using Mma.Client.Domains.eventManager;
using Mma.Client.Domains.objects;
using Mma.Client.Infrastructures.filesManager;

namespace Mma.Client.Domains.services;

public class EventManagerService : IEventManagerService
{
    private IList<LocalEvent> _events;
    private ICalendarRepo _repo;
    private Room _room;

    public EventManagerService(ICalendarRepo repo, Room roomTargeted)
    {
        _events = repo.RetrieveAll();
        _repo = repo;
        _room = roomTargeted;
    }

    public IList<LocalEvent> GetEventFromDay(DateTime date)
    {
        EventsDay = _events.Where(ev => date.Date >= ev.StartT.Date && date.Date <= ev.EndT.Date).ToList();
        return EventsDay;
    }

    public string IsOnSlot() =>
        _events.First().StartT <= DateTime.Now && DateTime.Now <= _events.First().EndT ?
            $"Créneau de {_events.First().StartT.ToShortTimeString()}" : $"Prochain à {_events.First().StartT.ToShortTimeString()}";

    public IList<LineSlot> MakeDay() =>
        MakeDay(DateTime.Now.Date);

    public IList<LineSlot> MakeDay(DateTime date)
    {
        var eachTime = new TimeSpan(8,30,0);
        IList<LineSlot> days = new List<LineSlot>();
        for (int i = 0; i < 18; i++)
        {
            days.Add(SetColor(eachTime,date));
            eachTime += new TimeSpan(0,30,0);
        }

        return days;
    }

    private LineSlot SetColor(TimeSpan eachTime, DateTime dateGiven)
    {
        var dateToFetch = dateGiven.Add(eachTime);
        GetEventFromDay(dateGiven);
        var eventSelect = EventsDay.FirstOrDefault(ev => ev.StartT <= dateToFetch  && ev.EndT > dateToFetch)
                          ?? new LocalEvent("x", DateOnly.FromDateTime(DateTime.Now.Date).ToDateTime(new TimeOnly(23, 58)) , DateOnly.FromDateTime(DateTime.Now.Date).ToDateTime(new TimeOnly(23, 59)));
        return dateToFetch >= eventSelect.StartT && dateToFetch < eventSelect.EndT ?
            new LineSlot{TimeKey = new TimeOnly(eachTime.Hours,eachTime.Minutes), Status = "#e30b45"}:
            new LineSlot{TimeKey = new TimeOnly(eachTime.Hours,eachTime.Minutes), Status = "#08fca7"};
    }

    public void AddEvent(LocalEvent localEvent, Users users, int nbrPeople)
    {
        if (nbrPeople > _room.Capacite)
        {
            Console.WriteLine("Trop de gens dans cette salle");
            return;
        }

        _repo.WriteTo(localEvent, users);
        Console.WriteLine("Evenement écrit avec succès");
    }

    public IList<LocalEvent> EventsDay
    {
        get; set;
    }

}
