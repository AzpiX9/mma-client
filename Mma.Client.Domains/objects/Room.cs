namespace Mma.Client.Domains.objects;

public class Room
{
    private int _capacite;
    private string _name;
    private string _idRoom;

    public Room(string idRoom, string name, int capacite)
    {
        _idRoom = idRoom ?? "R00";
        _name = name ?? "Backrooms";
        _capacite = capacite;
    }

    public string IdRoom
    {
        get => _idRoom;
        set => _idRoom = value;
    }

    public string Nom
    {
        get => _name; set => _name = value;
    }

    public int Capacite
    {
        get => _capacite; set => _capacite = value;
    }
}
