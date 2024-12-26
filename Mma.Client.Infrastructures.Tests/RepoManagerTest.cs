using System.Data;
using Microsoft.Data.Sqlite;
using Mma.Client.Domains;
using Mma.Client.Infrastructures;
using NSubstitute;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class RepoManagerTest
{
    private string DatabaseFilePath => Path.Join("Resources", "dbTests.sqlite");
    private ICalendarRepo _mockCalendarRepo;
    private IServiceRepo _mockServiceRepo;
    private IRepo<Users> _mockUserRepo;
    private RepoManager _repoManager;

    [SetUp]
    public void Setup()
    {
        _mockCalendarRepo = Substitute.For<ICalendarRepo>();
        _mockServiceRepo = Substitute.For<IServiceRepo>();
        _mockUserRepo = Substitute.For<IRepo<Users>>();


        _repoManager = new RepoManager(_mockCalendarRepo, _mockServiceRepo, _mockUserRepo, "Microsoft.Data.Sqlite");
    }

    [Test]
    public void Events_Should_Return_All_Events()
    {
        var events = new List<ILocalEvent> { Substitute.For<ILocalEvent>() };
        _mockCalendarRepo.RetrieveAll().Returns(events);

        var result = _repoManager.Events;

        Assert.That(1, Is.EqualTo(result.Count) );
        _mockCalendarRepo.Received(1).RetrieveAll();
    }

    [Test]
    public void AllServices_Should_Return_All_Services()
    {
        var services = new List<string> { "Service1", "Service2" };
        _mockServiceRepo.RetrieveAll().Returns(services);

        var result = _repoManager.AllServices;

        Assert.That(2, Is.EqualTo(result.Count));
        Assert.That(result.Contains("Service1"));
        _mockServiceRepo.Received(1).RetrieveAll();
    }




}
