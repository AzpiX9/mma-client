using Mma.Client.Domains;
using Mma.Client.Infrastructures.filesManager;

namespace Mma.Client.Infrastructures.Tests;


public class EvsCalRepoTest
{

    [Test]
    public void ShouldReadFile_AndGetItsSize_FromGivenRoom()
    {
        var pathTest = Path.Join("Resources", "Event.ics");
        var roomTest = "LC2";

        ICalendarRepo repo = new EvsCalRepo(pathTest,roomTest);
        repo.Read();
        Assert.That(repo.RetrieveAll().Count, Is.EqualTo(1));
    }

    [Test]
    public void ShouldWriteFile_AndGetItsSize_FromGivenRoom()
    {
        var pathTest = Path.Join("Resources", "Event2.ics");
        var roomTest = "LB1";


        var newEv = new LocalEvent("Hello World", DateTime.Now, DateTime.Now.AddHours(2));
        var user = new Users("AXXXXX","Alex Rodriguez","a.rodri@helmo.be");

        ICalendarRepo repo = new EvsCalRepo(pathTest, roomTest);
        repo.Read();

        repo.WriteTo(newEv, user);
        //Assert.That(repo.RetrieveAll().Count, Is.EqualTo(1));

    }

}
