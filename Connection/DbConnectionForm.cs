using BLogicPOS7SupportTool.Core;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace BLogicPOS7SupportTool.Connection
{
    public partial class DbConnectionForm : Form
    {
        private Point _dragOffset;

        public DbConnectionForm()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            pnlTop.MouseDown += TitleBar_MouseDown;
            pnlTop.MouseMove += TitleBar_MouseMove;
            lblTitle.MouseDown += TitleBar_MouseDown;
            lblTitle.MouseMove += TitleBar_MouseMove;

            lblClose.Click += (s, e) => Application.Exit();
            btnCancel.Click += (s, e) => Application.Exit();
            btnConnect.Click += btnConnect_Click;

            // Forward click on wrapper panels to their textboxes
            pnlServer.Click += (s, e) => txtServer.Focus();
            pnlPosDb.Click += (s, e) => txtPosDb.Focus();
            pnlMerchantDb.Click += (s, e) => txtMerchantDb.Focus();
            pnlUsername.Click += (s, e) => txtUsername.Focus();
            pnlPassword.Click += (s, e) => txtPassword.Focus();
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            //if (e.Button == MouseButtons.Left)
            //    _dragOffset = e.Location;
        }

        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            //if (e.Button == MouseButtons.Left)
            //    Location = new Point(
            //        Location.X + e.X - _dragOffset.X,
            //        Location.Y + e.Y - _dragOffset.Y);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            string server = txtServer.Text.Trim();
            string posDb = txtPosDb.Text.Trim();
            string merchantDb = txtMerchantDb.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(posDb) || string.IsNullOrEmpty(merchantDb))
            {
                MessageBox.Show(
                    "Please fill in Server, BLogicPOS7 Database and Merchant Database.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string posConnStr = BuildConnectionString(server, posDb, username, password);
            string merchantConnStr = BuildConnectionString(server, merchantDb, username, password);

            btnConnect.Enabled = false;
            btnConnect.Text = "Connecting...";

            try
            {
                TestConnection(posConnStr, posDb);
                TestConnection(merchantConnStr, merchantDb);

                AppSession.PosDbName = posDb;
                AppSession.MerchantDbName = merchantDb;
                AppSession.BLOGICPOS7_Connection = posConnStr;
                AppSession.Merchant_Connection = merchantConnStr;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConnect.Enabled = true;
                btnConnect.Text = "Connect";
            }
        }

        private static string BuildConnectionString(string server, string database, string username, string password)
        {
            if (string.IsNullOrEmpty(username))
                return string.Format(
                    "Server={0};Database={1};Integrated Security=True;Connection Timeout=5;TrustServerCertificate=true;",
                    server, database);

            return string.Format(
                "Server={0};Database={1};User Id={2};Password={3};Connection Timeout=5;TrustServerCertificate=true;",
                server, database, username, password);
        }

        private static void TestConnection(string connectionString, string dbLabel)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                    conn.Open();
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Cannot connect to \"{0}\":\n{1}", dbLabel, ex.Message));
            }
        }
    }
}
