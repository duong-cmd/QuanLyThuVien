using System.Data;
using System.Drawing.Drawing2D;
using Microsoft.Data.SqlClient;

static class UI
{
    public static Color Accent = Color.FromArgb(52, 152, 219);
    public static Color Primary => Accent;
    public static readonly Color[] Palette = { Color.FromArgb(52, 152, 219), Color.FromArgb(46, 204, 113), Color.FromArgb(231, 76, 60),
        Color.FromArgb(230, 126, 34), Color.FromArgb(155, 89, 182), Color.FromArgb(52, 73, 94) };
    public static Color Mix(Color a, Color b, double t) => Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    public static Color Tint(Color c, double t) => Mix(c, Color.White, t);
    public static byte[] ReadImage(string path)
    {
        if (new FileInfo(path).Length > 3 * 1024 * 1024) throw new Exception("Ảnh quá lớn (tối đa 3 MB).");
        var b = File.ReadAllBytes(path);
        try { using var ms = new MemoryStream(b); using var img = Image.FromStream(ms); }
        catch { throw new Exception("Tệp này không phải ảnh hợp lệ (hỗ trợ JPG, PNG, BMP, GIF). Nếu là ảnh WebP/AVIF, hãy mở bằng Paint rồi Lưu thành PNG hoặc JPG."); }
        return b;
    }

    static Image logo;
    public static Image Logo()
    {
        if (logo == null)
        {
            using var s = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");
            if (s != null) { using var ms = new MemoryStream(); s.CopyTo(ms); using var img = Image.FromStream(ms); logo = new Bitmap(img); }
        }
        return logo;
    }

