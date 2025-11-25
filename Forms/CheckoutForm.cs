using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Nithadiene.Models;
using Nithadiene.Repositories;
using Nithadiene.Services;

namespace Nithadiene.Forms
{
    public partial class CheckoutForm : Form
    {
        private readonly int _userId;
        private readonly ICartRepository _cartRepository;
        private readonly IOrderService _orderService;
        private Label lblTotal;
        private TextBox txtAddress;
        private TextBox txtPhone;
        private ComboBox cmbPaymentMethod;
        private Button btnConfirm;
        private Button btnCancel;

        public CheckoutForm(int userId)
        {
            _userId = userId;
            _cartRepository = ServiceProvider.CartRepository;
            _orderService = ServiceProvider.OrderService;
            InitializeComponent();
            LoadOrderSummary();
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
            this.lblTotal = new Label();
            this.txtAddress = new TextBox();
            this.txtPhone = new TextBox();
            this.cmbPaymentMethod = new ComboBox();
            this.btnConfirm = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Panel header style epure
            var panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(0, 31, 64)
            };

            var lblTitle = new Label
            {
                Text = "FINALISER LA COMMANDE",
                Font = new Font("Helvetica", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(40, 25),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitle);

            // Panel formulaire
            var panelForm = new Panel
            {
                Location = new Point(40, 110),
                Size = new Size(520, 390),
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

            // Total
            var panelTotalBg = new Panel
            {
                Location = new Point(15, 15),
                Size = new Size(490, 50),
                BackColor = Color.FromArgb(249, 249, 249)
            };
            
            this.lblTotal.Font = new Font("Helvetica", 16F, FontStyle.Bold);
            this.lblTotal.ForeColor = Color.FromArgb(0, 31, 64);
            this.lblTotal.Location = new Point(15, 12);
            this.lblTotal.AutoSize = true;
            panelTotalBg.Controls.Add(lblTotal);
            panelForm.Controls.Add(panelTotalBg);

            // Adresse de livraison
            var lblAddress = new Label
            {
                Text = "Adresse de livraison:",
                Location = new Point(15, 85),
                AutoSize = true,
                Font = new Font("Helvetica", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51)
            };

            this.txtAddress.Location = new Point(15, 110);
            this.txtAddress.Size = new Size(490, 23);
            this.txtAddress.Font = new Font("Helvetica", 11F);
            this.txtAddress.Multiline = true;
            this.txtAddress.Height = 70;
            this.txtAddress.BorderStyle = BorderStyle.FixedSingle;

            // Téléphone
            var lblPhone = new Label
            {
                Text = "Telephone:",
                Location = new Point(15, 195),
                AutoSize = true,
                Font = new Font("Helvetica", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51)
            };

            this.txtPhone.Location = new Point(15, 220);
            this.txtPhone.Size = new Size(220, 25);
            this.txtPhone.Font = new Font("Helvetica", 11F);
            this.txtPhone.BorderStyle = BorderStyle.FixedSingle;

            // Mode de paiement
            var lblPayment = new Label
            {
                Text = "Mode de paiement:",
                Location = new Point(15, 265),
                AutoSize = true,
                Font = new Font("Helvetica", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51)
            };

            this.cmbPaymentMethod.Location = new Point(15, 290);
            this.cmbPaymentMethod.Size = new Size(250, 25);
            this.cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Font = new Font("Helvetica", 11F);
            this.cmbPaymentMethod.Items.AddRange(new object[] { 
                "Carte bancaire", 
                "PayPal", 
                "Paiement a la livraison" 
            });
            this.cmbPaymentMethod.SelectedIndex = 0;

            var lblInfo = new Label
            {
                Text = "Vos informations sont securisees",
                Font = new Font("Helvetica", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(102, 102, 102),
                Location = new Point(15, 330),
                AutoSize = true
            };

            panelForm.Controls.AddRange(new Control[] 
            { 
                lblAddress, txtAddress, lblPhone, txtPhone, 
                lblPayment, cmbPaymentMethod, lblInfo 
            });

            // Boutons modernes arrondis
            this.btnCancel.BackColor = Color.FromArgb(189, 195, 199);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Font = new Font("Helvetica", 12F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(40, 520);
            this.btnCancel.Size = new Size(200, 55);
            this.btnCancel.Text = "ANNULER";
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.Click += (s, e) => this.Close();
            this.btnCancel.Region = CreateRoundedRegion(200, 55, 8);

            this.btnConfirm.BackColor = Color.FromArgb(33, 96, 158);
            this.btnConfirm.FlatStyle = FlatStyle.Flat;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.Font = new Font("Helvetica", 13F, FontStyle.Bold);
            this.btnConfirm.ForeColor = Color.White;
            this.btnConfirm.Location = new Point(260, 520);
            this.btnConfirm.Size = new Size(300, 55);
            this.btnConfirm.Text = "CONFIRMER LA COMMANDE";
            this.btnConfirm.Cursor = Cursors.Hand;
            this.btnConfirm.Click += BtnConfirm_Click;
            this.btnConfirm.Region = CreateRoundedRegion(300, 55, 8);

            // CheckoutForm
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(249, 249, 249);
            this.ClientSize = new Size(600, 600);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(panelForm);
            this.Controls.Add(panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CheckoutForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "PAIEMENT";

            this.ResumeLayout(false);
        }

        private void LoadOrderSummary()
        {
            decimal total = _cartRepository.GetCartTotal(_userId);
            lblTotal.Text = $"Total a payer: {total:C}";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Veuillez entrer une adresse de livraison.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Veuillez entrer un numero de telephone.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            try
            {
                var cartItems = _cartRepository.GetCartItems(_userId);
                if (cartItems.Count == 0)
                {
                    MessageBox.Show("Votre panier est vide!", "Erreur", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var order = _orderService.CreateOrder(_userId, cartItems);
                _cartRepository.ClearCart(_userId);

                MessageBox.Show(
                    $"Commande #{order.Id} creee avec succes!\n\n" +
                    $"Total: {order.TotalAmount:C}\n" +
                    $"Adresse: {txtAddress.Text}\n" +
                    $"Telephone: {txtPhone.Text}\n" +
                    $"Paiement: {cmbPaymentMethod.Text}\n\n" +
                    "Vous recevrez une confirmation par email.",
                    "Commande confirmee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la creation de la commande: {ex.Message}", 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
