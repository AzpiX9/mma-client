using System.Text;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class EvsCalRepo : ICalendarRepo
{
    private readonly string _pathFile;
    private readonly string _roomId;
    private IList<LocalEvent> _events = new List<LocalEvent>();

    public EvsCalRepo(string pathFile, string roomId)
    {
        _pathFile = pathFile;
        _roomId = roomId;
        if (!File.Exists(_pathFile))
        {
            using var aFile = File.Create(_pathFile);
            Calendar calendar = new Calendar();
            Console.WriteLine("creating calendar...");
            var serializer = new CalendarSerializer();
            serializer.Serialize(calendar, aFile, Encoding.UTF8);
        }

        Read();
    }

    public void Read()
    {
        _events.Clear();
        using StreamReader file = new (_pathFile);
        var cal = Calendar.Load(file);

        var events = cal.Events.Where(ev => ev.Location != null && ev.Location.Contains(_roomId))
            .ToList();

        foreach (var ev in events)
        {
            var dto = Parse(ev);
            _events.Add(new(dto.Summary, dto.Start, dto.End));
        }
    }

    /**
     * <summary>Parse an event from ics file to a readable item.</summary>
     * <returns>Parsed event as DTO.</returns>
     */
    private EventDto Parse(CalendarEvent eventGiven) =>
        new(eventGiven.Summary, eventGiven.DtStart.AsUtc, eventGiven.DtEnd.AsUtc);

    public IList<LocalEvent> RetrieveAll() => _events;

    public LocalEvent this[string id]
    {
        get
        {
            var parts = id.Split('_');
            if (parts.Length != 2 || !DateTime.TryParse(parts[0], out var start) || !DateTime.TryParse(parts[1], out var end))
            {
                throw new ArgumentException($"L'ID '{id}' n'est pas au format valide (Start_End).");
            }

            var localEvent = _events.FirstOrDefault(e => e.StartT == start && e.EndT == end);
            if (localEvent == null)
            {
                throw new KeyNotFoundException($"Aucun événement trouvé avec l'ID '{id}'.");
            }

            return localEvent;
        }
    }

    public void WriteTo(LocalEvent obj, IUsers organizer)
    {
        if (IsWeekend(obj))
        {
            return;
        }

        var calendarContent = File.ReadAllText(_pathFile);
        var cal = Calendar.Load(calendarContent);

        var newEvent = new CalendarEvent
        {
            Summary = obj.Summary,
            Start = new CalDateTime(obj.StartT,"utc"),
            End = new CalDateTime(obj.EndT,"utc"),
            Location = _roomId,
            Uid = $"{_roomId}-{obj.StartT}-{organizer.IdUser}",
            Organizer = new Organizer($"{organizer.NomFull}_{organizer.IdUser}_{organizer.EMail}"),
        };

        if (cal.Events.Any(e => EventsOverlap(newEvent, e)))
        {
            throw new LocalEventException($"Créneau {obj.StartT} déja occupé");
        }

        cal.Events.Add(newEvent);
        _events.Add(obj);

        var serializer = new CalendarSerializer();
        File.WriteAllText(_pathFile, serializer.SerializeToString(cal));
        Console.WriteLine("Success");
    }

    private bool EventsOverlap(CalendarEvent newEvent, CalendarEvent existingEvent)
        => newEvent.Start.AsUtc < existingEvent.End.AsUtc && newEvent.End.AsUtc > existingEvent.Start.AsUtc;

    private static bool IsWeekend(LocalEvent obj) =>
        (obj.StartT.DayOfWeek == DayOfWeek.Saturday || obj.StartT.DayOfWeek == DayOfWeek.Sunday) ||
        (obj.EndT.DayOfWeek == DayOfWeek.Saturday || obj.EndT.DayOfWeek == DayOfWeek.Sunday);
}
