using FastFood.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FastFood.Views
{
    public partial class FrmProduit : Form
    {
        private readonly ItemsDtos produit;
        public FrmProduit(ItemsDtos item)
        {
            produit = item;
            InitializeComponent();
        }
        private void AfficheProduit() {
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
    }
}
