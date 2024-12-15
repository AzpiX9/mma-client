using Mma.Client.Domains;

namespace Mma.Client.Presentations;

public record BookingInput(string UserMatr, DateOnly Jour, TimeOnly Debut, TimeOnly Fin, string Description, int NbPeople, IList<string> ServicesChosen)
{
    public BookingCreating Transform(string roomId)
        => new(roomId,UserMatr,new DateTime(Jour,Debut),new DateTime(Jour,Fin),Description,NbPeople);
}
