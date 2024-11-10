using Mma.Client.Domains.objects;

namespace Mma.Client.Domains.eventManager;

public class EventManager : IEventManager
{
    private IList<LocalEvent> _events;

    public EventManager(IList<LocalEvent> events)
        => _events = events;

    public void GetEventFromDay(DateTime date)
     => _events = _events.Where(ev => date <= ev.StartT || date <= ev.EndT).ToList() ;

    public string IsOnSlot() =>
        _events.First().StartT <= DateTime.Now && DateTime.Now <= _events.First().EndT ?
            $"Créneau de {_events.First().StartT.ToShortTimeString()}" : $"Prochain à {_events.First().StartT.ToShortTimeString()}";

    public IList<LineSlot> MakeDay()
    {
        var eachTime = new TimeSpan(8,0,0);
        IList<LineSlot> days = new List<LineSlot>();
        for (int i = 0; i < 18; i++)
        {
            days.Add(SetColor(eachTime));
            eachTime += new TimeSpan(0,30,0);
        }

        return days;
    }

    private LineSlot SetColor(TimeSpan eachTime)
    {
        var eventSelect = _events.FirstOrDefault(ev => ev.StartT.TimeOfDay <= eachTime && ev.EndT.TimeOfDay >= eachTime)
                          ?? new LocalEvent("x", DateOnly.FromDateTime(DateTime.Now.Date).ToDateTime(new TimeOnly(23, 58)) , DateOnly.FromDateTime(DateTime.Now.Date).ToDateTime(new TimeOnly(23, 59)));
        return eachTime >= eventSelect.StartT.TimeOfDay && eachTime <= eventSelect.EndT.TimeOfDay ?
            new LineSlot{TimeKey = new TimeOnly(eachTime.Hours,eachTime.Minutes), Status = "#e30b45"}:
            new LineSlot{TimeKey = new TimeOnly(eachTime.Hours,eachTime.Minutes), Status = "#08fca7"};
    }

    public IList<LocalEvent> EventsDay => _events;
}
