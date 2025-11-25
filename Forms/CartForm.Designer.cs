namespace Nithadiene.Forms
{
    partial class CartForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCart;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnContinueShopping;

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
            this.flowLayoutPanelCart = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnContinueShopping = new System.Windows.Forms.Button();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Mon Panier";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            
            // flowLayoutPanelCart
            this.flowLayoutPanelCart.AutoScroll = true;
            this.flowLayoutPanelCart.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flowLayoutPanelCart.Location = new System.Drawing.Point(12, 55);
            this.flowLayoutPanelCart.Name = "flowLayoutPanelCart";
            this.flowLayoutPanelCart.Size = new System.Drawing.Size(660, 450);
            this.flowLayoutPanelCart.TabIndex = 1;
            
            // lblTotal
            this.lblTotal.AutoSize = false;
            this.lblTotal.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotal.Location = new System.Drawing.Point(12, 515);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(300, 30);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Total: 0,00 €";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            
            // btnContinueShopping
            this.btnContinueShopping.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnContinueShopping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContinueShopping.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.btnContinueShopping.ForeColor = System.Drawing.Color.White;
            this.btnContinueShopping.Location = new System.Drawing.Point(350, 515);
            this.btnContinueShopping.Name = "btnContinueShopping";
            this.btnContinueShopping.Size = new System.Drawing.Size(150, 40);
            this.btnContinueShopping.TabIndex = 3;
            this.btnContinueShopping.Text = "Continuer";
            this.btnContinueShopping.UseVisualStyleBackColor = false;
            this.btnContinueShopping.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnContinueShopping.Click += new System.EventHandler(this.btnContinueShopping_Click);
            
            // btnCheckout
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Location = new System.Drawing.Point(520, 515);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(150, 40);
            this.btnCheckout.TabIndex = 4;
            this.btnCheckout.Text = "Commander";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            
            // CartForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 567);
            this.Controls.Add(this.btnCheckout);
            this.Controls.Add(this.btnContinueShopping);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.flowLayoutPanelCart);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CartForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mon Panier - Nithadiene";
            this.ResumeLayout(false);
        }
    }
}
