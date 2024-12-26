using Mma.Client.Domains;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures;

public class RepoManager : IRepoManager
{
    private readonly ICalendarRepo _repo;
    private readonly IServiceRepo _servo;
    private readonly IRepo<Users> _userRepo;
    private readonly string _provider;

    public RepoManager(ICalendarRepo repo, IServiceRepo servo, IRepo<Users> userRepo, string provider)
    {
        _repo = repo;
        _servo = servo;
        _userRepo = userRepo;
        _provider = provider;
    }

    public IList<ILocalEvent> Events => _repo.RetrieveAll();

    public IList<string> AllServices => _servo.RetrieveAll();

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
