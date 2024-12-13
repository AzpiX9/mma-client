namespace Mma.Client.Domains;

public record BookingCreating(string SalleId, string UserMatr, DateTime Debut, DateTime Fin, string Description, int NbPeople)
{
    public bool IsWeekend() =>
        (Debut.DayOfWeek == DayOfWeek.Saturday || Debut.DayOfWeek == DayOfWeek.Sunday) ||
        (Fin.DayOfWeek == DayOfWeek.Saturday || Fin.DayOfWeek == DayOfWeek.Sunday);

    public ILocalEvent ToLocalEvent() => new LocalEvent(Description, Debut, Fin);
}
