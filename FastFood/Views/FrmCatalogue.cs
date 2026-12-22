using FastFood.Controllers;
using FastFood.DTOs;
namespace FastFood.Views
{
    public partial class FrmCatalogue : Form
    {
        private readonly ItemController controller;

        public FrmCatalogue()
        {
            InitializeComponent();
            controller = new ItemController(this);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmCatalogue_Load(object sender, EventArgs e)
        {
            controller.ChargeItems();
        }
        public void AfficherItems(List<ItemsDtos> items)
        {

            flpProduits.Controls.Clear();
            foreach (ItemsDtos item in items)
            {
                Panel carte = CreerCarteProduit(item);
                flpProduits.Controls.Add(carte);
            }

        }
        public void AfficherMessage(string message)
        {
            MessageBox.Show(message);
        }
        private Panel CreerCarteProduit(ItemsDtos item)
        {
            //Configure the panel
            Panel panel = new Panel();

            panel.Width = 200;
            panel.Height = 250;
            panel.BorderStyle = BorderStyle.FixedSingle;

            //Create the picturebox
            PictureBox picture = new PictureBox();
            picture.Width = 180;
            picture.Height = 140;
            picture.Location = new Point(10, 10);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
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
            picture.Click += (sender, e) =>
            {

                using (FrmProduit Formulaire = new FrmProduit(item))
                {
                    Formulaire.ShowDialog(this);
                }
            };
            picture.Cursor = Cursors.Hand;




            //Create the name label 
            //nom
            Label labelNom = new Label();
            labelNom.Text = item.nom;
            labelNom.Location = new Point(10, 160);
            labelNom.AutoSize = true;
            panel.Controls.Add(labelNom);

            //prix
            Label labelPrix = new Label();
            labelPrix.Text = item.prix.ToString("F2") + " €";
            labelPrix.Location = new Point(10, 185);
            labelPrix.AutoSize = true;
            panel.Controls.Add(labelPrix);

            //stock
            Label labelStock = new Label();
            labelStock.Text = "Stock :" + item.stock.ToString();
            labelStock.Location = new Point(10, 210);
            labelStock.AutoSize = true;
            panel.Controls.Add(labelStock);


            return panel;

        }

        private void btnPanier_Click(object sender, EventArgs e)
        {
            using (FrmPanier formulaire = new FrmPanier(1001))
            {
                formulaire.ShowDialog(this);
            }
        }
    }
}
