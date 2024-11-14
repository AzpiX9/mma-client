namespace Mma.Client.Domains;

public interface IWriteRepo<T, U>
{
    void WriteTo(T obj, U usr);
}
