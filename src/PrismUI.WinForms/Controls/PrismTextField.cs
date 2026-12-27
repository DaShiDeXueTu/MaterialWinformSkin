using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;
using PrismUI.WinForms.Theme.ColorEngine;

namespace PrismUI.WinForms.Controls;

public enum TextFieldVariant
{
    Outlined,
    Filled
}

public class PrismTextField : PrismContainerControlBase
{
    private readonly TextBox _textBox;
    private TextFieldVariant _variant = TextFieldVariant.Outlined;
    private string _label = string.Empty;
    private string _placeholder = "Enter text...";
    private string _helperText = string.Empty;
    private string _errorText = string.Empty;
    private PrismGlyph _leadingGlyph = PrismGlyph.None;
    private bool _isPassword;
    private bool _passwordVisible;
    private bool _focused;

    [DefaultValue(TextFieldVariant.Outlined)]
    public TextFieldVariant Variant
    {
        get => _variant;
        set { _variant = value; ApplyTheme(Scheme); Invalidate(); }
    }

    [DefaultValue("")]
    public string Label
    {
        get => _label;
        set { _label = value ?? string.Empty; LayoutInnerTextBox(); Invalidate(); }
    }

    [DefaultValue("Enter text...")]
    public string Placeholder
    {
        get => _placeholder;
        set { _placeholder = value ?? string.Empty; _textBox.PlaceholderText = _placeholder; Invalidate(); }
    }

    [DefaultValue("")]
    public string HelperText
    {
        get => _helperText;
        set { _helperText = value ?? string.Empty; LayoutInnerTextBox(); Invalidate(); }
    }

    [DefaultValue("")]
    public string ErrorText
    {
        get => _errorText;
        set { _errorText = value ?? string.Empty; LayoutInnerTextBox(); Invalidate(); }
    }

    [DefaultValue(PrismGlyph.None)]
    public PrismGlyph LeadingGlyph
    {
        get => _leadingGlyph;
        set { _leadingGlyph = value; LayoutInnerTextBox(); Invalidate(); }
    }

    [DefaultValue(false)]
    public bool IsPassword
    {
        get => _isPassword;
        set
        {
            _isPassword = value;
            UpdatePasswordChar();
            LayoutInnerTextBox();
            Invalidate();
        }
    }

    [DefaultValue("")]
    [AllowNull]
    public override string Text
    {
        get => _textBox.Text;
        set => _textBox.Text = value ?? string.Empty;
    }

    public new event EventHandler? TextChanged;

    public PrismTextField()
    {
        Font = PrismTypography.GetFont(TextScale.Body);

        _textBox = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = Font,
            PlaceholderText = _placeholder
        };

        _textBox.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        _textBox.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        _textBox.TextChanged += (_, e) => TextChanged?.Invoke(this, e);
        _textBox.MouseDown += (_, _) => { _focused = true; Invalidate(); };

