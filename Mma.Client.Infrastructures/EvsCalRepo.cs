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
    private IList<ILocalEvent> _events = new List<ILocalEvent>();
    private string _lastId = string.Empty;

    public EvsCalRepo(string pathFile, string roomId)
    {
        _pathFile = pathFile;
        _roomId = roomId;
        if (new FileInfo(_pathFile).Length <= 3 || !File.Exists(_pathFile))
        {
            Console.WriteLine("creating calendar...");
            using var aFile = File.Create(_pathFile);
            var calendar = new Calendar();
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

        foreach (var dto in events.Select(ev => Parse(ev)))
        {
            _events.Add(new LocalEvent(dto.Summary, dto.Start, dto.End));
        }
    }

    /**
     * <summary>Parse an event from ics file to a readable item.</summary>
     * <returns>Parsed event as DTO.</returns>
     */
    private EventDto Parse(CalendarEvent eventGiven) =>
        new(eventGiven.Summary, eventGiven.DtStart.AsUtc, eventGiven.DtEnd.AsUtc);

    public IList<ILocalEvent> RetrieveAll() => _events;

    public ILocalEvent this[string id]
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

    public void WriteTo(BookingCreating obj, IUsers organizer)
    {
        if (obj.IsWeekend())
        {
            return;
        }

        var calendarContent = File.ReadAllText(_pathFile);
        var cal = Calendar.Load(calendarContent);

        var newEvent = new CalendarEvent
        {
            Summary = obj.Description,
            Start = new CalDateTime(obj.Debut,"utc"),
            End = new CalDateTime(obj.Fin,"utc"),
            Location = _roomId,
            Uid = $"{_roomId}-{obj.Debut}-{organizer.IdUser}",
            Organizer = new Organizer($"{organizer.NomFull}_{organizer.IdUser}_{organizer.EMail}"),
        };

        if (cal.Events.Any(e => EventsOverlap(newEvent, e)))
        {
            throw new LocalEventException($"Créneau {obj.Debut} déja occupé");
        }

        cal.Events.Add(newEvent);
        _events.Add(obj.ToLocalEvent());
        _lastId = newEvent.DtStamp.ToString();
        var serializer = new CalendarSerializer();
        File.WriteAllText(_pathFile, serializer.SerializeToString(cal));
        Console.WriteLine("Success");
    }

    public string LastId => _lastId;

    public string Connection => string.Empty;

    private bool EventsOverlap(CalendarEvent newEvent, CalendarEvent existingEvent)
        => newEvent.Start.AsUtc < existingEvent.End.AsUtc && newEvent.End.AsUtc > existingEvent.Start.AsUtc;
}
