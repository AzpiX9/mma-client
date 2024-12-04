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
            if (value == null)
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
}
