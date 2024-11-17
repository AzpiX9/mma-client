namespace Mma.Client.Domains;

public class RoomSizeException :Exception
{
    public RoomSizeException(string message) : base(message)
    {
    }
}
