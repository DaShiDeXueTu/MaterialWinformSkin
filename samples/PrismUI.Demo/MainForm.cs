using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Controls;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;
using PrismUI.WinForms.Theme.ColorEngine;

namespace PrismUI.Demo;

public sealed class MainForm : PrismForm
{
    private readonly PrismNavigationSidebar _sidebar;
    private readonly Panel _contentHost;
    private readonly List<Panel> _pages = new();
    private readonly List<(Label label, bool muted)> _labelStyles = new();

    public MainForm()
    {
        Text = "PrismUI for WinForms — Material 3 Design System";
        StartPosition = FormStartPosition.CenterScreen;

        // Clamp initial window size to working area while honoring DPI
        var workArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
        int targetW = Math.Min(S(1160), (int)(workArea.Width * 0.88));
        int targetH = Math.Min(S(780), (int)(workArea.Height * 0.88));
        Size = new Size(targetW, targetH);

        _sidebar = new PrismNavigationSidebar
        {
            HeaderTitle = "Prism UI",
            HeaderSubtitle = "WinForms M3"
        };
        _sidebar.SetItems(
            new NavigationItem { Id = "theme", Label = "Theme Studio", Glyph = PrismGlyph.Palette, Badge = "4" },
            new NavigationItem { Id = "overview", Label = "Overview & Charts", Glyph = PrismGlyph.Home },
            new NavigationItem { Id = "buttons", Label = "Buttons & Selection", Glyph = PrismGlyph.Components },
            new NavigationItem { Id = "inputs", Label = "Inputs & Progress", Glyph = PrismGlyph.Sliders },
            new NavigationItem { Id = "lists", Label = "Lists & Overlays", Glyph = PrismGlyph.List, Badge = "New" }
        );
        _sidebar.SelectedIndexChanged += (_, _) => SwitchPage(_sidebar.SelectedIndex);

        _contentHost = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = PrismDpi.ScalePadding(this, 28, 22, 28, 28)
        };
        _contentHost.Resize += (_, _) => SyncPageWidths();

        Controls.Add(_contentHost);
        Controls.Add(_sidebar);

