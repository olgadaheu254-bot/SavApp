using System;
using System.Drawing;
using System.Windows.Forms;

namespace SavApp
{
    public class FormInscription : Form
    {
        private TextBox txtNom;
        private TextBox txtEmail;
        private TextBox txtMotDePasse;
        private TextBox txtConfirmerMotDePasse;
        private Button btnInscription;
        private Label lblMessage;
        private LinkLabel lnkAllerConnexion;

        public FormInscription()
        {
            InitialiserComposants();
        }

        private void InitialiserComposants()
        {
            Text = "SAV - Inscription";
            Width = 420;
            Height = 450;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var lblTitre = new Label
            {
                Text = "Créer un compte",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(120, 20)
            };

            var lblNom = new Label { Text = "Nom", Location = new Point(30, 70), AutoSize = true };
            txtNom = new TextBox { Location = new Point(30, 90), Width = 340 };

            var lblEmail = new Label { Text = "Email", Location = new Point(30, 130), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(30, 150), Width = 340 };

            var lblMdp = new Label { Text = "Mot de passe", Location = new Point(30, 190), AutoSize = true };
            txtMotDePasse = new TextBox { Location = new Point(30, 210), Width = 340, UseSystemPasswordChar = true };

            var lblConfirmMdp = new Label { Text = "Confirmer le mot de passe", Location = new Point(30, 250), AutoSize = true };
            txtConfirmerMotDePasse = new TextBox { Location = new Point(30, 270), Width = 340, UseSystemPasswordChar = true };

            btnInscription = new Button
            {
                Text = "S'inscrire",
                Location = new Point(30, 310),
                Width = 340,
                Height = 35,
                BackColor = Color.FromArgb(30, 130, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnInscription.Click += BtnInscription_Click;

            lblMessage = new Label
            {
                Location = new Point(30, 355),
                Width = 340,
                ForeColor = Color.Red,
                AutoSize = false
            };

            lnkAllerConnexion = new LinkLabel
            {
                Text = "Déjà un compte ? Se connecter",
                Location = new Point(105, 380),
                AutoSize = true
            };
            lnkAllerConnexion.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lblTitre, lblNom, txtNom, lblEmail, txtEmail,
                lblMdp, txtMotDePasse, lblConfirmMdp, txtConfirmerMotDePasse,
                btnInscription, lblMessage, lnkAllerConnexion
            });
        }

        private void BtnInscription_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string nom = txtNom.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mdp = txtMotDePasse.Text;
            string confirmMdp = txtConfirmerMotDePasse.Text;

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(mdp))
            {
                lblMessage.Text = "Merci de remplir tous les champs.";
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                lblMessage.Text = "Email invalide.";
                return;
            }

            if (mdp.Length < 6)
            {
                lblMessage.Text = "Le mot de passe doit contenir au moins 6 caractères.";
                return;
            }

            if (mdp != confirmMdp)
            {
                lblMessage.Text = "Les mots de passe ne correspondent pas.";
                return;
            }

            // [alt] email disponible / email déjà utilisé
            if (Database.EmailExiste(email))
            {
                lblMessage.Text = "Cet email est déjà utilisé.";
                return;
            }

            string hash = BCrypt.Net.BCrypt.HashPassword(mdp);
            Database.CreerUtilisateur(nom, email, hash);

            MessageBox.Show("Compte créé avec succès. Vous pouvez maintenant vous connecter.", "Inscription réussie",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Close();
        }
    }
}
