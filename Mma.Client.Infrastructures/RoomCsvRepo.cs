using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class RoomCsvRepo : IRepo<Room>
{
    private string _filePath;
    private IList<Room> _rooms = new List<Room>();

    public RoomCsvRepo(string filePath)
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
        _rooms.Clear();
        using var fs = new StreamReader(_filePath);
        string? line;
        while ((line = fs.ReadLine()) != null)
        {
            var lineSplit = line.Split(";");
            _rooms.Add(new Room(lineSplit[0],lineSplit[1],int.Parse(lineSplit[2])));
        }

    }

    public IList<Room> RetrieveAll() => _rooms;

    public Room this[string id] =>
        _rooms.FirstOrDefault(r => id.Equals(r.IdRoom)) ?? throw new InvalidOperationException();
}
