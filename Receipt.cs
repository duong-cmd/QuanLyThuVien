using System.Data;
using System.Drawing.Printing;
using System.Globalization;

class Receipt
{
    public string Title = "", Footer = "Cảm ơn quý độc giả!";
    public List<string> Info = new();
    public List<(string, string)> Rows = new(), Totals = new();
    int idx;

    static string Money(decimal d) => d.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";

    public static Receipt ForLoan(int id)
    {
        var h = Db.Query(@"SELECT p.SoPhieu,p.NgayMuon,g.MaDocGia,g.HoTen,t.HoTen NV FROM PhieuMuon p JOIN DocGia g ON g.MaDG=p.MaDG
            JOIN TaiKhoan t ON t.MaTK=p.MaTK WHERE p.MaPhieu=@p", ("@p", id)).Rows[0];
        var r = new Receipt { Title = "PHIẾU MƯỢN SÁCH" };
        r.Info.Add($"Số phiếu: {h["SoPhieu"]}");
        r.Info.Add($"Ngày mượn: {(DateTime)h["NgayMuon"]:dd/MM/yyyy HH:mm}");
        r.Info.Add($"Độc giả: {h["HoTen"]} ({h["MaDocGia"]})");
        r.Info.Add($"Thủ thư: {h["NV"]}");
        foreach (DataRow x in Db.Query(@"SELECT m.MaVach,s.TenSach,m.HanTra FROM ChiTietMuon m JOIN BanSao b ON b.MaVach=m.MaVach
            JOIN DauSach s ON s.MaDauSach=b.MaDauSach WHERE m.MaPhieu=@p", ("@p", id)).Rows)
            r.Rows.Add(($"{x["TenSach"]}\nMã vạch: {x["MaVach"]}", $"Hạn trả {(DateTime)x["HanTra"]:dd/MM/yyyy}"));
        r.Totals.Add(("TỔNG SỐ CUỐN MƯỢN", r.Rows.Count.ToString()));
        r.Footer = "Vui lòng trả sách đúng hạn. Trả trễ sẽ bị phạt theo quy định.";
        return r;
    }

    public void Preview()
    {
        using var pd = new PrintDocument();
        pd.DefaultPageSettings.PaperSize = new PaperSize("A5", 583, 827);
        pd.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40);
        pd.BeginPrint += (s, e) => idx = 0;
        pd.PrintPage += Draw;
        using var dlg = new PrintPreviewDialog { Document = pd, Width = 900, Height = 820, StartPosition = FormStartPosition.CenterScreen };
        dlg.ShowDialog();
    }

    void Draw(object s, PrintPageEventArgs e)
    {
        var g = e.Graphics; var m = e.MarginBounds; float y = m.Top;
        using var fT = new Font("Segoe UI", 16, FontStyle.Bold); using var fB = new Font("Segoe UI", 10);
        using var fBd = new Font("Segoe UI", 10, FontStyle.Bold); using var fS = new Font("Segoe UI", 8.5f, FontStyle.Italic);
        using var accent = new SolidBrush(UI.Mix(UI.Accent, Color.Black, 0.2)); using var pen = new Pen(Color.Gray) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
        var center = new StringFormat { Alignment = StringAlignment.Center }; var far = new StringFormat { Alignment = StringAlignment.Far };
        g.DrawString("THƯ VIỆN HỌC VIỆN NGÂN HÀNG", fBd, Brushes.Black, new RectangleF(m.Left, y, m.Width, 22), center); y += 24;
        g.DrawString(Title, fT, accent, new RectangleF(m.Left, y, m.Width, 34), center); y += 42;
        foreach (var l in Info) { g.DrawString(l, fB, Brushes.Black, m.Left, y); y += 20; }
        y += 6; g.DrawLine(pen, m.Left, y, m.Right, y); y += 8;
        while (idx < Rows.Count)
        {
            if (y > m.Bottom - 170) { e.HasMorePages = true; return; }
            var (l, r) = Rows[idx];
            g.DrawString(l, fB, Brushes.Black, new RectangleF(m.Left, y, m.Width - 120, 40));
            g.DrawString(r, fB, Brushes.Black, new RectangleF(m.Left, y, m.Width, 20), far);
            y += 44; idx++;
        }
        g.DrawLine(pen, m.Left, y, m.Right, y); y += 8;
        for (int i = 0; i < Totals.Count; i++)
        {
            var f = i == Totals.Count - 1 ? fBd : fB; var (l, r) = Totals[i];
            g.DrawString(l, f, Brushes.Black, new RectangleF(m.Left, y, m.Width - 100, 20));
            g.DrawString(r, f, Brushes.Black, new RectangleF(m.Left, y, m.Width, 20), far); y += 22;
        }
        y += 14; g.DrawString(Footer, fS, Brushes.DimGray, new RectangleF(m.Left, y, m.Width, 40), center);
        g.DrawString("Người lập phiếu ký tên", fS, Brushes.DimGray, new RectangleF(m.Left, y + 50, m.Width, 20), far);
        e.HasMorePages = false;
    }
}
