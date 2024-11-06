namespace Mma.Client.Domains;

public interface IRepo<T>
{
    void Read();
    IList<T> RetrieveAll();
    T GetById(int id);
}
