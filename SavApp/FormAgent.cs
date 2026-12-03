using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SavApp
{
    public class FormAgent : Form
    {
        private static readonly string[] Statuts = { "Nouveau", "En cours", "Résolu", "Clôturé" };

        private readonly string _nom;

        private ComboBox cmbFiltreStatut;
        private TextBox txtFiltreClient;
        private DateTimePicker dtpFiltreDate;
        private Label lblCompteur;
        private DataGridView grille;
        private TextBox txtDetail;
        private PictureBox picPhoto;
        private Label lblAucunePhoto;
        private ComboBox cmbNouveauStatut;
        private Button btnMiseAJour;
        private Button btnConversation;
        private Button btnHistorique;
        private Label lblMessage;

        public FormAgent(string nom)
        {
            _nom = nom;
            InitialiserComposants();
            ChargerTickets();
        }

        private void InitialiserComposants()
        {
            Text = "SAV - Espace agent";
            Width = 1000;
            Height = 720;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var lblTitre = new Label
            {
                Text = $"Espace agent SAV - {_nom}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            var btnDeconnexion = new Button
            {
                Text = "Déconnexion",
                Location = new Point(870, 12),
                Width = 110,
                Height = 30
            };
            btnDeconnexion.Click += (s, e) => Close();

            // --- Filtres ---
            var lblStatut = new Label { Text = "Statut", Location = new Point(20, 65), AutoSize = true };
            cmbFiltreStatut = new ComboBox
            {
                Location = new Point(20, 85),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFiltreStatut.Items.Add("Tous");
            cmbFiltreStatut.Items.AddRange(Statuts);
            cmbFiltreStatut.SelectedIndex = 0;

            var lblClient = new Label { Text = "Client (nom ou email)", Location = new Point(190, 65), AutoSize = true };
            txtFiltreClient = new TextBox { Location = new Point(190, 85), Width = 220 };

            var lblDate = new Label { Text = "Date", Location = new Point(430, 65), AutoSize = true };
            dtpFiltreDate = new DateTimePicker
            {
                Location = new Point(430, 85),
                Width = 150,
                Format = DateTimePickerFormat.Short,
                ShowCheckBox = true,
                Checked = false
            };

            var btnFiltrer = new Button { Text = "Filtrer", Location = new Point(600, 82), Width = 100, Height = 28 };
            btnFiltrer.Click += (s, e) => ChargerTickets();

            var btnReinitialiser = new Button { Text = "Réinitialiser", Location = new Point(710, 82), Width = 110, Height = 28 };
            btnReinitialiser.Click += (s, e) =>
            {
                cmbFiltreStatut.SelectedIndex = 0;
                txtFiltreClient.Clear();
                dtpFiltreDate.Checked = false;
                ChargerTickets();
            };

            lblCompteur = new Label { Location = new Point(840, 88), AutoSize = true };

            // --- Liste des tickets ---
            grille = new DataGridView
            {
                Location = new Point(20, 125),
                Size = new Size(960, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "N°", Width = 50 });
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Client", HeaderText = "Client", Width = 130 });
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodeProduit", HeaderText = "Code produit", Width = 110 });
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            grille.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatut", DataPropertyName = "Statut", HeaderText = "Statut", Width = 100 });
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DateCreation", HeaderText = "Date", Width = 130 });
            grille.SelectionChanged += (s, e) => AfficherDetail();
            grille.CellFormatting += Grille_CellFormatting;

            // --- Détail du ticket sélectionné ---
            var groupe = new GroupBox
            {
                Text = "Détail de la demande",
                Location = new Point(20, 405),
                Size = new Size(960, 265)
            };

            txtDetail = new TextBox
            {
                Location = new Point(15, 25),
                Size = new Size(470, 225),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White
            };

            picPhoto = new PictureBox
            {
                Location = new Point(500, 25),
                Size = new Size(250, 225),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            lblAucunePhoto = new Label
            {
                Text = "Aucune photo",
                AutoSize = true,
                Location = new Point(75, 100),
                BackColor = Color.Transparent
            };
            picPhoto.Controls.Add(lblAucunePhoto);

            var lblNouveauStatut = new Label { Text = "Nouveau statut", Location = new Point(770, 25), AutoSize = true };
            cmbNouveauStatut = new ComboBox
            {
                Location = new Point(770, 45),
                Width = 175,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbNouveauStatut.Items.AddRange(Statuts);

            btnMiseAJour = new Button
            {
                Text = "Mettre à jour le statut",
                Location = new Point(770, 75),
                Width = 175,
                Height = 35,
                BackColor = Color.FromArgb(30, 130, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnMiseAJour.Click += BtnMiseAJour_Click;

            btnConversation = new Button
            {
                Text = "Répondre au client",
                Location = new Point(770, 120),
                Width = 175,
                Height = 35,
                BackColor = Color.FromArgb(30, 90, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConversation.Click += BtnConversation_Click;

            btnHistorique = new Button
            {
                Text = "Historique du client",
                Location = new Point(770, 163),
                Width = 175,
                Height = 35,
                FlatStyle = FlatStyle.Standard
            };
            btnHistorique.Click += BtnHistorique_Click;

            lblMessage = new Label
            {
                Location = new Point(770, 208),
                Size = new Size(175, 42),
                AutoSize = false
            };

            groupe.Controls.AddRange(new Control[]
            {
                txtDetail, picPhoto, lblNouveauStatut, cmbNouveauStatut,
                btnMiseAJour, btnConversation, btnHistorique, lblMessage
            });

            Controls.AddRange(new Control[]
            {
                lblTitre, btnDeconnexion,
                lblStatut, cmbFiltreStatut, lblClient, txtFiltreClient, lblDate, dtpFiltreDate,
                btnFiltrer, btnReinitialiser, lblCompteur,
                grille, groupe
            });
        }

        private void Grille_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || grille.Columns[e.ColumnIndex].Name != "colStatut")
                return;

            switch (e.Value?.ToString())
            {
                case "Nouveau": e.CellStyle.ForeColor = Color.FromArgb(30, 90, 180); break;
                case "En cours": e.CellStyle.ForeColor = Color.DarkOrange; break;
                case "Résolu": e.CellStyle.ForeColor = Color.FromArgb(30, 130, 76); break;
                case "Clôturé": e.CellStyle.ForeColor = Color.Gray; break;
            }
        }

        private void ChargerTickets()
        {
            int? idSelectionne = (grille.CurrentRow?.DataBoundItem as TicketAgent)?.Id;

            string statut = cmbFiltreStatut.Text == "Tous" ? "" : cmbFiltreStatut.Text;
            string client = txtFiltreClient.Text.Trim();
            string date = dtpFiltreDate.Checked ? dtpFiltreDate.Value.ToString("yyyy-MM-dd") : "";

            var tickets = Database.RecupererTicketsAgent(statut, client, date);
            grille.DataSource = tickets;
            lblCompteur.Text = $"{tickets.Count} demande(s)";

            if (idSelectionne != null)
            {
                foreach (DataGridViewRow ligne in grille.Rows)
                {
                    if (((TicketAgent)ligne.DataBoundItem).Id == idSelectionne)
                    {
                        grille.CurrentCell = ligne.Cells[0];
                        break;
                    }
                }
            }

            AfficherDetail();
        }

        private void AfficherDetail()
        {
            lblMessage.Text = "";
            var ticket = grille.CurrentRow?.DataBoundItem as TicketAgent;

            if (ticket == null)
            {
                txtDetail.Text = "";
                ChargerPhoto(null);
                cmbNouveauStatut.SelectedIndex = -1;
                cmbNouveauStatut.Enabled = false;
                btnMiseAJour.Enabled = false;
                btnConversation.Enabled = false;
                btnHistorique.Enabled = false;
                return;
            }

            txtDetail.Text =
                $"Client : {ticket.Client} ({ticket.Email}){Environment.NewLine}" +
                $"Code produit : {ticket.CodeProduit}{Environment.NewLine}" +
                $"Date : {ticket.DateCreation}{Environment.NewLine}{Environment.NewLine}" +
                ticket.Description;

            cmbNouveauStatut.Enabled = true;
            btnMiseAJour.Enabled = true;
            btnConversation.Enabled = true;
            btnHistorique.Enabled = true;
            cmbNouveauStatut.SelectedItem = ticket.Statut;
            ChargerPhoto(ticket.CheminPhoto);
        }

        private void ChargerPhoto(string cheminRelatif)
        {
            picPhoto.Image?.Dispose();
            picPhoto.Image = null;
            lblAucunePhoto.Visible = true;

            if (string.IsNullOrEmpty(cheminRelatif))
                return;

            string cheminComplet = Path.Combine(AppContext.BaseDirectory, cheminRelatif);
            if (!File.Exists(cheminComplet))
                return;

            using var original = Image.FromFile(cheminComplet);
            picPhoto.Image = new Bitmap(original);
            lblAucunePhoto.Visible = false;
        }

        private void BtnMiseAJour_Click(object sender, EventArgs e)
        {
            var ticket = grille.CurrentRow?.DataBoundItem as TicketAgent;
            if (ticket == null)
                return;

            string nouveauStatut = cmbNouveauStatut.Text;
            if (nouveauStatut == ticket.Statut)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Le ticket a déjà ce statut.";
                return;
            }

            Database.MettreAJourStatut(ticket.Id, nouveauStatut);
            ChargerTickets();

            lblMessage.ForeColor = Color.Green;
            lblMessage.Text = "Statut mis à jour.";
        }

        private void BtnConversation_Click(object sender, EventArgs e)
        {
            var ticket = grille.CurrentRow?.DataBoundItem as TicketAgent;
            if (ticket == null)
                return;

            using var conversation = new FormConversation(ticket.Id, "Agent", _nom);
            conversation.ShowDialog();
        }

        // Affiche toutes les demandes du client de la ligne sélectionnée
        private void BtnHistorique_Click(object sender, EventArgs e)
        {
            var ticket = grille.CurrentRow?.DataBoundItem as TicketAgent;
            if (ticket == null)
                return;

            cmbFiltreStatut.SelectedIndex = 0;
            dtpFiltreDate.Checked = false;
            txtFiltreClient.Text = ticket.Email;
            ChargerTickets();

            lblMessage.ForeColor = Color.Black;
            lblMessage.Text = $"Historique de {ticket.Client}. Cliquez sur Réinitialiser pour tout revoir.";
        }
    }
}
