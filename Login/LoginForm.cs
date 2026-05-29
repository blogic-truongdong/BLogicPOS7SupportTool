using System;
using System.Windows.Forms;

namespace BLogicPOS7SupportTool.Login
{
    public partial class LoginForm : Form
    {
        // ── Credentials ────────────────────────────────────────────────
        // Stored as constants; swap for a service/config call in production.
        private const string ValidUsername = "admin";
        private const string ValidPassword = "8559";

        public LoginForm()
        {
            InitializeComponent();

            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;
        }

        // ── Validation ─────────────────────────────────────────────────

        /// <summary>
        /// Pure credential check — no UI side-effects.
        /// Ordinal comparison prevents locale-dependent surprises.
        /// </summary>
        private static bool ValidateCredentials(string username, string password)
        {
            return string.Equals(username, ValidUsername, StringComparison.Ordinal)
                && string.Equals(password, ValidPassword, StringComparison.Ordinal);
        }

        // ── Login logic ────────────────────────────────────────────────

        /// <summary>
        /// Central login handler called by both the button click and Enter key.
        /// </summary>
        private void AttemptLogin()
        {
            try
            {
                string username = txtUsername.Texts.Trim();
                string password = txtPassword.Texts;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show(
                        "Please enter both username and password.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (ValidateCredentials(username, password))
                {
                    DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ── Event handlers ─────────────────────────────────────────────

        private void btnLogin_Click(object sender, EventArgs e) => AttemptLogin();

        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();

        /// <summary>
        /// Press Enter from any control to trigger login.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                if (txtUsername.Focused)
                {
                    txtPassword.Focus();
                    return true;
                }
                AttemptLogin();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
