using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class RoomCsvRepo : IRepo<Room>
{
    private string _filePath;
    private IList<Room> _rooms = new List<Room>();

    public RoomCsvRepo(string filePath)
    {
        _filePath = filePath;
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
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }

    public IList<Room> RetrieveAll() => _rooms;

    public Room GetById(int id) => _rooms[id];
}
