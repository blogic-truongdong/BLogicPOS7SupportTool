using BLogicPOS7SupportTool.Connection;
using BLogicPOS7SupportTool.Dashboard;
using BLogicPOS7SupportTool.Login;
using System;
using System.Windows.Forms;

namespace BLogicPOS7SupportTool
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    Application.Exit();
                    return;
                }
            }

            using (var dbForm = new DbConnectionForm())
            {
                if (dbForm.ShowDialog() != DialogResult.OK)
                {
                    Application.Exit();
                    return;
                }
            }

            Application.Run(new MainForm());
        }
    }
}
