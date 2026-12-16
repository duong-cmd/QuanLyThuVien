using System.Data;

partial class UcTongQuan : UserControl
{
    public UcTongQuan() { InitializeComponent(); }

    public UcTongQuan(Action<string> go) : this()
    {
        UI.Header(pnlHeader); UI.StyleGrid(dgvLate); UI.StyleGrid(dgvLow);
        decimal N(string q) => Convert.ToDecimal(Db.Scalar(q));
        string F(decimal d) => d.ToString("N0");
        const string lowSql = @"SELECT d.MaSach,d.TenSach,
            (SELECT COUNT(*) FROM BanSao b WHERE b.MaDauSach=d.MaDauSach AND b.TrangThai=N'SanCo') SanCo
            FROM DauSach d WHERE d.HoatDong=1";

        kpiBanSao.Value = F(N("SELECT COUNT(*) FROM BanSao")); kpiBanSao.Sub = F(N("SELECT COUNT(*) FROM DauSach")) + " đầu sách";
        kpiMuonNay.Value = F(N("SELECT COUNT(*) FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu WHERE CAST(p.NgayMuon AS DATE)=CAST(GETDATE() AS DATE)"));
        kpiQuaHan.Value = F(N("SELECT COUNT(*) FROM ChiTietMuon WHERE DaTra=0 AND HanTra<CAST(GETDATE() AS DATE)"));
        kpiSapHet.Value = F(N("SELECT COUNT(*) FROM (" + lowSql + ") x WHERE SanCo<=1"));
        kpiDocGia.Value = F(N("SELECT COUNT(*) FROM DocGia WHERE HoatDong=1"));
        kpiBanSao.Click += (s, e) => go("Đầu sách & Bản sao");
        kpiMuonNay.Click += (s, e) => go("Mượn / Trả sách");
        kpiQuaHan.Click += (s, e) => go("Mượn / Trả sách");
        kpiSapHet.Click += (s, e) => go("Đầu sách & Bản sao");
        kpiDocGia.Click += (s, e) => go("Độc giả");

        barChart.BarColor = Color.FromArgb(19, 41, 95);
        barChart.Data = Db.Query(@"SELECT FORMAT(p.NgayMuon,'yyyy-MM') Thang, COUNT(*) Luot FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu
            WHERE p.NgayMuon>=DATEADD(MONTH,-5,DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1))
            GROUP BY FORMAT(p.NgayMuon,'yyyy-MM') ORDER BY 1").AsEnumerable().Select(r => ((string)r[0], (int)r[1])).ToList();

        dgvLate.DataSource = Db.Query(@"SELECT TOP 6 g.HoTen,s.TenSach,DATEDIFF(DAY,m.HanTra,CAST(GETDATE() AS DATE)) SoNgayTre
            FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu JOIN DocGia g ON g.MaDG=p.MaDG
            JOIN BanSao b ON b.MaVach=m.MaVach JOIN DauSach s ON s.MaDauSach=b.MaDauSach
            WHERE m.DaTra=0 AND m.HanTra<CAST(GETDATE() AS DATE) ORDER BY SoNgayTre DESC");
        UI.Headers(dgvLate, "HoTen=Độc giả", "TenSach=Sách", "SoNgayTre=Trễ (ngày)");
        dgvLow.DataSource = Db.Query("SELECT TOP 6 * FROM (" + lowSql + ") x WHERE SanCo<=1 ORDER BY SanCo, MaSach");
        UI.Headers(dgvLow, "MaSach=Mã", "TenSach=Tên sách", "SanCo=Còn lại");
    }
}
