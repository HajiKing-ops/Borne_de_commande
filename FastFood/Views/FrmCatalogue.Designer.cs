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
            tlpCatalogue = new TableLayoutPanel();
            pnlHeader = new Panel();
            pnlFooter = new Panel();
            tlpCatalogue.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // LblTitre
            // 
            LblTitre.AutoSize = true;
            LblTitre.Font = new Font("Segoe UI", 24F);
            LblTitre.ForeColor = Color.FromArgb(185, 67, 36);
            LblTitre.Location = new Point(20, 5);
            LblTitre.Name = "LblTitre";
            LblTitre.Size = new Size(175, 45);
            LblTitre.TabIndex = 0;
            LblTitre.Text = "FASTFOOD";
            // 
            // lblSousTitre
            // 
            lblSousTitre.AutoSize = true;
            lblSousTitre.ForeColor = SystemColors.WindowFrame;
            lblSousTitre.Location = new Point(23, 50);
            lblSousTitre.Name = "lblSousTitre";
            lblSousTitre.Size = new Size(161, 20);
            lblSousTitre.TabIndex = 1;
            lblSousTitre.Text = "Choisissez vos produits";
            // 
            // flpProduits
            // 
            flpProduits.AutoScroll = true;
            flpProduits.Dock = DockStyle.Fill;
            flpProduits.Location = new Point(3, 94);
            flpProduits.Margin = new Padding(3, 4, 3, 4);
            flpProduits.Name = "flpProduits";
            flpProduits.Padding = new Padding(16);
            flpProduits.Size = new Size(1233, 774);
            flpProduits.TabIndex = 2;
            flpProduits.Paint += flpProduits_Paint;
            // 
            // btnPanier
            // 
            btnPanier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPanier.BackColor = Color.FromArgb(185, 67, 36);
            btnPanier.Cursor = Cursors.Hand;
            btnPanier.FlatAppearance.BorderSize = 0;
            btnPanier.FlatStyle = FlatStyle.Flat;
            btnPanier.Font = new Font("Segoe UI", 12F);
            btnPanier.ForeColor = Color.White;
            btnPanier.Location = new Point(988, 13);
            btnPanier.Margin = new Padding(3, 4, 3, 4);
            btnPanier.Name = "btnPanier";
            btnPanier.Size = new Size(230, 50);
            btnPanier.TabIndex = 3;
            btnPanier.Text = "Voir mon panier";
            btnPanier.UseVisualStyleBackColor = false;
            btnPanier.Click += btnPanier_Click;
            // 
            // tlpCatalogue
            // 
            tlpCatalogue.ColumnCount = 1;
            tlpCatalogue.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCatalogue.Controls.Add(pnlFooter, 0, 2);
            tlpCatalogue.Controls.Add(pnlHeader, 0, 0);
            tlpCatalogue.Controls.Add(flpProduits, 0, 1);
            tlpCatalogue.Dock = DockStyle.Fill;
            tlpCatalogue.Location = new Point(0, 0);
            tlpCatalogue.Name = "tlpCatalogue";
            tlpCatalogue.RowCount = 3;
            tlpCatalogue.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpCatalogue.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCatalogue.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            tlpCatalogue.Size = new Size(1239, 948);
            tlpCatalogue.TabIndex = 5;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(LblTitre);
            pnlHeader.Controls.Add(lblSousTitre);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 10, 20, 10);
            pnlHeader.Size = new Size(1239, 90);
            pnlHeader.TabIndex = 0;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnPanier);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(0, 872);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1239, 76);
            pnlFooter.TabIndex = 0;
            // 
            // FrmCatalogue
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 241);
            ClientSize = new Size(1239, 948);
            Controls.Add(tlpCatalogue);
            Font = new Font("Segoe UI", 11F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(958, 787);
            Name = "FrmCatalogue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FastFood — Catalogue";
            Load += FrmCatalogue_Load;
            tlpCatalogue.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label LblTitre;
        private Label lblSousTitre;
        private FlowLayoutPanel flpProduits;
        private Button btnPanier;
        private TableLayoutPanel tlpCatalogue;
        private Panel pnlHeader;
        private Panel pnlFooter;
    }
}