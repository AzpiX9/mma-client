namespace Mma.Client.Domains;

public interface IUserRepo
{
    void Read();
    void RetrieveAll();
    void GetUserById(long id);
}
