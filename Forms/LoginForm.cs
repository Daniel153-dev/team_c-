using System;
using System.Windows.Forms;

namespace Nithadiene.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            
            // Ajouter l'événement KeyPress pour Enter
            txtPassword.KeyPress += TxtPassword_KeyPress;
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Validation
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Veuillez entrer un nom d'utilisateur");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Veuillez entrer un mot de passe");
                txtPassword.Focus();
                return;
            }

            // Tentative de connexion
            try
            {
                if (ServiceProvider.AuthenticationService.Login(username, password))
                {
                    var user = ServiceProvider.AuthenticationService.CurrentUser;

                    // Ouvrir le formulaire approprié selon le rôle
                    if (user.IsAdmin)
                    {
                        MessageBox.Show("Connexion admin réussie! Gestion produits disponible via ProductManagementForm.", 
                            "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Pour l'instant, on ouvre directement ProductManagementForm
                        var productForm = new ProductManagementForm();
                        productForm.ShowDialog();
                    }
                    else
                    {
                        var mainForm = new MainForm();
                        mainForm.Show();
                    }

                    this.Hide();
                }
                else
                {
                    ShowError("Nom d'utilisateur ou mot de passe incorrect");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Erreur lors de la connexion: {ex.Message}");
            }
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var registerForm = new RegisterForm();
            registerForm.ShowDialog();
            
            // Si l'inscription réussit, on peut se connecter automatiquement
            if (registerForm.RegistrationSuccessful)
            {
                txtUsername.Text = registerForm.RegisteredUsername;
                txtPassword.Focus();
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
