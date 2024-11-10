using Mma.Client.Domains.objects;

namespace Mma.Client.Domains.eventManager;

public interface IEventManager
{
    void GetEventFromDay(DateTime date);

    string IsOnSlot();

    IList<LineSlot> MakeDay();

    public IList<LocalEvent> EventsDay { get; }
}
