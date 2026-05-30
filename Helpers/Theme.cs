using System.Drawing;

namespace LibraryMS.Helpers
{
    public static class Theme
    {
        // 🎨 Colour Palette — Soft Lilac + Warm Cream + Deep Plum
        public static Color Background = Color.FromArgb(255, 248, 250); // blush white
        public static Color SidebarBg = Color.FromArgb(180, 210, 230); // pastel sky blue
        public static Color SidebarHover = Color.FromArgb(15, 10, 25); // deeper pastel blue
        public static Color Accent = Color.FromArgb(255, 182, 193); // pastel pink
        public static Color AccentDark = Color.FromArgb(210, 140, 160); // dusty rose
        public static Color CardBg = Color.FromArgb(255, 253, 255); // soft white
        public static Color CardShadow = Color.FromArgb(220, 210, 230); // lilac shadow
        public static Color TextDark = Color.FromArgb(80, 60, 80); // soft dark plum
        public static Color TextLight = Color.FromArgb(255, 255, 255); // white
        public static Color TextMuted = Color.FromArgb(160, 140, 160); // muted mauve
        public static Color Success = Color.FromArgb(150, 220, 180); // pastel mint
        public static Color Warning = Color.FromArgb(255, 218, 150); // pastel peach
        public static Color Danger = Color.FromArgb(255, 160, 170); // pastel coral
        public static Color InputBg = Color.FromArgb(255, 250, 252); // blush near-white
        public static Color InputBorder = Color.FromArgb(210, 190, 210); // soft mauve
        public static Color TableHeader = Color.FromArgb(220, 235, 250); // pastel baby blue
        public static Color TableRowAlt = Color.FromArgb(255, 248, 252); // blush tint

        // 🔤 Fonts
        public static Font FontTitle        = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static Font FontHeading      = new Font("Segoe UI", 14f, FontStyle.Bold);
        public static Font FontSubheading   = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static Font FontBody         = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static Font FontSmall        = new Font("Segoe UI", 9f,  FontStyle.Regular);
        public static Font FontBig          = new Font("Segoe UI", 28f, FontStyle.Bold);
        public static Font FontSidebar      = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static Font FontSidebarBold  = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static Font FontInput        = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static Font FontButton       = new Font("Segoe UI", 10f, FontStyle.Bold);
    }
}
