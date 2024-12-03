namespace Mma.Client.Domains.Tests;

[TestFixture]
public class UsersTests
{
    [Test]
    public void should_CreateUser_WithDefaultValues()
    {
        // Arrange
        string idUser = "123";

        // Act
        var user = new Users(idUser,null,null);

        // Assert
        Assert.That(user.IdUser, Is.EqualTo("123"));
        Assert.That(user.NomFull, Is.EqualTo("John Doe"));
        Assert.That(user.EMail, Is.EqualTo("j.doe@helmo.be"));
    }


    [Test]
    public void should_UseProvidedFullName()
    {
        // Arrange
        var user = new Users("123", "Alice Smith",null);

        // Assert
        Assert.That(user.NomFull, Is.EqualTo("Alice Smith"));
    }

    [Test]
    public void Should_CreateUser_WithDefaultValues()
    {
        // Act
        var user = new Users("123",null,null);

        // Assert
        Assert.That(user.IdUser, Is.EqualTo("123"));
        Assert.That(user.NomFull, Is.EqualTo("John Doe"));
        Assert.That(user.EMail, Is.EqualTo("j.doe@helmo.be"));
    }

    [Test]
    public void Should_CreateUser_WithCustomValues()
    {
        // Act
        var user = new Users("456", "Jane Smith", "jane.smith@example.com");

        // Assert
        Assert.That(user.IdUser, Is.EqualTo("456"));
        Assert.That(user.NomFull, Is.EqualTo("Jane Smith"));
        Assert.That(user.EMail, Is.EqualTo("jane.smith@example.com"));
    }

    [Test]
    public void Should_AllowEmail_WithValidFormat()
    {
        // Act
        var user = new Users("101", "Valid User", "valid.email@example.com");

        // Assert
        Assert.That(user.EMail, Is.EqualTo("valid.email@example.com"));
    }

    [Test]
    public void Should_ThrowUserValidationException_WhenEmailIsInvalid()
    {
        // Act & Assert
        var ex = Assert.Throws<UserException>(() =>
            new Users("789", "Invalid User", "invalid-email"));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Does.Contain("The email 'invalid-email' is invalid."));
    }

    [Test]
    public void Should_ThrowUserValidationException_WhenEmailIsClearlyInvalid()
    {
        Assert.Throws<UserException>(() =>
            new Users("789", "Test User", "not-an-email"));
    }

    [Test]
    public void Should_ThrowUserValidationException_WhenEmailIsMissingDomain()
    {
        // Act & Assert
        var ex = Assert.Throws<UserException>(() =>
            new Users("102", "Missing Domain", "username@"));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Does.Contain("The email 'username@' is invalid."));
    }

    [Test]
    public void Should_CreateUser_WithEmptyFullName()
    {
        // Act
        var user = new Users("103",null,null);

        // Assert
        Assert.That(user.NomFull, Is.EqualTo("John Doe"));
    }


    [Test]
    public void Should_CreateUser_WhenNameIsValid()
    {
        // Act
        var user = new Users("123", "John Doe",null);

        // Assert
        Assert.That(user.NomFull, Is.EqualTo("John Doe"));
    }

    [Test]
    public void Should_CreateUser_WhenNameContainsHyphen()
    {
        // Act
        var user = new Users("123", "Jean-Pierre",null);

        // Assert
        Assert.That(user.NomFull, Is.EqualTo("Jean-Pierre"));
    }
}
