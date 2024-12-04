namespace Mma.Client.Domains;

public interface ICalendarRepo : IRepo<ILocalEvent>, IWriteRepo<ILocalEvent, IUsers>
{
}
