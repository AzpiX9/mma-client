using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class RepoManager : IRepoManager
{
    private readonly ICalendarRepo _repo;
    private readonly IServiceRepo _servo;
    private readonly IRepo<Users> _userRepo;

    public RepoManager(ICalendarRepo repo, IServiceRepo servo, IRepo<Users> userRepo)
    {
        _repo = repo;
        _servo = servo;
        _userRepo = userRepo;
    }

    public IList<ILocalEvent> GetEvents() => _repo.RetrieveAll();

    public IList<string> GetAllServices() => _servo.RetrieveAll();

    public void WriteNewEvent(BookingCreating booking, IList<string> services)
    {
        var user = _userRepo[booking.UserMatr];
        _repo.WriteTo(booking,user);
        _servo.WriteServices(services,_repo.GetLastId());
    }

    public IUsers RetriveAnyUserFromMatr(string matrId) => _userRepo[matrId];
}
