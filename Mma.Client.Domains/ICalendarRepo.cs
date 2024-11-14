using Mma.Client.Domains;
using Mma.Client.Domains.objects;

namespace Mma.Client.Infrastructures.filesManager;

public interface ICalendarRepo : IRepo<LocalEvent>, IWriteRepo<LocalEvent, Users>
{

}
