namespace Mma.Client.Domains;

public class LocalEvent(string summary, DateTime startT, DateTime endT) : ILocalEvent
{
    private ISet<string> _services = new HashSet<string>();

    public string Summary { get; init; } = summary;

    public DateTime StartT { get; } = startT;

    public DateTime EndT { get; } = endT;

    public ISet<string> Services
    {
        get => _services;
        set
        {
            if (Equals(value, _services))
            {
                return;
            }

            _services.Clear();
            _services = value;
        }
    }

    public bool IsWeekend() =>
        (StartT.DayOfWeek == DayOfWeek.Saturday || StartT.DayOfWeek == DayOfWeek.Sunday) ||
        (EndT.DayOfWeek == DayOfWeek.Saturday || EndT.DayOfWeek == DayOfWeek.Sunday);

    public override bool Equals(object? obj)
    {
        if (obj is not LocalEvent other)
        {
            return false;
        }

        return Summary == other.Summary &&
               StartT == other.StartT &&
               EndT == other.EndT;
    }

    public override int GetHashCode()
        => HashCode.Combine(Summary, StartT, EndT);

    public static bool operator ==(LocalEvent? left, LocalEvent? right)
    {
        if (left is null && right is null)
        {
            return true;
        }

        if (left is null || right is null)
        {
            return false;
        }

        return left.Equals(right);
    }

    public static bool operator !=(LocalEvent? left, LocalEvent? right)
        => !(left == right);
}
