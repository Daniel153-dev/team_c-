using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Nithadiene.Models;

namespace Nithadiene.Forms
{
    public partial class MainForm : Form
    {
        private List<Product> _allProducts;
        private List<Product> _filteredProducts;
        private int _userId;
        private Panel panelHeader;
        private Label lblWelcome;
        private Button btnCart;
        private Button btnOrders;
        private Button btnLogout;
        private FlowLayoutPanel flowLayoutProducts;
        private Label lblCartCount;

        public MainForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.lblWelcome = new Label();
            this.btnCart = new Button();
            this.btnOrders = new Button();
            this.btnLogout = new Button();
            this.lblCartCount = new Label();
            this.flowLayoutProducts = new FlowLayoutPanel();
            
            this.SuspendLayout();
            
            // panelHeader - Style épuré bleu foncé
            this.panelHeader.BackColor = Color.FromArgb(0, 31, 64); // --couleur-primaire
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 80;
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.btnLogout);
            this.panelHeader.Controls.Add(this.btnCart);
            this.panelHeader.Controls.Add(this.btnOrders);
            this.panelHeader.Controls.Add(this.lblCartCount);
            
            // lblWelcome
            this.lblWelcome.Font = new Font("Helvetica", 18, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.White;
            this.lblWelcome.Location = new Point(30, 28);
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Text = "BOUTIQUE";
            
            // btnOrders - Style moderne arrondi
            this.btnOrders.BackColor = Color.FromArgb(33, 96, 158); // --couleur-bouton-primaire
            this.btnOrders.FlatStyle = FlatStyle.Flat;
            this.btnOrders.FlatAppearance.BorderSize = 0;
            this.btnOrders.Font = new Font("Helvetica", 10, FontStyle.Bold);
            this.btnOrders.ForeColor = Color.White;
            this.btnOrders.Location = new Point(850, 20);
            this.btnOrders.Size = new Size(140, 45);
            this.btnOrders.Text = "COMMANDES";
            this.btnOrders.Cursor = Cursors.Hand;
            this.btnOrders.Click += btnOrders_Click;
            this.btnOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(59, 123, 181);
            // Coins arrondis
            this.btnOrders.Region = CreateRoundedRegion(140, 45, 8);
            
            // btnCart - Style moderne arrondi
            this.btnCart.BackColor = Color.FromArgb(33, 96, 158);
            this.btnCart.FlatStyle = FlatStyle.Flat;
            this.btnCart.FlatAppearance.BorderSize = 0;
            this.btnCart.Font = new Font("Helvetica", 10, FontStyle.Bold);
            this.btnCart.ForeColor = Color.White;
            this.btnCart.Location = new Point(1000, 20);
            this.btnCart.Size = new Size(110, 45);
            this.btnCart.Text = "PANIER";
            this.btnCart.Cursor = Cursors.Hand;
            this.btnCart.Click += btnCart_Click;
            this.btnCart.FlatAppearance.MouseOverBackColor = Color.FromArgb(59, 123, 181);
            this.btnCart.Region = CreateRoundedRegion(110, 45, 8);
            
            // lblCartCount - Badge arrondi
            this.lblCartCount.BackColor = Color.FromArgb(254, 202, 47); // --couleur-secondaire
            this.lblCartCount.Font = new Font("Helvetica", 10, FontStyle.Bold);
            this.lblCartCount.ForeColor = Color.FromArgb(0, 31, 64);
            this.lblCartCount.Location = new Point(1095, 15);
            this.lblCartCount.Size = new Size(30, 30);
            this.lblCartCount.Text = "0";
            this.lblCartCount.TextAlign = ContentAlignment.MiddleCenter;
            this.lblCartCount.Visible = false;
            this.lblCartCount.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(Color.FromArgb(254, 202, 47)))
                {
                    e.Graphics.FillEllipse(brush, 0, 0, 30, 30);
                }
                TextRenderer.DrawText(e.Graphics, lblCartCount.Text, lblCartCount.Font,
                    lblCartCount.ClientRectangle, Color.FromArgb(0, 31, 64),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            
            // btnLogout - Style jaune accent
            this.btnLogout.BackColor = Color.FromArgb(254, 202, 47);
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Font = new Font("Helvetica", 10, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.FromArgb(0, 31, 64);
            this.btnLogout.Location = new Point(1120, 20);
            this.btnLogout.Size = new Size(70, 45);
            this.btnLogout.Text = "SORTIR";
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Click += btnLogout_Click;
            this.btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 215, 90);
            this.btnLogout.Region = CreateRoundedRegion(70, 45, 8);
            
            // flowLayoutProducts - Fond clair épuré
            this.flowLayoutProducts.AutoScroll = true;
            this.flowLayoutProducts.BackColor = Color.FromArgb(249, 249, 249);
            this.flowLayoutProducts.Dock = DockStyle.Fill;
            this.flowLayoutProducts.Padding = new Padding(30, 30, 30, 30);
            
            // MainForm
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 750);
            this.Controls.Add(this.flowLayoutProducts);
            this.Controls.Add(this.panelHeader);
            this.Name = "MainForm";
            this.Text = "BOUTIQUE - E-Commerce";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += MainForm_FormClosing;
            
