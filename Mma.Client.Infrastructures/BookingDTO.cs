using Mma.Client.Domains;

namespace Mma.Client.Infrastructures;

public class BookingDTO
{
    public static LocalEvent ChangeToLE(BookingCreating bookingCreating)
        => new LocalEvent(bookingCreating.Description, bookingCreating.Debut, bookingCreating.Fin);
}
