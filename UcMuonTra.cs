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

    void btnLoc_Click(object sender, EventArgs e) => UI.Try(LoadReaders);
    void btnLamMoi_Click(object sender, EventArgs e) => UI.Try(() => { txtTimDG.Clear(); LoadReaders(); });
    void btnTai_Click(object sender, EventArgs e) => UI.Try(LoadLoans);
    void btnTraChon_Click(object sender, EventArgs e) => UI.Try(ReturnSel);
    void btnTraAll_Click(object sender, EventArgs e) => UI.Try(ReturnAll);
    void btnGiaHan_Click(object sender, EventArgs e) => UI.Try(ExtendSel);
    void btnHuyMuon_Click(object sender, EventArgs e) => UI.Try(CancelSel);

    void LoadReaders()
    {
        dgvDocGia.DataSource = Db.Query(@"SELECT g.MaDG,g.MaDocGia,g.HoTen,g.SoDienThoai,COUNT(*) DangMuon,
            SUM(CASE WHEN m.HanTra<CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) QuaHan, MIN(m.HanTra) HanGanNhat
            FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu JOIN DocGia g ON g.MaDG=p.MaDG
            WHERE m.DaTra=0 AND (g.HoTen LIKE @k OR g.MaDocGia LIKE @k)
            GROUP BY g.MaDG,g.MaDocGia,g.HoTen,g.SoDienThoai ORDER BY QuaHan DESC, g.HoTen", ("@k", "%" + txtTimDG.Text.Trim() + "%"));
        UI.Headers(dgvDocGia, "MaDocGia=Mã độc giả", "HoTen=Họ tên", "SoDienThoai=Điện thoại", "DangMuon=Đang mượn", "QuaHan=Quá hạn", "HanGanNhat=Hạn gần nhất");
        dgvDocGia.Columns["MaDG"].Visible = false; dgvDocGia.Columns["SoDienThoai"].Visible = false;
    }

    void LoadLoans()
    {
        var d = Lib.ParseId(txtMaDG2.Text, "Mã độc giả (ví dụ DG0001)");
        dgvMuon.DataSource = Db.Query(@"SELECT m.MaCT,p.SoPhieu,m.MaVach,s.TenSach,p.NgayMuon,m.HanTra,m.SoLanGiaHan,
            CASE WHEN m.HanTra<CAST(GETDATE() AS DATE) THEN DATEDIFF(DAY,m.HanTra,CAST(GETDATE() AS DATE)) ELSE 0 END QuaHan
            FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu JOIN BanSao b ON b.MaVach=m.MaVach JOIN DauSach s ON s.MaDauSach=b.MaDauSach
            WHERE p.MaDG=@d AND m.DaTra=0 ORDER BY m.HanTra", ("@d", d));
        UI.Headers(dgvMuon, "SoPhieu=Số phiếu", "MaVach=Mã vạch", "TenSach=Tên sách", "NgayMuon=Ngày mượn", "HanTra=Hạn trả", "SoLanGiaHan=Lần gia hạn", "QuaHan=Ngày quá hạn");
        dgvMuon.Columns["MaCT"].Visible = false;
    }

    List<DataGridViewRow> Picked()
    {
        var l = dgvMuon.SelectedRows.Cast<DataGridViewRow>().ToList();
        if (l.Count == 0) throw new Exception("Hãy chọn ít nhất một cuốn."); return l;
    }

    void ReturnSel()
    {
        var ids = Picked().Select(r => (int)r.Cells["MaCT"].Value).ToList();
        var tt = new[] { "Tot", "Hong", "Mat" }[cboTT.SelectedIndex]; var tot = Lib.Return(ids, tt);
        LoadLoans(); LoadBooks(); LoadReaders();
        if (UI.Confirm($"Đã trả {ids.Count} cuốn.\nTổng tiền phạt: {Money(tot)}\n\nBạn có muốn IN hóa đơn trả sách không?")) Receipt.ForReturn(txtMaDG2.Text, ids, tt).Preview();
    }

    void ReturnAll()
    {
        if (dgvMuon.Rows.Count == 0) throw new Exception("Chưa có sách nào để trả. Hãy chọn độc giả ở danh sách bên trái hoặc nhập mã rồi tải sách đang mượn.");
        if (!UI.Confirm($"Trả TOÀN BỘ {dgvMuon.Rows.Count} cuốn của độc giả này với tình trạng '{cboTT.Text}'?")) return;
        dgvMuon.SelectAll(); ReturnSel();
    }

    void CancelSel()
    {
        var ids = Picked().Select(r => (int)r.Cells["MaCT"].Value).ToList();
        if (!UI.Confirm($"Hủy {ids.Count} lượt mượn đã chọn? Sách sẽ trở về trạng thái sẵn có.")) return;
        Lib.CancelLoan(ids); LoadLoans(); LoadBooks(); LoadReaders();
    }

    void ExtendSel()
    {
        int ok = 0; var errs = new List<string>();
        foreach (var r in Picked())
        {
            try { Lib.Extend((int)r.Cells["MaCT"].Value); ok++; }
            catch (UnauthorizedAccessException) { throw; }
            catch (Exception e) { errs.Add($"{r.Cells["MaVach"].Value}: {e.Message}"); }
        }
        UI.Info($"Gia hạn thành công {ok} cuốn." + (errs.Count > 0 ? "\n\nKhông gia hạn được:\n" + string.Join("\n", errs) : ""));
        LoadLoans(); LoadReaders();
    }
}
