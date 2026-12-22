using FastFood.Controllers;
using FastFood.DTOs;
using System.Linq;
namespace FastFood.Views
{
    public partial class FrmPanier : Form
    {
        private readonly ConsultationPanierController CPanierC;
        private readonly int numCommande;
        public FrmPanier(int numCommande)
        {
            this.numCommande = numCommande;
            InitializeComponent();
            CPanierC = new ConsultationPanierController(this);
        }

        // Affiche un message à l'utilisateur
        public void AfficherMessage(string message)
        {
            MessageBox.Show(message);
        }

        // Affiche les produits du panier et actualise le montant total
        public void AfficherPanier(List<PanierDtos> items)
        {
            flpPanier.Controls.Clear();
            lblCommande.Text = $"Commande n° {numCommande}";
            foreach (PanierDtos item in items)
            {
                Panel carte = CreerLignePanier(item);
                flpPanier.Controls.Add(carte);
            }

            CalculerTotal(items);
            btnValider.Enabled = items.Any();
        }
        // >Crée une ligne du panier avec les informations du produit et le bouton de suppression
        private Panel CreerLignePanier(PanierDtos item)
        {
            Panel panel = new Panel();

            panel.Width = 680;
            panel.Height = 150;
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.None;
            panel.Margin = new Padding(0, 0, 0, 12);

            //Create the picturebox
            PictureBox picture = new PictureBox();
            picture.Width = 120;
            picture.Height = 120;
            picture.Location = new Point(15, 15);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.BackColor = Color.White;
            panel.Controls.Add(picture);


            //implement image loading here 
            if (!string.IsNullOrWhiteSpace(item.image))
            {
                string chemin = Path.Combine(AppContext.BaseDirectory, "Resources", "Images", item.image);
                if (File.Exists(chemin))
                {
                    picture.Image = Image.FromFile(chemin);
                }
            }



            //Create the name label 
            //nom
            Label labelNom = new Label();

            labelNom.Text = item.nom;
            labelNom.Location = new Point(155, 15);
            labelNom.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            labelNom.ForeColor = Color.FromArgb(32, 37, 43);
            labelNom.AutoSize = true;
            panel.Controls.Add(labelNom);

            //prix
            Label labelPrix = new Label();
            labelPrix.Text = item.prix.ToString("F2") + " €";
            labelPrix.Location = new Point(155, 55);
            labelPrix.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            labelPrix.ForeColor = Color.FromArgb(100, 100, 100);
            labelPrix.AutoSize = true;
            panel.Controls.Add(labelPrix);

            //quantite
            Label labelquantite = new Label();
            labelquantite.Text = "quantité :" + item.quantite.ToString();
            labelquantite.Location = new Point(155, 85);
            labelquantite.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            labelquantite.ForeColor = Color.FromArgb(100, 100, 100);
            labelquantite.AutoSize = true;
            panel.Controls.Add(labelquantite);

            //sous-total
            Label labelsous_total = new Label();
            labelsous_total.Text = item.sousTotal.ToString("F2") + " €";
            labelsous_total.Location = new Point(490, 20);
            labelsous_total.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            labelsous_total.ForeColor = Color.FromArgb(185, 67, 36);
            labelsous_total.AutoSize = true;
            panel.Controls.Add(labelsous_total);

            //btn Supprimer
            Button btnSupprimer = new Button();
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.Location = new Point(420, 96);
            btnSupprimer.AutoSize = true;
            panel.Controls.Add(btnSupprimer);

            //btn supprimer 
            btnSupprimer.Click += (sender, e) =>
            {
                CPanierC.SupprimerProduit(item.idPanier, numCommande);
            };

            return panel;



        }
        // Calcule et affiche le montant total du panier
        private void CalculerTotal(List<PanierDtos> items)
        {
            var total = items.Sum(item => item.sousTotal);
            lblTotal.Text = "Total : " + total.ToString("F2") + " €";
        }

        // Ferme le panier sans modifier la commande en cours
        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Charge les produits du panier à l'ouverture du formulaire
        private void FrmPanaier_Load(object sender, EventArgs e)
        {
            CPanierC.ChargePanier(numCommande);
        }
        // Demande la validation de la commande et retourne le résultat au catalogue

        private void btnValider_Click(object sender, EventArgs e)
        {
            bool resultat = CPanierC.ValiderCommande(numCommande);
            if (resultat)
            {
                DialogResult = DialogResult.OK;
            }
        }
        // Demande confirmation avant d'annuler la commande en cours
        private void btnAnnulerCommande_Click(object sender, EventArgs e)
        {
            DialogResult reponse = MessageBox.Show("Voulez-vous vraiment annuler votre commande ?", "Confirmation d'annulation",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (reponse == DialogResult.Yes)
            {
                if (CPanierC.AnnulerCommande(numCommande))
                {
                    DialogResult = DialogResult.Abort;
                }
            }
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
