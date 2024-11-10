using Mma.Client.Infrastructures.filesManager;

namespace Mma.Client.Infrastructures.Tests;


public class EvsCalRepoTest
{

    [Test]
    public void ShouldReadFile()
    {
        var pathTest = Path.Join("Resources", "Event.ics");
        var roomTest = "LB2";

        var repo = new EvsCalRepo(pathTest,roomTest);
        repo.Read();
        //TODO: continue.
    }

    //TODO: fais d'autre tests batârd 🤬
}
