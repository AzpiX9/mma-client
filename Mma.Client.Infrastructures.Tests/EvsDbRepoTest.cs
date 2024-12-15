using Mma.Client.Infrastructures;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class EvsDbRepoTest
{

   private string DatabaseFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "TestDatabase.db");
    private string ConnectionString => $"Data Source={DatabaseFilePath};Version=3;";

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

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Reservation;";
        command.ExecuteNonQuery();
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


}
