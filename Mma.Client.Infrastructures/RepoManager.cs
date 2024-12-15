using Mma.Client.Domains;
using MySql.Data.MySqlClient;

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
        using var connection = new MySqlConnection(_repo.Connection);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var user = _userRepo[booking.UserMatr];
            _repo.WriteTo(booking,user);
            _servo.WriteServices(services,_repo.LastId);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IUsers RetriveAnyUserFromMatr(string matrId) => _userRepo[matrId];
}
