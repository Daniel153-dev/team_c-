using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Nithadiene.Models;
using Nithadiene.Repositories;

namespace Nithadiene.Forms
{
    public partial class CatalogForm : Form
    {
        private readonly IProductRepository _productRepository;
        private readonly ICartRepository _cartRepository;
        private readonly int _userId;

        public CatalogForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _productRepository = ServiceProvider.ProductRepository;
            _cartRepository = ServiceProvider.CartRepository;
            LoadProducts();
        }

        private void LoadProducts()
        {
            flowLayoutPanel.Controls.Clear();
            var products = _productRepository.GetActiveProducts();

            foreach (var product in products)
            {
                CreateProductCard(product);
            }
        }

        private void CreateProductCard(Product product)
        {
            // Panel principal pour chaque produit
            Panel card = new Panel
            {
                Width = 200,
                Height = 320,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                BackColor = Color.White
            };

            // Image du produit
            PictureBox picProduct = new PictureBox
            {
                Width = 180,
                Height = 180,
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Charger l'image
            if (!string.IsNullOrEmpty(product.ImageUrl) && File.Exists(product.ImageUrl))
            {
                try
                {
                    picProduct.Image = Image.FromFile(product.ImageUrl);
                }
                catch
                {
                    picProduct.BackColor = Color.LightGray;
                }
            }
            else
            {
                picProduct.BackColor = Color.LightGray;
            }

            // Nom du produit
            Label lblName = new Label
            {
                Text = product.Name,
                Location = new Point(10, 200),
                Width = 180,
                Height = 20,
                Font = new Font("Arial", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Prix
            Label lblPrice = new Label
            {
                Text = product.Price.ToString("C"),
                Location = new Point(10, 225),
                Width = 180,
                Height = 20,
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.Green,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Stock
            Label lblStock = new Label
            {
                Text = $"Stock: {product.StockQuantity}",
                Location = new Point(10, 245),
                Width = 180,
                Height = 20,
                Font = new Font("Arial", 8),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Bouton Ajouter au panier
            Button btnAddToCart = new Button
            {
                Text = "Ajouter au panier",
                Location = new Point(35, 275),
                Width = 130,
                Height = 30,
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.Click += (sender, e) => AddToCart(product);

            // Ajouter tous les contrôles à la carte
            card.Controls.Add(picProduct);
            card.Controls.Add(lblName);
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblStock);
            card.Controls.Add(btnAddToCart);

            // Ajouter la carte au flowLayoutPanel
            flowLayoutPanel.Controls.Add(card);
        }

        private void AddToCart(Product product)
        {
            if (product.StockQuantity <= 0)
            {
                MessageBox.Show("Ce produit est en rupture de stock.", "Stock insuffisant", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var cartItem = _cartRepository.GetCartItemByProductId(_userId, product.Id);

                if (cartItem != null)
                {
                    // Produit déjà dans le panier, augmenter la quantité
                    if (cartItem.Quantity < product.StockQuantity)
                    {
                        cartItem.Quantity++;
                        _cartRepository.UpdateCartItem(cartItem);
                        MessageBox.Show($"Quantité de '{product.Name}' mise à jour dans le panier.", 
                            "Panier", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Stock insuffisant pour augmenter la quantité.", 
                            "Stock insuffisant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    // Nouveau produit dans le panier
                    var newCartItem = new CartItem
                    {
                        UserId = _userId,
                        ProductId = product.Id,
                        Quantity = 1,
                        AddedAt = DateTime.Now
                    };
                    _cartRepository.AddCartItem(newCartItem);
                    MessageBox.Show($"'{product.Name}' ajouté au panier!", "Panier", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            var cartForm = new CartForm(_userId);
            cartForm.ShowDialog();
            LoadProducts(); // Recharger pour mettre à jour les stocks
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim().ToLower();
            
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadProducts();
                return;
            }

            flowLayoutPanel.Controls.Clear();
            var products = _productRepository.GetActiveProducts();

            foreach (var product in products)
            {
                if (product.Name.ToLower().Contains(searchTerm) || 
                    product.Category.ToLower().Contains(searchTerm))
                {
                    CreateProductCard(product);
                }
            }
        }
    }
}
