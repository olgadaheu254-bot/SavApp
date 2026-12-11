using System;
using System.Drawing;
using System.Windows.Forms;

namespace SavApp
{
    // Fenêtre de choix de la solution proposée par l'agent
    public class FormSolution : Form
    {
        private ComboBox cmbType;
        private TextBox txtCommentaire;

        public string TypeSolution => cmbType.Text;
        public string Commentaire => txtCommentaire.Text.Trim();

        public FormSolution(int ticketId)
        {
            Text = $"SAV - Solution (demande n°{ticketId})";
            Width = 460;
            Height = 330;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblType = new Label { Text = "Type de solution", Location = new Point(20, 20), AutoSize = true };
            cmbType = new ComboBox
            {
                Location = new Point(20, 42),
                Width = 400,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbType.Items.AddRange(new object[] { "Réparation", "Échange", "Remboursement" });
            cmbType.SelectedIndex = 0;

            var lblCommentaire = new Label
            {
                Text = "Commentaire pour le client (facultatif)",
                Location = new Point(20, 80),
                AutoSize = true
            };
            txtCommentaire = new TextBox
            {
                Location = new Point(20, 102),
                Size = new Size(400, 90),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            var btnValider = new Button
            {
                Text = "Valider",
                Location = new Point(230, 210),
                Width = 90,
                Height = 32,
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(30, 130, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var btnAnnuler = new Button
            {
                Text = "Annuler",
                Location = new Point(330, 210),
                Width = 90,
                Height = 32,
                DialogResult = DialogResult.Cancel
            };

            AcceptButton = btnValider;
            CancelButton = btnAnnuler;

            Controls.AddRange(new Control[]
            {
                lblType, cmbType, lblCommentaire, txtCommentaire, btnValider, btnAnnuler
            });
        }
    }
}
