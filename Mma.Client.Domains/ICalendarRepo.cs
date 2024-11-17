namespace Mma.Client.Domains;

public interface ICalendarRepo : IRepo<LocalEvent>, IWriteRepo<LocalEvent, IUsers>
{
}
