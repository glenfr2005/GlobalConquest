using FontStashSharp;
using Microsoft.Xna.Framework;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI.Styles;

namespace GlobalConquest.UI;

/// <summary>
/// Visual theme for the whole UI (fonts, colours, menu highlights). Look only: nothing here
/// changes what any menu or panel does. Apply() must run before any Myra widget is created,
/// because widgets copy their style from the stylesheet when they are constructed.
/// Fonts are OFL fonts shipped in Content/fonts (licences next to them).
/// </summary>
public static class Theme
{
    // Palette (slate UI, from the approved "in-game A" mockup)
    public static readonly Color Bar = new Color(22, 26, 33);          // menu bar
    public static readonly Color Panel = new Color(18, 22, 28);        // side panels
    public static readonly Color Card = new Color(26, 32, 41);         // team cards
    public static readonly Color Line = new Color(42, 49, 60);         // borders, dividers
    public static readonly Color LineStrong = new Color(58, 65, 77);
    public static readonly Color Text = new Color(232, 234, 238);
    public static readonly Color TextSoft = new Color(215, 221, 230);
    public static readonly Color Muted = new Color(138, 151, 168);
    public static readonly Color Accent = new Color(240, 216, 74);     // Execute!, shortcut letters
    public static readonly Color MenuSelect = new Color(184, 74, 18);  // main-menu highlight
    public static readonly Color MenuCard = new Color(16, 19, 25) * 0.92f;   // premultiplied

    // Team colours, the same as the map art (art-src/make_art.py FACTIONS)
    public static readonly Color Amber = new Color(240, 222, 40);
    public static readonly Color Ocher = new Color(245, 140, 30);
    public static readonly Color Magenta = new Color(226, 60, 226);
    public static readonly Color Cyan = new Color(40, 205, 240);

    public const string MainMenuStyle = "mainmenu";

    static FontSystem? heading;   // Rajdhani Bold
    static FontSystem? headingSemi; // Rajdhani SemiBold
    static FontSystem? body;      // Barlow Regular
    static FontSystem? bodySemi;  // Barlow SemiBold
    static bool applied;

    public static SpriteFontBase? Heading(int size) => heading?.GetFont(size);
    public static SpriteFontBase? HeadingSemi(int size) => headingSemi?.GetFont(size);
    public static SpriteFontBase? Body(int size) => body?.GetFont(size);
    public static SpriteFontBase? BodySemi(int size) => bodySemi?.GetFont(size);

