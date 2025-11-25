using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Nithadiene.Models;
using Nithadiene.Repositories;

namespace Nithadiene.Forms
{
    public partial class CartForm : Form
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;
        private readonly int _userId;
        private ListView listCart;
        private Label lblTotal;
        private Button btnCheckout;
        private Button btnClear;
        private Button btnBack;

        public CartForm(int userId)
        {
            _userId = userId;
            _cartRepository = ServiceProvider.CartRepository;
            _productRepository = ServiceProvider.ProductRepository;
            InitializeComponent();
            LoadCart();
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

        private void InitializeComponent()
        {
            this.listCart = new ListView();
            this.lblTotal = new Label();
            this.btnCheckout = new Button();
            this.btnClear = new Button();
            this.btnBack = new Button();

            this.SuspendLayout();

            // Panel header style épuré
            var panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.FromArgb(0, 31, 64)
            };

            var lblTitle = new Label
            {
                Text = "MON PANIER",
                Font = new Font("Helvetica", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 28),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitle);

            // listCart
            this.listCart.Font = new Font("Helvetica", 11F);
            this.listCart.FullRowSelect = true;
            this.listCart.GridLines = true;
            this.listCart.BorderStyle = BorderStyle.None;
            this.listCart.Location = new Point(30, 110);
            this.listCart.Name = "listCart";
            this.listCart.Size = new Size(840, 420);
            this.listCart.TabIndex = 0;
            this.listCart.View = View.Details;
            this.listCart.BackColor = Color.White;
            this.listCart.Columns.Add("Produit", 350);
            this.listCart.Columns.Add("Prix unitaire", 130);
            this.listCart.Columns.Add("Quantite", 110);
            this.listCart.Columns.Add("Sous-total", 140);
            this.listCart.Columns.Add("Actions", 100);
            this.listCart.MouseDoubleClick += ListCart_MouseDoubleClick;

            // Panel total
            var panelTotal = new Panel
            {
                Location = new Point(30, 545),
                Size = new Size(840, 60),
                BackColor = Color.White
            };
            panelTotal.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using (var pen = new Pen(Color.FromArgb(33, 96, 158), 2))
                {
                    g.DrawRectangle(pen, 0, 0, panelTotal.Width - 1, panelTotal.Height - 1);
                }
            };

            // lblTotal
            this.lblTotal.Font = new Font("Helvetica", 24F, FontStyle.Bold);
            this.lblTotal.ForeColor = Color.FromArgb(0, 31, 64);
            this.lblTotal.Location = new Point(15, 12);
            this.lblTotal.AutoSize = true;
            this.lblTotal.Text = "Total: 0,00 EUR";
            panelTotal.Controls.Add(lblTotal);

            var lblInstruction = new Label
            {
                Text = "Double-cliquez sur un article pour modifier ou supprimer",
                Font = new Font("Helvetica", 10F, FontStyle.Italic),
                ForeColor = Color.FromArgb(102, 102, 102),
                Location = new Point(380, 22),
                AutoSize = true
            };
            panelTotal.Controls.Add(lblInstruction);

            // Boutons modernes arrondis
            this.btnBack.BackColor = Color.FromArgb(189, 195, 199);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Font = new Font("Helvetica", 12F, FontStyle.Bold);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Location = new Point(30, 625);
            this.btnBack.Size = new Size(180, 55);
            this.btnBack.Text = "RETOUR";
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.Click += (s, e) => this.Close();
            this.btnBack.Region = CreateRoundedRegion(180, 55, 8);

            this.btnClear.BackColor = Color.FromArgb(231, 76, 60);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Font = new Font("Helvetica", 12F, FontStyle.Bold);
            this.btnClear.ForeColor = Color.White;
            this.btnClear.Location = new Point(230, 625);
            this.btnClear.Size = new Size(200, 55);
            this.btnClear.Text = "VIDER LE PANIER";
            this.btnClear.Cursor = Cursors.Hand;
            this.btnClear.Click += BtnClear_Click;
            this.btnClear.Region = CreateRoundedRegion(200, 55, 8);

