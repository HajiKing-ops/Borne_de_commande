namespace FastFood.Views
{
    partial class FrmProduit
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
            picProduit = new PictureBox();
            lblNom = new Label();
            lblDescription = new Label();
            lblPrix = new Label();
            lblStock = new Label();
            lblTotal = new Label();
            nudQuantite = new NumericUpDown();
            btnAjouter = new Button();
            btnAnnuler = new Button();
            lblQuantite = new Label();
            tlpProduit = new TableLayoutPanel();
            pnlDetails = new Panel();
            pnlActions = new Panel();
            ((System.ComponentModel.ISupportInitialize)picProduit).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantite).BeginInit();
            tlpProduit.SuspendLayout();
            pnlDetails.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // picProduit
            // 
            picProduit.BackColor = Color.White;
            picProduit.Dock = DockStyle.Fill;
            picProduit.Location = new Point(20, 20);
            picProduit.Margin = new Padding(0, 0, 15, 15);
            picProduit.Name = "picProduit";
            picProduit.Size = new Size(402, 521);
            picProduit.SizeMode = PictureBoxSizeMode.Zoom;
            picProduit.TabIndex = 0;
            picProduit.TabStop = false;
            picProduit.Click += picProduit_Click;
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 22F);
            lblNom.ForeColor = Color.FromArgb(32, 37, 43);
            lblNom.Location = new Point(20, 15);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(233, 41);
            lblNom.TabIndex = 1;
            lblNom.Text = "Nom du produit";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = SystemColors.WindowFrame;
            lblDescription.Location = new Point(20, 65);
            lblDescription.MaximumSize = new Size(320, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description";
            // 
            // lblPrix
            // 
            lblPrix.AutoSize = true;
            lblPrix.Font = new Font("Segoe UI", 20F);
            lblPrix.ForeColor = Color.FromArgb(185, 67, 36);
            lblPrix.Location = new Point(20, 120);
            lblPrix.Name = "lblPrix";
            lblPrix.Size = new Size(0, 37);
            lblPrix.TabIndex = 3;
            lblPrix.Click += lblPrix_Click;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.ForeColor = Color.SeaGreen;
            lblStock.Location = new Point(20, 170);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(142, 20);
            lblStock.TabIndex = 4;
            lblStock.Text = "Produit disponible : ";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 20F);
            lblTotal.ForeColor = Color.FromArgb(185, 67, 36);
            lblTotal.Location = new Point(20, 280);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(87, 37);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total :";
            // 
            // nudQuantite
            // 
            nudQuantite.Font = new Font("Segoe UI", 16F);
            nudQuantite.Location = new Point(150, 210);
            nudQuantite.Margin = new Padding(3, 4, 3, 4);
            nudQuantite.MaximumSize = new Size(110, 0);
            nudQuantite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantite.Name = "nudQuantite";
            nudQuantite.Size = new Size(77, 36);
            nudQuantite.TabIndex = 6;
            nudQuantite.TextAlign = HorizontalAlignment.Center;
            nudQuantite.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantite.ValueChanged += nudQuantite_ValueChanged;
            // 
            // btnAjouter
            // 
            btnAjouter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAjouter.BackColor = Color.FromArgb(185, 67, 36);
            btnAjouter.Cursor = Cursors.Hand;
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.Font = new Font("Segoe UI", 12F);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(658, 10);
            btnAjouter.Margin = new Padding(3, 4, 3, 4);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(240, 45);
            btnAjouter.TabIndex = 7;
            btnAjouter.Text = "Ajouter au panier";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Cursor = Cursors.Hand;
            btnAnnuler.FlatStyle = FlatStyle.Flat;
            btnAnnuler.Font = new Font("Segoe UI", 12F);
            btnAnnuler.ForeColor = Color.FromArgb(32, 37, 43);
            btnAnnuler.Location = new Point(10, 10);
            btnAnnuler.Margin = new Padding(3, 4, 3, 4);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(160, 45);
            btnAnnuler.TabIndex = 8;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // lblQuantite
            // 
            lblQuantite.AutoSize = true;
            lblQuantite.Font = new Font("Segoe UI", 12F);
            lblQuantite.ForeColor = Color.FromArgb(32, 37, 43);
            lblQuantite.Location = new Point(20, 215);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Size = new Size(77, 21);
            lblQuantite.TabIndex = 9;
            lblQuantite.Text = "Quantité :";
            lblQuantite.Click += lblQuantite_Click;
            // 
            // tlpProduit
            // 
            tlpProduit.ColumnCount = 2;
            tlpProduit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45.6736031F));
            tlpProduit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54.3263969F));
            tlpProduit.Controls.Add(picProduit, 0, 0);
            tlpProduit.Controls.Add(pnlDetails, 1, 0);
            tlpProduit.Controls.Add(pnlActions, 0, 1);
            tlpProduit.Dock = DockStyle.Fill;
            tlpProduit.Location = new Point(0, 0);
            tlpProduit.Name = "tlpProduit";
            tlpProduit.Padding = new Padding(20);
            tlpProduit.RowCount = 2;
            tlpProduit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpProduit.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpProduit.Size = new Size(953, 641);
            tlpProduit.TabIndex = 10;
            // 
            // pnlDetails
            // 
            pnlDetails.AutoScroll = true;
            pnlDetails.AutoSize = true;
            pnlDetails.BackColor = Color.White;
            pnlDetails.Controls.Add(lblQuantite);
            pnlDetails.Controls.Add(nudQuantite);
            pnlDetails.Controls.Add(lblTotal);
            pnlDetails.Controls.Add(lblNom);
            pnlDetails.Controls.Add(lblDescription);
            pnlDetails.Controls.Add(lblPrix);
            pnlDetails.Controls.Add(lblStock);
            pnlDetails.Dock = DockStyle.Fill;
            pnlDetails.Location = new Point(437, 20);
            pnlDetails.Margin = new Padding(0, 0, 15, 15);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(481, 521);
            pnlDetails.TabIndex = 1;
            pnlDetails.Paint += pnlDetails_Paint;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.White;
            tlpProduit.SetColumnSpan(pnlActions, 2);
            pnlActions.Controls.Add(btnAjouter);
            pnlActions.Controls.Add(btnAnnuler);
            pnlActions.Dock = DockStyle.Fill;
            pnlActions.Location = new Point(20, 556);
            pnlActions.Margin = new Padding(0);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(913, 65);
            pnlActions.TabIndex = 2;
            pnlActions.Paint += pnlActions_Paint;
            // 
            // FrmProduit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 245, 241);
            ClientSize = new Size(953, 641);
            Controls.Add(tlpProduit);
            Font = new Font("Segoe UI", 11F);
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimumSize = new Size(855, 627);
            Name = "FrmProduit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FastFood — Produit";
            Load += FrmProduit_cs_Load;
            ((System.ComponentModel.ISupportInitialize)picProduit).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantite).EndInit();
            tlpProduit.ResumeLayout(false);
            tlpProduit.PerformLayout();
            pnlDetails.ResumeLayout(false);
            pnlDetails.PerformLayout();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picProduit;
        private Label lblNom;
        private Label lblDescription;
        private Label lblPrix;
        private Label lblStock;
        private Label lblTotal;
        private NumericUpDown nudQuantite;
        private Button btnAjouter;
        private Button btnAnnuler;
        private Label lblQuantite;
        private TableLayoutPanel tlpProduit;
        private Panel pnlDetails;
        private Panel pnlActions;
    }
}