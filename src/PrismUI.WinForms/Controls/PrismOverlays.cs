using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;
using Timer = System.Windows.Forms.Timer;

namespace PrismUI.WinForms.Controls;

public enum BannerSeverity
{
    Info,
    Success,
    Warning,
    Error
}

public class PrismBanner : PrismControlBase
{
    private BannerSeverity _severity = BannerSeverity.Info;
    private string _title = "Information";
    private string _message = "Dynamic Material 3 color roles adapt automatically to your seed color.";

    [DefaultValue(BannerSeverity.Info)]
    public BannerSeverity Severity
    {
        get => _severity;
        set { _severity = value; Invalidate(); }
    }

    [DefaultValue("Information")]
    public string Title
    {
        get => _title;
        set { _title = value ?? string.Empty; Invalidate(); }
    }

    [DefaultValue("Dynamic Material 3 color roles adapt automatically to your seed color.")]
    public string Message
    {
        get => _message;
        set { _message = value ?? string.Empty; Invalidate(); }
    }

    public PrismBanner()
    {
        Size = PrismDpi.ScaleSize(this, 480, 68);
    }

    protected override void OnDpiScaleChanged()
    {
        Height = S(68);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        (Color bg, Color accent, PrismGlyph glyph) = _severity switch
        {
            BannerSeverity.Success => (Scheme.SuccessContainer, Scheme.Success, PrismGlyph.Success),
            BannerSeverity.Warning => (Scheme.WarningContainer, Scheme.Warning, PrismGlyph.Warning),
            BannerSeverity.Error => (Scheme.ErrorContainer, Scheme.Error, PrismGlyph.Error),
            _ => (Scheme.PrimaryContainer, Scheme.Primary, PrismGlyph.Info)
        };

        var rect = new RectangleF(1, 1, Width - 3, Height - 3);
        using var path = PrismGraphics.CreateRoundedRectPath(rect, Sf(AppCorner.Md));
        using (var brush = new SolidBrush(bg))
        {
            g.FillPath(brush, path);
        }

        float iconSize = Sf(20f);
        float iconX = Sf(18f);
        PrismGlyphPainter.Draw(g, glyph, new RectangleF(iconX, (Height - iconSize) / 2f, iconSize, iconSize), accent, Math.Max(1.5f, Sf(1.9f)));

        using var tFont = PrismTypography.GetFont(TextScale.Headline);
        using var mFont = PrismTypography.GetFont(TextScale.Footnote);

        var tSz = PrismGraphics.MeasureTextCrisp(g, _title, tFont);
        var mSz = PrismGraphics.MeasureTextCrisp(g, _message, mFont);
        float gap = Sf(3f);
        float totalH = tSz.Height + mSz.Height + gap;
        float ty = (Height - totalH) / 2f;
        float textX = iconX + iconSize + Sf(14f);

        PrismGraphics.DrawTextCrisp(g, _title, tFont, new PointF(textX, ty), Scheme.OnSurface);
        PrismGraphics.DrawTextCrisp(g, _message, mFont, new PointF(textX, ty + tSz.Height + gap), Scheme.OnSurfaceVariant);
    }
}

public static class PrismSnackbar
{
    public static void Show(Form owner, string message, string? actionText = null, Action? onAction = null, int durationMs = 3000)
    {
        var scheme = ThemeManager.Current;
        int h = PrismDpi.Scale(owner, 48);
        int maxW = PrismDpi.Scale(owner, 460);
        int minW = PrismDpi.Scale(owner, 280);
        int w = Math.Min(maxW, Math.Max(minW, owner.ClientSize.Width - PrismDpi.Scale(owner, 64)));

        var toast = new Panel
        {
            Height = h,
            Width = w,
            BackColor = scheme.InverseSurface,
            Visible = false
        };

        toast.Paint += (_, e) =>
        {
            var g = e.Graphics;
            PrismGraphics.ConfigureHighQuality(g);
            var rect = new RectangleF(0, 0, toast.Width - 1, toast.Height - 1);
            using var path = PrismGraphics.CreateRoundedRectPath(rect, PrismDpi.ScaleF(owner, AppCorner.Md));
            using var bg = new SolidBrush(scheme.InverseSurface);
            g.FillPath(bg, path);

            using var font = PrismTypography.GetFont(TextScale.Callout);
            using var fg = new SolidBrush(scheme.OnInverseSurface);
            var sz = g.MeasureString(message, font, new PointF(0, 0), StringFormat.GenericTypographic);
            g.DrawString(message, font, fg,
                new PointF(PrismDpi.ScaleF(owner, 18f), (toast.Height - sz.Height) / 2f),
                StringFormat.GenericTypographic);
        };

        if (!string.IsNullOrEmpty(actionText))
        {
            var btn = new Label
            {
                Text = actionText,
                AutoSize = true,
                ForeColor = scheme.InversePrimary,
                BackColor = Color.Transparent,
                Font = PrismTypography.GetFont(TextScale.Callout, emphasized: true),
                Cursor = Cursors.Hand
            };
            btn.Location = new Point(toast.Width - btn.PreferredWidth - PrismDpi.Scale(owner, 18), (toast.Height - btn.PreferredHeight) / 2);
            btn.Click += (_, _) =>
            {
                onAction?.Invoke();
                toast.Dispose();
            };
            toast.Controls.Add(btn);
        }

        toast.Location = new Point((owner.ClientSize.Width - toast.Width) / 2, owner.ClientSize.Height - toast.Height - PrismDpi.Scale(owner, 24));
        toast.Anchor = AnchorStyles.Bottom;
        owner.Controls.Add(toast);
        toast.BringToFront();
        toast.Visible = true;

        var timer = new Timer { Interval = durationMs };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            timer.Dispose();
            if (!toast.IsDisposed) toast.Dispose();
        };
        timer.Start();
    }
}

