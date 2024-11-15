namespace Mma.Client.Domains;

public interface IEventManagerService
{
    IList<LocalEvent> GetEventFromDay(DateTime date);

    string IsOnSlot();

    IList<LineSlot> MakeDay();

    IList<LineSlot> MakeDay(DateTime date);

    IList<LocalEvent> EventsDay { get; }

    void AddEvent(LocalEvent localEvent, Users users, int nbrPeople);
}
