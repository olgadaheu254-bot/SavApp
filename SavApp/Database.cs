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
        public string Solution { get; set; }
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
        public string Solution { get; set; }
        public string DateCreation { get; set; }
    }

    public class Adresse
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public string Rue { get; set; }
        public string CodePostal { get; set; }
        public string Ville { get; set; }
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

                CREATE TABLE IF NOT EXISTS Solutions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TicketId INTEGER NOT NULL,
                    TypeSolution TEXT NOT NULL,
                    Commentaire TEXT,
                    DateSolution TEXT NOT NULL,
                    FOREIGN KEY (TicketId) REFERENCES Tickets(Id)
                );

                CREATE TABLE IF NOT EXISTS Profils (
                    UtilisateurId INTEGER PRIMARY KEY,
                    Telephone TEXT,
                    CheminPhoto TEXT,
                    FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
                );

                CREATE TABLE IF NOT EXISTS Adresses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UtilisateurId INTEGER NOT NULL,
                    Libelle TEXT NOT NULL,
                    Rue TEXT NOT NULL,
                    CodePostal TEXT NOT NULL,
                    Ville TEXT NOT NULL,
                    FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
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
                SELECT t.Id, t.CodeProduit, t.Description, t.CheminPhoto, t.Statut, t.DateCreation,
                       (SELECT s.TypeSolution FROM Solutions s WHERE s.TicketId = t.Id ORDER BY s.Id DESC LIMIT 1)
                FROM Tickets t
                WHERE t.UtilisateurId = $uid
                ORDER BY t.Id DESC";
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
                    DateCreation = reader.GetString(5),
                    Solution = reader.IsDBNull(6) ? "" : reader.GetString(6)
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
                SELECT t.Id, u.Nom, u.Email, t.CodeProduit, t.Description, t.CheminPhoto, t.Statut, t.DateCreation,
                       (SELECT s.TypeSolution FROM Solutions s WHERE s.TicketId = t.Id ORDER BY s.Id DESC LIMIT 1)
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
                    DateCreation = reader.GetString(7),
                    Solution = reader.IsDBNull(8) ? "" : reader.GetString(8)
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

        // typeSolution = "Réparation", "Échange" ou "Remboursement"
        public static void EnregistrerSolution(int ticketId, string typeSolution, string commentaire)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Solutions (TicketId, TypeSolution, Commentaire, DateSolution)
                VALUES ($ticket, $type, $commentaire, $date)";
            command.Parameters.AddWithValue("$ticket", ticketId);
            command.Parameters.AddWithValue("$type", typeSolution);
            command.Parameters.AddWithValue("$commentaire", commentaire ?? "");
            command.Parameters.AddWithValue("$date", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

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

        // ---------- Compte client ----------

        public static (string Nom, string Email, string Telephone, string CheminPhoto)? RecupererProfil(int utilisateurId)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT u.Nom, u.Email, p.Telephone, p.CheminPhoto
                FROM Utilisateurs u
                LEFT JOIN Profils p ON p.UtilisateurId = u.Id
                WHERE u.Id = $id";
            command.Parameters.AddWithValue("$id", utilisateurId);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return (
                    reader.GetString(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? "" : reader.GetString(2),
                    reader.IsDBNull(3) ? "" : reader.GetString(3)
                );
            }
            return null;
        }

        public static bool EmailUtiliseParAutre(string email, int utilisateurId)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Utilisateurs WHERE Email = $email AND Id <> $id";
            command.Parameters.AddWithValue("$email", email);
            command.Parameters.AddWithValue("$id", utilisateurId);

            long count = (long)command.ExecuteScalar()!;
            return count > 0;
        }

        public static void MettreAJourProfil(int utilisateurId, string nom, string email, string telephone)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var miseAJour = connection.CreateCommand();
            miseAJour.CommandText = "UPDATE Utilisateurs SET Nom = $nom, Email = $email WHERE Id = $id";
            miseAJour.Parameters.AddWithValue("$nom", nom);
            miseAJour.Parameters.AddWithValue("$email", email);
            miseAJour.Parameters.AddWithValue("$id", utilisateurId);
            miseAJour.ExecuteNonQuery();

            var profil = connection.CreateCommand();
            profil.CommandText = @"
                INSERT INTO Profils (UtilisateurId, Telephone) VALUES ($id, $tel)
                ON CONFLICT(UtilisateurId) DO UPDATE SET Telephone = excluded.Telephone";
            profil.Parameters.AddWithValue("$id", utilisateurId);
            profil.Parameters.AddWithValue("$tel", telephone ?? "");
            profil.ExecuteNonQuery();
        }

        // cheminPhoto = null pour retirer la photo
        public static void EnregistrerPhotoProfil(int utilisateurId, string cheminPhoto)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Profils (UtilisateurId, CheminPhoto) VALUES ($id, $photo)
                ON CONFLICT(UtilisateurId) DO UPDATE SET CheminPhoto = excluded.CheminPhoto";
            command.Parameters.AddWithValue("$id", utilisateurId);
            command.Parameters.AddWithValue("$photo", (object)cheminPhoto ?? DBNull.Value);

            command.ExecuteNonQuery();
        }

        public static string RecupererHashMotDePasse(int utilisateurId)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT MotDePasseHash FROM Utilisateurs WHERE Id = $id";
            command.Parameters.AddWithValue("$id", utilisateurId);

            return command.ExecuteScalar() as string;
        }

        public static void MettreAJourMotDePasse(int utilisateurId, string nouveauHash)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Utilisateurs SET MotDePasseHash = $hash WHERE Id = $id";
            command.Parameters.AddWithValue("$hash", nouveauHash);
            command.Parameters.AddWithValue("$id", utilisateurId);

            command.ExecuteNonQuery();
        }

        // ---------- Adresses du client ----------

        public static List<Adresse> RecupererAdresses(int utilisateurId)
        {
            var adresses = new List<Adresse>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Libelle, Rue, CodePostal, Ville
                FROM Adresses
                WHERE UtilisateurId = $uid
                ORDER BY Id ASC";
            command.Parameters.AddWithValue("$uid", utilisateurId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                adresses.Add(new Adresse
                {
                    Id = reader.GetInt32(0),
                    Libelle = reader.GetString(1),
                    Rue = reader.GetString(2),
                    CodePostal = reader.GetString(3),
                    Ville = reader.GetString(4)
                });
            }
            return adresses;
        }

        public static void AjouterAdresse(int utilisateurId, string libelle, string rue, string codePostal, string ville)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Adresses (UtilisateurId, Libelle, Rue, CodePostal, Ville)
                VALUES ($uid, $libelle, $rue, $cp, $ville)";
            command.Parameters.AddWithValue("$uid", utilisateurId);
            command.Parameters.AddWithValue("$libelle", libelle);
            command.Parameters.AddWithValue("$rue", rue);
            command.Parameters.AddWithValue("$cp", codePostal);
            command.Parameters.AddWithValue("$ville", ville);

            command.ExecuteNonQuery();
        }

        public static void ModifierAdresse(int adresseId, int utilisateurId, string libelle, string rue, string codePostal, string ville)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Adresses
                SET Libelle = $libelle, Rue = $rue, CodePostal = $cp, Ville = $ville
                WHERE Id = $id AND UtilisateurId = $uid";
            command.Parameters.AddWithValue("$libelle", libelle);
            command.Parameters.AddWithValue("$rue", rue);
            command.Parameters.AddWithValue("$cp", codePostal);
            command.Parameters.AddWithValue("$ville", ville);
            command.Parameters.AddWithValue("$id", adresseId);
            command.Parameters.AddWithValue("$uid", utilisateurId);

            command.ExecuteNonQuery();
        }

        public static void SupprimerAdresse(int adresseId, int utilisateurId)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Adresses WHERE Id = $id AND UtilisateurId = $uid";
            command.Parameters.AddWithValue("$id", adresseId);
            command.Parameters.AddWithValue("$uid", utilisateurId);

            command.ExecuteNonQuery();
        }
    }
}
