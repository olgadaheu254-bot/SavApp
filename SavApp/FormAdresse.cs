using System;
using System.Drawing;
using System.Windows.Forms;

namespace SavApp
{
    // Fenêtre d'ajout ou de modification d'une adresse
    public class FormAdresse : Form
    {
        private TextBox txtLibelle;
        private TextBox txtRue;
        private TextBox txtCodePostal;
        private TextBox txtVille;
        private Label lblErreur;

        public string Libelle => string.IsNullOrWhiteSpace(txtLibelle.Text) ? "Domicile" : txtLibelle.Text.Trim();
        public string Rue => txtRue.Text.Trim();
        public string CodePostal => txtCodePostal.Text.Trim();
        public string Ville => txtVille.Text.Trim();

        // existante = null pour une nouvelle adresse
        public FormAdresse(Adresse existante)
        {
            Text = existante == null ? "SAV - Nouvelle adresse" : "SAV - Modifier l'adresse";
            Width = 420;
            Height = 330;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblLibelle = new Label { Text = "Nom de l'adresse (ex : Domicile, Travail)", Location = new Point(20, 15), AutoSize = true };
            txtLibelle = new TextBox { Location = new Point(20, 35), Width = 360 };

            var lblRue = new Label { Text = "Rue et numéro", Location = new Point(20, 70), AutoSize = true };
            txtRue = new TextBox { Location = new Point(20, 90), Width = 360 };

            var lblCodePostal = new Label { Text = "Code postal", Location = new Point(20, 125), AutoSize = true };
            txtCodePostal = new TextBox { Location = new Point(20, 145), Width = 120 };

            var lblVille = new Label { Text = "Ville", Location = new Point(160, 125), AutoSize = true };
            txtVille = new TextBox { Location = new Point(160, 145), Width = 220 };

            lblErreur = new Label
            {
                Location = new Point(20, 185),
                Width = 360,
                ForeColor = Color.Red,
                AutoSize = false
            };

            var btnValider = new Button
            {
                Text = "Valider",
                Location = new Point(190, 215),
                Width = 90,
                Height = 32,
                BackColor = Color.FromArgb(30, 130, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnValider.Click += BtnValider_Click;

            var btnAnnuler = new Button
            {
                Text = "Annuler",
                Location = new Point(290, 215),
                Width = 90,
                Height = 32,
                DialogResult = DialogResult.Cancel
            };

            AcceptButton = btnValider;
            CancelButton = btnAnnuler;

            if (existante != null)
            {
                txtLibelle.Text = existante.Libelle;
                txtRue.Text = existante.Rue;
                txtCodePostal.Text = existante.CodePostal;
                txtVille.Text = existante.Ville;
            }

            Controls.AddRange(new Control[]
            {
                lblLibelle, txtLibelle, lblRue, txtRue, lblCodePostal, txtCodePostal,
                lblVille, txtVille, lblErreur, btnValider, btnAnnuler
            });
        }

        private void BtnValider_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRue.Text) ||
                string.IsNullOrWhiteSpace(txtCodePostal.Text) ||
                string.IsNullOrWhiteSpace(txtVille.Text))
            {
                lblErreur.Text = "Merci de renseigner la rue, le code postal et la ville.";
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
