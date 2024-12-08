using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public interface IServiceRepo : IRepo<string>
{
    void WriteServices(IList<string> services, string bookingId);
}
