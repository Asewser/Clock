using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ClockApp.Controls;

public class SegmentDisplay : GraphicsView, IDrawable
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(SegmentDisplay), "",
        propertyChanged: (b, _, _) => ((SegmentDisplay)b).Invalidate());

    public static readonly BindableProperty DigitColorProperty = BindableProperty.Create(
        nameof(DigitColor), typeof(Color), typeof(SegmentDisplay), Colors.Cyan,
        propertyChanged: (b, _, _) => ((SegmentDisplay)b).Invalidate());

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public Color DigitColor
    {
        get => (Color)GetValue(DigitColorProperty);
        set => SetValue(DigitColorProperty, value);
    }

    private static readonly string[] Digits =
    {
        "abcdef", "bc", "abdeg", "abcdg", "bcfg",
        "acdfg", "acdefg", "abc", "abcdefg", "abcdfg"
    };

    private const float DigitW = 1f;
    private const float ColonW = 0.4f;
    private const float GapW = 0.3f;
    private const float AspectH = 1.8f;

    public SegmentDisplay()
    {
        Drawable = this;
    }

    private static float WidthOf(char ch) => char.IsDigit(ch) ? DigitW : ColonW;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var text = Text ?? "";
        if (text.Length == 0) return;

        float units = GapW * (text.Length - 1);
        foreach (var ch in text) units += WidthOf(ch);

        float w = Math.Min(dirtyRect.Width * 0.95f / units, dirtyRect.Height * 0.9f / AspectH);
        float h = w * AspectH;
        float t = w * 0.18f;

        float x = dirtyRect.X + (dirtyRect.Width - units * w) / 2;
        float y = dirtyRect.Y + (dirtyRect.Height - h) / 2;

        foreach (var ch in text)
        {
            float cw = WidthOf(ch) * w;

            if (char.IsDigit(ch)) DrawDigit(canvas, ch - '0', x, y, w, h, t);
            else if (ch == ':') DrawColon(canvas, x + cw / 2, y, h, t);
            else if (ch == '.') DrawDot(canvas, x + cw / 2, y, h, t);

            x += cw + GapW * w;
        }
    }

    private void DrawDigit(ICanvas c, int d, float x, float y, float w, float h, float t)
    {
        float g = t * 0.25f;
        float hLen = w - t - 2 * g;
        float vLen = h / 2 - t - 2 * g;
        float r = t / 2;
        string on = Digits[d];

        void Seg(char name, float sx, float sy, float sw, float sh)
        {
            c.FillColor = on.Contains(name) ? DigitColor : DigitColor.WithAlpha(0.1f);
            c.FillRoundedRectangle(sx, sy, sw, sh, r);
        }

        Seg('a', x + t / 2 + g, y, hLen, t);
        Seg('g', x + t / 2 + g, y + h / 2 - t / 2, hLen, t);
        Seg('d', x + t / 2 + g, y + h - t, hLen, t);
        Seg('f', x, y + t / 2 + g, t, vLen);
        Seg('b', x + w - t, y + t / 2 + g, t, vLen);
        Seg('e', x, y + h / 2 + t / 2 + g, t, vLen);
        Seg('c', x + w - t, y + h / 2 + t / 2 + g, t, vLen);
    }

    private void DrawColon(ICanvas c, float cx, float y, float h, float t)
    {
        c.FillColor = DigitColor;
        c.FillCircle(cx, y + h * 0.32f, t * 0.6f);
        c.FillCircle(cx, y + h * 0.68f, t * 0.6f);
    }

    private void DrawDot(ICanvas c, float cx, float y, float h, float t)
    {
        c.FillColor = DigitColor;
        c.FillCircle(cx, y + h - t * 0.6f, t * 0.6f);
    }
}