            this.btnCheckout.BackColor = Color.FromArgb(33, 96, 158);
            this.btnCheckout.FlatStyle = FlatStyle.Flat;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.Font = new Font("Helvetica", 14F, FontStyle.Bold);
            this.btnCheckout.ForeColor = Color.White;
            this.btnCheckout.Location = new Point(650, 625);
            this.btnCheckout.Size = new Size(220, 55);
            this.btnCheckout.Text = "COMMANDER";
            this.btnCheckout.Cursor = Cursors.Hand;
            this.btnCheckout.Click += BtnCheckout_Click;
            this.btnCheckout.Region = CreateRoundedRegion(220, 55, 8);

            // CartForm
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(249, 249, 249);
            this.ClientSize = new Size(900, 700);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCheckout);
            this.Controls.Add(panelTotal);
            this.Controls.Add(this.listCart);
            this.Controls.Add(panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "CartForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "MON PANIER";

            this.ResumeLayout(false);
        }

        private void LoadCart()
        {
            listCart.Items.Clear();
            var cartItems = _cartRepository.GetCartItems(_userId);

            if (cartItems.Count == 0)
            {
                var emptyItem = listCart.Items.Add("Votre panier est vide");
                emptyItem.ForeColor = Color.Gray;
                lblTotal.Text = "Total: 0,00 €";
                btnCheckout.Enabled = false;
                btnClear.Enabled = false;
                return;
            }

            decimal total = 0;
            btnCheckout.Enabled = true;
            btnClear.Enabled = true;

            foreach (var item in cartItems)
            {
                var product = _productRepository.GetProductById(item.ProductId);
                if (product == null) continue;

                decimal subtotal = product.Price * item.Quantity;
                total += subtotal;

                var listItem = listCart.Items.Add(product.Name);
                listItem.SubItems.Add(product.Price.ToString("C"));
                listItem.SubItems.Add(item.Quantity.ToString());
                listItem.SubItems.Add(subtotal.ToString("C"));
                listItem.SubItems.Add("Modifier | Supprimer");
                listItem.Tag = item;
            }

            lblTotal.Text = $"Total: {total:C}";
        }

        private void ListCart_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listCart.SelectedItems.Count == 0) return;

            var item = listCart.SelectedItems[0];
            var cartItem = item.Tag as CartItem;
            if (cartItem == null) return;

            var product = _productRepository.GetProductById(cartItem.ProductId);

            using (var form = new Form())
            {
                form.Text = "Modifier la quantité";
                form.Size = new Size(350, 200);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;

                var lblProduct = new Label
                {
                    Text = $"Produit: {product.Name}",
                    Location = new Point(20, 20),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };

                var lblQty = new Label
                {
                    Text = "Quantité:",
                    Location = new Point(20, 60),
                    AutoSize = true
                };

                var numQty = new NumericUpDown
                {
                    Location = new Point(100, 58),
                    Width = 80,
                    Minimum = 1,
                    Maximum = product.StockQuantity,
                    Value = cartItem.Quantity
                };

                var btnOk = new Button
                {
                    Text = "Modifier",
                    Location = new Point(150, 110),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.OK
                };

                var btnDelete = new Button
                {
                    Text = "Supprimer",
                    Location = new Point(240, 110),
                    Size = new Size(80, 30),
                    BackColor = Color.FromArgb(231, 76, 60),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnDelete.Click += (s, ev) =>
                {
                    _cartRepository.RemoveFromCart(_userId, cartItem.ProductId);
                    form.Close();
                    LoadCart();
                };

                form.Controls.AddRange(new Control[] { lblProduct, lblQty, numQty, btnOk, btnDelete });
                form.AcceptButton = btnOk;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    _cartRepository.UpdateCartItemQuantity(_userId, cartItem.ProductId, (int)numQty.Value);
                    LoadCart();
                }
            }
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            var cartItems = _cartRepository.GetCartItems(_userId);
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Votre panier est vide!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var checkoutForm = new CheckoutForm(_userId);
            if (checkoutForm.ShowDialog() == DialogResult.OK)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Voulez-vous vraiment vider votre panier?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _cartRepository.ClearCart(_userId);
                LoadCart();
                MessageBox.Show("Panier vidé!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
