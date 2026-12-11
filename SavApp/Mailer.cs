using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;

namespace SavApp
{
    // Envoi des emails de notification.
    // Si le fichier email.config est absent, l'email est simulé :
    // il est enregistré dans le dossier "emails" à côté de l'application.
    public static class Mailer
    {
        private static readonly string FichierConfig = Path.Combine(AppContext.BaseDirectory, "email.config");
        private static readonly string DossierSimulation = Path.Combine(AppContext.BaseDirectory, "emails");

        public static (bool Envoye, string Info) Envoyer(string destinataire, string sujet, string corps)
        {
            var config = LireConfig();
            if (config == null)
            {
                return Simuler(destinataire, sujet, corps);
            }

            try
            {
                using var message = new MailMessage(config["Expediteur"], destinataire, sujet, corps);
                using var client = new SmtpClient(config["Serveur"], int.Parse(config["Port"]))
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(config["Utilisateur"], config["MotDePasse"]),
                    Timeout = 10000
                };
                client.Send(message);
                return (true, "Email envoyé au client.");
            }
            catch (Exception ex)
            {
                string detail = ex.Message.Length > 40 ? ex.Message.Substring(0, 40) + "..." : ex.Message;
                return (false, "Email non envoyé : " + detail);
            }
        }

        private static Dictionary<string, string> LireConfig()
        {
            if (!File.Exists(FichierConfig))
                return null;

            var config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string ligne in File.ReadAllLines(FichierConfig))
            {
                int position = ligne.IndexOf('=');
                if (position <= 0 || ligne.TrimStart().StartsWith("#"))
                    continue;

                config[ligne.Substring(0, position).Trim()] = ligne.Substring(position + 1).Trim();
            }

            foreach (string cle in new[] { "Serveur", "Port", "Utilisateur", "MotDePasse", "Expediteur" })
            {
                if (!config.ContainsKey(cle) || string.IsNullOrWhiteSpace(config[cle]))
                    return null;
            }
            return config;
        }

        private static (bool Envoye, string Info) Simuler(string destinataire, string sujet, string corps)
        {
            try
            {
                Directory.CreateDirectory(DossierSimulation);
                string nomFichier = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".txt";
                string contenu = $"A : {destinataire}{Environment.NewLine}Objet : {sujet}{Environment.NewLine}{Environment.NewLine}{corps}";
                File.WriteAllText(Path.Combine(DossierSimulation, nomFichier), contenu);
                return (true, "Email simulé (SMTP non configuré).");
            }
            catch (Exception ex)
            {
                return (false, "Email non envoyé : " + ex.Message);
            }
        }
    }
}
