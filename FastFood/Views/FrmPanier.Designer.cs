namespace FastFood.Views
{
    partial class FrmPanier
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
            lblTitre = new Label();
            lblCommande = new Label();
            flpPanier = new FlowLayoutPanel();
            lblTotal = new Label();
            btnRetour = new Button();
            btnValider = new Button();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Location = new Point(289, 20);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(70, 15);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Votre panier";
            // 
            // lblCommande
            // 
            lblCommande.AutoSize = true;
            lblCommande.Location = new Point(113, 282);
            lblCommande.Name = "lblCommande";
            lblCommande.Size = new Size(85, 15);
            lblCommande.TabIndex = 1;
            lblCommande.Text = "Commande n°";
            // 
            // flpPanier
            // 
            flpPanier.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpPanier.AutoScroll = true;
            flpPanier.FlowDirection = FlowDirection.TopDown;
            flpPanier.Location = new Point(113, 56);
            flpPanier.Name = "flpPanier";
            flpPanier.Size = new Size(437, 241);
            flpPanier.TabIndex = 2;
            flpPanier.WrapContents = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(113, 317);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(72, 15);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "\tTotal : 0,00 €";
            // 
            // btnRetour
            // 
            btnRetour.Location = new Point(113, 361);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(181, 23);
            btnRetour.TabIndex = 4;
            btnRetour.Text = "Continuer mes achats";
            btnRetour.UseVisualStyleBackColor = true;
            btnRetour.Click += btnRetour_Click;
            // 
            // btnValider
            // 
            btnValider.Location = new Point(118, 409);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(159, 24);
            btnValider.TabIndex = 5;
            btnValider.Text = "Valider la commande";
            btnValider.UseVisualStyleBackColor = true;
            // 
            // FrmPanier
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(721, 445);
            Controls.Add(btnValider);
            Controls.Add(btnRetour);
            Controls.Add(lblTotal);
            Controls.Add(flpPanier);
            Controls.Add(lblCommande);
            Controls.Add(lblTitre);
            Name = "FrmPanier";
            Text = "FrmPanaier";
            Load += FrmPanaier_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblCommande;
        private FlowLayoutPanel flpPanier;
        private Label lblTotal;
        private Button btnRetour;
        private Button btnValider;
    }
}