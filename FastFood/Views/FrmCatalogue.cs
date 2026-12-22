using FastFood.Controllers;
using FastFood.DTOs;
namespace FastFood.Views
{
    public partial class FrmCatalogue : Form
    {
        private readonly ItemController controller;
        private readonly CommandeController commandeController;
        private int numCommande;

        public FrmCatalogue()
        {
            InitializeComponent();
            controller = new ItemController(this);
            commandeController = new CommandeController();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        // Crée une nouvelle commande et charge les produits du catalogue
        private void FrmCatalogue_Load(object sender, EventArgs e)
        {
            try
            {
                numCommande = commandeController.CreerCommande();
                controller.ChargeItems();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                btnPanier.Enabled = false;
                flpProduits.Enabled = false;

                AfficherMessage("Impossible de démarrer la commande.");
            }
            
        }
        //Affiche dynamiquement les cartes des produits dans le catalogue
        public void AfficherItems(List<ItemsDtos> items)
        {

            flpProduits.Controls.Clear();
            foreach (ItemsDtos item in items)
            {
                Panel carte = CreerCarteProduit(item);
                flpProduits.Controls.Add(carte);
            }

        }
        //Affiche un message à l'utilisateur
        public void AfficherMessage(string message)
        {
            MessageBox.Show(message);
        }

        //Crée une carte produit avec son image, son prix et sa disponibilité
        private Panel CreerCarteProduit(ItemsDtos item)
        {
            //Configure the panel
            Panel panel = new Panel();

            panel.Width = 250;
            panel.Height = 340;
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.None;
            panel.Margin = new Padding(12);

            //Create the picturebox
            PictureBox picture = new PictureBox();

            picture.Width = 220;
            picture.Height = 170;
            picture.Location = new Point(15, 15);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.BackColor = Color.White;
            picture.Enabled = item.stock > 0;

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
            picture.Click += (sender, e) => OuvrirProduit(item);
            picture.Cursor = Cursors.Hand;




            //Create the name label 
            //nom
            Label labelNom = new Label();

            labelNom.Text = item.nom;
            labelNom.Location = new Point(15, 195);
            labelNom.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            labelNom.ForeColor = Color.FromArgb(32, 37, 43);
            labelNom.AutoSize = true;

            panel.Controls.Add(labelNom);

            //prix
            Label labelPrix = new Label();

            labelPrix.Text = item.prix.ToString("F2") + " €";
            labelPrix.Location = new Point(15, 230);
            labelPrix.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            labelPrix.ForeColor = Color.FromArgb(185, 67, 36);
            labelPrix.AutoSize = true;

            panel.Controls.Add(labelPrix);

            //stock
            Label labelStock = new Label();

            labelStock.Location = new Point(15, 264);
            labelStock.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            labelStock.AutoSize = true;

            if (item.stock > 0)
            {
                labelStock.Text = "Disponible";
                labelStock.ForeColor = Color.SeaGreen;
            }
            else
            {
                labelStock.Text = "Rupture de stock";
                labelStock.ForeColor = Color.Firebrick;
            }

            panel.Controls.Add(labelStock);

            Button btnChoisir = new Button();

         
            btnChoisir.Size = new Size(220, 38);
            btnChoisir.Location = new Point(15, 290);
            btnChoisir.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnChoisir.BackColor = Color.FromArgb(185, 67, 36);
            btnChoisir.ForeColor = Color.White;
            btnChoisir.FlatStyle = FlatStyle.Flat;
            btnChoisir.FlatAppearance.BorderSize = 0;
            btnChoisir.Cursor = Cursors.Hand;
            btnChoisir.UseVisualStyleBackColor = false;


            panel.Controls.Add(btnChoisir);

            btnChoisir.Click += (sender, e) => OuvrirProduit(item);
            btnChoisir.Text = item.stock > 0 ? "Choisir" : "Indisponible";
            btnChoisir.Enabled = item.stock > 0;


            return panel;

        }
        // Ouvre le panier et renouvelle la commande après validation ou annulation
        private void btnPanier_Click(object sender, EventArgs e)
        {
            using (FrmPanier formulaire = new FrmPanier(numCommande))
            {
                try
                {
                    var resultat = formulaire.ShowDialog(this);
                    if (resultat == DialogResult.OK || resultat == DialogResult.Abort)
                    {
                        numCommande = commandeController.CreerCommande();
                        controller.ChargeItems();
                    }
                }
                catch (Exception ex)
                {
                    AfficherMessage("Impossible de démarrer la commande.");
                    System.Diagnostics.Debug.WriteLine(ex);
                    btnPanier.Enabled = false;
                    flpProduits.Enabled = false;
                }
            }
        }

        private void flpProduits_Paint(object sender, PaintEventArgs e)
        {

        }
        //Ouvre la fenêtre de sélection du produit pour la commande en cours
        private void OuvrirProduit(ItemsDtos item)
        {
            using (FrmProduit formulaire = new FrmProduit(item, numCommande))
            {
                formulaire.ShowDialog(this);
            }
        }
    }
}
