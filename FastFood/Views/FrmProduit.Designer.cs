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
            ((System.ComponentModel.ISupportInitialize)picProduit).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantite).BeginInit();
            SuspendLayout();
            // 
            // picProduit
            // 
            picProduit.Location = new Point(271, 44);
            picProduit.Name = "picProduit";
            picProduit.Size = new Size(265, 186);
            picProduit.TabIndex = 0;
            picProduit.TabStop = false;
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(351, 244);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(93, 15);
            lblNom.TabIndex = 1;
            lblNom.Text = "Nom du produit";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(364, 261);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(67, 15);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description";
            // 
            // lblPrix
            // 
            lblPrix.AutoSize = true;
            lblPrix.Location = new Point(271, 290);
            lblPrix.Name = "lblPrix";
            lblPrix.Size = new Size(75, 15);
            lblPrix.TabIndex = 3;
            lblPrix.Text = "Prix unitaire :";
            lblPrix.Click += lblPrix_Click;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(271, 319);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(100, 15);
            lblStock.TabIndex = 4;
            lblStock.Text = "Stock disponible :";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(271, 386);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(39, 15);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total :";
            // 
            // nudQuantite
            // 
            nudQuantite.Font = new Font("Segoe UI", 9F);
            nudQuantite.Location = new Point(388, 343);
            nudQuantite.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudQuantite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantite.Name = "nudQuantite";
            nudQuantite.Size = new Size(67, 23);
            nudQuantite.TabIndex = 6;
            nudQuantite.TextAlign = HorizontalAlignment.Center;
            nudQuantite.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantite.ValueChanged += nudQuantite_ValueChanged;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(388, 425);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(129, 23);
            btnAjouter.TabIndex = 7;
            btnAjouter.Text = "Ajouter au panier";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(281, 425);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(75, 23);
            btnAnnuler.TabIndex = 8;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            // 
            // lblQuantite
            // 
            lblQuantite.AutoSize = true;
            lblQuantite.Location = new Point(272, 349);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Size = new Size(59, 15);
            lblQuantite.TabIndex = 9;
            lblQuantite.Text = "Quantité :";
            lblQuantite.Click += lblQuantite_Click;
            // 
            // FrmProduit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 656);
            Controls.Add(lblQuantite);
            Controls.Add(btnAnnuler);
            Controls.Add(btnAjouter);
            Controls.Add(nudQuantite);
            Controls.Add(lblTotal);
            Controls.Add(lblStock);
            Controls.Add(lblPrix);
            Controls.Add(lblDescription);
            Controls.Add(lblNom);
            Controls.Add(picProduit);
            Name = "FrmProduit";
            Text = "FrmProduit_cs";
            Load += FrmProduit_cs_Load;
            ((System.ComponentModel.ISupportInitialize)picProduit).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantite).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
    }
}