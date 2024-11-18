namespace Mma.Client.Domains;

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
        EventsDay = _events.Where(ev => DateTime.Now < ev.EndT)
            .OrderBy(ev => ev.StartT).ToList();
    }

    public IList<LocalEvent> GetEventFromDay(DateTime date) => EventsDay
        .Where(ev => ev.StartT.Date == date.Date).ToList();

    public string IsOnSlot()
    {
        var eventsSlots = GetEventFromDay(DateTime.Now);
        Console.WriteLine(eventsSlots.Count);

        if (!eventsSlots.Any())
        {
            return "Disponible pour le reste de la journée";
        }

        if (eventsSlots.First().StartT <= DateTime.Now && eventsSlots.First().EndT > DateTime.Now)
        {
            return $"Créneau de {eventsSlots.First().StartT.ToShortTimeString()}";
        }

        if (!eventsSlots.Skip(1).Any())
        {
            return $"Prochain à {eventsSlots.First().StartT.ToShortTimeString()}";
        }

        return $"Prochain à {eventsSlots.Skip(1).First().EndT.ToShortTimeString()}";
    }

    public IList<LineSlot> MakeDay() =>
        MakeDay(DateTime.Now.Date);

    public IList<LineSlot> MakeDay(DateTime date)
    {
        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            return new List<LineSlot>();
        }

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
        GetEventFromDay(dateToFetch);
        var filtered = _events.Where(ev => dateGiven.Date >= ev.StartT.Date && dateGiven.Date <= ev.EndT.Date).ToList();
        var eventSelect = filtered.FirstOrDefault(ev => ev.StartT <= dateToFetch  && ev.EndT > dateToFetch)
                          ?? new LocalEvent("x", DateOnly.FromDateTime(DateTime.Now.Date).ToDateTime(new TimeOnly(23, 58)) , DateOnly.FromDateTime(DateTime.Now.Date).ToDateTime(new TimeOnly(23, 59)));
        return dateToFetch >= eventSelect.StartT && dateToFetch < eventSelect.EndT ?
            new LineSlot{TimeKey = new TimeOnly(eachTime.Hours,eachTime.Minutes), Status = "#e30b45"}:
            new LineSlot{TimeKey = new TimeOnly(eachTime.Hours,eachTime.Minutes), Status = "#08fca7"};
    }

    public void AddEvent(LocalEvent localEvent, Users users, int nbrPeople)
    {
        if (nbrPeople > _room.Capacite)
        {
            throw new RoomSizeException("Le nombre de personne est supérieur à celle de la salle");
        }

        if (users == null)
        {
            throw new UserException("Cet utilisateur n'existe pas");
        }

        try
        {
            _repo.WriteTo(localEvent, users);
        }
        catch (LocalEventException e)
        {
            throw new UserException(e.Message);
        }
    }

    public IList<LocalEvent> EventsDay
    {
        get; set;
    }
}
