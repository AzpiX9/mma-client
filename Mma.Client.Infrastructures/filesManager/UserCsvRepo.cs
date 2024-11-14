using Mma.Client.Domains;
using Mma.Client.Domains.objects;

namespace Mma.Client.Infrastructures.filesManager;

public class UserCsvRepo : IRepo<Users>
{
    private string _filePath;
    private IList<Users> _users = new List<Users>();

    public UserCsvRepo(string filePath)
    {
        _filePath = filePath;
        Read();
    }

    public void Read()
    {
        _users.Clear();
        using (StreamReader fs = new StreamReader(_filePath))
        {
            string? line;
            try
            {
                while ((line = fs.ReadLine()) != null)
                {
                    var lineSplit = line.Split(";");
                    _users.Add(new Users(lineSplit[0],$"{lineSplit[1]}_{lineSplit[2]}", lineSplit[3]));
                }
            }
            catch (IOException e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }

    public IList<Users> RetrieveAll() => _users;

    public Users this[string id]
        => _users.FirstOrDefault(u => id.Equals(u.IdUser));

}
