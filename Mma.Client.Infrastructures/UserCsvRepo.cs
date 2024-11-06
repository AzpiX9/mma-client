using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class UserCsvRepo : IRepo<Users>
{
    private string _filePath;
    private IList<Users> _users = new List<Users>();

    public void Read() => throw new NotImplementedException();

    public IList<Users> RetrieveAll() => _users;

    public Users GetById(int id) => _users[id];
}
