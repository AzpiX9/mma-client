using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Mma.Client.Domains;
using Mma.Client.Domains.objects;

namespace Mma.Client.Infrastructures.filesManager;

//TODO: Doit pouvoir écrire dans le fichier .ics
public class EvsCalRepo : ICalendarRepo
{
    private readonly string _pathFile;
    private readonly string _roomId;
    private IList<LocalEvent> _events = new List<LocalEvent>();

    public EvsCalRepo(string pathFile, string roomId)
    {
        _pathFile = pathFile;
        _roomId = roomId;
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
    private EventDTO Parse(CalendarEvent eventGiven) =>
        new(eventGiven.Summary, eventGiven.DtStart.AsUtc, eventGiven.DtEnd.AsUtc);

    public IList<LocalEvent> RetrieveAll() => _events;

    public LocalEvent this[string id] => throw new NotImplementedException(); //Accéder à un evenement

    public void WriteTo(LocalEvent obj, Users organizer)
    {
        if (IsWeekend(obj))
        {
            return;
        }

        _events.Add(obj);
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

        cal.Events.Add(newEvent);
        var serializer = new CalendarSerializer();
        File.WriteAllText(_pathFile, serializer.SerializeToString(cal));

        Console.WriteLine("Success");
    }

    private static bool IsWeekend(LocalEvent obj) =>
        (obj.StartT.DayOfWeek == DayOfWeek.Saturday || obj.StartT.DayOfWeek == DayOfWeek.Sunday) ||
        (obj.EndT.DayOfWeek == DayOfWeek.Saturday || obj.EndT.DayOfWeek == DayOfWeek.Sunday);
}
