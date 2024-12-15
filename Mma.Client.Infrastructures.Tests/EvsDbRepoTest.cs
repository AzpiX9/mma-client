using Mma.Client.Infrastructures;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class EvsDbRepoTest
{
    private string DatabaseFilePath => Path.Join("Resources", "dbTests.sqlite");
    private string ConnectionString => $"Server=127.0.0.1;Port=3306;Database={DatabaseFilePath};User Id=root;Password=password;";

    [SetUp]
    public void SetUp()
    {
        // Vérification que le fichier SQLite existe
        if (!File.Exists(DatabaseFilePath))
        {
            throw new FileNotFoundException($"Le fichier de base de données SQLite est introuvable : {DatabaseFilePath}");
        }

        // Nettoyer la base de données
        using var connection = new SQLiteConnection(ConnectionString);
        connection.Open();
        using var delExists = new SQLiteCommand($"DROP TABLE IF EXISTS Reservation", connection);
        delExists.ExecuteNonQuery();
        using var commandCreat = connection.CreateCommand();
        commandCreat.CommandText = "CREATE TABLE Reservation (idReservation INTEGER PRIMARY KEY AUTOINCREMENT,salle VARCHAR(5),matricule VARCHAR(7),jourReservation VARCHAR(11),debut VARCHAR(11),fin VARCHAR(11),description VARCHAR(25),nbPersonnes INTEGER);";
        commandCreat.ExecuteNonQuery();
    }

    private void SeedData()
    {
        // Ajouter des données dans la table Reservation
        using var connection = new SQLiteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Reservation (salle, matricule, jourReservation, debut, fin, description, nbPersonnes)
            VALUES
                ('A101', '12345', '2024-12-13', '08:00:00', '10:00:00', 'Morning Meeting', 10),
                ('B202', '54321', '2024-12-14', '14:00:00', '16:00:00', 'Weekend Event', 20);
        ";
        command.ExecuteNonQuery();
    }

    [Test]
    public void Read_ShouldRetrieveAllEvents()
    {
        // Arrange
        SeedData();
        var repo = new EvsDbRepo(ConnectionString,"A101");

        // Act
        //var events = repo.RetrieveAll();

        // Assert
        //Assert.That(events, Has.Count.EqualTo(1));

        //var event1 = events[0];
        //Assert.Multiple(() =>
        //{
        //    Assert.That(event1.Summary, Is.EqualTo("Morning Meeting"));
        //    Assert.That(new DateTime(2024, 12, 13, 8, 0, 0), Is.EqualTo(event1.StartT));
        //    Assert.That(new DateTime(2024, 12, 13, 10, 0, 0), Is.EqualTo(event1.EndT));
        //});


    }


}
