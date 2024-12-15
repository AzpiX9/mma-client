namespace Mma.Client.Domains;

public interface IRepoManager
{
    IList<ILocalEvent> GetEvents();

    IList<string> GetAllServices();

    void WriteNewEvent(BookingCreating booking, IList<string> services);

    IUsers RetriveAnyUserFromMatr(string matrId);
}
