namespace Mma.Client.Domains.objects;

public record struct LineSlot
{
    private readonly TimeOnly _time;
    private readonly string _status;

    public TimeOnly TimeKey{ get => _time; init => _time = value; }

    public string Status { get => _status; init => _status = value; }
}
