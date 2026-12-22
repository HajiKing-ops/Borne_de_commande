namespace FastFood.Views
{
    partial class FrmCatalogue
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LblTitre = new Label();
            lblSousTitre = new Label();
            flpProduits = new FlowLayoutPanel();
            btnPanier = new Button();
            SuspendLayout();
            // 
            // LblTitre
            // 
            LblTitre.AutoSize = true;
            LblTitre.Location = new Point(213, 55);
            LblTitre.Name = "LblTitre";
            LblTitre.Size = new Size(68, 15);
            LblTitre.TabIndex = 0;
            LblTitre.Text = "FAST FOOD";
            // 
            // lblSousTitre
            // 
            lblSousTitre.AutoSize = true;
            lblSousTitre.Location = new Point(183, 100);
            lblSousTitre.Name = "lblSousTitre";
            lblSousTitre.Size = new Size(129, 15);
            lblSousTitre.TabIndex = 1;
            lblSousTitre.Text = "Choisissez vos produits";
            // 
            // flpProduits
            // 
            flpProduits.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpProduits.AutoScroll = true;
            flpProduits.Location = new Point(71, 145);
            flpProduits.Name = "flpProduits";
            flpProduits.Size = new Size(145, 158);
            flpProduits.TabIndex = 2;
            // 
            // btnPanier
            // 
            btnPanier.Location = new Point(71, 433);
            btnPanier.Name = "btnPanier";
            btnPanier.Size = new Size(75, 23);
            btnPanier.TabIndex = 3;
            btnPanier.Text = "Voir le panier";
            btnPanier.UseVisualStyleBackColor = true;
            btnPanier.Click += btnPanier_Click;
            // 
            // FrmCatalogue
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(840, 468);
            Controls.Add(btnPanier);
            Controls.Add(flpProduits);
            Controls.Add(lblSousTitre);
            Controls.Add(LblTitre);
            Name = "FrmCatalogue";
            Text = "FrmCatalogue";
            Load += FrmCatalogue_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitre;
        private Label lblSousTitre;
        private FlowLayoutPanel flpProduits;
        private Button btnPanier;
    }
}