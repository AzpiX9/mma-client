namespace Mma.Client.Domains;

public interface IServiceRepo : IRepo<string>
{
    void WriteServices(IList<string> services, string bookingId);
}
