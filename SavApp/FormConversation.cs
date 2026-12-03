using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SavApp
{
    public class FormConversation : Form
    {
        private readonly int _ticketId;
        private readonly string _role;
        private readonly string _nom;

        private TextBox txtHistorique;
        private TextBox txtReponse;
        private Label lblMessage;

        // role = "Client" ou "Agent"
        public FormConversation(int ticketId, string role, string nom)
        {
            _ticketId = ticketId;
            _role = role;
            _nom = nom;
            InitialiserComposants();
            ChargerMessages();
        }

        private void InitialiserComposants()
        {
            Text = $"SAV - Conversation (demande n°{_ticketId})";
            Width = 600;
            Height = 520;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblTitre = new Label
            {
                Text = $"Demande n°{_ticketId}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            txtHistorique = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(545, 270),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White
            };

            var lblReponse = new Label { Text = "Votre message", Location = new Point(20, 330), AutoSize = true };
            txtReponse = new TextBox
            {
                Location = new Point(20, 350),
                Size = new Size(545, 70),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            var btnEnvoyer = new Button
            {
                Text = "Envoyer",
                Location = new Point(415, 430),
                Width = 150,
                Height = 35,
                BackColor = Color.FromArgb(30, 90, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEnvoyer.Click += BtnEnvoyer_Click;

            lblMessage = new Label
            {
                Location = new Point(20, 438),
                Width = 380,
                ForeColor = Color.Red,
                AutoSize = false
            };

            Controls.AddRange(new Control[]
            {
                lblTitre, txtHistorique, lblReponse, txtReponse, btnEnvoyer, lblMessage
            });
        }

        private void ChargerMessages()
        {
            var messages = Database.RecupererMessages(_ticketId);
            var sb = new StringBuilder();

            if (messages.Count == 0)
            {
                sb.Append("Aucun message pour le moment.");
            }

            foreach (var m in messages)
            {
                string qui = m.Role == "Agent" ? $"Agent SAV ({m.Auteur})" : $"Client ({m.Auteur})";
                sb.AppendLine($"[{m.DateEnvoi}] {qui} :");
                sb.AppendLine(m.Contenu);
                sb.AppendLine();
            }

            txtHistorique.Text = sb.ToString();
            txtHistorique.SelectionStart = txtHistorique.Text.Length;
            txtHistorique.ScrollToCaret();
        }

        private void BtnEnvoyer_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string contenu = txtReponse.Text.Trim();
            if (string.IsNullOrWhiteSpace(contenu))
            {
                lblMessage.Text = "Écrivez un message avant d'envoyer.";
                return;
            }

            Database.AjouterMessage(_ticketId, _role, _nom, contenu);
            txtReponse.Clear();
            ChargerMessages();
        }
    }
}
