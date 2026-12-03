using System;
using System.Drawing;
using System.Windows.Forms;

namespace SavApp
{
    public class FormConnexion : Form
    {
        private TextBox txtEmail;
        private TextBox txtMotDePasse;
        private Button btnConnexion;
        private Label lblMessage;
        private LinkLabel lnkAllerInscription;

        public FormConnexion()
        {
            InitialiserComposants();
        }

        private void InitialiserComposants()
        {
            Text = "SAV - Connexion";
            Width = 420;
            Height = 340;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var lblTitre = new Label
            {
                Text = "Application SAV",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(120, 20)
            };

            var lblEmail = new Label { Text = "Email", Location = new Point(30, 70), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(30, 90), Width = 340 };

            var lblMdp = new Label { Text = "Mot de passe", Location = new Point(30, 130), AutoSize = true };
            txtMotDePasse = new TextBox { Location = new Point(30, 150), Width = 340, UseSystemPasswordChar = true };

            btnConnexion = new Button
            {
                Text = "Se connecter",
                Location = new Point(30, 190),
                Width = 340,
                Height = 35,
                BackColor = Color.FromArgb(30, 90, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConnexion.Click += BtnConnexion_Click;

            lblMessage = new Label
            {
                Location = new Point(30, 235),
                Width = 340,
                ForeColor = Color.Red,
                AutoSize = false
            };

            lnkAllerInscription = new LinkLabel
            {
                Text = "Pas encore de compte ? S'inscrire",
                Location = new Point(100, 265),
                AutoSize = true
            };
            lnkAllerInscription.Click += (s, e) =>
            {
                Hide();
                using var inscription = new FormInscription();
                inscription.ShowDialog();
                Show();
            };

            Controls.AddRange(new Control[]
            {
                lblTitre, lblEmail, txtEmail, lblMdp, txtMotDePasse,
                btnConnexion, lblMessage, lnkAllerInscription
            });
        }

        private void BtnConnexion_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string email = txtEmail.Text.Trim();
            string mdp = txtMotDePasse.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(mdp))
            {
                lblMessage.Text = "Merci de remplir tous les champs.";
                return;
            }

            var utilisateur = Database.RecupererUtilisateurParEmail(email);

            // [alt] identifiants valides / identifiants invalides
            if (utilisateur == null || !BCrypt.Net.BCrypt.Verify(mdp, utilisateur.Value.MotDePasseHash))
            {
                lblMessage.Text = "Email ou mot de passe incorrect.";
                return;
            }

            var u = utilisateur.Value;

            Hide();
            if (u.Role == "Agent")
            {
                using var espaceAgent = new FormAgent(u.Nom);
                espaceAgent.ShowDialog();
            }
            else
            {
                using var espaceClient = new FormClient(u.Id, u.Nom);
                espaceClient.ShowDialog();
            }
            txtMotDePasse.Clear();
            Show();
        }
    }
}
