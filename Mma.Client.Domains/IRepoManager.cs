namespace Mma.Client.Domains;

public interface IRepoManager
{
    IList<ILocalEvent> Events { get; }

    IList<string> AllServices { get; }

    void WriteNewEvent(BookingCreating booking, IList<string> services);

    IUsers RetriveAnyUserFromMatr(string matrId);
}
