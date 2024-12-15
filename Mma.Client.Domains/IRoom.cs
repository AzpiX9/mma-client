namespace Mma.Client.Domains;

public interface IRoom
{
    string IdRoom { get; set; }
    string Nom { get; set; }
    int Capacite { get; set; }

    bool Oversized(int given);
}
