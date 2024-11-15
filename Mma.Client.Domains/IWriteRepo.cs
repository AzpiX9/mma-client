namespace Mma.Client.Domains;

public interface IWriteRepo<in T, in TU>
{
    void WriteTo(T obj, TU usr);
}
