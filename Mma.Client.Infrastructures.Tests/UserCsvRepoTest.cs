using Mma.Client.Domains;
using Mma.Client.Infrastructures;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class UserCsvRepoTests
{
    private string filePath = Path.Join("Resources", "users.csv");

    [Test]
    public void ShouldPopulateUsers_WhenCsvIsValid()
    {
        // Arrange
        var repo = new UserCsvRepo(filePath);

        // Act
        var users = repo.RetrieveAll();

        // Assert
        Assert.That(users.Count, Is.EqualTo(10));
        Assert.That(users[0].IdUser, Is.EqualTo("A123456"));
        Assert.That(users[0].NomFull, Is.EqualTo("Jean_Dupont"));
        Assert.That(users[0].EMail, Is.EqualTo("j.dupont@helmo.be"));
    }

    [Test]
    public void ShouldReturnAllUsers_WhenRetrieveAllIsCalled()
    {
        // Arrange
        var repo = new UserCsvRepo(filePath);

        // Act
        var users = repo.RetrieveAll();

        // Assert
        Assert.That(users, Is.Not.Null);
        Assert.That(users.Count, Is.EqualTo(10));
    }

    [Test]
    public void ShouldReturnCorrectUser_WhenIdExists()
    {
        // Arrange
        var repo = new UserCsvRepo(filePath);

        // Act
        var user = repo["B234567"];

        // Assert
        Assert.That(user, Is.Not.Null);
        Assert.That(user.IdUser, Is.EqualTo("B234567"));
        Assert.That(user.NomFull, Is.EqualTo("Marie_Dubois"));
    }

    [Test]
    public void ShouldReturnNull_WhenIdDoesNotExist()
    {
        // Arrange
        var repo = new UserCsvRepo(filePath);

        // Act
        var user = repo["999"];

        // Assert
        Assert.That(user, Is.Null);
    }

    [Test]
    public void ShouldThrowFileNotFoundException_WhenFileDoesNotExist()
    {
        // Arrange
        var filePath = "nonexistent.csv";

        // Act & Assert
        Assert.That(() => new UserCsvRepo(filePath), Throws.TypeOf<CsvException>());
    }
}
