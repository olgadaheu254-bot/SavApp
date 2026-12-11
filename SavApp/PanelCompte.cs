using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SavApp
{
    // Onglet "Mon compte" de l'espace client : profil, mot de passe, adresses
    public class PanelCompte : UserControl
    {
        private readonly int _utilisateurId;

        // Déclenché quand le client change son nom (pour mettre à jour l'accueil)
        public event Action<string> NomModifie;

        private PictureBox picPhoto;
        private Label lblPasDePhoto;
        private TextBox txtNom;
        private TextBox txtEmail;
        private TextBox txtTelephone;
        private Label lblMsgProfil;
        private TextBox txtAncienMdp;
        private TextBox txtNouveauMdp;
        private TextBox txtConfirmerMdp;
        private Label lblMsgMdp;
        private DataGridView grilleAdresses;

        public PanelCompte(int utilisateurId)
        {
            _utilisateurId = utilisateurId;
            InitialiserComposants();
            ChargerProfil();
            ChargerAdresses();
        }

        private void InitialiserComposants()
        {
            // ---------- Profil ----------
            var groupeProfil = new GroupBox
            {
                Text = "Mon profil",
                Location = new Point(10, 10),
                Size = new Size(370, 305)
            };

            picPhoto = new PictureBox
            {
                Location = new Point(15, 25),
                Size = new Size(90, 90),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke
            };
            lblPasDePhoto = new Label
            {
                Text = "Pas de photo",
                AutoSize = true,
                Location = new Point(8, 36),
                BackColor = Color.Transparent
            };
            picPhoto.Controls.Add(lblPasDePhoto);

            var btnPhoto = new Button { Text = "Changer la photo", Location = new Point(120, 40), Width = 140, Height = 28 };
            btnPhoto.Click += BtnPhoto_Click;

            var btnRetirerPhoto = new Button { Text = "Retirer la photo", Location = new Point(120, 75), Width = 140, Height = 28 };
            btnRetirerPhoto.Click += (s, e) =>
            {
                Database.EnregistrerPhotoProfil(_utilisateurId, null);
                AfficherPhoto(null);
            };

            var lblNom = new Label { Text = "Nom", Location = new Point(15, 128), AutoSize = true };
            txtNom = new TextBox { Location = new Point(15, 146), Width = 340 };

            var lblEmail = new Label { Text = "Email (identifiant de connexion)", Location = new Point(15, 176), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(15, 194), Width = 340 };

            var lblTelephone = new Label { Text = "Téléphone", Location = new Point(15, 224), AutoSize = true };
            txtTelephone = new TextBox { Location = new Point(15, 242), Width = 340 };

            var btnEnregistrer = new Button
            {
                Text = "Enregistrer le profil",
                Location = new Point(15, 270),
                Width = 150,
                Height = 28,
                BackColor = Color.FromArgb(30, 90, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEnregistrer.Click += BtnEnregistrerProfil_Click;

            lblMsgProfil = new Label
            {
                Location = new Point(175, 272),
                Size = new Size(185, 28),
                AutoSize = false
            };

            groupeProfil.Controls.AddRange(new Control[]
            {
                picPhoto, btnPhoto, btnRetirerPhoto, lblNom, txtNom, lblEmail, txtEmail,
                lblTelephone, txtTelephone, btnEnregistrer, lblMsgProfil
            });

            // ---------- Mot de passe ----------
            var groupeMdp = new GroupBox
            {
                Text = "Changer le mot de passe",
                Location = new Point(395, 10),
                Size = new Size(370, 215)
            };

            var lblAncien = new Label { Text = "Ancien mot de passe", Location = new Point(15, 25), AutoSize = true };
            txtAncienMdp = new TextBox { Location = new Point(15, 43), Width = 340, UseSystemPasswordChar = true };

            var lblNouveau = new Label { Text = "Nouveau mot de passe (6 caractères minimum)", Location = new Point(15, 73), AutoSize = true };
            txtNouveauMdp = new TextBox { Location = new Point(15, 91), Width = 340, UseSystemPasswordChar = true };

            var lblConfirmer = new Label { Text = "Confirmer le nouveau mot de passe", Location = new Point(15, 121), AutoSize = true };
            txtConfirmerMdp = new TextBox { Location = new Point(15, 139), Width = 340, UseSystemPasswordChar = true };

            var btnMdp = new Button
            {
                Text = "Modifier le mot de passe",
                Location = new Point(15, 172),
                Width = 170,
                Height = 28,
                BackColor = Color.FromArgb(30, 130, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnMdp.Click += BtnMdp_Click;

            lblMsgMdp = new Label
            {
                Location = new Point(195, 170),
                Size = new Size(165, 36),
                AutoSize = false
            };

            groupeMdp.Controls.AddRange(new Control[]
            {
                lblAncien, txtAncienMdp, lblNouveau, txtNouveauMdp,
                lblConfirmer, txtConfirmerMdp, btnMdp, lblMsgMdp
            });

            // ---------- Adresses ----------
            var groupeAdresses = new GroupBox
            {
                Text = "Mes adresses",
                Location = new Point(10, 322),
                Size = new Size(755, 175)
            };

            grilleAdresses = new DataGridView
            {
                Location = new Point(15, 25),
                Size = new Size(610, 135),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            grilleAdresses.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Libelle", HeaderText = "Nom", Width = 100 });
            grilleAdresses.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Rue", HeaderText = "Rue", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            grilleAdresses.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodePostal", HeaderText = "Code postal", Width = 90 });
            grilleAdresses.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ville", HeaderText = "Ville", Width = 120 });

            var btnAjouter = new Button { Text = "Ajouter", Location = new Point(640, 25), Width = 100, Height = 30 };
            btnAjouter.Click += BtnAjouterAdresse_Click;

            var btnModifier = new Button { Text = "Modifier", Location = new Point(640, 65), Width = 100, Height = 30 };
            btnModifier.Click += BtnModifierAdresse_Click;

            var btnSupprimer = new Button { Text = "Supprimer", Location = new Point(640, 105), Width = 100, Height = 30 };
            btnSupprimer.Click += BtnSupprimerAdresse_Click;

            groupeAdresses.Controls.AddRange(new Control[]
            {
                grilleAdresses, btnAjouter, btnModifier, btnSupprimer
            });

            Controls.AddRange(new Control[] { groupeProfil, groupeMdp, groupeAdresses });
        }

        // ---------- Profil ----------

        private void ChargerProfil()
        {
            var profil = Database.RecupererProfil(_utilisateurId);
            if (profil == null)
                return;

            txtNom.Text = profil.Value.Nom;
            txtEmail.Text = profil.Value.Email;
            txtTelephone.Text = profil.Value.Telephone;
            AfficherPhoto(profil.Value.CheminPhoto);
        }

        private void AfficherPhoto(string cheminRelatif)
        {
            picPhoto.Image?.Dispose();
            picPhoto.Image = null;
            lblPasDePhoto.Visible = true;

            if (string.IsNullOrEmpty(cheminRelatif))
                return;

            string cheminComplet = Path.Combine(AppContext.BaseDirectory, cheminRelatif);
            if (!File.Exists(cheminComplet))
                return;

            using var original = Image.FromFile(cheminComplet);
            picPhoto.Image = new Bitmap(original);
            lblPasDePhoto.Visible = false;
        }

        private void BtnPhoto_Click(object sender, EventArgs e)
        {
            using var dialogue = new OpenFileDialog
            {
                Title = "Choisir une photo de profil",
                Filter = "Images (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dialogue.ShowDialog() != DialogResult.OK)
                return;

            string dossier = Path.Combine(AppContext.BaseDirectory, "photos", "profils");
            Directory.CreateDirectory(dossier);

            string nomFichier = _utilisateurId + "_" + Guid.NewGuid().ToString("N") + Path.GetExtension(dialogue.FileName);
            File.Copy(dialogue.FileName, Path.Combine(dossier, nomFichier));

            string cheminRelatif = Path.Combine("photos", "profils", nomFichier);
            Database.EnregistrerPhotoProfil(_utilisateurId, cheminRelatif);
            AfficherPhoto(cheminRelatif);
        }

        private void BtnEnregistrerProfil_Click(object sender, EventArgs e)
        {
            lblMsgProfil.ForeColor = Color.Red;
            lblMsgProfil.Text = "";

            string nom = txtNom.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telephone = txtTelephone.Text.Trim();

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(email))
            {
                lblMsgProfil.Text = "Le nom et l'email sont obligatoires.";
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                lblMsgProfil.Text = "Email invalide.";
                return;
            }

            if (Database.EmailUtiliseParAutre(email, _utilisateurId))
            {
                lblMsgProfil.Text = "Cet email est déjà utilisé.";
                return;
            }

            Database.MettreAJourProfil(_utilisateurId, nom, email, telephone);
            NomModifie?.Invoke(nom);

            lblMsgProfil.ForeColor = Color.Green;
            lblMsgProfil.Text = "Profil enregistré.";
        }

        // ---------- Mot de passe ----------

        private void BtnMdp_Click(object sender, EventArgs e)
        {
            lblMsgMdp.ForeColor = Color.Red;
            lblMsgMdp.Text = "";

            string ancien = txtAncienMdp.Text;
            string nouveau = txtNouveauMdp.Text;
            string confirmation = txtConfirmerMdp.Text;

            if (string.IsNullOrEmpty(ancien) || string.IsNullOrEmpty(nouveau) || string.IsNullOrEmpty(confirmation))
            {
                lblMsgMdp.Text = "Remplissez les trois champs.";
                return;
            }

            string hash = Database.RecupererHashMotDePasse(_utilisateurId);
            if (hash == null || !BCrypt.Net.BCrypt.Verify(ancien, hash))
            {
                lblMsgMdp.Text = "Ancien mot de passe incorrect.";
                return;
            }

            if (nouveau.Length < 6)
            {
                lblMsgMdp.Text = "Le nouveau mot de passe doit contenir au moins 6 caractères.";
                return;
            }

            if (nouveau != confirmation)
            {
                lblMsgMdp.Text = "Les deux mots de passe ne correspondent pas.";
                return;
            }

            if (nouveau == ancien)
            {
                lblMsgMdp.Text = "Le nouveau mot de passe doit être différent de l'ancien.";
                return;
            }

            Database.MettreAJourMotDePasse(_utilisateurId, BCrypt.Net.BCrypt.HashPassword(nouveau));

            txtAncienMdp.Clear();
            txtNouveauMdp.Clear();
            txtConfirmerMdp.Clear();

            lblMsgMdp.ForeColor = Color.Green;
            lblMsgMdp.Text = "Mot de passe modifié.";
        }

        // ---------- Adresses ----------

        private void ChargerAdresses()
        {
            grilleAdresses.DataSource = Database.RecupererAdresses(_utilisateurId);
        }

        private void BtnAjouterAdresse_Click(object sender, EventArgs e)
        {
            using var fenetre = new FormAdresse(null);
            if (fenetre.ShowDialog() != DialogResult.OK)
                return;

            Database.AjouterAdresse(_utilisateurId, fenetre.Libelle, fenetre.Rue, fenetre.CodePostal, fenetre.Ville);
            ChargerAdresses();
        }

        private void BtnModifierAdresse_Click(object sender, EventArgs e)
        {
            var adresse = grilleAdresses.CurrentRow?.DataBoundItem as Adresse;
            if (adresse == null)
            {
                MessageBox.Show("Sélectionnez d'abord une adresse.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var fenetre = new FormAdresse(adresse);
            if (fenetre.ShowDialog() != DialogResult.OK)
                return;

            Database.ModifierAdresse(adresse.Id, _utilisateurId, fenetre.Libelle, fenetre.Rue, fenetre.CodePostal, fenetre.Ville);
            ChargerAdresses();
        }

        private void BtnSupprimerAdresse_Click(object sender, EventArgs e)
        {
            var adresse = grilleAdresses.CurrentRow?.DataBoundItem as Adresse;
            if (adresse == null)
            {
                MessageBox.Show("Sélectionnez d'abord une adresse.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var reponse = MessageBox.Show($"Supprimer l'adresse « {adresse.Libelle} » ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (reponse != DialogResult.Yes)
                return;

            Database.SupprimerAdresse(adresse.Id, _utilisateurId);
            ChargerAdresses();
        }
    }
}
