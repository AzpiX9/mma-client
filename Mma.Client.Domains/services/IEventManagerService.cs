using Mma.Client.Domains.objects;

namespace Mma.Client.Domains.eventManager;

public interface IEventManagerService
{
    IList<LocalEvent> GetEventFromDay(DateTime date);

    string IsOnSlot();

    IList<LineSlot> MakeDay();

    IList<LineSlot> MakeDay(DateTime date);

    IList<LocalEvent> EventsDay { get; }

    void AddEvent(LocalEvent localEvent, Users users, int nbrPeople);
}
