using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;

namespace BLogicPOS7SupportTool.Core
{
    /// <summary>
    /// Central design-system token file.
    /// All colors, fonts, and sizing constants live here.
    /// </summary>
    static class Theme
    {
        // ─────────────────────────────────────────────────────────────
        // BACKGROUND
        // ─────────────────────────────────────────────────────────────

        /// <summary>Main white canvas — forms, content panels, cards.</summary>
        public static readonly Color BgBase      = Color.White;

        /// <summary>Subtle off-white used for alternating rows, input wrappers.</summary>
        public static readonly Color BgSubtle    = Color.FromArgb(248, 249, 250);   // #F8F9FA

        /// <summary>Sidebar / left-nav background.</summary>
        public static readonly Color BgSidebar   = Color.FromArgb(245, 246, 248);   // #F5F6F8

        /// <summary>Title-bar strip at the top of MainForm.</summary>
        public static readonly Color BgTitleBar  = Color.White;

        /// <summary>Card / panel surface (slightly lifted from BgBase).</summary>
        public static readonly Color BgCard      = Color.FromArgb(252, 252, 253);   // #FCFCFD

        // ─────────────────────────────────────────────────────────────
        // TEXT
        // ─────────────────────────────────────────────────────────────

        /// <summary>Primary body text — near-black, softer than pure black.</summary>
        public static readonly Color TextPrimary   = Color.FromArgb(15,  17,  22);  // #0F1116

        /// <summary>Secondary / caption / placeholder text.</summary>
        public static readonly Color TextSecondary = Color.FromArgb(100, 105, 115); // #646973

        /// <summary>Muted section-header labels ("OPERATIONS").</summary>
        public static readonly Color TextMuted     = Color.FromArgb(148, 152, 160); // #949890 → muted

        /// <summary>Text on coloured (blue) active nav items.</summary>
        public static readonly Color TextOnAccent  = Color.White;

        /// <summary>Link / interactive text color.</summary>
        public static readonly Color TextLink      = Color.FromArgb(11,  87,  208); // #0B57D0

        // ─────────────────────────────────────────────────────────────
        // ACCENT — primary brand blue
        // ─────────────────────────────────────────────────────────────

        /// <summary>Default accent — buttons, active items, focus rings.</summary>
        public static readonly Color Accent        = Color.FromArgb(11,  87,  208); // #0B57D0

        /// <summary>Darker accent — mouse-down on primary buttons.</summary>
        public static readonly Color AccentPressed = Color.FromArgb(8,   66,  160); // #0842A0

        /// <summary>Lighter accent — hover on primary buttons.</summary>
        public static readonly Color AccentHover   = Color.FromArgb(26, 103,  220); // #1A67DC

        /// <summary>Very light accent tint — hover bg on nav items, selection bg.</summary>
        public static readonly Color AccentTint    = Color.FromArgb(232, 240, 254); // #E8F0FE

        // ─────────────────────────────────────────────────────────────
        // BORDERS / DIVIDERS
        // ─────────────────────────────────────────────────────────────

        /// <summary>Default border — panels, inputs, grid lines.</summary>
        public static readonly Color BorderDefault = Color.FromArgb(218, 220, 224); // #DADCE0

        /// <summary>Stronger border — focused inputs, active cards.</summary>
        public static readonly Color BorderFocus   = Color.FromArgb(11,  87,  208); // same as Accent

        /// <summary>Hairline separator between sidebar and content.</summary>
        public static readonly Color BorderDivider = Color.FromArgb(230, 232, 236); // #E6E8EC

        // ─────────────────────────────────────────────────────────────
        // INTERACTIVE STATES — navigation items (sidebar Panels)
        // ─────────────────────────────────────────────────────────────

        /// <summary>Nav item — normal background.</summary>
        public static readonly Color NavBgNormal   = Color.Transparent;

        /// <summary>Nav item — mouse hover background.</summary>
        public static readonly Color NavBgHover    = Color.FromArgb(232, 240, 254); // AccentTint

        /// <summary>Nav item — mouse-down / click background.</summary>
        public static readonly Color NavBgPressed  = Color.FromArgb(210, 227, 252); // #D2E3FC

        /// <summary>Nav item — currently active/selected background.</summary>
        public static readonly Color NavBgActive   = Color.FromArgb(11,  87,  208); // Accent

        /// <summary>Nav item text — normal.</summary>
        public static readonly Color NavTextNormal = Color.FromArgb(55,  60,  70);  // #373C46

        /// <summary>Nav item text — active (on blue bg).</summary>
        public static readonly Color NavTextActive = Color.White;

        // ─────────────────────────────────────────────────────────────
        // INTERACTIVE STATES — rows & list items (DataGridView etc.)
        // ─────────────────────────────────────────────────────────────

