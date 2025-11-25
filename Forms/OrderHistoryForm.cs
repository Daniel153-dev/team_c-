using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Nithadiene.Models;
using Nithadiene.Services;

namespace Nithadiene.Forms
{
    public partial class OrderHistoryForm : Form
    {
        private readonly int _userId;
        private readonly IOrderService _orderService;
        private ListView listOrders;
        private ListView listOrderDetails;
        private Button btnClose;

        public OrderHistoryForm(int userId)
        {
            _userId = userId;
            _orderService = ServiceProvider.OrderService;
            InitializeComponent();
            LoadOrders();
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
            this.listOrders = new ListView();
            this.listOrderDetails = new ListView();
            this.btnClose = new Button();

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
                Text = "HISTORIQUE DES COMMANDES",
                Font = new Font("Helvetica", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 28),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitle);

            // Section mes commandes
            var panelOrders = new Panel
            {
                Location = new Point(30, 110),
                Size = new Size(840, 280),
                BackColor = Color.White
            };
            panelOrders.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using (var pen = new Pen(Color.FromArgb(220, 220, 220), 1))
                {
                    g.DrawRectangle(pen, 0, 0, panelOrders.Width - 1, panelOrders.Height - 1);
                }
            };

            var lblOrders = new Label
            {
                Text = "MES COMMANDES",
                Font = new Font("Helvetica", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51),
                Location = new Point(15, 10),
                AutoSize = true
            };
            panelOrders.Controls.Add(lblOrders);

            // listOrders
            this.listOrders.Font = new Font("Helvetica", 11F);
            this.listOrders.FullRowSelect = true;
            this.listOrders.GridLines = true;
            this.listOrders.BorderStyle = BorderStyle.None;
            this.listOrders.Location = new Point(15, 40);
            this.listOrders.Size = new Size(810, 225);
            this.listOrders.View = View.Details;
            this.listOrders.BackColor = Color.FromArgb(249, 249, 249);
            this.listOrders.Columns.Add("No Commande", 110);
            this.listOrders.Columns.Add("Date", 170);
            this.listOrders.Columns.Add("Statut", 150);
            this.listOrders.Columns.Add("Total", 130);
            this.listOrders.Columns.Add("Articles", 90);
            this.listOrders.SelectedIndexChanged += ListOrders_SelectedIndexChanged;
            panelOrders.Controls.Add(listOrders);

            // Section détails
            var panelDetails = new Panel
            {
                Location = new Point(30, 410),
                Size = new Size(840, 190),
                BackColor = Color.White
            };
            panelDetails.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using (var pen = new Pen(Color.FromArgb(220, 220, 220), 1))
                {
                    g.DrawRectangle(pen, 0, 0, panelDetails.Width - 1, panelDetails.Height - 1);
                }
            };

            var lblDetails = new Label
            {
                Text = "DETAILS DE LA COMMANDE SELECTIONNEE",
                Font = new Font("Helvetica", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51),
                Location = new Point(15, 10),
                AutoSize = true
            };
            panelDetails.Controls.Add(lblDetails);

            // listOrderDetails
            this.listOrderDetails.Font = new Font("Helvetica", 10F);
            this.listOrderDetails.FullRowSelect = true;
            this.listOrderDetails.GridLines = true;
            this.listOrderDetails.BorderStyle = BorderStyle.None;
            this.listOrderDetails.Location = new Point(15, 40);
            this.listOrderDetails.Size = new Size(810, 135);
            this.listOrderDetails.View = View.Details;
            this.listOrderDetails.BackColor = Color.FromArgb(249, 249, 249);
            this.listOrderDetails.Columns.Add("Produit", 400);
            this.listOrderDetails.Columns.Add("Prix unitaire", 130);
            this.listOrderDetails.Columns.Add("Quantite", 110);
            this.listOrderDetails.Columns.Add("Sous-total", 140);
            panelDetails.Controls.Add(listOrderDetails);

            // btnClose - Style moderne arrondi
            this.btnClose.BackColor = Color.FromArgb(33, 96, 158);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Font = new Font("Helvetica", 12F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(690, 620);
            this.btnClose.Size = new Size(180, 50);
            this.btnClose.Text = "FERMER";
            this.btnClose.Cursor = Cursors.Hand;
            this.btnClose.Click += (s, e) => this.Close();
            this.btnClose.Region = CreateRoundedRegion(180, 50, 8);

            var lblInfo = new Label
            {
                Text = "Cliquez sur une commande pour voir ses details",
                Font = new Font("Helvetica", 10F, FontStyle.Italic),
                ForeColor = Color.FromArgb(102, 102, 102),
                Location = new Point(30, 635),
                AutoSize = true
            };

            // OrderHistoryForm
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(249, 249, 249);
            this.ClientSize = new Size(900, 690);
            this.Controls.Add(lblInfo);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(panelDetails);
            this.Controls.Add(panelOrders);
            this.Controls.Add(panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "OrderHistoryForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "MES COMMANDES";

            this.ResumeLayout(false);
        }

        private void LoadOrders()
        {
            listOrders.Items.Clear();
            listOrderDetails.Items.Clear();

            var orders = _orderService.GetUserOrders(_userId);

            if (orders.Count == 0)
            {
                var item = listOrders.Items.Add("Aucune commande");
                item.ForeColor = Color.Gray;
                return;
            }

            foreach (var order in orders.OrderByDescending(o => o.CreatedAt))
            {
                var item = listOrders.Items.Add($"#{order.Id}");
                item.SubItems.Add(order.CreatedAt.ToString("dd/MM/yyyy HH:mm"));
                
                var statusSubItem = item.SubItems.Add(GetStatusText(order.Status));
                statusSubItem.ForeColor = GetStatusColor(order.Status);
                
                item.SubItems.Add(order.FormattedTotal);
                item.SubItems.Add(order.TotalItems.ToString());
                item.Tag = order;
            }

            if (orders.Count > 0)
            {
                listOrders.Items[0].Selected = true;
            }
        }

        private void ListOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            listOrderDetails.Items.Clear();

            if (listOrders.SelectedItems.Count == 0) return;

            var order = listOrders.SelectedItems[0].Tag as Order;
            if (order == null) return;

            foreach (var item in order.OrderItems)
            {
                var listItem = listOrderDetails.Items.Add(item.ProductName);
                listItem.SubItems.Add(item.UnitPrice.ToString("C"));
                listItem.SubItems.Add(item.Quantity.ToString());
                listItem.SubItems.Add(item.Subtotal.ToString("C"));
            }
        }

        private string GetStatusText(string status)
        {
            switch (status)
            {
                case "Pending": return "En attente";
                case "Processing": return "En traitement";
                case "Shipped": return "Expediee";
                case "Delivered": return "Livree";
                case "Cancelled": return "Annulee";
                case "Completed": return "Terminee";
                default: return status;
            }
        }

        private Color GetStatusColor(string status)
        {
            switch (status)
            {
                case "Pending": return Color.FromArgb(254, 202, 47);
                case "Processing": return Color.FromArgb(33, 96, 158);
                case "Shipped": return Color.FromArgb(155, 89, 182);
                case "Delivered":
                case "Completed": return Color.FromArgb(39, 174, 96);
                case "Cancelled": return Color.FromArgb(231, 76, 60);
                default: return Color.Black;
            }
        }
    }
}
