using FastFood.DTOs;
using FastFood.Controllers;

namespace FastFood.Views
{
    public partial class FrmProduit : Form
    {
        private readonly ItemsDtos produit;
        private readonly int numCommande;
        private readonly PanierController controller;
        public FrmProduit(ItemsDtos item, int numCommande)
        {
            produit = item;
            InitializeComponent();
            controller = new PanierController(this);
            this.numCommande = numCommande;
        }
        private void AfficheProduit()
        {
            lblNom.Text = produit.nom;
            lblDescription.Text = produit.description ?? "Aucune description disponible";
            lblPrix.Text = produit.prix.ToString("F2") + " €";
            lblStock.Text = produit.stock.ToString();

            if (!string.IsNullOrWhiteSpace(produit.image))
            {
                string chemin = Path.Combine(AppContext.BaseDirectory, "Resources", "Images", produit.image);
                if (File.Exists(chemin))
                {
                    picProduit.Image = Image.FromFile(chemin);
                }
            }
            ConfigureQuantite();
            CalculerTotal();

        }
        private void CalculerTotal()
        {
            decimal total = produit.prix * nudQuantite.Value;
            lblTotal.Text = "Total :" + total.ToString("F2") + " €";
        }
        private void nudQuantite_ValueChanged(object sender, EventArgs e)
        {
            CalculerTotal();
        }

        private void ConfigureQuantite()
        {
            if (produit.stock == 0)
            {
                btnAjouter.Enabled = false;
                nudQuantite.Minimum = 0;
                nudQuantite.Maximum = 0;
                nudQuantite.Value = 0;
                nudQuantite.Enabled = false;
                lblStock.Text = "Produit indisponible";
            }
            else
            {
                btnAjouter.Enabled = true;
                nudQuantite.Minimum = 1;
                nudQuantite.Value = 1;
                nudQuantite.Maximum = produit.stock;
                nudQuantite.Enabled = true;
                lblStock.Text = $"Produit disponible : {produit.stock}";
            }
        }
        private void FrmProduit_cs_Load(object sender, EventArgs e)
        {
            AfficheProduit();
        }

        private void lblPrix_Click(object sender, EventArgs e)
        {

        }

        private void lblQuantite_Click(object sender, EventArgs e)
        {

        }
        public void AfficherMessage(string message)
        {
            MessageBox.Show(message);
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            int quantite = (int)nudQuantite.Value;
            int idItem = produit.idItem;
            controller.AjouterAuPanier(idItem, numCommande, quantite);

        }

        private void pnlDetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlActions_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void picProduit_Click(object sender, EventArgs e)
        {

        }
    }
}
