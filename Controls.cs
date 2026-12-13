using System.ComponentModel;
using System.Drawing.Drawing2D;


class GradientPanel : Panel
{
    Color a = Color.FromArgb(52, 152, 219), b = Color.FromArgb(38, 112, 169);
    [Category("Appearance")] public Color ColorA { get => a; set { a = value; Invalidate(); } }
    [Category("Appearance")] public Color ColorB { get => b; set { b = value; Invalidate(); } }
    public GradientPanel() { DoubleBuffered = true; ResizeRedraw = true; }
    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width == 0 || Height == 0) return;
        using var br = new LinearGradientBrush(ClientRectangle, a, b, LinearGradientMode.ForwardDiagonal);
        e.Graphics.FillRectangle(br, ClientRectangle);
    }
}

class KpiCard : Panel
{
    string icon = "📚", value = "0", title = "Tiêu đề", sub = "Mô tả"; Color col = Color.FromArgb(52, 152, 219); bool hover;
    [Category("Appearance")] public string Icon { get => icon; set { icon = value; Invalidate(); } }
    [Category("Appearance")] public string Value { get => value; set { this.value = value; Invalidate(); } }
    [Category("Appearance")] public string Title { get => title; set { title = value; Invalidate(); } }
    [Category("Appearance")] public string Sub { get => sub; set { sub = value; Invalidate(); } }
    [Category("Appearance")] public Color Accent { get => col; set { col = value; Invalidate(); } }
    public KpiCard()
    {
        DoubleBuffered = true; ResizeRedraw = true; Cursor = Cursors.Hand; Margin = new Padding(6, 0, 6, 14);
        MouseEnter += (s, e) => { hover = true; Invalidate(); };
        MouseLeave += (s, e) => { hover = false; Invalidate(); };
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var bg = new SolidBrush(hover ? UI.Tint(col, 0.94) : Color.White)) g.FillRectangle(bg, r);
        using (var pen = new Pen(Color.FromArgb(226, 232, 240))) g.DrawRectangle(pen, r);
        using (var bar = new SolidBrush(col)) g.FillRectangle(bar, 0, 0, 6, Height);
        var c = new Rectangle(24, 18, 46, 46);
        using (var cb = new SolidBrush(UI.Tint(col, 0.86))) g.FillEllipse(cb, c);
        var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using (var fi = new Font("Segoe UI Emoji", 17)) using (var ib = new SolidBrush(col)) g.DrawString(icon, fi, ib, c, center);
        var trim = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        using (var fv = new Font("Segoe UI", 26, FontStyle.Bold)) using (var nb = new SolidBrush(Color.FromArgb(19, 41, 95)))
            g.DrawString(value, fv, nb, new RectangleF(22, 70, Width - 30, 46), trim);
        using (var ft = new Font("Segoe UI", 10.5f, FontStyle.Bold)) using (var tb = new SolidBrush(Color.FromArgb(55, 65, 81)))
            g.DrawString(title, ft, tb, new RectangleF(24, 118, Width - 32, 24), trim);
        using (var fs = new Font("Segoe UI", 9)) using (var sb = new SolidBrush(Color.FromArgb(107, 114, 128)))
            g.DrawString(sub, fs, sb, new RectangleF(24, 142, Width - 32, 22), trim);
    }
}

class BarChart : Control
{
    public List<(string, int)> Data = new();
    public Color? BarColor;
    public BarChart() { DoubleBuffered = true; BackColor = Color.White; }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Color.White);
        using var f = new Font("Segoe UI", 8.5f);
        if (Data.Count == 0) { g.DrawString("Chưa có dữ liệu", f, Brushes.Gray, 10, 10); return; }
        int max = Math.Max(1, Data.Max(d => d.Item2)); float w = Width / (float)Data.Count;
        for (int i = 0; i < Data.Count; i++)
        {
            float h = (Height - 56) * Data[i].Item2 / max;
            var r = new RectangleF(i * w + w * 0.2f, Height - 30 - h, w * 0.6f, h);
            using (var br = new SolidBrush(BarColor ?? UI.Palette[i % UI.Palette.Length])) g.FillRectangle(br, r);
            g.DrawString(Data[i].Item2.ToString(), f, Brushes.Black, r.X, r.Y - 16);
            g.DrawString(Data[i].Item1[^Math.Min(5, Data[i].Item1.Length)..], f, Brushes.Gray, i * w + w * 0.12f, Height - 24);
        }
    }
}
