using Mma.Client.Domains;
using Mma.Client.Domains.objects;

namespace Mma.Client.Infrastructures.filesManager;

public class UserCsvRepo : IRepo<Users>
{
    private string _filePath;
    private IList<Users> _users = new List<Users>();

    public void Read() => throw new NotImplementedException();

    public IList<Users> RetrieveAll() => _users;

    public Users this[string id] //TODO: indexeur via matricule
    {
        get => throw new NotImplementedException();
    }
}
