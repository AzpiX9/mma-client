using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class UserCsvRepo : IRepo<Users>
{
    private string _filePath;
    private IList<Users> _users = new List<Users>();

    public UserCsvRepo(string filePath)
    {
        _filePath = filePath;
        try
        {
            Read();
        }
        catch (FileNotFoundException e)
        {
            throw new CsvException("fichier invalide",e);
        }
    }

    public void Read()
    {
        _users.Clear();

        using StreamReader fs = new StreamReader(_filePath);
        string? line;

        while ((line = fs.ReadLine()) != null)
        {
            var lineSplit = line.Split(";");
            _users.Add(new Users(lineSplit[0],$"{lineSplit[1]}_{lineSplit[2]}", lineSplit[3]));
        }
    }

    public IList<Users> RetrieveAll() => _users;

    public Users this[string id]
        => _users.FirstOrDefault(u => id.Equals(u.IdUser))!;
}
