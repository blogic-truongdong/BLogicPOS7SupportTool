using System;
using System.Drawing;
using System.Windows.Forms;

namespace BLogicPOS7SupportTool.Dashboard
{
    public partial class MainForm : Form
    {
        private static readonly Color ActiveBg = Color.FromArgb(43, 107, 230); // #2B6BE6
        private static readonly Color ActiveFg = Color.White;
        private static readonly Color DefaultBg = Color.White;
        private static readonly Color DefaultFg = Color.FromArgb(50, 50, 50);

        private Label _activeNav;

        public MainForm()
        {
            InitializeComponent();
            WireNavEvents();
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += (s, e) => Application.Exit();
            SetActiveNav(btnHome);
        }

        private void WireNavEvents()
        {
            Label[] navItems =
            {
                btnHome, btnReceipt, btnEmployee, btnMerchant,
                btnItems, btnShifts, btnAdvancedFuntions
            };

            foreach (var lbl in navItems)
            {
                lbl.Cursor = Cursors.Hand;
                lbl.Click += NavItem_Click;
            }
        }

        private void NavItem_Click(object sender, EventArgs e)
        {
            SetActiveNav((Label)sender);
        }

        private void SetActiveNav(Label selected)
        {
            if (_activeNav != null)
            {
                _activeNav.BackColor = DefaultBg;
                _activeNav.ForeColor = DefaultFg;
            }

            selected.BackColor = ActiveBg;
            selected.ForeColor = ActiveFg;
            _activeNav = selected;
        }
    }
}
