using System.Drawing;

namespace WacOSLauncher
{
    internal sealed class Palette
    {
        public Color Bg;
        public Color Card;
        public Color CardBorder;
        public Color Hairline;
        public Color Text;
        public Color TextSecondary;
        public Color TextMuted;
        public Color Accent;
        public Color AccentHover;
        public Color AccentDown;
        public Color AccentText;
        public Color Link;
        public Color LinkHover;
        public Color Button;
        public Color ButtonBorder;
        public Color ButtonDisabled;
        public Color LogBg;
        public Color LogText;
    }

    internal static class Theme
    {
        public static readonly Palette Light = new Palette();
        public static readonly Palette Dark = new Palette();

        public static bool IsDark;
        public static Palette P;

        static Theme()
        {
            // 浅色：暖纸底 + 墨黑，仍保持严格的黑白灰关系
            Light.Bg = Color.FromArgb(246, 244, 238);
            Light.Card = Color.FromArgb(255, 254, 250);
            Light.CardBorder = Color.FromArgb(218, 215, 207);
            Light.Hairline = Color.FromArgb(154, 151, 143);
            Light.Text = Color.FromArgb(16, 16, 16);
            Light.TextSecondary = Color.FromArgb(52, 52, 50);
            Light.TextMuted = Color.FromArgb(105, 103, 97);
            Light.Accent = Color.FromArgb(16, 16, 16);
            Light.AccentHover = Color.FromArgb(42, 42, 40);
            Light.AccentDown = Color.FromArgb(0, 0, 0);
            Light.AccentText = Color.FromArgb(250, 248, 242);
            Light.Link = Color.FromArgb(16, 16, 16);
            Light.LinkHover = Color.FromArgb(105, 103, 97);
            Light.Button = Color.FromArgb(255, 254, 250);
            Light.ButtonBorder = Color.FromArgb(128, 125, 117);
            Light.ButtonDisabled = Color.FromArgb(243, 241, 235);
            Light.LogBg = Color.FromArgb(251, 249, 243);
            Light.LogText = Color.FromArgb(35, 35, 33);

            // 深色：近黑底 + 暖纸白，避免纯白刺眼
            Dark.Bg = Color.FromArgb(8, 8, 9);
            Dark.Card = Color.FromArgb(20, 20, 22);
            Dark.CardBorder = Color.FromArgb(46, 46, 49);
            Dark.Hairline = Color.FromArgb(86, 86, 90);
            Dark.Text = Color.FromArgb(245, 243, 237);
            Dark.TextSecondary = Color.FromArgb(202, 200, 193);
            Dark.TextMuted = Color.FromArgb(146, 144, 137);
            Dark.Accent = Color.FromArgb(245, 243, 237);
            Dark.AccentHover = Color.FromArgb(218, 216, 209);
            Dark.AccentDown = Color.FromArgb(255, 255, 255);
            Dark.AccentText = Color.FromArgb(8, 8, 9);
            Dark.Link = Color.FromArgb(245, 243, 237);
            Dark.LinkHover = Color.FromArgb(146, 144, 137);
            Dark.Button = Color.FromArgb(20, 20, 22);
            Dark.ButtonBorder = Color.FromArgb(86, 86, 90);
            Dark.ButtonDisabled = Color.FromArgb(20, 20, 22);
            Dark.LogBg = Color.FromArgb(5, 5, 6);
            Dark.LogText = Color.FromArgb(242, 240, 234);

            P = Light;
        }

        public static void Set(bool dark)
        {
            IsDark = dark;
            P = dark ? Dark : Light;
        }
    }
}
