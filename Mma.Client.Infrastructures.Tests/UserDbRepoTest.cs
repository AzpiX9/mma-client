using System.Data.Common;
using Microsoft.Data.Sqlite;
using Mma.Client.Infrastructures;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class UserDbRepoTest
{
    private UserDbRepo _repo;
    private string _connectionString;
    private string DatabaseFilePath => Path.Join("Resources", "dbTests.sqlite");
    private string _provider = "Microsoft.Data.Sqlite";

    [SetUp]
    public void Setup()
    {
        _connectionString = $"Data Source={DatabaseFilePath};";
        DbProviderFactories.RegisterFactory(_provider, SqliteFactory.Instance);
        InitializeDatabase();
        _repo = new UserDbRepo(_connectionString, _provider);
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
                              DROP TABLE IF EXISTS Member;
                              CREATE TABLE Member(userMatr TEXT PRIMARY KEY,userFullName TEXT,userMail TEXT);

                              INSERT INTO Member(userMatr, userFullName, userMail)VALUES ('A123456', 'Jean Dupont', 'j.dupont@helmo.be');
                              INSERT INTO Member(userMatr, userFullName, userMail)VALUES ('B234567', 'Marie Dubois', 'm.dubois@helmo.be');
                              INSERT INTO Member(userMatr, userFullName, userMail)VALUES ('C345678', 'Pierre Martin', 'p.martin@helmo.be');
                              """;
        command.ExecuteNonQuery();
    }

    [TearDown]
    public void Cleanup()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DROP TABLE Member;";
        command.ExecuteNonQuery();
    }

    [Test]
    public void RetrieveAll_ShouldReturnAllUsers()
    {
        // Act
        var users = _repo.RetrieveAll();

        // Assert
        Assert.That(users.Count, Is.EqualTo(3));
        Assert.That(users[0].NomFull, Is.EqualTo("Jean Dupont"));
        Assert.That(users[2].EMail, Is.EqualTo("p.martin@helmo.be"));
    }

    [Test]
    public void RetrieveUserById_ShouldReturnCorrectUser()
    {
        // Act
        var user = _repo["C345678"];

        // Assert
        Assert.That(user, Is.Not.Null);
        Assert.That(user.IdUser, Is.EqualTo("C345678"));
        Assert.That(user.NomFull, Is.EqualTo("Pierre Martin"));
    }

}
