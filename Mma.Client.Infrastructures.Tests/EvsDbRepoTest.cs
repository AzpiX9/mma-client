using Mma.Client.Infrastructures;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class EvsDbRepoTest : EvsDbRepo
{
    private string DatabaseFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "dbTests.sqlite");
    private string ConnectionString => $"Data Source={DatabaseFilePath};Version=3;";

    public EvsDbRepoTest(string connectionString) : base("", 0, "", "", "")
    {
        typeof(EvsDbRepo)
            .GetField("_connectionString", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(this, connectionString);
    }

    [SetUp]
        public void SetUp()
        {
            // Vérifier si le fichier existe dans le dossier Resources
            if (!File.Exists(DatabaseFilePath))
            {
                throw new FileNotFoundException($"Database file not found at {DatabaseFilePath}");
            }

            // Réinitialiser la base en supprimant toutes les données
            using var connection = new SQLiteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Reservation;";
            command.ExecuteNonQuery();
        }

        private void SeedData()
        {
            // Insérer des données dans la table Reservation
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
            var repo = new EvsDbRepoTest(ConnectionString);

            // Act
            var events = repo.RetrieveAll();

            // Assert
            Assert.That(2, Is.EqualTo(events.Count));

            var event1 = events[0];
            Assert.That(event1.Summary, Is.EqualTo("Morning Meeting"));
            Assert.That(new DateTime(2024, 12, 13, 8, 0, 0), Is.EqualTo(event1.StartT));
            Assert.That(new DateTime(2024, 12, 13, 10, 0, 0), Is.EqualTo(event1.EndT));

            var event2 = events[1];
            Assert.That(event2.Summary, Is.EqualTo("Weekend Event"));
            Assert.That(new DateTime(2024, 12, 14, 14, 0, 0), Is.EqualTo(event2.StartT));
            Assert.That(new DateTime(2024, 12, 14, 16, 0, 0), Is.EqualTo(event2.EndT));
        }


}