        BuildPages();
        SwitchPage(0);
        ApplyTheme(ThemeManager.Current);
        SyncPageWidths();
    }

    private void SyncPageWidths()
    {
        if (_contentHost == null || _pages.Count == 0) return;
        int avail = _contentHost.ClientSize.Width - _contentHost.Padding.Horizontal - S(16);
        int pageW = Math.Clamp(avail, S(480), S(980));
        foreach (var page in _pages)
        {
            if (page.Width != pageW)
            {
                page.Width = pageW;
                foreach (Control child in page.Controls)
                {
                    if (child is PrismCard card)
                    {
                        if (card.AutoSize)
                            card.MinimumSize = new Size(pageW, 0);
                        card.Width = pageW;
                    }
                    else if (child is TableLayoutPanel or PrismBanner or PrismListGroup)
                    {
                        child.Width = pageW;
                    }
                }
            }
        }
    }

    private void SwitchPage(int index)
    {
        for (int i = 0; i < _pages.Count; i++)
        {
            _pages[i].Visible = i == index;
        }
        _contentHost.AutoScrollPosition = Point.Empty;
        SyncPageWidths();
    }

    private void BuildPages()
    {
        _pages.Add(BuildThemeStudioPage());
        _pages.Add(BuildOverviewPage());
        _pages.Add(BuildButtonsPage());
        _pages.Add(BuildInputsPage());
        _pages.Add(BuildListsOverlaysPage());

        foreach (var page in _pages)
        {
            page.Visible = false;
            _contentHost.Controls.Add(page);
        }
    }

    private Label MakeLabel(string text, TextScale scale, bool muted = false, bool emphasized = false)
    {
        var lbl = new Label
        {
            Text = text,
            Font = PrismTypography.GetFont(scale, emphasized),
            AutoSize = true,
            UseMnemonic = false,
            BackColor = Color.Transparent,
            ForeColor = muted ? Scheme.OnSurfaceVariant : Scheme.OnSurface
        };
        _labelStyles.Add((lbl, muted));
        return lbl;
    }

    private FlowLayoutPanel CreatePageContainer(string title, string subtitle)
    {
        var page = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };

        var header = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 18)
        };

        var t = MakeLabel(title, TextScale.LargeTitle);
        t.Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 4);
        var s = MakeLabel(subtitle, TextScale.Callout, muted: true);
        s.Margin = Padding.Empty;

        header.Controls.Add(t);
        header.Controls.Add(s);
        page.Controls.Add(header);
        return page;
    }

    private PrismCard CreateSectionCard(string? title, CardVariant variant, out FlowLayoutPanel body)
    {
        var card = new PrismCard
        {
            Variant = variant,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = PrismDpi.ScalePadding(this, 22, 20, 22, 20),
            Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 16)
        };

        body = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent
        };

        if (!string.IsNullOrEmpty(title))
        {
            var lbl = MakeLabel(title, TextScale.Headline);
            lbl.Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 12);
            body.Controls.Add(lbl);
        }

        card.Controls.Add(body);
        return card;
    }

    private FlowLayoutPanel CreateHorizontalRow(int bottomGap = 12) => new()
    {
        FlowDirection = FlowDirection.LeftToRight,
        WrapContents = true,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        BackColor = Color.Transparent,
        Margin = PrismDpi.ScalePadding(this, 0, 0, 0, bottomGap)
    };

    private Panel BuildThemeStudioPage()
    {
        var page = CreatePageContainer(
            "Theme Studio",
            "Start with one seed color and choose a style. Every Material 3 role updates in real time.");

        var configCard = CreateSectionCard("Seed Color & Style", CardVariant.Elevated, out var cfgBody);

        // Seed color row
        var seedRow = CreateHorizontalRow(16);
        Color[] presets =
        {
            Color.FromArgb(0x00, 0x7A, 0xFF), // Prism iOS Blue
            Color.FromArgb(0x67, 0x50, 0xA4), // M3 Baseline Purple
            Color.FromArgb(0x10, 0xB9, 0x81), // Emerald
            Color.FromArgb(0xF4, 0x3F, 0x5E), // Rose
            Color.FromArgb(0xF5, 0x9E, 0x0B), // Amber
            Color.FromArgb(0x06, 0xB6, 0xD4)  // Cyan
        };

        int swatchSize = S(38);
        foreach (Color c in presets)
        {
            Color preset = c;
            var swatch = new Panel
            {
                Size = new Size(swatchSize, swatchSize),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Margin = PrismDpi.ScalePadding(this, 0, 1, 10, 1)
            };
            swatch.Paint += (_, e) =>
            {
                var g = e.Graphics;
                PrismGraphics.ConfigureHighQuality(g);
                bool selected = ThemeManager.Current.SeedColor.ToArgb() == preset.ToArgb();
                float pad = Sf(2f);
                var circleRect = new RectangleF(pad, pad, swatch.Width - pad * 2f - 1f, swatch.Height - pad * 2f - 1f);
                using (var fill = new SolidBrush(preset))
                {
                    g.FillEllipse(fill, circleRect);
                }
                if (selected)
                {
                    float ringInset = Sf(4.5f);
                    using var innerRing = new Pen(Color.White, Math.Max(2f, Sf(2.4f)));
                    g.DrawEllipse(innerRing,
                        circleRect.X + ringInset, circleRect.Y + ringInset,
                        circleRect.Width - ringInset * 2f, circleRect.Height - ringInset * 2f);
                }
            };
            swatch.Click += (_, _) => ThemeManager.SetSeedColor(preset);
            ThemeManager.ThemeChanged += (_, _) => swatch.Invalidate();
            seedRow.Controls.Add(swatch);
        }

        var customBtn = new PrismButton
        {
            Text = "Custom Color",
            Variant = PrismButtonVariant.Tonal,
            ButtonSize = PrismButtonSize.Small,
            Glyph = PrismGlyph.Palette,
            Margin = PrismDpi.ScalePadding(this, 6, 3, 0, 2)
        };
        customBtn.SizeToFit(132);
        customBtn.Click += (_, _) =>
        {
            using var dlg = new ColorDialog { Color = ThemeManager.Current.SeedColor, FullOpen = true };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ThemeManager.SetSeedColor(dlg.Color);
            }
        };
        seedRow.Controls.Add(customBtn);
        cfgBody.Controls.Add(seedRow);

        // Style & Dark Mode row
        var styleRow = CreateHorizontalRow(0);
        var styleSeg = new PrismSegmentedControl
        {
            Size = PrismDpi.ScaleSize(this, 440, 42),
            Margin = PrismDpi.ScalePadding(this, 0, 0, 24, 6)
        };
        styleSeg.SetItems("Vivid", "Tinted", "Soft", "Monochrome");
        styleSeg.SelectedIndexChanged += (_, _) => ThemeManager.SetStyle((ColorStyle)styleSeg.SelectedIndex);
        styleRow.Controls.Add(styleSeg);

        var darkWrap = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            BackColor = Color.Transparent,
            Margin = PrismDpi.ScalePadding(this, 0, 5, 0, 0)
        };
        var darkLbl = MakeLabel("Dark Mode", TextScale.Callout, emphasized: true);
        darkLbl.Margin = PrismDpi.ScalePadding(this, 0, 6, 10, 0);
        var darkSwitch = new PrismSwitch { Checked = Scheme.IsDark };
        darkSwitch.CheckedChanged += (_, _) =>
        {
            var next = darkSwitch.Checked ? Brightness.Dark : Brightness.Light;
            ThemeManager.SetTheme(ThemeManager.Current.SeedColor, next, ThemeManager.Current.Style);
        };
        ThemeManager.ThemeChanged += (_, s) =>
        {
            if (darkSwitch.Checked != s.IsDark) darkSwitch.Checked = s.IsDark;
        };
        darkWrap.Controls.Add(darkLbl);
        darkWrap.Controls.Add(darkSwitch);
        styleRow.Controls.Add(darkWrap);

        cfgBody.Controls.Add(styleRow);
        page.Controls.Add(configCard);

        // Live HCT Color Roles Preview Card
        var rolesCard = new PrismCard
        {
            Variant = CardVariant.Outlined,
            Height = S(280),
            Padding = PrismDpi.ScalePadding(this, 22, 18, 22, 18),
            Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 16)
        };
        var rolesTitle = MakeLabel("Generated HCT Color Roles", TextScale.Title3, emphasized: true);
        rolesTitle.Dock = DockStyle.Top;
        rolesTitle.Padding = PrismDpi.ScalePadding(this, 0, 0, 0, 12);

        var swatchGrid = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        swatchGrid.Paint += (_, e) =>
        {
            var g = e.Graphics;
            PrismGraphics.ConfigureHighQuality(g);
            var s = ThemeManager.Current;
            (string name, Color bg, Color fg)[] roles =
            {
                ("Primary", s.Primary, s.OnPrimary),
                ("PrimaryContainer", s.PrimaryContainer, s.OnPrimaryContainer),
                ("Secondary", s.Secondary, s.OnSecondary),
                ("SecondaryContainer", s.SecondaryContainer, s.OnSecondaryContainer),
                ("Tertiary", s.Tertiary, s.OnTertiary),
                ("Surface", s.Surface, s.OnSurface),
                ("SurfaceContainer", s.SurfaceContainer, s.OnSurface),
                ("SurfaceHigh", s.SurfaceContainerHigh, s.OnSurface),
                ("Error", s.Error, s.OnError),
                ("Success", s.Success, s.OnSuccess),
                ("Warning", s.Warning, s.OnWarning),
                ("InverseSurface", s.InverseSurface, s.OnInverseSurface)
            };

            int cols = 4;
            int rows = 3;
            float gap = Sf(10f);
            float w = (swatchGrid.Width - (cols - 1) * gap) / cols;
            float h = (swatchGrid.Height - (rows - 1) * gap) / rows;
            if (w <= 20 || h <= 20) return;

            using var nameFont = PrismTypography.GetFont(TextScale.Caption1, emphasized: true);
            using var hexFont = PrismTypography.GetFont(TextScale.Caption2);

            for (int i = 0; i < roles.Length; i++)
            {
                int r = i / cols;
                int c = i % cols;
                var rect = new RectangleF(c * (w + gap), r * (h + gap), w, h);
                using var path = PrismGraphics.CreateRoundedRectPath(rect, Sf(AppCorner.Md));
                using var b = new SolidBrush(roles[i].bg);
                using var pen = new Pen(s.OutlineVariant, 1f);
                g.FillPath(b, path);
                g.DrawPath(pen, path);

                var nSz = PrismGraphics.MeasureTextCrisp(g, roles[i].name, nameFont);
                string hex = $"#{roles[i].bg.R:X2}{roles[i].bg.G:X2}{roles[i].bg.B:X2}";
                var hSz = PrismGraphics.MeasureTextCrisp(g, hex, hexFont);
                float totalTextH = nSz.Height + hSz.Height + Sf(2f);
                float ty = rect.Y + (rect.Height - totalTextH) / 2f;

                PrismGraphics.DrawTextCrisp(g, roles[i].name, nameFont, new PointF(rect.X + Sf(12f), ty), roles[i].fg);
                PrismGraphics.DrawTextCrisp(g, hex, hexFont, new PointF(rect.X + Sf(12f), ty + nSz.Height + Sf(2f)), roles[i].fg);
            }
        };
        ThemeManager.ThemeChanged += (_, _) => swatchGrid.Invalidate();
        rolesCard.Controls.Add(swatchGrid);
        rolesCard.Controls.Add(rolesTitle);
        page.Controls.Add(rolesCard);

        return page;
    }

    private Panel BuildOverviewPage()
    {
        var page = CreatePageContainer(
            "Overview & Charts",
            "Elevated cards, status banners, proportion bars, and smooth line charts.");

        var banner = new PrismBanner
        {
            Height = S(68),
            Severity = BannerSeverity.Info,
            Title = "Material 3 Dynamic Engine Active",
            Message = "All surfaces, charts, and badges automatically harmonize with your chosen seed color.",
            Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 16)
        };
        page.Controls.Add(banner);

        // Responsive 2-column grid (62% chart, 38% breakdown)
        var grid = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Height = S(280),
            BackColor = Color.Transparent,
            Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 16)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        // Chart card
        var chartCard = new PrismCard
        {
            Dock = DockStyle.Fill,
            Variant = CardVariant.Elevated,
            Padding = PrismDpi.ScalePadding(this, 20, 18, 20, 16),
            Margin = PrismDpi.ScalePadding(this, 0, 0, 12, 0)
        };
        var chartHeader = CreateHorizontalRow(8);
        chartHeader.Dock = DockStyle.Top;
        var cTitle = MakeLabel("Weekly Activity", TextScale.Title3, emphasized: true);
        cTitle.Margin = PrismDpi.ScalePadding(this, 0, 2, 12, 0);
        var badge = new PrismBadge { Text = "+24.8%", Tone = PrismBadgeTone.Success };
        badge.UpdateAutoSize();
        chartHeader.Controls.Add(cTitle);
        chartHeader.Controls.Add(badge);

        var chart = new PrismLineChart { Dock = DockStyle.Fill };
        chartCard.Controls.Add(chart);
        chartCard.Controls.Add(chartHeader);
        grid.Controls.Add(chartCard, 0, 0);

        // Proportion & Metrics card
        var propCard = new PrismCard
        {
            Dock = DockStyle.Fill,
            Variant = CardVariant.Filled,
            Padding = PrismDpi.ScalePadding(this, 20, 18, 20, 16),
            Margin = PrismDpi.ScalePadding(this, 6, 0, 0, 0)
        };
        var propStack = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };
        var pTitle = MakeLabel("Storage Breakdown", TextScale.Title3, emphasized: true);
        pTitle.Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 14);

        var propBar = new PrismProportionBar
        {
            Width = S(260),
            Height = S(64),
            Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 14)
        };
        propBar.SetSegments(
            new ProportionSegment { Label = "UI", Value = 48 },
            new ProportionSegment { Label = "Assets", Value = 32 },
            new ProportionSegment { Label = "Cache", Value = 20 }
        );
        propCard.Resize += (_, _) => propBar.Width = Math.Max(S(140), propCard.ClientSize.Width - propCard.Padding.Horizontal - S(8));

        var tagsRow = CreateHorizontalRow(0);
        var tag1 = new PrismBadge { Text = "HCT Ready", Tone = PrismBadgeTone.Primary, Margin = PrismDpi.ScalePadding(this, 0, 0, 8, 8) };
        var tag2 = new PrismBadge { Text = "60 FPS", Tone = PrismBadgeTone.Warning, Margin = PrismDpi.ScalePadding(this, 0, 0, 8, 8) };
        var tag3 = new PrismBadge { Text = "PerMonitorV2", Tone = PrismBadgeTone.Neutral, Margin = PrismDpi.ScalePadding(this, 0, 0, 8, 8) };
        tag1.UpdateAutoSize();
        tag2.UpdateAutoSize();
        tag3.UpdateAutoSize();
        tagsRow.Controls.Add(tag1);
        tagsRow.Controls.Add(tag2);
        tagsRow.Controls.Add(tag3);

        propStack.Controls.Add(pTitle);
        propStack.Controls.Add(propBar);
        propStack.Controls.Add(tagsRow);
        propCard.Controls.Add(propStack);
        grid.Controls.Add(propCard, 1, 0);

        page.Controls.Add(grid);
        return page;
    }

    private Panel BuildButtonsPage()
    {
        var page = CreatePageContainer(
            "Buttons & Selection",
            "Animated ink ripples, icon buttons, segmented controls, chips, switches, and radios.");

        var btnCard = CreateSectionCard("Button Variants & Sizes", CardVariant.Filled, out var btnBody);

        var variantRow = CreateHorizontalRow(14);
        var variants = new[]
        {
            ("Filled", PrismButtonVariant.Filled, PrismGlyph.Sparkles),
            ("Tonal", PrismButtonVariant.Tonal, PrismGlyph.Palette),
            ("Outlined", PrismButtonVariant.Outlined, PrismGlyph.Settings),
            ("Elevated", PrismButtonVariant.Elevated, PrismGlyph.Add),
            ("Text", PrismButtonVariant.Text, PrismGlyph.ChevronRight)
        };

        foreach (var (txt, v, g) in variants)
        {
            var b = new PrismButton
            {
                Text = txt,
                Variant = v,
                Glyph = g,
                Margin = PrismDpi.ScalePadding(this, 0, 0, 10, 8)
            };
            b.SizeToFit(108);
            b.Click += (_, _) => PrismSnackbar.Show(this, $"Clicked {txt} button");
            variantRow.Controls.Add(b);
        }
        btnBody.Controls.Add(variantRow);

        var secondRow = CreateHorizontalRow(0);
        var iconTypes = new[] { IconButtonVariant.Standard, IconButtonVariant.Filled, IconButtonVariant.Tonal, IconButtonVariant.Outlined };
        for (int i = 0; i < iconTypes.Length; i++)
        {
            var ib = new PrismIconButton
            {
                Variant = iconTypes[i],
                Glyph = PrismGlyph.Bell,
                Toggleable = true,
                Selected = i == 1,
                Margin = PrismDpi.ScalePadding(this, 0, 4, 8, 4)
            };
            secondRow.Controls.Add(ib);
        }

        var smBtn = new PrismButton { Text = "Small", ButtonSize = PrismButtonSize.Small, Margin = PrismDpi.ScalePadding(this, 18, 6, 10, 4) };
        var mdBtn = new PrismButton { Text = "Medium", ButtonSize = PrismButtonSize.Medium, Margin = PrismDpi.ScalePadding(this, 0, 3, 10, 4) };
        var lgBtn = new PrismButton { Text = "Large", ButtonSize = PrismButtonSize.Large, Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 4) };
        smBtn.SizeToFit(86);
        mdBtn.SizeToFit(104);
        lgBtn.SizeToFit(116);
        secondRow.Controls.Add(smBtn);
        secondRow.Controls.Add(mdBtn);
        secondRow.Controls.Add(lgBtn);
        btnBody.Controls.Add(secondRow);
        page.Controls.Add(btnCard);

        // Selection Controls Card
        var selCard = CreateSectionCard("Selection Controls & Chips", CardVariant.Outlined, out var selBody);

        var chipRow = CreateHorizontalRow(16);
        var chip1 = new PrismChip { Text = "Material 3", Selected = true, Margin = PrismDpi.ScalePadding(this, 0, 0, 10, 6) };
        var chip2 = new PrismChip { Text = "Liquid Glass", Glyph = PrismGlyph.Sparkles, Margin = PrismDpi.ScalePadding(this, 0, 0, 10, 6) };
        var chip3 = new PrismChip { Text = "WinForms", ShowCloseButton = true, Margin = PrismDpi.ScalePadding(this, 0, 0, 10, 6) };
        chip1.UpdateAutoWidth();
        chip2.UpdateAutoWidth();
        chip3.UpdateAutoWidth();
        chipRow.Controls.Add(chip1);
        chipRow.Controls.Add(chip2);
        chipRow.Controls.Add(chip3);
        selBody.Controls.Add(chipRow);

        var controlsGrid = new TableLayoutPanel
        {
            ColumnCount = 3,
            RowCount = 1,
            AutoSize = true,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };
        controlsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        controlsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        controlsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var swCol = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, BackColor = Color.Transparent, Margin = PrismDpi.ScalePadding(this, 0, 6, 32, 0) };
        swCol.Controls.Add(new PrismSwitch { Checked = true, Margin = PrismDpi.ScalePadding(this, 0, 0, 12, 0) });
        swCol.Controls.Add(new PrismSwitch { Checked = false });

        var cbCol = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, BackColor = Color.Transparent, Margin = PrismDpi.ScalePadding(this, 0, 0, 32, 0) };
        cbCol.Controls.Add(new PrismCheckbox { Text = "Enable Animations", Checked = true, Size = PrismDpi.ScaleSize(this, 210, 36) });
        cbCol.Controls.Add(new PrismCheckbox { Text = "High Contrast", Checked = false, Size = PrismDpi.ScaleSize(this, 210, 36) });

        var rbCol = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, BackColor = Color.Transparent };
        rbCol.Controls.Add(new PrismRadioButton { Text = "Vivid Palette", Checked = true, Size = PrismDpi.ScaleSize(this, 200, 36) });
        rbCol.Controls.Add(new PrismRadioButton { Text = "Soft Palette", Checked = false, Size = PrismDpi.ScaleSize(this, 200, 36) });

        controlsGrid.Controls.Add(swCol, 0, 0);
        controlsGrid.Controls.Add(cbCol, 1, 0);
        controlsGrid.Controls.Add(rbCol, 2, 0);
        selBody.Controls.Add(controlsGrid);

        page.Controls.Add(selCard);
        return page;
    }

    private Panel BuildInputsPage()
    {
        var page = CreatePageContainer(
            "Inputs & Progress",
            "Outlined & filled text fields, sliders with value bubbles, progress indicators, and tabs.");

        var inputCard = new PrismCard
        {
            Variant = CardVariant.Filled,
            Height = S(236),
            Padding = PrismDpi.ScalePadding(this, 22, 18, 22, 16),
            Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 16)
        };

        var inputLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, S(54)));
        inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, S(86)));
        inputLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var search = new PrismSearchField { Dock = DockStyle.Fill, Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 10) };
        inputLayout.Controls.Add(search, 0, 0);
        inputLayout.SetColumnSpan(search, 2);

        var tf1 = new PrismTextField
        {
            Label = "Project Name",
            Placeholder = "PrismUI.WinForms",
            HelperText = "Used as the root namespace",
            LeadingGlyph = PrismGlyph.Layers,
            Dock = DockStyle.Fill,
            Margin = PrismDpi.ScalePadding(this, 0, 0, 10, 8)
        };
        var tf2 = new PrismTextField
        {
            Label = "API Secret",
            Placeholder = "Enter password",
            IsPassword = true,
            Variant = TextFieldVariant.Filled,
            ErrorText = "Minimum 8 characters required",
            Dock = DockStyle.Fill,
            Margin = PrismDpi.ScalePadding(this, 10, 0, 0, 8)
        };
        inputLayout.Controls.Add(tf1, 0, 1);
        inputLayout.Controls.Add(tf2, 1, 1);

        var tabs = new PrismTabView { Dock = DockStyle.Left, Width = S(420), Margin = PrismDpi.ScalePadding(this, 0, 4, 0, 0) };
        tabs.SetTabs("Design Tokens", "Components", "Motion");
        inputLayout.Controls.Add(tabs, 0, 2);
        inputLayout.SetColumnSpan(tabs, 2);

        inputCard.Controls.Add(inputLayout);
        page.Controls.Add(inputCard);

        // Sliders & Progress Card
        var progCard = CreateSectionCard("Slider & Progress Indicators", CardVariant.Elevated, out var progBody);

        var progRow = CreateHorizontalRow(0);
        var leftStack = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            BackColor = Color.Transparent,
            Margin = PrismDpi.ScalePadding(this, 0, 0, 40, 0)
        };

        var slider = new PrismSlider { Size = PrismDpi.ScaleSize(this, 360, 48), Value = 65, Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 12) };
        var progDet = new PrismProgressBar { Size = PrismDpi.ScaleSize(this, 360, 14), Value = 0.65f, Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 16) };
        slider.ValueChanged += (_, _) => progDet.Value = slider.Value / 100f;
        var progInd = new PrismProgressBar { Size = PrismDpi.ScaleSize(this, 360, 14), Indeterminate = true };

        leftStack.Controls.Add(slider);
        leftStack.Controls.Add(progDet);
        leftStack.Controls.Add(progInd);

        var spinner = new PrismLoadingIndicator { Margin = PrismDpi.ScalePadding(this, 0, 24, 0, 0) };

        progRow.Controls.Add(leftStack);
        progRow.Controls.Add(spinner);
        progBody.Controls.Add(progRow);
        page.Controls.Add(progCard);

        return page;
    }

    private Panel BuildListsOverlaysPage()
    {
        var page = CreatePageContainer(
            "Lists & Overlays",
            "Inset grouped list rows with GlyphBadges, modal dialogs, and floating snackbars.");

        var listGroup = new PrismListGroup
        {
            Height = S(286),
            Margin = PrismDpi.ScalePadding(this, 0, 0, 0, 18)
        };

        var row4 = new PrismListRow { Title = "Diagnostics & Logs", Subtitle = "No issues detected", Glyph = PrismGlyph.Error, GlyphTone = GlyphTone.Error, TrailingText = "Clean", ShowSeparator = false };
        var row3 = new PrismListRow { Title = "Appearance & Theme", Subtitle = "Dynamic HCT Color Engine", Glyph = PrismGlyph.Palette, GlyphTone = GlyphTone.Settings, TrailingText = "Vivid" };
        var row2 = new PrismListRow { Title = "Storage & Cache", Subtitle = "14.2 MB used", Glyph = PrismGlyph.Layers, GlyphTone = GlyphTone.Data, TrailingText = "Optimize" };
        var row1 = new PrismListRow { Title = "Network & Sync", Subtitle = "Connected to local workspace", Glyph = PrismGlyph.Home, GlyphTone = GlyphTone.Connection, TrailingText = "Active" };

        listGroup.Controls.Add(row4);
        listGroup.Controls.Add(row3);
        listGroup.Controls.Add(row2);
        listGroup.Controls.Add(row1);
        page.Controls.Add(listGroup);

        var overlayCard = CreateSectionCard("Dialogs & Snackbars", CardVariant.Outlined, out var overlayBody);
        var btnRow = CreateHorizontalRow(0);

        var dlgBtn = new PrismButton
        {
            Text = "Open Material 3 Dialog",
            Variant = PrismButtonVariant.Filled,
            Glyph = PrismGlyph.Sparkles,
            Margin = PrismDpi.ScalePadding(this, 0, 0, 12, 0)
        };
        dlgBtn.SizeToFit(210);
        dlgBtn.Click += (_, _) =>
        {
            using var dlg = new PrismDialog(
                "Apply Prism Theme?",
                "This demonstrates a Material 3 modal dialog with rounded Xxl corners and semantic actions.",
                "Apply",
                "Cancel");
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                PrismSnackbar.Show(this, "Dialog confirmed!", "Undo");
            }
        };

        var snackBtn = new PrismButton
        {
            Text = "Show Snackbar",
            Variant = PrismButtonVariant.Tonal,
            Glyph = PrismGlyph.Bell
        };
        snackBtn.SizeToFit(160);
        snackBtn.Click += (_, _) => PrismSnackbar.Show(this, "Theme synced across all WinForms controls.", "Dismiss");

        btnRow.Controls.Add(dlgBtn);
        btnRow.Controls.Add(snackBtn);
        overlayBody.Controls.Add(btnRow);
        page.Controls.Add(overlayCard);

        return page;
    }

    public override void ApplyTheme(ColorScheme scheme)
    {
        base.ApplyTheme(scheme);
        if (_contentHost != null)
        {
            _contentHost.BackColor = scheme.Surface;
        }
        foreach (var (lbl, muted) in _labelStyles)
        {
            if (!lbl.IsDisposed)
            {
                lbl.ForeColor = muted ? scheme.OnSurfaceVariant : scheme.OnSurface;
            }
        }
    }
}
