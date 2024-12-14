namespace Mma.Client.Domains;

public interface IEventManagerService
{
    IList<ILocalEvent> GetEventFromDay(DateTime date);

    string IsOnSlot();

    IList<LineSlot> MakeDay();

    IList<LineSlot> MakeDay(DateTime date);

    IList<ILocalEvent> EventsDay { get; }

    void TryAddEvent(ILocalEvent localEvent, IUsers? users, int nbrPeople);
}
