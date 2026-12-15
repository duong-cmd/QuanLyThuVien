using System.Drawing.Printing;
using System.Data;

static class Code128
{
    static readonly string[] P =
    {
        "212222", "222122", "222221", "121223", "121322", "131222", "122213", "122312",
        "132212", "221213", "221312", "231212", "112232", "122132", "122231", "113222",
        "123122", "123221", "223211", "221132", "221231", "213212", "223112", "312131",
        "311222", "321122", "321221", "312212", "322112", "322211", "212123", "212321",
        "232121", "111323", "131123", "131321", "112313", "132113", "132311", "211313",
        "231113", "231311", "112133", "112331", "132131", "113123", "113321", "133121",
        "313121", "211331", "231131", "213113", "213311", "213131", "311123", "311321",
        "331121", "312113", "312311", "332111", "314111", "221411", "431111", "111224",
        "111422", "121124", "121421", "141122", "141221", "112214", "112412", "122114",
        "122411", "142112", "142211", "241211", "221114", "413111", "241112", "134111",
        "111242", "121142", "121241", "114212", "124112", "124211", "411212", "421112",
        "421211", "212141", "214121", "412121", "111143", "111341", "131141", "114113",
        "114311", "411113", "411311", "113141", "114131", "311141", "411131", "211412",
        "211214", "211232", "2331112"
    };

    public static int[] Encode(string text)
    {
        var codes = new List<int> { 104 };
        foreach (char ch in text)
        {
            if (ch < 32 || ch > 126) throw new Exception($"Ký tự '{ch}' không dùng được trong mã vạch.");
            codes.Add(ch - 32);
        }
        int sum = 104; for (int i = 1; i < codes.Count; i++) sum += codes[i] * i;
        codes.Add(sum % 103); codes.Add(106);
        return codes.ToArray();
    }

    public static void Draw(Graphics g, string text, RectangleF area)
    {
        var codes = Encode(text);
        int modules = codes.Sum(c => P[c].Sum(d => d - '0'));
        float unit = area.Width / (modules + 20), x = area.X + 10 * unit;
        foreach (var c in codes)
        {
            bool bar = true;
            foreach (char d in P[c])
            {
                float w = (d - '0') * unit;
                if (bar) g.FillRectangle(Brushes.Black, x, area.Y, w, area.Height);
                x += w; bar = !bar;
            }
        }
    }
}

class LabelSheet
{
    readonly List<(string Code, string Title)> items = new(); int idx;
    readonly bool perPage;

    public LabelSheet(DataTable dt, bool perPage = false)
    {
        this.perPage = perPage;
        foreach (DataRow r in dt.Rows) items.Add(((string)r["MaVach"], (string)r["TenSach"]));
    }

    public void Preview()
    {
        using var pd = new PrintDocument();
        if (perPage) { pd.DefaultPageSettings.PaperSize = new PaperSize("Tem 62x30", 244, 118); pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0); }
        else { pd.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169); pd.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40); }
        pd.BeginPrint += (s, e) => idx = 0;
        pd.PrintPage += Draw;
        using var dlg = new PrintPreviewDialog { Document = pd, Width = 900, Height = 820, StartPosition = FormStartPosition.CenterScreen };
        dlg.ShowDialog();
    }

    void Draw(object s, PrintPageEventArgs e)
    {
        var g = e.Graphics;
        if (perPage)
        {
            DrawLabel(g, 0, 0, e.PageBounds.Width, e.PageBounds.Height, items[idx].Code, items[idx].Title, false);
            idx++; e.HasMorePages = idx < items.Count; return;
        }
        var m = e.MarginBounds; const int cols = 3, rows = 8;
        float cw = m.Width / (float)cols, ch = m.Height / (float)rows;
        for (int pos = 0; pos < cols * rows && idx < items.Count; pos++, idx++)
            DrawLabel(g, m.Left + (pos % cols) * cw, m.Top + (pos / cols) * ch, cw, ch, items[idx].Code, items[idx].Title, true);
        e.HasMorePages = idx < items.Count;
    }

    static void DrawLabel(Graphics g, float x, float y, float cw, float ch, string code, string title, bool border)
    {
        using var fSmall = new Font("Segoe UI", 6.5f); using var fTitle = new Font("Segoe UI", 8.5f, FontStyle.Bold); using var fCode = new Font("Consolas", 9, FontStyle.Bold);
        var center = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        if (border) { using var pen = new Pen(Color.LightGray) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash }; g.DrawRectangle(pen, x + 3, y + 3, cw - 6, ch - 6); }
        g.DrawString("THƯ VIỆN HỌC VIỆN NGÂN HÀNG", fSmall, Brushes.Gray, new RectangleF(x + 6, y + 6, cw - 12, 12), center);
        g.DrawString(title, fTitle, Brushes.Black, new RectangleF(x + 8, y + 18, cw - 16, 16), center);
        Code128.Draw(g, code, new RectangleF(x + 12, y + 38, cw - 24, ch - 38 - 32));
        g.DrawString(code, fCode, Brushes.Black, new RectangleF(x + 8, y + ch - 30, cw - 16, 18), center);
    }
}