        Controls.Add(_textBox);
        Size = PrismDpi.ScaleSize(this, 260, 74);
        ApplyTheme(ThemeManager.Current);
        LayoutInnerTextBox();
    }

    protected override void OnDpiScaleChanged()
    {
        LayoutInnerTextBox();
    }

    private void UpdatePasswordChar()
    {
        _textBox.UseSystemPasswordChar = _isPassword && !_passwordVisible;
    }

    public override void ApplyTheme(ColorScheme scheme)
    {
        Color boxBg = _variant == TextFieldVariant.Filled
            ? scheme.SurfaceContainerHighest
            : scheme.SurfaceContainerLowest;
        if (_textBox != null)
        {
            _textBox.BackColor = boxBg;
            _textBox.ForeColor = scheme.OnSurface;
        }
        base.ApplyTheme(scheme);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutInnerTextBox();
    }

    private RectangleF GetBoxRect()
    {
        bool hasLabel = !string.IsNullOrEmpty(_label);
        bool hasBottomText = !string.IsNullOrEmpty(_errorText) || !string.IsNullOrEmpty(_helperText);
        float boxTop = hasLabel ? Sf(10f) : Sf(2f);
        float bottomReserve = hasBottomText ? Sf(20f) : Sf(2f);
        float boxH = Math.Max(Sf(38f), Height - boxTop - bottomReserve);
        return new RectangleF(Sf(1f), boxTop, Width - Sf(2f) - 1f, boxH);
    }

    private void LayoutInnerTextBox()
    {
        if (_textBox == null) return;
        var boxRect = GetBoxRect();
        int leftPad = _leadingGlyph != PrismGlyph.None ? S(42) : S(14);
        int rightPad = _isPassword ? S(40) : S(14);
        int w = Math.Max(S(40), Width - leftPad - rightPad);
        int textH = _textBox.PreferredHeight;
        int y = (int)Math.Round(boxRect.Y + (boxRect.Height - textH) / 2f);

        _textBox.Location = new Point(leftPad, Math.Max(2, y));
        _textBox.Width = w;
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (_isPassword && e.X >= Width - S(38))
        {
            _passwordVisible = !_passwordVisible;
            UpdatePasswordChar();
            Invalidate();
            return;
        }
        _textBox.Focus();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        Color parentBg = Parent?.BackColor ?? Scheme.Surface;
        if (parentBg == Color.Transparent) parentBg = Scheme.Surface;
        g.Clear(parentBg);

        bool hasError = !string.IsNullOrEmpty(_errorText);
        bool hasLabel = !string.IsNullOrEmpty(_label);
        bool hasBottomText = hasError || !string.IsNullOrEmpty(_helperText);

        var boxRect = GetBoxRect();

        Color boxBg = _variant == TextFieldVariant.Filled
            ? Scheme.SurfaceContainerHighest
            : Scheme.SurfaceContainerLowest;

        if (_textBox.BackColor != boxBg)
            _textBox.BackColor = boxBg;

        using var path = PrismGraphics.CreateRoundedRectPath(boxRect, Sf(AppCorner.Md));
        using (var bgBrush = new SolidBrush(boxBg))
        {
            g.FillPath(bgBrush, path);
        }

        Color borderColor = hasError
            ? Scheme.Error
            : _focused
                ? Scheme.Primary
                : Scheme.OutlineVariant;

        float borderWidth = (_focused || hasError) ? Math.Max(1.5f, Sf(1.8f)) : Math.Max(1f, Sf(1.1f));
        using (var pen = new Pen(borderColor, borderWidth))
        {
            g.DrawPath(pen, path);
        }

        if (hasLabel)
        {
            using var labelFont = PrismTypography.GetFont(TextScale.Caption1, emphasized: _focused || hasError);
            var sz = PrismGraphics.MeasureTextCrisp(g, _label, labelFont);
            var pillRect = new RectangleF(Sf(12f), boxRect.Y - sz.Height / 2f, sz.Width + Sf(8f), sz.Height);
            using var pillBrush = new SolidBrush(parentBg);
            g.FillRectangle(pillBrush, pillRect);
            PrismGraphics.DrawTextCrisp(g, _label, labelFont, new PointF(Sf(16f), pillRect.Y),
                hasError ? Scheme.Error : _focused ? Scheme.Primary : Scheme.OnSurfaceVariant);
        }

        if (_leadingGlyph != PrismGlyph.None)
        {
            float iconSize = Sf(18f);
            Color iconColor = hasError ? Scheme.Error : _focused ? Scheme.Primary : Scheme.OnSurfaceVariant;
            PrismGlyphPainter.Draw(g, _leadingGlyph,
                new RectangleF(Sf(13f), boxRect.Y + (boxRect.Height - iconSize) / 2f, iconSize, iconSize),
                iconColor, Math.Max(1.4f, Sf(1.8f)));
        }

        if (_isPassword)
        {
            float iconSize = Sf(18f);
            PrismGlyphPainter.Draw(
                g,
                _passwordVisible ? PrismGlyph.EyeOff : PrismGlyph.Eye,
                new RectangleF(boxRect.Right - iconSize - Sf(12f), boxRect.Y + (boxRect.Height - iconSize) / 2f, iconSize, iconSize),
                Scheme.OnSurfaceVariant,
                Math.Max(1.4f, Sf(1.7f)));
        }

        if (hasBottomText)
        {
            string msg = hasError ? _errorText : _helperText;
            using var msgFont = PrismTypography.GetFont(TextScale.Caption1);
            PrismGraphics.DrawTextCrisp(g, msg, msgFont, new PointF(Sf(12f), boxRect.Bottom + Sf(3f)),
                hasError ? Scheme.Error : Scheme.OnSurfaceVariant);
        }
    }
}

public class PrismSearchField : PrismTextField
{
    public PrismSearchField()
    {
        LeadingGlyph = PrismGlyph.Search;
        Placeholder = "Search components, colors, settings...";
        Size = PrismDpi.ScaleSize(this, 320, 44);
    }
}
