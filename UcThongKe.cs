using System.Data;

partial class UcThongKe : UserControl
{
    public UcThongKe()
    {
        InitializeComponent();
        if (UI.IsDesign) return;
        Session.Require(Role.ThongKe);
        UI.Header(pnlHeader);
        foreach (var g in new[] { dgvTop, dgvLate, dgvStock }) UI.StyleGrid(g);
        decimal N(string q) => Convert.ToDecimal(Db.Scalar(q));
        lblTongKet.Text = $"Tổng: {N("SELECT COUNT(*) FROM DauSach"):N0} đầu sách   •   {N("SELECT COUNT(*) FROM BanSao"):N0} bản sao   •   " +
            $"{N("SELECT COUNT(*) FROM ChiTietMuon WHERE DaTra=0"):N0} đang mượn   •   {N("SELECT COUNT(*) FROM ChiTietMuon WHERE DaTra=0 AND HanTra<CAST(GETDATE() AS DATE)"):N0} quá hạn   •   " +
            $"tiền phạt đã thu {N("SELECT ISNULL(SUM(SoTien),0) FROM TienPhat"):N0} đ";

        barChart.Data = Db.Query(@"SELECT FORMAT(p.NgayMuon,'yyyy-MM') Thang, COUNT(*) Luot FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu
            WHERE p.NgayMuon>=DATEADD(MONTH,-11,DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1)) GROUP BY FORMAT(p.NgayMuon,'yyyy-MM') ORDER BY 1")
            .AsEnumerable().Select(r => ((string)r[0], (int)r[1])).ToList();

        Fill(dgvTop, @"SELECT TOP 10 d.TenSach,COUNT(*) LuotMuon FROM ChiTietMuon m JOIN BanSao b ON b.MaVach=m.MaVach JOIN DauSach d ON d.MaDauSach=b.MaDauSach
            GROUP BY d.TenSach ORDER BY 2 DESC", "TenSach=Tên sách", "LuotMuon=Lượt mượn");
        Fill(dgvLate, @"SELECT g.MaDocGia,g.HoTen,d.TenSach,m.MaVach,m.HanTra,DATEDIFF(DAY,m.HanTra,CAST(GETDATE() AS DATE)) SoNgayTre
            FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu JOIN DocGia g ON g.MaDG=p.MaDG JOIN BanSao b ON b.MaVach=m.MaVach JOIN DauSach d ON d.MaDauSach=b.MaDauSach
            WHERE m.DaTra=0 AND m.HanTra<CAST(GETDATE() AS DATE) ORDER BY SoNgayTre DESC", "MaDocGia=Mã ĐG", "HoTen=Độc giả", "TenSach=Sách", "MaVach=Mã vạch", "HanTra=Hạn trả", "SoNgayTre=Ngày trễ");
        Fill(dgvStock, @"SELECT d.MaSach,d.TenSach,COUNT(b.MaVach) Tong,
            SUM(CASE WHEN b.TrangThai=N'SanCo' THEN 1 ELSE 0 END) SanCo, SUM(CASE WHEN b.TrangThai=N'DangMuon' THEN 1 ELSE 0 END) DangMuon,
            SUM(CASE WHEN b.TrangThai IN (N'Hong',N'Mat') THEN 1 ELSE 0 END) HongMat
            FROM DauSach d LEFT JOIN BanSao b ON b.MaDauSach=d.MaDauSach GROUP BY d.MaDauSach,d.MaSach,d.TenSach ORDER BY d.MaDauSach",
            "MaSach=Mã sách", "TenSach=Tên sách", "Tong=Tổng", "SanCo=Sẵn có", "DangMuon=Đang mượn", "HongMat=Hỏng/Mất");
    }

    static void Fill(DataGridView g, string sql, params string[] headers) { g.DataSource = Db.Query(sql); UI.Headers(g, headers); }
}
