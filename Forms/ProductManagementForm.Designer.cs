using System.Drawing;
using System.Windows.Forms;

namespace Nithadiene.Forms
{
    partial class ProductManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.NumericUpDown numStock;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.PictureBox picProduct;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblCategory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.numStock = new System.Windows.Forms.NumericUpDown();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.picProduct = new System.Windows.Forms.PictureBox();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            this.SuspendLayout();
            
            // Panel header style épuré
            var panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(0, 31, 64)
            };

            var lblTitle = new Label
            {
                Text = "DASHBOARD ADMIN - GESTION DES PRODUITS",
                Font = new Font("Helvetica", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 28),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitle);
            
            // dgvProducts - Style moderne
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.BackgroundColor = Color.White;
            this.dgvProducts.BorderStyle = BorderStyle.None;
            this.dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 96, 158);
            this.dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Helvetica", 10F, FontStyle.Bold);
            this.dgvProducts.ColumnHeadersHeight = 40;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.RowTemplate.Height = 35;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Columns.Add("Id", "ID");
            this.dgvProducts.Columns.Add("Name", "Nom");
            this.dgvProducts.Columns.Add("Price", "Prix");
            this.dgvProducts.Columns.Add("Stock", "Stock");
            this.dgvProducts.Columns.Add("Category", "Categorie");
            this.dgvProducts.Columns.Add("Status", "Statut");
            this.dgvProducts.Columns[0].Visible = false;
            this.dgvProducts.Location = new Point(30, 100);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.Size = new Size(640, 450);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            
            // Panel formulaire épuré
            var panelForm = new Panel
            {
                Location = new Point(690, 100),
                Size = new Size(280, 520),
                BackColor = Color.White
            };
            panelForm.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using (var pen = new Pen(Color.FromArgb(220, 220, 220), 1))
                {
                    g.DrawRectangle(pen, 0, 0, panelForm.Width - 1, panelForm.Height - 1);
                }
            };
            
            // picProduct
            this.picProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProduct.Location = new Point(15, 15);
            this.picProduct.Name = "picProduct";
            this.picProduct.Size = new Size(250, 200);
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduct.BackColor = Color.White;
            this.picProduct.TabIndex = 1;
            this.picProduct.TabStop = false;
            
            // btnSelectImage - Style moderne arrondi
            this.btnSelectImage.BackColor = Color.FromArgb(33, 96, 158);
            this.btnSelectImage.FlatStyle = FlatStyle.Flat;
            this.btnSelectImage.FlatAppearance.BorderSize = 0;
            this.btnSelectImage.Font = new Font("Helvetica", 10F, FontStyle.Bold);
            this.btnSelectImage.ForeColor = Color.White;
            this.btnSelectImage.Location = new Point(15, 225);
            this.btnSelectImage.Size = new Size(250, 35);
            this.btnSelectImage.Text = "SELECTIONNER IMAGE";
            this.btnSelectImage.Cursor = Cursors.Hand;
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);
            this.btnSelectImage.Region = CreateRoundedRegion(250, 35, 6);
            
            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Font = new Font("Helvetica", 10F, FontStyle.Bold);
            this.lblName.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblName.Location = new Point(15, 275);
            this.lblName.Text = "Nom du produit:";
            
            // txtName
            this.txtName.BorderStyle = BorderStyle.FixedSingle;
            this.txtName.Font = new Font("Helvetica", 10F);
            this.txtName.Location = new Point(15, 298);
            this.txtName.Size = new Size(250, 25);
            
            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new Font("Helvetica", 10F, FontStyle.Bold);
            this.lblDescription.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblDescription.Location = new Point(15, 335);
            this.lblDescription.Text = "Description:";
            
            // txtDescription
            this.txtDescription.BorderStyle = BorderStyle.FixedSingle;
            this.txtDescription.Font = new Font("Helvetica", 9.5F);
            this.txtDescription.Location = new Point(15, 358);
            this.txtDescription.Multiline = true;
            this.txtDescription.Size = new Size(250, 60);
            
            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new Font("Helvetica", 9F, FontStyle.Bold);
            this.lblPrice.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblPrice.Location = new Point(30, 570);
            this.lblPrice.Text = "Prix:";
            
            // txtPrice
            this.txtPrice.BorderStyle = BorderStyle.FixedSingle;
            this.txtPrice.Font = new Font("Helvetica", 10F);
            this.txtPrice.Location = new Point(30, 593);
            this.txtPrice.Size = new Size(120, 25);
            
            // lblStock
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new Font("Helvetica", 9F, FontStyle.Bold);
            this.lblStock.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblStock.Location = new Point(170, 570);
            this.lblStock.Text = "Stock:";
            
            // numStock
            this.numStock.BorderStyle = BorderStyle.FixedSingle;
            this.numStock.Font = new Font("Helvetica", 10F);
            this.numStock.Location = new Point(170, 593);
            this.numStock.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numStock.Size = new Size(120, 25);
            
            // lblCategory
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new Font("Helvetica", 9F, FontStyle.Bold);
            this.lblCategory.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblCategory.Location = new Point(310, 570);
            this.lblCategory.Text = "Categorie:";
            
            // txtCategory
            this.txtCategory.BorderStyle = BorderStyle.FixedSingle;
            this.txtCategory.Font = new Font("Helvetica", 10F);
            this.txtCategory.Location = new Point(310, 593);
            this.txtCategory.Size = new Size(150, 25);
            
            // chkActive
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Font = new Font("Helvetica", 10F, FontStyle.Bold);
            this.chkActive.ForeColor = Color.FromArgb(51, 51, 51);
            this.chkActive.Location = new Point(480, 595);
            this.chkActive.Text = "Actif";
            this.chkActive.UseVisualStyleBackColor = true;
            
            panelForm.Controls.AddRange(new Control[] 
            { 
                picProduct, btnSelectImage, lblName, txtName, 
                lblDescription, txtDescription 
            });
            
            // Boutons d'action modernes arrondis
            this.btnAdd.BackColor = Color.FromArgb(33, 96, 158);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new Font("Helvetica", 11F, FontStyle.Bold);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.Location = new Point(30, 640);
            this.btnAdd.Size = new Size(130, 45);
            this.btnAdd.Text = "NOUVEAU";
            this.btnAdd.Cursor = Cursors.Hand;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.Region = CreateRoundedRegion(130, 45, 8);
            
            this.btnSave.BackColor = Color.FromArgb(33, 96, 158);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new Font("Helvetica", 11F, FontStyle.Bold);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(170, 640);
            this.btnSave.Size = new Size(140, 45);
            this.btnSave.Text = "ENREGISTRER";
            this.btnSave.Cursor = Cursors.Hand;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Region = CreateRoundedRegion(140, 45, 8);
            
            this.btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Font = new Font("Helvetica", 11F, FontStyle.Bold);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Location = new Point(320, 640);
            this.btnDelete.Size = new Size(130, 45);
            this.btnDelete.Text = "SUPPRIMER";
            this.btnDelete.Cursor = Cursors.Hand;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.Region = CreateRoundedRegion(130, 45, 8);
            
            this.btnLogout.BackColor = Color.FromArgb(254, 202, 47);
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Font = new Font("Helvetica", 11F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.FromArgb(0, 31, 64);
            this.btnLogout.Location = new Point(820, 640);
            this.btnLogout.Size = new Size(150, 45);
            this.btnLogout.Text = "DECONNEXION";
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.btnLogout.Region = CreateRoundedRegion(150, 45, 8);
            
            // ProductManagementForm
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(249, 249, 249);
            this.ClientSize = new Size(1000, 710);
            this.Controls.Add(panelForm);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.chkActive);
            this.Controls.Add(this.txtCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.numStock);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ProductManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard Admin - Gestion des Produits";
            
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Drawing.Region CreateRoundedRegion(int width, int height, int radius)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(width - radius, 0, radius, radius, 270, 90);
            path.AddArc(width - radius, height - radius, radius, radius, 0, 90);
            path.AddArc(0, height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return new System.Drawing.Region(path);
        }
    }
}
