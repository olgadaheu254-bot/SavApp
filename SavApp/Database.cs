using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace SavApp
{
    public class Ticket
    {
        public int Id { get; set; }
        public string CodeProduit { get; set; }
        public string Description { get; set; }
        public string CheminPhoto { get; set; }
        public string Statut { get; set; }
        public string DateCreation { get; set; }
    }

    public class TicketAgent
    {
        public int Id { get; set; }
        public string Client { get; set; }
        public string Email { get; set; }
        public string CodeProduit { get; set; }
        public string Description { get; set; }
        public string CheminPhoto { get; set; }
        public string Statut { get; set; }
        public string DateCreation { get; set; }
    }

    public class MessageTicket
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string Role { get; set; }
        public string Auteur { get; set; }
        public string Contenu { get; set; }
        public string DateEnvoi { get; set; }
    }

    public static class Database
    {
        private static readonly string DbPath = Path.Combine(AppContext.BaseDirectory, "sav.db");
        public static string ConnectionString => $"Data Source={DbPath}";

        public static void Initialiser()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Utilisateurs (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nom TEXT NOT NULL,
                    Email TEXT NOT NULL UNIQUE,
                    MotDePasseHash TEXT NOT NULL,
                    Role TEXT NOT NULL DEFAULT 'Client'
                );

                CREATE TABLE IF NOT EXISTS Tickets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UtilisateurId INTEGER NOT NULL,
                    CodeProduit TEXT NOT NULL,
                    Description TEXT NOT NULL,
                    CheminPhoto TEXT,
                    Statut TEXT NOT NULL DEFAULT 'Nouveau',
                    DateCreation TEXT NOT NULL,
                    FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
                );

                CREATE TABLE IF NOT EXISTS Messages (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TicketId INTEGER NOT NULL,
                    Role TEXT NOT NULL,
                    Auteur TEXT NOT NULL,
                    Contenu TEXT NOT NULL,
                    DateEnvoi TEXT NOT NULL,
                    FOREIGN KEY (TicketId) REFERENCES Tickets(Id)
                );
            ";
            command.ExecuteNonQuery();

            // Compte agent créé automatiquement s'il n'en existe aucun
            command.CommandText = "SELECT COUNT(*) FROM Utilisateurs WHERE Role = 'Agent'";
            long nbAgents = (long)command.ExecuteScalar()!;
            if (nbAgents == 0)
            {
                string hash = BCrypt.Net.BCrypt.HashPassword("agent123");
                CreerUtilisateur("Agent SAV", "agent@sav.local", hash, "Agent");
            }
        }

        public static bool EmailExiste(string email)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Utilisateurs WHERE Email = $email";
            command.Parameters.AddWithValue("$email", email);

            long count = (long)command.ExecuteScalar()!;
            return count > 0;
        }

        public static void CreerUtilisateur(string nom, string email, string motDePasseHash, string role = "Client")
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Utilisateurs (Nom, Email, MotDePasseHash, Role)
                VALUES ($nom, $email, $hash, $role)";
            command.Parameters.AddWithValue("$nom", nom);
            command.Parameters.AddWithValue("$email", email);
            command.Parameters.AddWithValue("$hash", motDePasseHash);
            command.Parameters.AddWithValue("$role", role);

            command.ExecuteNonQuery();
        }

        public static (int Id, string Nom, string MotDePasseHash, string Role)? RecupererUtilisateurParEmail(string email)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Nom, MotDePasseHash, Role FROM Utilisateurs WHERE Email = $email";
            command.Parameters.AddWithValue("$email", email);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return (
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3)
                );
            }
            return null;
        }

        public static void CreerTicket(int utilisateurId, string codeProduit, string description, string cheminPhoto)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Tickets (UtilisateurId, CodeProduit, Description, CheminPhoto, Statut, DateCreation)
                VALUES ($uid, $code, $desc, $photo, 'Nouveau', $date)";
            command.Parameters.AddWithValue("$uid", utilisateurId);
            command.Parameters.AddWithValue("$code", codeProduit);
            command.Parameters.AddWithValue("$desc", description);
            command.Parameters.AddWithValue("$photo", (object)cheminPhoto ?? DBNull.Value);
            command.Parameters.AddWithValue("$date", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

            command.ExecuteNonQuery();
        }

        public static List<Ticket> RecupererTicketsUtilisateur(int utilisateurId)
        {
            var tickets = new List<Ticket>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, CodeProduit, Description, CheminPhoto, Statut, DateCreation
                FROM Tickets
                WHERE UtilisateurId = $uid
                ORDER BY Id DESC";
            command.Parameters.AddWithValue("$uid", utilisateurId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                tickets.Add(new Ticket
                {
                    Id = reader.GetInt32(0),
                    CodeProduit = reader.GetString(1),
                    Description = reader.GetString(2),
                    CheminPhoto = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Statut = reader.GetString(4),
                    DateCreation = reader.GetString(5)
                });
            }
            return tickets;
        }

        // Liste des tickets pour l'agent, avec filtres (valeur vide = pas de filtre)
        // date au format yyyy-MM-dd
        public static List<TicketAgent> RecupererTicketsAgent(string statut, string client, string date)
        {
            var tickets = new List<TicketAgent>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT t.Id, u.Nom, u.Email, t.CodeProduit, t.Description, t.CheminPhoto, t.Statut, t.DateCreation
                FROM Tickets t
                JOIN Utilisateurs u ON u.Id = t.UtilisateurId
                WHERE ($statut = '' OR t.Statut = $statut)
                  AND ($client = '' OR u.Nom LIKE '%' || $client || '%' OR u.Email LIKE '%' || $client || '%')
                  AND ($date = '' OR substr(t.DateCreation, 1, 10) = $date)
                ORDER BY t.Id DESC";
            command.Parameters.AddWithValue("$statut", statut ?? "");
            command.Parameters.AddWithValue("$client", client ?? "");
            command.Parameters.AddWithValue("$date", date ?? "");

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                tickets.Add(new TicketAgent
                {
                    Id = reader.GetInt32(0),
                    Client = reader.GetString(1),
                    Email = reader.GetString(2),
                    CodeProduit = reader.GetString(3),
                    Description = reader.GetString(4),
                    CheminPhoto = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Statut = reader.GetString(6),
                    DateCreation = reader.GetString(7)
                });
            }
            return tickets;
        }

        public static void MettreAJourStatut(int ticketId, string nouveauStatut)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Tickets SET Statut = $statut WHERE Id = $id";
            command.Parameters.AddWithValue("$statut", nouveauStatut);
            command.Parameters.AddWithValue("$id", ticketId);

            command.ExecuteNonQuery();
        }

        // role = "Client" ou "Agent"
        public static void AjouterMessage(int ticketId, string role, string auteur, string contenu)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Messages (TicketId, Role, Auteur, Contenu, DateEnvoi)
                VALUES ($ticket, $role, $auteur, $contenu, $date)";
            command.Parameters.AddWithValue("$ticket", ticketId);
            command.Parameters.AddWithValue("$role", role);
            command.Parameters.AddWithValue("$auteur", auteur);
            command.Parameters.AddWithValue("$contenu", contenu);
            command.Parameters.AddWithValue("$date", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

            command.ExecuteNonQuery();
        }

        public static List<MessageTicket> RecupererMessages(int ticketId)
        {
            var messages = new List<MessageTicket>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, TicketId, Role, Auteur, Contenu, DateEnvoi
                FROM Messages
                WHERE TicketId = $ticket
                ORDER BY Id ASC";
            command.Parameters.AddWithValue("$ticket", ticketId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                messages.Add(new MessageTicket
                {
                    Id = reader.GetInt32(0),
                    TicketId = reader.GetInt32(1),
                    Role = reader.GetString(2),
                    Auteur = reader.GetString(3),
                    Contenu = reader.GetString(4),
                    DateEnvoi = reader.GetString(5)
                });
            }
            return messages;
        }
    }
}
