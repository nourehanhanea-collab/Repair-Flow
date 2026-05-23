using System.Drawing;

namespace RepairFlow.UI
{
    internal static class UiTheme
    {
        // Brand
        public static readonly Color Navy = Color.FromArgb(44, 62, 107);
        public static readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color DeepBlue = Color.FromArgb(29, 78, 216);

        // Surfaces
        public static readonly Color CardBg = Color.White;
        public static readonly Color SidebarBg = Color.FromArgb(248, 248, 248);
        public static readonly Color SidebarItemActiveBg = Color.FromArgb(229, 236, 250);
        public static readonly Color InputFill = Color.FromArgb(243, 244, 246);

        // Borders & dividers
        public static readonly Color Border = Color.FromArgb(218, 218, 218);
        public static readonly Color BorderDefault = Color.FromArgb(209, 213, 219);
        public static readonly Color BorderValid = Color.FromArgb(34, 197, 94);
        public static readonly Color BorderInvalid = Color.FromArgb(239, 68, 68);

        // Text
        public static readonly Color TextDark = Color.FromArgb(17, 24, 39);
        public static readonly Color TextBody = Color.FromArgb(60, 60, 60);
        public static readonly Color TextMuted = Color.FromArgb(107, 114, 128);
        public static readonly Color TextFaint = Color.FromArgb(150, 150, 150);

        // Feedback
        public static readonly Color Success = Color.FromArgb(39, 201, 63);
        public static readonly Color Danger = Color.FromArgb(231, 76, 60);
        public static readonly Color ErrorRed = Color.FromArgb(220, 38, 38);
        public static readonly Color DisabledGray = Color.FromArgb(156, 163, 175);

        // Repair status — background / foreground pairs
        public static readonly Color StatusNewBg = Color.FromArgb(232, 240, 252);
        public static readonly Color StatusNewFg = Color.FromArgb(44, 62, 107);
        public static readonly Color StatusInspectBg = Color.FromArgb(255, 248, 222);
        public static readonly Color StatusInspectFg = Color.FromArgb(155, 105, 0);
        public static readonly Color StatusRepairBg = Color.FromArgb(252, 232, 230);
        public static readonly Color StatusRepairFg = Color.FromArgb(192, 57, 43);
        public static readonly Color StatusReadyBg = Color.FromArgb(228, 244, 232);
        public static readonly Color StatusReadyFg = Color.FromArgb(37, 134, 41);
        public static readonly Color StatusDeliveredBg = Color.FromArgb(242, 232, 255);
        public static readonly Color StatusDeliveredFg = Color.FromArgb(107, 33, 168);
    }
}