    static FontSystem? load(string file)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Content", "fonts", file);
        if (!File.Exists(path))
        {
            Globals.Log("Theme: font not found, keeping the default font: " + path);
            return null;
        }
        var fs = new FontSystem();
        fs.AddFont(File.ReadAllBytes(path));
        // Fallback for characters the new fonts lack (the arrows on build-direction and treaty
        // buttons): Inter, the font Myra drew the whole UI with before, built into Myra itself.
        byte[]? fallback = myraFont();
        if (fallback != null)
            fs.AddFont(fallback);
        return fs;
    }

    static byte[]? myraFontBytes;

    static byte[]? myraFont()
    {
        if (myraFontBytes != null)
            return myraFontBytes;
        using Stream? stream = typeof(Stylesheet).Assembly.GetManifestResourceStream("Myra.Resources.Inter-Regular.ttf");
        if (stream == null)
        {
            Globals.Log("Theme: Myra's built-in font not found; arrows may not show.");
            return null;
        }
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        myraFontBytes = memory.ToArray();
        return myraFontBytes;
    }

    static LabelStyle label(LabelStyle? from, SpriteFontBase? font, Color color)
    {
        var style = from != null ? new LabelStyle(from) : new LabelStyle();
        if (font != null)
            style.Font = font;
        style.TextColor = color;
        return style;
    }

    public static void Apply()
    {
        if (applied)
            return;
        applied = true;
        try
        {
            heading = load("Rajdhani-Bold.ttf");
            headingSemi = load("Rajdhani-SemiBold.ttf");
            body = load("Barlow-Regular.ttf");
            bodySemi = load("Barlow-SemiBold.ttf");

            Stylesheet ss = Stylesheet.Current;

            // Plain text everywhere (labels, details panel, windows, forms)
            ss.LabelStyle = label(ss.LabelStyle, Body(16), Text);
            if (ss.TextBoxStyle != null && Body(16) != null)
            {
                ss.TextBoxStyle.Font = Body(16);
                ss.TextBoxStyle.TextColor = Text;
            }
            if (ss.ButtonStyle?.LabelStyle != null)
                ss.ButtonStyle.LabelStyle = label(ss.ButtonStyle.LabelStyle, BodySemi(16), Text);
            if (ss.ComboBoxStyle?.LabelStyle != null)
                ss.ComboBoxStyle.LabelStyle = label(ss.ComboBoxStyle.LabelStyle, Body(16), Text);
            if (ss.ListBoxStyle?.ListItemStyle?.LabelStyle != null)
                ss.ListBoxStyle.ListItemStyle.LabelStyle = label(ss.ListBoxStyle.ListItemStyle.LabelStyle, Body(16), Text);
            if (ss.WindowStyle != null)
            {
                if (ss.WindowStyle.TitleStyle != null)
                    ss.WindowStyle.TitleStyle = label(ss.WindowStyle.TitleStyle, Heading(18), Text);
                ss.WindowStyle.Background = new SolidBrush(Panel);
                ss.WindowStyle.Border = new SolidBrush(LineStrong);
            }

            // In-game menu bar (Execute!, Destinations, ...)
            MenuStyle bar = ss.HorizontalMenuStyle;
            bar.Background = new SolidBrush(Bar);
            bar.LabelStyle = label(bar.LabelStyle, BodySemi(16), TextSoft);
            bar.SpecialCharColor = Accent;
            bar.SelectionHoverBackground = new SolidBrush(Line);
            bar.SelectionBackground = new SolidBrush(LineStrong);

            // Drop-downs and context menus
            MenuStyle drop = ss.VerticalMenuStyle;
            drop.Background = new SolidBrush(Panel);
            drop.Border = new SolidBrush(LineStrong);
            drop.BorderThickness = new Thickness(1);
            drop.LabelStyle = label(drop.LabelStyle, Body(16), Text);
            drop.SpecialCharColor = Accent;
            drop.SelectionHoverBackground = new SolidBrush(Line);
            drop.SelectionBackground = new SolidBrush(LineStrong);

            // The big menu on the title screens (Play Game, Join Game, Quit, ...)
            var main = new MenuStyle(drop);
            main.Background = new SolidBrush(MenuCard);
            main.Border = new SolidBrush(LineStrong);
            main.BorderThickness = new Thickness(1);
            main.Padding = new Thickness(14, 14, 14, 14);
            main.MinWidth = 360;
            main.LabelStyle = label(drop.LabelStyle, Heading(26), Text);
            // each row reads as its own button: faint fill, outline, gap between rows
            main.LabelStyle.Padding = new Thickness(18, 10, 18, 8);
            main.LabelStyle.Margin = new Thickness(0, 5, 0, 5);
            main.LabelStyle.Background = new SolidBrush(Color.White * 0.06f);   // premultiplied: faint white
            main.LabelStyle.Border = new SolidBrush(new Color(96, 106, 122));
            main.LabelStyle.BorderThickness = new Thickness(1);
            main.LabelStyle.MinWidth = 330;   // every button the same width
            main.SpecialCharColor = Accent;
            main.SelectionHoverBackground = new SolidBrush(MenuSelect);
            main.SelectionBackground = new SolidBrush(MenuSelect);
            ss.VerticalMenuStyles[MainMenuStyle] = main;
        }
        catch (Exception ex)
        {
            // A theme problem must never stop the game: fall back to Myra's default look.
            Globals.Log("Theme.Apply(): " + ex);
        }
    }
}