        /// <summary>Row hover highlight.</summary>
        public static readonly Color RowHover      = Color.FromArgb(240, 244, 255); // #F0F4FF

        /// <summary>Row selected / focused highlight.</summary>
        public static readonly Color RowSelected   = Color.FromArgb(232, 240, 254); // AccentTint

        /// <summary>Row selected text color.</summary>
        public static readonly Color RowSelectedText = Color.FromArgb(15, 17, 22);  // TextPrimary (readable on light)

        /// <summary>Alternating row stripe (even rows).</summary>
        public static readonly Color RowStripe     = Color.FromArgb(250, 251, 252); // #FAFBFC

        // ─────────────────────────────────────────────────────────────
        // INTERACTIVE STATES — buttons
        // ─────────────────────────────────────────────────────────────
        // Primary button: blue fill
        public static readonly Color BtnPrimaryBg        = Color.FromArgb(11,  87,  208);
        public static readonly Color BtnPrimaryBgHover   = Color.FromArgb(26, 103,  220);
        public static readonly Color BtnPrimaryBgPressed = Color.FromArgb(8,   66,  160);
        public static readonly Color BtnPrimaryFg        = Color.White;

        // Secondary button: white fill, grey border
        public static readonly Color BtnSecondaryBg        = Color.White;
        public static readonly Color BtnSecondaryBgHover   = Color.FromArgb(245, 246, 248);
        public static readonly Color BtnSecondaryBgPressed = Color.FromArgb(232, 234, 237);
        public static readonly Color BtnSecondaryFg        = Color.FromArgb(55,  60,  70);
        public static readonly Color BtnSecondaryBorder    = Color.FromArgb(218, 220, 224);

        // Danger button: red fill (void, delete actions)
        public static readonly Color BtnDangerBg        = Color.FromArgb(197, 34,  31);
        public static readonly Color BtnDangerBgHover   = Color.FromArgb(179, 25,  22);
        public static readonly Color BtnDangerBgPressed = Color.FromArgb(154, 15,  12);
        public static readonly Color BtnDangerFg        = Color.White;

        // ─────────────────────────────────────────────────────────────
        // STATUS / SEMANTIC COLORS
        // ─────────────────────────────────────────────────────────────

        public static readonly Color StatusSuccess     = Color.FromArgb(30,  142,  62);  // green
        public static readonly Color StatusSuccessBg   = Color.FromArgb(230, 248,  236);
        public static readonly Color StatusWarning     = Color.FromArgb(234, 134,   0);  // amber
        public static readonly Color StatusWarningBg   = Color.FromArgb(255, 248,  225);
        public static readonly Color StatusError       = Color.FromArgb(197,  34,   31); // red
        public static readonly Color StatusErrorBg     = Color.FromArgb(252, 232,  230);
        public static readonly Color StatusInfo        = Color.FromArgb(11,   87,  208); // blue (=Accent)
        public static readonly Color StatusInfoBg      = Color.FromArgb(232, 240,  254);

        // ─────────────────────────────────────────────────────────────
        // SIZING
        // ─────────────────────────────────────────────────────────────

        public const int SidebarWidth    = 240;
        public const int TitleBarHeight  = 48;
        public const int NavItemHeight   = 44;
        public const int NavItemRadius   = 6;    // px, for rounded-rect hit-testing reference
        public const int InputRadius     = 4;
        public const int CardRadius      = 8;

        // ─────────────────────────────────────────────────────────────
        // TYPOGRAPHY
        // ─────────────────────────────────────────────────────────────

        public static FontFamily FontFamily { get; private set; }

        static Theme()
        {
            try
            {
                var pfc = new PrivateFontCollection();
                string fontPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Resources", "Fonts", "Roboto-Regular.ttf");

                if (File.Exists(fontPath))
                {
                    pfc.AddFontFile(fontPath);
                    FontFamily = pfc.Families[0];
                }
                else
                {
                    FontFamily = new FontFamily("Segoe UI");
                }
            }
            catch
            {
                FontFamily = new FontFamily("Segoe UI");
            }
        }

        /// <summary>Create a font from the theme font family.</summary>
        public static Font Font(float size, FontStyle style = FontStyle.Regular)
            => new Font(FontFamily, size, style);

        // Convenience font presets
        public static Font FontBody        => Font(12f);
        public static Font FontBodyBold    => Font(12f, FontStyle.Bold);
        public static Font FontSmall       => Font(10f);
        public static Font FontCaption     => Font(9f,  FontStyle.Bold);
        public static Font FontPageTitle   => Font(18f);
        public static Font FontSectionHead => Font(9f,  FontStyle.Bold);
    }
}
