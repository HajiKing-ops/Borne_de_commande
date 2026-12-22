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
            lblTotal = new Label();
            btnRetour = new Button();
            btnValider = new Button();
            tlpPanier = new TableLayoutPanel();
            pnlFooter = new Panel();
            pnlHeader = new Panel();
            btnAnnulerCommande = new Button();
            flpPanier = new FlowLayoutPanel();
            tlpPanier.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 24F);
            lblTitre.ForeColor = Color.FromArgb(32, 37, 43);
            lblTitre.Location = new Point(20, 5);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(194, 45);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Votre panier";
            // 
            // lblCommande
            // 
            lblCommande.AutoSize = true;
            lblCommande.ForeColor = SystemColors.WindowFrame;
            lblCommande.Location = new Point(23, 50);
            lblCommande.Name = "lblCommande";
            lblCommande.Size = new Size(104, 20);
            lblCommande.TabIndex = 1;
            lblCommande.Text = "Commande n°";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 24F);
            lblTotal.ForeColor = Color.FromArgb(185, 67, 36);
            lblTotal.Location = new Point(12, 14);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(197, 45);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Total : 0,00 €";
            // 
            // btnRetour
            // 
            btnRetour.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRetour.CausesValidation = false;
            btnRetour.Cursor = Cursors.Hand;
            btnRetour.FlatStyle = FlatStyle.Flat;
            btnRetour.Font = new Font("Segoe UI", 12F);
            btnRetour.ForeColor = Color.FromArgb(32, 37, 43);
            btnRetour.Location = new Point(12, 63);
            btnRetour.Margin = new Padding(3, 4, 3, 4);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(240, 50);
            btnRetour.TabIndex = 4;
            btnRetour.Text = "Continuer mes achats";
            btnRetour.UseVisualStyleBackColor = false;
            btnRetour.Click += btnRetour_Click;
            // 
            // btnValider
            // 
            btnValider.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnValider.BackColor = Color.FromArgb(185, 67, 36);
            btnValider.Cursor = Cursors.Hand;
            btnValider.FlatAppearance.BorderSize = 0;
            btnValider.FlatStyle = FlatStyle.Flat;
            btnValider.Font = new Font("Segoe UI", 12F);
            btnValider.ForeColor = Color.White;
            btnValider.Location = new Point(795, 63);
            btnValider.Margin = new Padding(3, 4, 3, 4);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(260, 50);
            btnValider.TabIndex = 5;
            btnValider.Text = "Valider la commande";
            btnValider.UseVisualStyleBackColor = false;
            btnValider.Click += btnValider_Click;
            // 
            // tlpPanier
            // 
            tlpPanier.ColumnCount = 1;
            tlpPanier.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPanier.Controls.Add(pnlFooter, 0, 2);
            tlpPanier.Controls.Add(pnlHeader, 0, 0);
            tlpPanier.Controls.Add(flpPanier, 0, 1);
            tlpPanier.Dock = DockStyle.Fill;
            tlpPanier.Location = new Point(0, 0);
            tlpPanier.Name = "tlpPanier";
            tlpPanier.RowCount = 3;
            tlpPanier.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpPanier.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPanier.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));
            tlpPanier.Size = new Size(1067, 881);
            tlpPanier.TabIndex = 6;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnValider);
            pnlFooter.Controls.Add(btnRetour);
            pnlFooter.Controls.Add(lblTotal);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(0, 741);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1067, 140);
            pnlFooter.TabIndex = 2;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnAnnulerCommande);
            pnlHeader.Controls.Add(lblTitre);
            pnlHeader.Controls.Add(lblCommande);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1067, 90);
            pnlHeader.TabIndex = 1;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // btnAnnulerCommande
            // 
            btnAnnulerCommande.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnnulerCommande.FlatStyle = FlatStyle.Flat;
            btnAnnulerCommande.ForeColor = Color.Firebrick;
            btnAnnulerCommande.Location = new Point(835, 25);
            btnAnnulerCommande.Name = "btnAnnulerCommande";
            btnAnnulerCommande.Size = new Size(220, 45);
            btnAnnulerCommande.TabIndex = 2;
            btnAnnulerCommande.Text = "Annuler la commande";
            btnAnnulerCommande.UseVisualStyleBackColor = true;
            btnAnnulerCommande.Click += btnAnnulerCommande_Click;
            // 
            // flpPanier
            // 
            flpPanier.AutoScroll = true;
            flpPanier.Dock = DockStyle.Fill;
            flpPanier.FlowDirection = FlowDirection.TopDown;
            flpPanier.Location = new Point(0, 90);
            flpPanier.Margin = new Padding(0);
            flpPanier.Name = "flpPanier";
            flpPanier.Padding = new Padding(16);
            flpPanier.Size = new Size(1067, 651);
            flpPanier.TabIndex = 0;
            flpPanier.WrapContents = false;
            // 
            // FrmPanier
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 241);
            ClientSize = new Size(1067, 881);
            Controls.Add(tlpPanier);
            Font = new Font("Segoe UI", 11F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(889, 654);
            Name = "FrmPanier";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FastFood — Panier";
            Load += FrmPanaier_Load;
            tlpPanier.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitre;
        private Label lblCommande;
        private Label lblTotal;
        private Button btnRetour;
        private Button btnValider;
        private TableLayoutPanel tlpPanier;
        private Panel pnlHeader;
        private FlowLayoutPanel flpPanier;
        private Panel pnlFooter;
        private Button btnAnnulerCommande;
    }
}