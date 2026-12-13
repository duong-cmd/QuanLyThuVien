partial class UcNhatKy : UserControl
{
    public UcNhatKy()
    {
        InitializeComponent();
        if (UI.IsDesign) return;
        Session.Require();
        UI.Header(pnlHeader); UI.StyleGrid(dgv);
        dtpTu.Value = DateTime.Today.AddDays(-7); dtpDen.Value = DateTime.Today;
        UI.Try(Tai);
    }

    void btnLoc_Click(object sender, EventArgs e) => UI.Try(Tai);
    void btnLamMoi_Click(object sender, EventArgs e)
    { txtTim.Clear(); dtpTu.Value = DateTime.Today.AddDays(-7); dtpDen.Value = DateTime.Today; UI.Try(Tai); }

    void Tai()
    {
        dgv.DataSource = Db.Query(@"SELECT TOP 1000 n.MaNK,n.ThoiGian,ISNULL(t.HoTen,N'(hệ thống)') NguoiDung,n.HanhDong,n.DoiTuong,n.ChiTiet
            FROM NhatKy n LEFT JOIN TaiKhoan t ON t.MaTK=n.MaTK
            WHERE n.ThoiGian>=@a AND n.ThoiGian<DATEADD(DAY,1,@b)
              AND (n.HanhDong LIKE @k OR n.DoiTuong LIKE @k OR n.ChiTiet LIKE @k OR t.HoTen LIKE @k)
            ORDER BY n.MaNK DESC", ("@a", dtpTu.Value.Date), ("@b", dtpDen.Value.Date), ("@k", "%" + txtTim.Text.Trim() + "%"));
        dgv.Columns["MaNK"].Visible = false;
        UI.Headers(dgv, "ThoiGian=Thời gian", "NguoiDung=Người thực hiện", "HanhDong=Hành động", "DoiTuong=Đối tượng", "ChiTiet=Chi tiết");
        lblDem.Text = $"{dgv.Rows.Count} dòng (hiển thị tối đa 1000 dòng mới nhất)";
    }
}
