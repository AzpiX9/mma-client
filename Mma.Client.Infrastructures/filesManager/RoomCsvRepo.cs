using Mma.Client.Domains;
using Mma.Client.Domains.objects;

namespace Mma.Client.Infrastructures.filesManager;

public class RoomCsvRepo : IRepo<Room>
{
    private string _filePath;
    private IList<Room> _rooms = new List<Room>();

    public RoomCsvRepo(string filePath)
    {
        _filePath = filePath;
        Read();
    }

    public void Read()
    {
        _rooms.Clear();
        using (StreamReader fs = new StreamReader(_filePath))
        {
            string? line;
            try
            {
                while ((line = fs.ReadLine()) != null)
                {
                    var lineSplit = line.Split(";");
                    _rooms.Add(new Room(lineSplit[0],lineSplit[1],int.Parse(lineSplit[2])));
                }
            }
            catch (IOException e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }

    public IList<Room> RetrieveAll() => _rooms;

    public Room this[string id] =>
        _rooms
            .FirstOrDefault(r => id.Equals(r.IdRoom)) ?? throw new InvalidOperationException();
}
