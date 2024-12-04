namespace Mma.Client.Domains;

public interface ILocalEvent
{
    public string Summary { get; init; }

    public DateTime StartT { get; }

    public DateTime EndT { get; }

    public ISet<string> Services { get; set; }

    public bool IsWeekend();
}
