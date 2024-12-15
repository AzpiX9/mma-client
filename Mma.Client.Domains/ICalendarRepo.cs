namespace Mma.Client.Domains;

public interface ICalendarRepo : IRepo<ILocalEvent>, IWriteRepo<BookingCreating, IUsers>
{
    string LastId { get; }

    string Connection { get; }
}
