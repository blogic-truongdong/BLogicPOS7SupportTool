using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BLogicPOS7SupportTool.Core
{
    /// <summary>
    /// Extension / utility methods that wire Theme tokens onto WinForms controls.
    /// Call these from form constructors or InitializeComponent post-setup.
    /// </summary>
    static class ThemeHelper
    {
        // ─────────────────────────────────────────────────────────────
        // DataGridView
        // ─────────────────────────────────────────────────────────────

        public static void ApplyTheme(this DataGridView grid)
        {
            grid.BorderStyle                                      = BorderStyle.None;
            grid.CellBorderStyle                                  = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor                                        = Theme.BorderDefault;
            grid.BackgroundColor                                  = Theme.BgBase;
            grid.DefaultCellStyle.BackColor                      = Theme.BgBase;
            grid.DefaultCellStyle.ForeColor                      = Theme.TextPrimary;
            grid.DefaultCellStyle.Font                           = Theme.FontBody;
            grid.DefaultCellStyle.SelectionBackColor             = Theme.RowSelected;
            grid.DefaultCellStyle.SelectionForeColor             = Theme.RowSelectedText;
            grid.AlternatingRowsDefaultCellStyle.BackColor       = Theme.RowStripe;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.RowSelected;
            grid.ColumnHeadersDefaultCellStyle.BackColor         = Theme.BgSubtle;
            grid.ColumnHeadersDefaultCellStyle.ForeColor         = Theme.TextPrimary;
            grid.ColumnHeadersDefaultCellStyle.Font              = Theme.FontBodyBold;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.BgSubtle;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextPrimary;
            grid.ColumnHeadersBorderStyle                        = DataGridViewHeaderBorderStyle.Single;
            grid.EnableHeadersVisualStyles                       = false;
            grid.RowHeadersVisible                               = false;
            grid.AllowUserToAddRows                              = false;
            grid.SelectionMode                                   = DataGridViewSelectionMode.FullRowSelect;
            grid.ReadOnly                                        = true;
            grid.AutoSizeColumnsMode                             = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height                              = 36;

            // Row hover effect
            grid.CellMouseEnter += Grid_CellMouseEnter;
            grid.CellMouseLeave += Grid_CellMouseLeave;
        }

        private static void Grid_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            var grid = (DataGridView)sender;
            if (e.RowIndex < 0) return;
            foreach (DataGridViewCell cell in grid.Rows[e.RowIndex].Cells)
            {
                if (!grid.Rows[e.RowIndex].Selected)
                    cell.Style.BackColor = Theme.RowHover;
            }
        }

        private static void Grid_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            var grid = (DataGridView)sender;
            if (e.RowIndex < 0) return;
            foreach (DataGridViewCell cell in grid.Rows[e.RowIndex].Cells)
            {
                if (!grid.Rows[e.RowIndex].Selected)
                    cell.Style.BackColor = Color.Empty; // revert to default
            }
        }

        // ─────────────────────────────────────────────────────────────
        // Primary Button
        // ─────────────────────────────────────────────────────────────

        public static void ApplyPrimary(this Button btn)
        {
            btn.FlatStyle                       = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize       = 0;
            btn.BackColor                       = Theme.BtnPrimaryBg;
            btn.ForeColor                       = Theme.BtnPrimaryFg;
            btn.Font                            = Theme.FontBody;
            btn.Cursor                          = Cursors.Hand;
            btn.Padding                         = new Padding(16, 0, 16, 0);
            btn.Height                          = 36;

            btn.MouseEnter += (s, e) => btn.BackColor = Theme.BtnPrimaryBgHover;
            btn.MouseLeave += (s, e) => btn.BackColor = Theme.BtnPrimaryBg;
            btn.MouseDown  += (s, e) => { if (e.Button == MouseButtons.Left) btn.BackColor = Theme.BtnPrimaryBgPressed; };
            btn.MouseUp    += (s, e) => btn.BackColor = btn.ClientRectangle.Contains(e.Location)
                                            ? Theme.BtnPrimaryBgHover
                                            : Theme.BtnPrimaryBg;
        }

        // ─────────────────────────────────────────────────────────────
        // Secondary Button
        // ─────────────────────────────────────────────────────────────

        public static void ApplySecondary(this Button btn)
        {
            btn.FlatStyle                       = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize       = 1;
            btn.FlatAppearance.BorderColor      = Theme.BtnSecondaryBorder;
            btn.BackColor                       = Theme.BtnSecondaryBg;
            btn.ForeColor                       = Theme.BtnSecondaryFg;
            btn.Font                            = Theme.FontBody;
            btn.Cursor                          = Cursors.Hand;
            btn.Padding                         = new Padding(16, 0, 16, 0);
            btn.Height                          = 36;

            btn.MouseEnter += (s, e) => btn.BackColor = Theme.BtnSecondaryBgHover;
            btn.MouseLeave += (s, e) => btn.BackColor = Theme.BtnSecondaryBg;
            btn.MouseDown  += (s, e) => { if (e.Button == MouseButtons.Left) btn.BackColor = Theme.BtnSecondaryBgPressed; };
            btn.MouseUp    += (s, e) => btn.BackColor = btn.ClientRectangle.Contains(e.Location)
                                            ? Theme.BtnSecondaryBgHover
                                            : Theme.BtnSecondaryBg;
        }

        // ─────────────────────────────────────────────────────────────
        // Danger Button
        // ─────────────────────────────────────────────────────────────

        public static void ApplyDanger(this Button btn)
        {
            btn.FlatStyle                 = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor                 = Theme.BtnDangerBg;
            btn.ForeColor                 = Theme.BtnDangerFg;
            btn.Font                      = Theme.FontBody;
            btn.Cursor                    = Cursors.Hand;
            btn.Padding                   = new Padding(16, 0, 16, 0);
            btn.Height                    = 36;

            btn.MouseEnter += (s, e) => btn.BackColor = Theme.BtnDangerBgHover;
            btn.MouseLeave += (s, e) => btn.BackColor = Theme.BtnDangerBg;
            btn.MouseDown  += (s, e) => { if (e.Button == MouseButtons.Left) btn.BackColor = Theme.BtnDangerBgPressed; };
            btn.MouseUp    += (s, e) => btn.BackColor = btn.ClientRectangle.Contains(e.Location)
                                            ? Theme.BtnDangerBgHover
                                            : Theme.BtnDangerBg;
        }

        // ─────────────────────────────────────────────────────────────
        // TextBox wrapped in a Panel border
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Call after designer setup. The Panel acts as the visible border.
        /// Focuses the TextBox and changes border color on focus/blur.
        /// </summary>
        public static void ApplyTheme(this TextBox txt, Panel wrapper)
        {
            wrapper.BackColor    = Theme.BgBase;
            wrapper.Padding      = new Padding(6, 5, 6, 5);
            SetWrapperBorder(wrapper, focused: false);

            txt.BorderStyle = BorderStyle.None;
            txt.Dock        = DockStyle.Fill;
            txt.BackColor   = Theme.BgBase;
            txt.ForeColor   = Theme.TextPrimary;
            txt.Font        = Theme.FontBody;

            wrapper.Click += (s, e) => txt.Focus();

            txt.GotFocus  += (s, e) => SetWrapperBorder(wrapper, focused: true);
            txt.LostFocus += (s, e) => SetWrapperBorder(wrapper, focused: false);
        }

        private static void SetWrapperBorder(Panel wrapper, bool focused)
        {
            wrapper.BackColor = focused ? Theme.BorderFocus : Theme.BorderDefault;
        }

        // ─────────────────────────────────────────────────────────────
        // Nav item Panel
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Wires hover / press / active states onto a sidebar nav-item panel.
        /// Call SetNavActive(panel, true) from the click handler for the active page.
        /// </summary>
        public static void ApplyNavItem(this Panel panel, Label lblText, bool isActive = false)
        {
            panel.Cursor    = Cursors.Hand;
            panel.Height    = Theme.NavItemHeight;
            panel.BackColor = Theme.BgSidebar;

            SetNavState(panel, lblText, isActive);

            panel.MouseEnter += (s, e) =>
            {
                if (!IsNavActive(panel)) SetNavState(panel, lblText, hover: true);
            };
            panel.MouseLeave += (s, e) =>
            {
                if (!IsNavActive(panel)) SetNavState(panel, lblText, hover: false);
            };
            panel.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && !IsNavActive(panel))
                {
                    panel.BackColor = Theme.NavBgPressed;
                    lblText.ForeColor = Theme.NavTextNormal;
                }
            };
            panel.MouseUp += (s, e) =>
            {
                if (!IsNavActive(panel))
                    SetNavState(panel, lblText, hover: panel.ClientRectangle.Contains(e.Location));
            };

            foreach (Control child in panel.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.MouseEnter += (s, e) => { if (!IsNavActive(panel)) SetNavState(panel, lblText, hover: true); };
                child.MouseLeave += (s, e) => { if (!IsNavActive(panel)) SetNavState(panel, lblText, hover: false); };
                child.MouseDown  += (s, e) =>
                {
                    var me = (MouseEventArgs)e;
                    if (me.Button == MouseButtons.Left && !IsNavActive(panel))
                    {
                        panel.BackColor   = Theme.NavBgPressed;
                        lblText.ForeColor = Theme.NavTextNormal;
                    }
                };
                child.MouseUp += (s, e) =>
                {
                    if (!IsNavActive(panel))
                    {
                        var me = (MouseEventArgs)e;
                        var pt = panel.PointToClient(child.PointToScreen(me.Location));
                        SetNavState(panel, lblText, hover: panel.ClientRectangle.Contains(pt));
                    }
                };
                child.Click += (s, e) =>
                    typeof(Control).GetMethod("OnClick",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                        ?.Invoke(panel, new object[] { e });
            }

            // Tag tracks active state to avoid magic strings
            if (!isActive) panel.Tag = "inactive";
        }

        public static void SetNavActive(Panel panel, Label lblText, bool active)
        {
            panel.Tag = active ? "active" : "inactive";
            SetNavState(panel, lblText, active);
        }

        private static void SetNavState(Panel panel, Label lblText, bool hover = false, bool? active = null)
        {
            bool isActive = active ?? IsNavActive(panel);
            if (isActive)
            {
                panel.BackColor   = Theme.NavBgActive;
                lblText.ForeColor = Theme.NavTextActive;
            }
            else if (hover)
            {
                panel.BackColor   = Theme.NavBgHover;
                lblText.ForeColor = Theme.NavTextNormal;
            }
            else
            {
                panel.BackColor   = Theme.BgSidebar;
                lblText.ForeColor = Theme.NavTextNormal;
            }
        }

        private static bool IsNavActive(Panel panel)
            => panel.Tag as string == "active";

        // ─────────────────────────────────────────────────────────────
        // ComboBox
        // ─────────────────────────────────────────────────────────────

        public static void ApplyTheme(this ComboBox combo)
        {
            combo.FlatStyle = FlatStyle.Flat;
            combo.BackColor = Theme.BgBase;
            combo.ForeColor = Theme.TextPrimary;
            combo.Font      = Theme.FontBody;
        }

        // ─────────────────────────────────────────────────────────────
        // Label helpers
        // ─────────────────────────────────────────────────────────────

        public static void AsPageTitle(this Label lbl)
        {
            lbl.Font      = Theme.FontPageTitle;
            lbl.ForeColor = Theme.TextPrimary;
        }

        public static void AsSectionHeader(this Label lbl)
        {
            lbl.Font      = Theme.FontSectionHead;
            lbl.ForeColor = Theme.TextMuted;
            lbl.Text      = lbl.Text.ToUpperInvariant();
        }

        public static void AsCaption(this Label lbl)
        {
            lbl.Font      = Theme.FontSmall;
            lbl.ForeColor = Theme.TextSecondary;
        }

        // ─────────────────────────────────────────────────────────────
        // Status badge — inline colored label
        // ─────────────────────────────────────────────────────────────

        public enum BadgeKind { Success, Warning, Error, Info }

        public static void ApplyBadge(this Label lbl, BadgeKind kind)
        {
            lbl.Font      = Theme.FontSmall;
            lbl.AutoSize  = true;
            lbl.Padding   = new Padding(6, 2, 6, 2);
            lbl.TextAlign = ContentAlignment.MiddleCenter;

            switch (kind)
            {
                case BadgeKind.Success:
                    lbl.BackColor = Theme.StatusSuccessBg;
                    lbl.ForeColor = Theme.StatusSuccess;
                    break;
                case BadgeKind.Warning:
                    lbl.BackColor = Theme.StatusWarningBg;
                    lbl.ForeColor = Theme.StatusWarning;
                    break;
                case BadgeKind.Error:
                    lbl.BackColor = Theme.StatusErrorBg;
                    lbl.ForeColor = Theme.StatusError;
                    break;
                default:
                    lbl.BackColor = Theme.StatusInfoBg;
                    lbl.ForeColor = Theme.StatusInfo;
                    break;
            }
        }
    }
}