public sealed class PrismDialog : Form
{
    public PrismDialog(
        string title,
        string message,
        string confirmText = "Confirm",
        string? cancelText = "Cancel",
        PrismGlyph glyph = PrismGlyph.Sparkles)
    {
        var scheme = ThemeManager.Current;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96f, 96f);
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        BackColor = scheme.SurfaceContainerHigh;
        DoubleBuffered = true;

        int pad = PrismDpi.Scale(this, 24);
        int w = PrismDpi.Scale(this, 420);
        int h = PrismDpi.Scale(this, 244);
        Size = new Size(w, h);

        int iconBoxSize = PrismDpi.Scale(this, 40);
        var iconBox = new Panel { Size = new Size(iconBoxSize, iconBoxSize), Location = new Point(pad, PrismDpi.Scale(this, 22)), BackColor = Color.Transparent };
        iconBox.Paint += (_, e) =>
        {
            PrismGraphics.ConfigureHighQuality(e.Graphics);
            float inset = PrismDpi.ScaleF(this, 6f);
            PrismGlyphPainter.Draw(e.Graphics, glyph,
                new RectangleF(inset, inset, iconBox.Width - inset * 2f, iconBox.Height - inset * 2f),
                scheme.Primary, Math.Max(1.6f, PrismDpi.ScaleF(this, 2.0f)));
        };

        var titleLabel = new Label
        {
            Text = title,
            Font = PrismTypography.GetFont(TextScale.Title2),
            ForeColor = scheme.OnSurface,
            Location = new Point(pad, PrismDpi.Scale(this, 70)),
            Size = new Size(w - pad * 2, PrismDpi.Scale(this, 32)),
            BackColor = Color.Transparent
        };

        var bodyLabel = new Label
        {
            Text = message,
            Font = PrismTypography.GetFont(TextScale.Callout),
            ForeColor = scheme.OnSurfaceVariant,
            Location = new Point(pad, PrismDpi.Scale(this, 108)),
            Size = new Size(w - pad * 2, PrismDpi.Scale(this, 60)),
            BackColor = Color.Transparent
        };

        var confirmBtn = new PrismButton
        {
            Text = confirmText,
            Variant = PrismButtonVariant.Filled
        };
        confirmBtn.SizeToFit(104);
        confirmBtn.Location = new Point(w - pad - confirmBtn.Width, h - pad - confirmBtn.Height);
        confirmBtn.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };

        Controls.Add(iconBox);
        Controls.Add(titleLabel);
        Controls.Add(bodyLabel);
        Controls.Add(confirmBtn);

        if (!string.IsNullOrEmpty(cancelText))
        {
            var cancelBtn = new PrismButton
            {
                Text = cancelText,
                Variant = PrismButtonVariant.Text
            };
            cancelBtn.SizeToFit(92);
            cancelBtn.Location = new Point(confirmBtn.Left - cancelBtn.Width - PrismDpi.Scale(this, 10), confirmBtn.Top);
            cancelBtn.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancelBtn);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);
        var scheme = ThemeManager.Current;
        var rect = new RectangleF(0, 0, Width - 1, Height - 1);
        using var path = PrismGraphics.CreateRoundedRectPath(rect, PrismDpi.ScaleF(this, AppCorner.Xxl));
        Region = new Region(path);
        using var pen = new Pen(scheme.OutlineVariant, Math.Max(1f, PrismDpi.ScaleF(this, 1.2f)));
        g.DrawPath(pen, path);
    }
}
