using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SavApp
{
    public class FormClient : Form
    {
        private readonly int _utilisateurId;
        private string _nom;

        private Label lblBienvenue;
        private TextBox txtCodeProduit;
        private TextBox txtDescription;
        private Button btnPhoto;
        private Label lblPhoto;
        private Button btnEnvoyer;
        private Label lblMessage;
        private DataGridView grille;
        private string _photoSelectionnee;

        public FormClient(int utilisateurId, string nom)
        {
            _utilisateurId = utilisateurId;
            _nom = nom;
            InitialiserComposants();
            ChargerTickets();
        }

        private void InitialiserComposants()
        {
            Text = "SAV - Espace client";
            Width = 820;
            Height = 660;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblBienvenue = new Label
            {
                Text = $"Bonjour {_nom}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            var btnDeconnexion = new Button
            {
                Text = "Déconnexion",
                Location = new Point(670, 12),
                Width = 110,
                Height = 30
            };
            btnDeconnexion.Click += (s, e) => Close();

            // ---------- Onglets ----------
            var onglets = new TabControl
            {
                Location = new Point(10, 55),
                Size = new Size(785, 545)
            };

            var ongletDemandes = new TabPage("Mes demandes");
            var ongletCompte = new TabPage("Mon compte");

            // ---------- Onglet "Mes demandes" ----------
            var groupe = new GroupBox
            {
                Text = "Nouvelle demande SAV",
                Location = new Point(8, 8),
                Size = new Size(755, 235)
            };

            var lblCode = new Label { Text = "Code produit", Location = new Point(15, 28), AutoSize = true };
            txtCodeProduit = new TextBox { Location = new Point(15, 48), Width = 300 };

            var lblDescription = new Label { Text = "Description du problème", Location = new Point(15, 80), AutoSize = true };
            txtDescription = new TextBox
            {
                Location = new Point(15, 100),
                Width = 725,
                Height = 70,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            btnPhoto = new Button { Text = "Joindre une photo", Location = new Point(15, 180), Width = 160, Height = 30 };
            btnPhoto.Click += BtnPhoto_Click;

            lblPhoto = new Label
            {
                Text = "Aucune photo sélectionnée",
                Location = new Point(185, 187),
                Width = 380,
                AutoSize = false
            };

            btnEnvoyer = new Button
            {
                Text = "Envoyer la demande",
                Location = new Point(585, 178),
                Width = 155,
                Height = 35,
                BackColor = Color.FromArgb(30, 90, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEnvoyer.Click += BtnEnvoyer_Click;

            lblMessage = new Label
            {
                Location = new Point(15, 213),
                Width = 725,
                ForeColor = Color.Red,
                AutoSize = false
            };

            groupe.Controls.AddRange(new Control[]
            {
                lblCode, txtCodeProduit, lblDescription, txtDescription,
                btnPhoto, lblPhoto, btnEnvoyer, lblMessage
            });

            var lblMesDemandes = new Label
            {
                Text = "Mes demandes",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(8, 252)
            };

            var lblAstuce = new Label
            {
                Text = "Double-cliquez sur une demande pour voir les réponses de l'agent",
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(140, 257)
            };

            var btnActualiser = new Button
            {
                Text = "Actualiser",
                Location = new Point(653, 248),
                Width = 110,
                Height = 28
            };
            btnActualiser.Click += (s, e) => ChargerTickets();

            grille = new DataGridView
            {
                Location = new Point(8, 280),
                Size = new Size(755, 220),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "N°", Width = 50 });
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodeProduit", HeaderText = "Code produit", Width = 110 });
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Statut", HeaderText = "Statut", Width = 90 });
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Solution", HeaderText = "Solution", Width = 110 });
            grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DateCreation", HeaderText = "Date", Width = 125 });
            grille.CellDoubleClick += Grille_CellDoubleClick;

            ongletDemandes.Controls.AddRange(new Control[]
            {
                groupe, lblMesDemandes, lblAstuce, btnActualiser, grille
            });

            // ---------- Onglet "Mon compte" ----------
            var panelCompte = new PanelCompte(_utilisateurId) { Dock = DockStyle.Fill };
            panelCompte.NomModifie += nouveauNom =>
            {
                _nom = nouveauNom;
                lblBienvenue.Text = $"Bonjour {_nom}";
            };
            ongletCompte.Controls.Add(panelCompte);

            onglets.TabPages.Add(ongletDemandes);
            onglets.TabPages.Add(ongletCompte);

            Controls.AddRange(new Control[] { lblBienvenue, btnDeconnexion, onglets });
        }

        private void Grille_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var ticket = grille.Rows[e.RowIndex].DataBoundItem as Ticket;
            if (ticket == null)
                return;

            using var conversation = new FormConversation(ticket.Id, "Client", _nom);
            conversation.ShowDialog();
        }

        private void BtnPhoto_Click(object sender, EventArgs e)
        {
            using var dialogue = new OpenFileDialog
            {
                Title = "Choisir une photo",
                Filter = "Images (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dialogue.ShowDialog() == DialogResult.OK)
            {
                _photoSelectionnee = dialogue.FileName;
                lblPhoto.Text = Path.GetFileName(_photoSelectionnee);
            }
        }

        private void BtnEnvoyer_Click(object sender, EventArgs e)
        {
            lblMessage.ForeColor = Color.Red;
            lblMessage.Text = "";

            string code = txtCodeProduit.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(description))
            {
                lblMessage.Text = "Merci de renseigner le code produit et la description.";
                return;
            }

            string cheminPhoto = null;
            if (!string.IsNullOrEmpty(_photoSelectionnee))
            {
                string dossier = Path.Combine(AppContext.BaseDirectory, "photos");
                Directory.CreateDirectory(dossier);

                string nomFichier = Guid.NewGuid().ToString("N") + Path.GetExtension(_photoSelectionnee);
                File.Copy(_photoSelectionnee, Path.Combine(dossier, nomFichier));
                cheminPhoto = Path.Combine("photos", nomFichier);
            }

            Database.CreerTicket(_utilisateurId, code, description, cheminPhoto);

            txtCodeProduit.Clear();
            txtDescription.Clear();
            _photoSelectionnee = null;
            lblPhoto.Text = "Aucune photo sélectionnée";

            lblMessage.ForeColor = Color.Green;
            lblMessage.Text = "Votre demande a bien été enregistrée.";

            ChargerTickets();
        }

        private void ChargerTickets()
        {
            grille.DataSource = Database.RecupererTicketsUtilisateur(_utilisateurId);
        }
    }
}
