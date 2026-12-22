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

        public void AfficherMessage(string message) 
        {
            MessageBox.Show(message);
        }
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

        private Panel CreerLignePanier(PanierDtos item)
        {
            Panel panel = new Panel();

            panel.Width = 600;
            panel.Height = 140;
            panel.BorderStyle = BorderStyle.FixedSingle;

            //Create the picturebox
            PictureBox picture = new PictureBox();
            picture.Width = 120;
            picture.Height = 120;
            picture.Location = new Point(10, 10);
            panel.Controls.Add(picture);
            picture.SizeMode = PictureBoxSizeMode.Zoom;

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
            labelNom.Location = new Point(150, 10);
            labelNom.AutoSize = true;
            panel.Controls.Add(labelNom);

            //prix
            Label labelPrix = new Label();
            labelPrix.Text = item.prix.ToString("F2") + " €";
            labelPrix.Location = new Point(150, 40);
            labelPrix.AutoSize = true;
            panel.Controls.Add(labelPrix);

            //quantite
            Label labelquantite = new Label();
            labelquantite.Text = "quantité :" + item.quantite.ToString();
            labelquantite.Location = new Point(150, 70);
            labelquantite.AutoSize = true;
            panel.Controls.Add(labelquantite);

            //sous-total
            Label labelsous_total = new Label();
            labelsous_total.Text = "sous-total :" + item.sousTotal.ToString("F2") + " €";
            labelsous_total.Location = new Point(420, 40);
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
        private void CalculerTotal(List<PanierDtos> items)
        {
            var total = items.Sum(item => item.sousTotal);
            lblTotal.Text = "Total : " + total.ToString("F2") + " €";
        }
        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void FrmPanaier_Load(object sender, EventArgs e)
        {
            CPanierC.ChargePanier(numCommande);
        }
    }
}
