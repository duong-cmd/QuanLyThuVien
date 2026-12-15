using System.Data;
using System.Globalization;

partial class UcMuonTra : UserControl
{
    readonly DataTable cart = new();
    int dg;

    public UcMuonTra()
    {
        InitializeComponent();
        if (UI.IsDesign) return;
        Session.Require(Role.ThuThu);
        UI.Header(pnlHeader);
        foreach (var g in new[] { dgvSach, dgvBanSao, dgvGio, dgvMuon, dgvDocGia }) UI.StyleGrid(g);
        cart.Columns.Add("MaVach"); cart.Columns.Add("TenSach");
        dgvGio.DataBindingComplete += (s, e) => UI.Headers(dgvGio, "MaVach=Mã vạch", "TenSach=Tên sách");
        dgvGio.DataSource = cart;
        picBia.Cursor = Cursors.Hand; picBia.Click += (s, e) => UI.Zoom(picBia);
        txtQuet.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; UI.Try(() => { AddCart(txtQuet.Text.Trim()); txtQuet.Clear(); }); } };
        dgvSach.SelectionChanged += (s, e) => LoadCopies();
        dgvBanSao.CellDoubleClick += (s, e) => UI.Try(() => AddCart(Sel(dgvBanSao, "MaVach")));
        dgvMuon.DataBindingComplete += (s, e) =>
        { foreach (DataGridViewRow r in dgvMuon.Rows) if ((int)r.Cells["QuaHan"].Value > 0) r.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226); };
        dgvDocGia.CellClick += (s, e) =>
        { if (e.RowIndex >= 0) UI.Try(() => { txtMaDG2.Text = dgvDocGia.Rows[e.RowIndex].Cells["MaDocGia"].Value.ToString(); LoadLoans(); }); };
        dgvDocGia.DataBindingComplete += (s, e) =>
        { foreach (DataGridViewRow r in dgvDocGia.Rows) if (Convert.ToInt32(r.Cells["QuaHan"].Value) > 0) r.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226); };
        UI.Try(LoadBooks);
    }

    void btnTabMuon_Click(object sender, EventArgs e) => Swap(true);
    void btnTabTra_Click(object sender, EventArgs e) => Swap(false);
    void Swap(bool borrow) { pnlMuon.Visible = borrow; pnlTra.Visible = !borrow; if (!borrow) UI.Try(LoadReaders); }

    static string Sel(DataGridView g, string col) => g.CurrentRow == null ? throw new Exception("Hãy chọn một dòng.") : (string)g.CurrentRow.Cells[col].Value;
    static string Money(decimal d) => d.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";

    void btnKiemTra_Click(object sender, EventArgs e) => UI.Try(CheckReader);
    void btnTimSach_Click(object sender, EventArgs e) => UI.Try(LoadBooks);
    void btnThemBan_Click(object sender, EventArgs e) => UI.Try(() => AddCart(Sel(dgvBanSao, "MaVach")));
    void btnBoDong_Click(object sender, EventArgs e) => UI.Try(() => { if (dgvGio.CurrentRow != null) cart.Rows.RemoveAt(dgvGio.CurrentRow.Index); });
    void btnLapPhieu_Click(object sender, EventArgs e) => UI.Try(CreateLoan);

    void CheckReader()
    {
        try { dg = Lib.ParseId(txtMaDG.Text, "Mã độc giả (ví dụ DG0001)"); } catch { dg = 0; throw; }
        var r = Db.Query(@"SELECT d.MaDocGia,d.HoTen,d.NgayHetHan,d.HoatDong,
            (SELECT COUNT(*) FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu WHERE p.MaDG=d.MaDG AND m.DaTra=0) Dang,
            (SELECT COUNT(*) FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu WHERE p.MaDG=d.MaDG AND m.DaTra=0 AND m.HanTra<CAST(GETDATE() AS DATE)) QuaHan
            FROM DocGia d WHERE d.MaDG=@d", ("@d", dg));
        if (r.Rows.Count == 0) { dg = 0; lblDG.Text = "Không tìm thấy độc giả"; lblDG.ForeColor = UI.Danger; return; }
        var x = r.Rows[0]; var hh = (DateTime)x["NgayHetHan"];
        bool bad = hh < DateTime.Today || !(bool)x["HoatDong"] || (int)x["QuaHan"] > 0;
        lblDG.Text = $"{x["MaDocGia"]} — {x["HoTen"]} — thẻ hết hạn {hh:dd/MM/yyyy} — đang mượn {x["Dang"]} cuốn" + ((int)x["QuaHan"] > 0 ? $" ({x["QuaHan"]} quá hạn!)" : "") + (hh < DateTime.Today ? " — THẺ HẾT HẠN" : "");
        lblDG.ForeColor = bad ? UI.Danger : UI.Ok;
    }

    void LoadBooks()
    {
        dgvSach.DataSource = Db.Query(@"SELECT d.MaDauSach,d.MaSach,d.TenSach,d.TacGia,
            (SELECT COUNT(*) FROM BanSao b WHERE b.MaDauSach=d.MaDauSach AND b.TrangThai=N'SanCo') SanCo
            FROM DauSach d WHERE d.HoatDong=1 AND (d.TenSach LIKE @k OR d.TacGia LIKE @k) ORDER BY d.MaDauSach", ("@k", "%" + txtTim.Text.Trim() + "%"));
        dgvSach.Columns["MaDauSach"].Visible = false;
        UI.Headers(dgvSach, "MaSach=Mã sách", "TenSach=Tên sách", "TacGia=Tác giả", "SanCo=Bản sẵn có");
        LoadCopies();
    }

    void LoadCopies()
    {
        if (dgvSach.CurrentRow?.DataBoundItem is not DataRowView v) { dgvBanSao.DataSource = null; lblAv.Text = ""; picBia.Image = null; return; }
        picBia.Image?.Dispose(); picBia.Image = UI.Cover(v.Row["MaDauSach"]);
        var d = Db.Query("SELECT MaVach FROM BanSao WHERE MaDauSach=@d AND TrangThai=N'SanCo' ORDER BY MaVach", ("@d", v.Row["MaDauSach"]));
        dgvBanSao.DataSource = d; UI.Headers(dgvBanSao, "MaVach=Bản sao sẵn có (nhấp đúp để thêm)");
        if (d.Rows.Count == 0) { lblAv.Text = "HẾT SÁCH SẴN CÓ: mọi bản sao đều đang được mượn/không khả dụng (thư viện vẫn sở hữu đầu sách này)."; lblAv.ForeColor = UI.Danger; }
        else { lblAv.Text = $"Còn {d.Rows.Count} bản sao sẵn có."; lblAv.ForeColor = UI.Ok; }
    }

    void AddCart(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return;
        var r = Db.Query("SELECT b.TrangThai,d.TenSach,d.HoatDong FROM BanSao b JOIN DauSach d ON d.MaDauSach=b.MaDauSach WHERE b.MaVach=@v", ("@v", code));
        if (r.Rows.Count == 0) throw new Exception($"Không tìm thấy mã vạch {code}.");
        var st = (string)r.Rows[0]["TrangThai"];
        if (st != "SanCo") throw new Exception($"Bản sao {code} đang ở trạng thái '{st}' nên KHÔNG thể giao.\nHãy chọn bản sao khác còn trống (nếu hết sách, hệ thống báo hết sách sẵn có).");
        if (!(bool)r.Rows[0]["HoatDong"]) throw new Exception("Đầu sách này đã ngừng sử dụng.");
        if (cart.AsEnumerable().Any(x => (string)x["MaVach"] == code)) throw new Exception("Bản sao này đã có trong phiếu.");
        cart.Rows.Add(code, r.Rows[0]["TenSach"]);
    }

    void CreateLoan()
    {
        if (dg == 0) throw new Exception("Hãy nhập và kiểm tra mã độc giả trước.");
        int id = 0;
        try { id = Lib.Borrow(dg, cart.AsEnumerable().Select(x => (string)x["MaVach"]).ToList(), (int)nDays.Value); }
        catch { LoadBooks(); throw; }
        cart.Rows.Clear(); LoadBooks(); CheckReader();
        if (UI.Confirm($"Đã lập phiếu mượn #{id}.\nBạn có muốn IN phiếu mượn không?")) Receipt.ForLoan(id).Preview();
    }

    void btnLoc_Click(object sender, EventArgs e) { }
    void btnLamMoi_Click(object sender, EventArgs e) { }
    void btnTai_Click(object sender, EventArgs e) { }
    void btnTraChon_Click(object sender, EventArgs e) { }
    void btnTraAll_Click(object sender, EventArgs e) { }
    void btnGiaHan_Click(object sender, EventArgs e) { }
    void btnHuyMuon_Click(object sender, EventArgs e) { }
    void LoadReaders() { }
    void LoadLoans() { }
}
