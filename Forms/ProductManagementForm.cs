using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Nithadiene.Models;
using Nithadiene.Repositories;

namespace Nithadiene.Forms
{
    public partial class ProductManagementForm : Form
    {
        private readonly IProductRepository _productRepository;
        private Product _selectedProduct;
        private string _selectedImagePath;

        public ProductManagementForm()
        {
            InitializeComponent();
            _productRepository = ServiceProvider.ProductRepository;
            LoadProducts();
        }

        private void LoadProducts()
        {
            dgvProducts.Rows.Clear();
            var products = _productRepository.GetAllProducts();
            
            foreach (var product in products)
            {
                dgvProducts.Rows.Add(
                    product.Id,
                    product.Name,
                    product.Price.ToString("C"),
                    product.StockQuantity,
                    product.Category,
                    product.IsActive ? "Actif" : "Inactif"
                );
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearForm();
            _selectedProduct = null;
            txtName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                string imagePath = SaveImage();

                if (_selectedProduct == null)
                {
                    // Nouveau produit
                    var product = new Product
                    {
                        Name = txtName.Text.Trim(),
                        Description = txtDescription.Text.Trim(),
                        Price = decimal.Parse(txtPrice.Text),
                        StockQuantity = (int)numStock.Value,
                        Category = txtCategory.Text.Trim(),
                        ImageUrl = imagePath,
                        IsActive = chkActive.Checked
                    };
                    _productRepository.AddProduct(product);
                    MessageBox.Show("Produit ajouté avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Mise à jour
                    _selectedProduct.Name = txtName.Text.Trim();
                    _selectedProduct.Description = txtDescription.Text.Trim();
                    _selectedProduct.Price = decimal.Parse(txtPrice.Text);
                    _selectedProduct.StockQuantity = (int)numStock.Value;
                    _selectedProduct.Category = txtCategory.Text.Trim();
                    if (!string.IsNullOrEmpty(imagePath))
                        _selectedProduct.ImageUrl = imagePath;
                    _selectedProduct.IsActive = chkActive.Checked;
                    
                    _productRepository.UpdateProduct(_selectedProduct);
                    MessageBox.Show("Produit mis à jour avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadProducts();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Veuillez sélectionner un produit à supprimer.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer '{_selectedProduct.Name}'?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _productRepository.DeleteProduct(_selectedProduct.Id);
                MessageBox.Show("Produit supprimé avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
                ClearForm();
            }
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Sélectionner une image";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _selectedImagePath = openFileDialog.FileName;
                    try
                    {
                        picProduct.Image = Image.FromFile(_selectedImagePath);
                        picProduct.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur de chargement de l'image: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Voulez-vous vraiment vous déconnecter?",
                "Déconnexion",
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

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int productId = Convert.ToInt32(dgvProducts.Rows[e.RowIndex].Cells[0].Value);
                _selectedProduct = _productRepository.GetProductById(productId);

                if (_selectedProduct != null)
                {
                    txtName.Text = _selectedProduct.Name;
                    txtDescription.Text = _selectedProduct.Description;
                    txtPrice.Text = _selectedProduct.Price.ToString("F2");
                    numStock.Value = _selectedProduct.StockQuantity;
                    txtCategory.Text = _selectedProduct.Category;
                    chkActive.Checked = _selectedProduct.IsActive;

                    // Charger l'image
                    LoadProductImage(_selectedProduct.ImageUrl);
                }
            }
        }

        private void LoadProductImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            {
                picProduct.Image = null;
                return;
            }

            try
            {
                picProduct.Image = Image.FromFile(imagePath);
                picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch
            {
                picProduct.Image = null;
            }
        }

        private string SaveImage()
        {
            if (string.IsNullOrEmpty(_selectedImagePath))
                return _selectedProduct?.ImageUrl ?? string.Empty;

            try
            {
                // Créer le dossier Images s'il n'existe pas
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                // Générer un nom unique
                string fileName = $"{Guid.NewGuid()}{Path.GetExtension(_selectedImagePath)}";
                string destinationPath = Path.Combine(imagesFolder, fileName);

                // Copier l'image
                File.Copy(_selectedImagePath, destinationPath, true);

                return destinationPath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la sauvegarde de l'image: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Le nom du produit est requis.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Le prix doit être un nombre positif.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            numStock.Value = 0;
            txtCategory.Clear();
            chkActive.Checked = true;
            picProduct.Image = null;
            _selectedProduct = null;
            _selectedImagePath = null;
        }
    }
}
