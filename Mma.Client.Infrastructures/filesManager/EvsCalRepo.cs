using Ical.Net;
using Ical.Net.CalendarComponents;
using Mma.Client.Domains;
using Mma.Client.Domains.objects;

namespace Mma.Client.Infrastructures.filesManager;

//TODO: Doit pouvoir écrire dans le fichier .ics
public class EvsCalRepo : IRepo<LocalEvent>
{
    private readonly string _pathFile;
    private readonly string _roomId;
    private IList<LocalEvent> _events = new List<LocalEvent>();

    public EvsCalRepo(string pathFile, string roomId)
    {
        _pathFile = pathFile;
        _roomId = roomId;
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
}
