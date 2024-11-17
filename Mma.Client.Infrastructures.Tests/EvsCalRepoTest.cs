using Mma.Client.Domains;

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
        var roomTest = "LC2";


        var newEv = new LocalEvent("Hello World", new DateTime(2024,11,18,8,0,0), new DateTime(2024,11,18,10,0,0));
        var user = new Users("AXXXXX","Alex_Rodriguez","a.rodri@helmo.be");

        ICalendarRepo repo = new EvsCalRepo(pathTest, roomTest);

        repo.WriteTo(newEv, user);
        repo.Read();


        Assert.That(repo.RetrieveAll().Count, Is.EqualTo(1));
    }

}
