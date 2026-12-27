using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;
using PrismUI.WinForms.Theme.ColorEngine;

namespace PrismUI.WinForms.Controls;

/// <summary>
/// Custom Material 3 Window with DPI-aware title bar, drag-to-move, resize, and live theme support.
/// </summary>
public class PrismForm : Form, IPrismThemed
{
    private const int LogicalTitleBarHeight = 46;
    private readonly Panel _titleBar;
    private readonly Label _titleLabel;
    private readonly PrismIconButton _themeToggleBtn;
    private readonly PrismIconButton _minBtn;
    private readonly PrismIconButton _maxBtn;
    private readonly PrismIconButton _closeBtn;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;

    protected ColorScheme Scheme => ThemeManager.Current;
    protected int S(int logicalPx) => PrismDpi.Scale(this, logicalPx);
    protected float Sf(float logicalPx) => PrismDpi.ScaleF(this, logicalPx);

    public PrismForm()
    {
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96f, 96f);
        FormBorderStyle = FormBorderStyle.None;
        DoubleBuffered = true;
        MinimumSize = PrismDpi.ScaleSize(this, 820, 560);
        Padding = new Padding(1);

        _titleBar = new Panel
        {
            Height = S(LogicalTitleBarHeight),
            Dock = DockStyle.Top,
            BackColor = Scheme.SurfaceContainerLow
        };
        _titleBar.Paint += (_, e) =>
        {
            using var pen = new Pen(Scheme.OutlineVariant, 1f);
            e.Graphics.DrawLine(pen, 0, _titleBar.Height - 1, _titleBar.Width, _titleBar.Height - 1);
        };

        _titleLabel = new Label
        {
            Text = Text,
            Font = PrismTypography.GetFont(TextScale.Headline),
            AutoSize = true,
            BackColor = Color.Transparent
        };

        _themeToggleBtn = new PrismIconButton
        {
            Glyph = Scheme.IsDark ? PrismGlyph.Sun : PrismGlyph.Moon,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _themeToggleBtn.Click += (_, _) => ThemeManager.ToggleBrightness();

        _minBtn = new PrismIconButton
        {
            Glyph = PrismGlyph.Minimize,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _minBtn.Click += (_, _) => WindowState = FormWindowState.Minimized;

        _maxBtn = new PrismIconButton
        {
            Glyph = PrismGlyph.Maximize,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _maxBtn.Click += (_, _) => ToggleMaximize();

        _closeBtn = new PrismIconButton
        {
            Glyph = PrismGlyph.Close,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _closeBtn.Click += (_, _) => Close();

        _titleBar.Controls.Add(_titleLabel);
        _titleBar.Controls.Add(_themeToggleBtn);
        _titleBar.Controls.Add(_minBtn);
        _titleBar.Controls.Add(_maxBtn);
        _titleBar.Controls.Add(_closeBtn);

        _titleBar.MouseDown += OnTitleBarMouseDown;
        _titleLabel.MouseDown += OnTitleBarMouseDown;
        _titleBar.DoubleClick += (_, _) => ToggleMaximize();

        Controls.Add(_titleBar);

        ThemeManager.ThemeChanged += OnGlobalThemeChanged;
        ApplyTheme(ThemeManager.Current);
        LayoutTitleBar();
    }

    private void ToggleMaximize()
    {
        WindowState = WindowState == FormWindowState.Maximized
            ? FormWindowState.Normal
            : FormWindowState.Maximized;
        _maxBtn.Glyph = WindowState == FormWindowState.Maximized
            ? PrismGlyph.Restore
            : PrismGlyph.Maximize;
    }

    private void OnTitleBarMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && e.Clicks == 1)
        {
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (_titleBar != null && e.Control != _titleBar)
        {
            _titleBar.SendToBack();
        }
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        if (_titleLabel != null)
        {
            _titleLabel.Text = Text;
            LayoutTitleBar();
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutTitleBar();
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        MinimumSize = PrismDpi.ScaleSize(this, 820, 560);
        LayoutTitleBar();
    }

    private void LayoutTitleBar()
    {
        if (_closeBtn == null || _titleBar == null) return;
        int barH = S(LogicalTitleBarHeight);
        _titleBar.Height = barH;

        int btnSize = S(34);
        int gap = S(4);
        int rightPad = S(8);
        int y = (barH - btnSize) / 2;

        _closeBtn.Size = new Size(btnSize, btnSize);
        _maxBtn.Size = new Size(btnSize, btnSize);
        _minBtn.Size = new Size(btnSize, btnSize);
        _themeToggleBtn.Size = new Size(btnSize, btnSize);

        int x = _titleBar.ClientSize.Width - rightPad - btnSize;
        _closeBtn.Location = new Point(x, y);
        x -= btnSize + gap;
        _maxBtn.Location = new Point(x, y);
        x -= btnSize + gap;
        _minBtn.Location = new Point(x, y);
        x -= btnSize + S(12);
        _themeToggleBtn.Location = new Point(x, y);

        _titleLabel.Location = new Point(S(16), (barH - _titleLabel.PreferredHeight) / 2);
    }

    private void OnGlobalThemeChanged(object? sender, ColorScheme scheme)
    {
        if (!IsDisposed) ApplyTheme(scheme);
    }

    public virtual void ApplyTheme(ColorScheme scheme)
    {
        BackColor = scheme.Surface;
        ForeColor = scheme.OnSurface;
        _titleBar.BackColor = scheme.SurfaceContainerLow;
        _titleLabel.ForeColor = scheme.OnSurface;
        _themeToggleBtn.Glyph = scheme.IsDark ? PrismGlyph.Sun : PrismGlyph.Moon;
        _titleBar.Invalidate();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Scheme.OutlineVariant, 1f);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }

    protected override void WndProc(ref Message m)
    {
        const int WM_NCHITTEST = 0x84;
        const int HTBOTTOMRIGHT = 17;
        const int HTBOTTOM = 15;
        const int HTRIGHT = 11;

        if (m.Msg == WM_NCHITTEST && WindowState == FormWindowState.Normal)
        {
            Point pos = PointToClient(Cursor.Position);
            int grip = S(8);
            if (pos.X >= Width - grip && pos.Y >= Height - grip)
            {
                m.Result = (IntPtr)HTBOTTOMRIGHT;
                return;
            }
            if (pos.X >= Width - grip)
            {
                m.Result = (IntPtr)HTRIGHT;
                return;
            }
            if (pos.Y >= Height - grip)
            {
                m.Result = (IntPtr)HTBOTTOM;
                return;
            }
        }
        base.WndProc(ref m);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ThemeManager.ThemeChanged -= OnGlobalThemeChanged;
        }
        base.Dispose(disposing);
    }
}