    public static Icon AppIcon()
    {
        var l = Logo(); if (l == null) return null;
        using var b = new Bitmap(64, 64);
        using (var g = Graphics.FromImage(b))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(l, new Rectangle(0, 0, 64, 64), new Rectangle((int)(l.Width * 0.05), (int)(l.Height * 0.12), (int)(l.Width * 0.47), (int)(l.Height * 0.84)), GraphicsUnit.Pixel);
        }
        return Icon.FromHandle(b.GetHicon());
    }

    public static void Zoom(PictureBox p)
    {
        if (p.Image == null) return;
        using var f = new FrmXemAnh(); f.Anh = p.Image; f.ShowDialog();
    }

    public static Image Cover(object maDauSach)
    {
        try { if (Db.Scalar("SELECT AnhBia FROM DauSach WHERE MaDauSach=@d", ("@d", maDauSach)) is byte[] b) return Image.FromStream(new MemoryStream(b)); }
        catch { }
        return null;
    }
    public static readonly Color Side = Color.FromArgb(19, 41, 95), Bg = Color.FromArgb(243, 244, 246),
        Ok = Color.FromArgb(16, 185, 129), Danger = Color.FromArgb(239, 68, 68), Warn = Color.FromArgb(217, 119, 6), Muted = Color.FromArgb(107, 114, 128),
        Text = Color.FromArgb(31, 41, 55);

    public static Font F(float s = 10f, bool b = false) => new("Segoe UI", s, b ? FontStyle.Bold : FontStyle.Regular);

    public static Label Lbl(string t, float s = 10f, bool b = false, Color? c = null) =>
        new() { Text = t, Font = F(s, b), ForeColor = c ?? Text, AutoSize = true, UseMnemonic = false, Margin = new Padding(0, 8, 8, 0) };

    public static Button Btn(string t, Color c, Action a)
    {
        var b = new Button { Text = t, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 36, AutoSize = true,
            Font = F(10, true), Cursor = Cursors.Hand, UseMnemonic = false, Margin = new Padding(0, 0, 8, 4), Padding = new Padding(8, 0, 8, 0) };
        b.FlatAppearance.BorderSize = 0; b.Click += (s, e) => Try(a); return b;
    }

    public static TextBox Txt(int w) => new() { Width = w, Font = F(10.5f), BorderStyle = BorderStyle.FixedSingle };

    public static Control Field(string label, Control c)
    {
        var p = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 0, 8) };
        var l = Lbl(label, 9, false, Muted); l.Margin = new Padding(0, 0, 0, 2); p.Controls.Add(l); p.Controls.Add(c); return p;
    }

    public static void StyleGrid(DataGridView g)
    {
        g.ReadOnly = true; g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeColumns = false; g.AllowUserToResizeRows = false; g.AllowUserToOrderColumns = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; g.BorderStyle = BorderStyle.None; g.BackgroundColor = Color.White;
        g.RowHeadersVisible = false; g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; g.EnableHeadersVisualStyles = false;
        g.Font = F(10); g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; g.GridColor = Color.FromArgb(229, 231, 235);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; g.ColumnHeadersHeight = 38;
        g.RowTemplate.Height = 32;
        g.ColumnHeadersDefaultCellStyle.BackColor = Tint(Accent, 0.88);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Mix(Accent, Color.Black, 0.25);
        g.ColumnHeadersDefaultCellStyle.Font = F(9.5f, true);
        g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tint(Accent, 0.88);
        g.DefaultCellStyle.SelectionBackColor = Tint(Accent, 0.78);
        g.DefaultCellStyle.SelectionForeColor = Text;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
        g.DataBindingComplete += (s, e) => { Polish(g); FitColumns(g); };
        g.SizeChanged += (s, e) => FitColumns(g);
        g.ColumnStateChanged += (s, e) => { if (e.StateChanged == DataGridViewElementStates.Visible) FitColumns(g); };
    }

    public static bool IsDesign => System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;

    public static void Header(GradientPanel p) { p.ColorA = Accent; p.ColorB = Mix(Accent, Color.Black, 0.28); }

    public static DataGridView Grid() { var g = new DataGridView { Dock = DockStyle.Fill }; StyleGrid(g); return g; }

    static void Polish(DataGridView g)
    {
        foreach (DataGridViewColumn c in g.Columns)
        {
            if (c.ValueType == typeof(DateTime))
                c.DefaultCellStyle.Format = g.Rows.Cast<DataGridViewRow>().Any(r => r.Cells[c.Index].Value is DateTime d && d.TimeOfDay != TimeSpan.Zero) ? "dd/MM/yyyy HH:mm" : "dd/MM/yyyy";
            else if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = "N0";
        }
    }

    static bool fitting;
    public static void FitColumns(DataGridView g)
    {
        if (fitting || g.Columns.Count == 0) return;
        fitting = true;
        try
        {
            var cols = g.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
            if (cols.Count == 0) return;
            int total = 0;
            foreach (var c in cols)
            {
                c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; c.MinimumWidth = 40;
                c.Width = Math.Max(40, c.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true) + 18);
                total += c.Width;
            }
            int avail = g.ClientSize.Width - 2;
            if (g.Controls.OfType<VScrollBar>().Any(v => v.Visible)) avail -= SystemInformation.VerticalScrollBarWidth;
            if (total < avail)
            {
                int extra = avail - total, used = 0;
                for (int i = 0; i < cols.Count; i++)
                {
                    int add = i == cols.Count - 1 ? extra - used : (int)(extra * (double)cols[i].Width / total);
                    cols[i].Width += add; used += add;
                }
            }
        }
        finally { fitting = false; }
    }

    public static void Headers(DataGridView g, params string[] map)
    { foreach (var m in map) { var kv = m.Split('='); if (g.Columns.Contains(kv[0])) g.Columns[kv[0]].HeaderText = kv[1]; } FitColumns(g); }

    public static TableLayoutPanel Stack(params (Control c, float h)[] items)
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = items.Length, BackColor = Color.White, Padding = new Padding(12) };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var (c, h) in items)
        {
            t.RowStyles.Add(h == 0 ? new RowStyle(SizeType.AutoSize) : h < 0 ? new RowStyle(SizeType.Percent, -h) : new RowStyle(SizeType.Absolute, h));
            c.Dock = DockStyle.Fill; t.Controls.Add(c);
        }
        return t;
    }

    public static FlowLayoutPanel Row(params Control[] cs)
    { var f = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Margin = new Padding(0) }; f.Controls.AddRange(cs); return f; }

    public static void Info(string m) => MessageBox.Show(m, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static void Error(string m) => MessageBox.Show(m, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    public static bool Confirm(string m) => MessageBox.Show(m, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void Try(Action a)
    {
        try { a(); }
        catch (SqlException e) when (e.Number == 547) { Error("Dữ liệu đang được sử dụng ở bảng khác hoặc vi phạm ràng buộc.\nHãy dùng 'ngừng sử dụng' thay vì xóa."); }
        catch (SqlException e) when (e.Number is 2601 or 2627) { Error("Dữ liệu bị trùng (mã/tên đã tồn tại)."); }
        catch (Exception e) { Error(e.Message); }
    }
}