            this.ResumeLayout(false);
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

        private void InitializeForm()
        {
            var user = ServiceProvider.AuthenticationService.CurrentUser;
            _userId = user.Id;
            this.lblWelcome.Text = $"?? Boutique - Bienvenue {user.Username}!";
            
            LoadProducts();
            UpdateCartCount();
        }

        private void LoadProducts()
        {
            try
            {
                _allProducts = ServiceProvider.ProductRepository.GetActiveProducts();
                _filteredProducts = new List<Product>(_allProducts);
                DisplayProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des produits: {ex.Message}", 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayProducts()
        {
            flowLayoutProducts.Controls.Clear();

            if (_filteredProducts.Count == 0)
            {
                var lblNoProducts = new Label
                {
                    Text = "Aucun produit disponible",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = Color.FromArgb(127, 140, 141),
                    AutoSize = true,
                    Margin = new Padding(20)
                };
                flowLayoutProducts.Controls.Add(lblNoProducts);
                return;
            }

            foreach (var product in _filteredProducts)
            {
                var productCard = CreateProductCard(product);
                flowLayoutProducts.Controls.Add(productCard);
            }
        }

        private Panel CreateProductCard(Product product)
        {
            var card = new Panel
            {
                Width = 300,
                Height = 420,
                BackColor = Color.White,
                Margin = new Padding(20),
                Padding = new Padding(0)
            };

            // Coins arrondis pour la carte
            card.Region = CreateRoundedRegion(300, 420, 12);

            // Ajouter effet d'ombre
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                
                using (var shadowBrush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                {
                    g.FillRectangle(shadowBrush, 3, 3, card.Width - 3, card.Height - 3);
                }
            };

            var panelImage = new Panel
            {
                Width = 300,
                Height = 200,
                BackColor = Color.FromArgb(249, 249, 249),
                Location = new Point(0, 0)
            };

            if (!string.IsNullOrEmpty(product.ImageUrl) && System.IO.File.Exists(product.ImageUrl))
            {
                try
                {
                    var picBox = new PictureBox
                    {
                        Image = Image.FromFile(product.ImageUrl),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Dock = DockStyle.Fill,
                        BackColor = Color.White
                    };
                    panelImage.Controls.Add(picBox);
                }
                catch
                {
                    AddImagePlaceholder(panelImage);
                }
            }
            else
            {
                AddImagePlaceholder(panelImage);
            }

            // Badge catégorie arrondi
            if (!string.IsNullOrEmpty(product.Category))
            {
                var lblCategory = new Label
                {
                    Text = product.Category.ToUpper(),
                    Font = new Font("Helvetica", 8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(0, 31, 64),
                    BackColor = Color.FromArgb(254, 202, 47),
                    AutoSize = false,
                    Size = new Size(100, 24),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(10, 10)
                };
                lblCategory.Region = CreateRoundedRegion(100, 24, 5);
                panelImage.Controls.Add(lblCategory);
                lblCategory.BringToFront();
            }

            var lblName = new Label
            {
                Text = product.Name,
                Font = new Font("Helvetica", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51),
                Location = new Point(15, 215),
                Width = 270,
                Height = 30,
                AutoEllipsis = true
            };

            var lblDescription = new Label
            {
                Text = product.Description ?? "",
                Font = new Font("Helvetica", 9.5F),
                ForeColor = Color.FromArgb(102, 102, 102),
                Location = new Point(15, 250),
                Width = 270,
                Height = 45,
                AutoEllipsis = true
            };

            var panelInfo = new Panel
            {
                Location = new Point(15, 300),
                Size = new Size(270, 40),
                BackColor = Color.FromArgb(249, 249, 249)
            };

            var lblPrice = new Label
            {
                Text = product.FormattedPrice,
                Font = new Font("Helvetica", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 31, 64),
                Location = new Point(5, 5),
                AutoSize = true
            };

            var lblStock = new Label
            {
                Text = $"{product.StockQuantity} en stock",
                Font = new Font("Helvetica", 9F, FontStyle.Bold),
                ForeColor = product.IsLowStock ? Color.FromArgb(231, 76, 60) : Color.FromArgb(33, 96, 158),
                Location = new Point(5, 5),
                AutoSize = true
            };
            lblStock.Left = panelInfo.Width - lblStock.PreferredWidth - 5;

            panelInfo.Controls.Add(lblPrice);
            panelInfo.Controls.Add(lblStock);

            var btnAddToCart = new Button
            {
                Text = "AJOUTER AU PANIER",
                Font = new Font("Helvetica", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(33, 96, 158),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 355),
                Width = 270,
                Height = 50,
                Cursor = Cursors.Hand,
                Tag = product.Id,
                Enabled = !product.IsOutOfStock
            };
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.FlatAppearance.MouseOverBackColor = Color.FromArgb(59, 123, 181);
            btnAddToCart.Click += BtnAddToCart_Click;
            btnAddToCart.Region = CreateRoundedRegion(270, 50, 8);

            btnAddToCart.MouseEnter += (s, e) =>
            {
                btnAddToCart.BackColor = Color.FromArgb(59, 123, 181);
            };
            btnAddToCart.MouseLeave += (s, e) =>
            {
                btnAddToCart.BackColor = Color.FromArgb(33, 96, 158);
            };

            if (product.IsOutOfStock)
            {
                btnAddToCart.Text = "RUPTURE DE STOCK";
                btnAddToCart.BackColor = Color.FromArgb(189, 195, 199);
                btnAddToCart.Enabled = false;
            }

            card.Controls.AddRange(new Control[] 
            { 
                panelImage, lblName, lblDescription, panelInfo, btnAddToCart 
            });

            return card;
        }

        private void AddImagePlaceholder(Panel panelImage)
        {
            var lblImagePlaceholder = new Label
            {
                Text = "IMAGE",
                Font = new Font("Helvetica", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(189, 195, 199),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            panelImage.Controls.Add(lblImagePlaceholder);
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            int productId = (int)button.Tag;

            try
            {
                int userId = ServiceProvider.AuthenticationService.CurrentUser.Id;
                ServiceProvider.CartRepository.AddToCart(userId, productId, 1);

                UpdateCartCount();

                MessageBox.Show("Produit ajouté au panier!", "Succès", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartCount()
        {
            try
            {
                int userId = ServiceProvider.AuthenticationService.CurrentUser.Id;
                int count = ServiceProvider.CartRepository.GetCartItemsCount(userId);

                if (count > 0)
                {
                    lblCartCount.Text = count.ToString();
                    lblCartCount.Visible = true;
                }
                else
                {
                    lblCartCount.Visible = false;
                }
            }
            catch { }
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            var cartForm = new CartForm(_userId);
            if (cartForm.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
                UpdateCartCount();
            }
            else
            {
                UpdateCartCount();
            }
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            var orderHistoryForm = new OrderHistoryForm(_userId);
            orderHistoryForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Voulez-vous vraiment vous déconnecter?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ServiceProvider.AuthenticationService.Logout();
                
                var loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ServiceProvider.AuthenticationService.IsAuthenticated)
            {
                Application.Exit();
            }
        }
    }
}
