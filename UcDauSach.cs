using System.Data;

partial class UcDauSach : UserControl
{
    int id; string title = "";

    public UcDauSach()
    {
        InitializeComponent();
        if (UI.IsDesign) return;
        Session.Require(Role.BoSung, Role.ThuThu);
        UI.Header(pnlHeader); UI.StyleGrid(dgvSach); UI.StyleGrid(dgvBanSao);
        bool edit = Session.Can(Role.BoSung);
        cboTL.DisplayMember = "TenTheLoai"; cboTL.ValueMember = "MaTheLoai"; cboTL.DataSource = Db.Query("SELECT * FROM TheLoai");
        picBia.Cursor = Cursors.Hand; picBia.Click += (s, e) => UI.Zoom(picBia);
        flowImg.Visible = flowBtns.Visible = btnThemMoi.Visible = edit;
        foreach (var b in new[] { btnThemBanSao, btnHong, btnMat, btnXoaBanSao, btnKhoiPhuc }) b.Visible = edit;
        lblSL.Visible = txtSL.Visible = edit; lblChiXem.Visible = !edit;
        dgvSach.SelectionChanged += (s, e) => Pick();
        dgvBanSao.CellFormatting += (s, e) =>
        {
            if (dgvBanSao.Columns[e.ColumnIndex].Name != "TrangThai") return;
            e.CellStyle.ForeColor = (e.Value as string) switch { "SanCo" => UI.Ok, "DangMuon" => UI.Primary, _ => UI.Danger };
            e.CellStyle.Font = UI.F(10, true);
        };
        UI.Try(LoadBooks);
    }

    void NeedBook() { if (id == 0) throw new Exception("Hãy chọn một đầu sách ở bảng bên phải."); }
    string Code() => dgvBanSao.CurrentRow == null ? throw new Exception("Hãy chọn một bản sao.") : (string)dgvBanSao.CurrentRow.Cells["MaVach"].Value;

    void btnTim_Click(object sender, EventArgs e) => UI.Try(LoadBooks);

    void btnThemSach_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        Session.Require(Role.BoSung);
        using var f = new FrmThemSach();
        if (f.ShowDialog() != DialogResult.OK) return;
        txtTim.Text = f.TenSach; LoadBooks(); UI.Info("Đã thêm sách mới" + (f.CoAnh ? " kèm ảnh bìa." : "."));
    });

    void btnCapNhat_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        NeedBook();
        if (!decimal.TryParse(txtGia.Text, out var gia)) throw new Exception("Giá bìa phải là số.");
        Lib.SaveBook(id, txtTen.Text, txtTG.Text, (int)cboTL.SelectedValue, txtNXB.Text, gia); LoadBooks();
    });

    void btnNgung_Click(object sender, EventArgs e) => UI.Try(() => { NeedBook(); Lib.ToggleBook(id); LoadBooks(); });

    void btnXoaSach_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        NeedBook();
        if (!UI.Confirm("Xóa vĩnh viễn đầu sách này và các bản sao của nó?")) return;
        Lib.DeleteBook(id); id = 0; LoadBooks();
    });

    void btnLamTrong_Click(object sender, EventArgs e) { id = 0; txtTen.Clear(); txtTG.Clear(); txtNXB.Clear(); txtGia.Clear(); }

    void btnChonAnh_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        NeedBook();
        using var dlg = new OpenFileDialog { Filter = "Ảnh (jpg, png, bmp, gif)|*.jpg;*.jpeg;*.jfif;*.png;*.bmp;*.gif|Tất cả tệp (*.*)|*.*", Title = "Chọn ảnh bìa" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        Lib.SetCover(id, UI.ReadImage(dlg.FileName)); ShowCover(); UI.Info("Đã cập nhật ảnh bìa.");
    });

    void btnXoaAnh_Click(object sender, EventArgs e) => UI.Try(() => { NeedBook(); Lib.SetCover(id, null); ShowCover(); });

    void btnThemBanSao_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        NeedBook();
        if (!int.TryParse(txtSL.Text, out var q)) throw new Exception("Số lượng không hợp lệ.");
        Lib.AddCopies(id, title, q); LoadBooks();
    });
    void btnHong_Click(object sender, EventArgs e) => UI.Try(() => { Lib.MarkCopy(Code(), "Hong"); LoadBooks(); });
    void btnMat_Click(object sender, EventArgs e) => UI.Try(() => { Lib.MarkCopy(Code(), "Mat"); LoadBooks(); });
    void btnXoaBanSao_Click(object sender, EventArgs e) => UI.Try(() => { Lib.DeleteCopy(Code()); LoadBooks(); });
    void btnKhoiPhuc_Click(object sender, EventArgs e) => UI.Try(() => { Lib.RestoreCopy(Code()); LoadBooks(); });

    DataTable SelectedLabels()
    {
        NeedBook();
        var rows = dgvBanSao.SelectedRows.Cast<DataGridViewRow>().OrderBy(r => r.Index).ToList();
        if (rows.Count == 0) throw new Exception("Hãy chọn ít nhất một bản sao trong bảng (giữ Ctrl hoặc Shift để chọn nhiều).");
        var d = new DataTable(); d.Columns.Add("MaVach"); d.Columns.Add("TenSach");
        foreach (var r in rows) d.Rows.Add((string)r.Cells["MaVach"].Value, title);
        return d;
    }

    void btnInNhan_Click(object sender, EventArgs e) => UI.Try(() => new LabelSheet(SelectedLabels()).Preview());

    void btnInTem_Click(object sender, EventArgs e) => UI.Try(() => new LabelSheet(SelectedLabels(), true).Preview());

    void btnInCaSach_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        NeedBook();
        var d = Db.Query("SELECT b.MaVach,s.TenSach FROM BanSao b JOIN DauSach s ON s.MaDauSach=b.MaDauSach WHERE b.MaDauSach=@d ORDER BY b.MaVach", ("@d", id));
        if (d.Rows.Count == 0) throw new Exception("Đầu sách này chưa có bản sao nào để in nhãn.");
        new LabelSheet(d).Preview();
    });

    void ShowCover() { picBia.Image?.Dispose(); picBia.Image = id == 0 ? null : UI.Cover(id); }

    void LoadBooks()
    {
        dgvSach.DataSource = Db.Query(@"SELECT d.MaDauSach,d.MaSach,d.TenSach,d.TacGia,d.MaTheLoai,t.TenTheLoai,d.NhaXuatBan,d.GiaBia,d.HoatDong,
            (SELECT COUNT(*) FROM BanSao b WHERE b.MaDauSach=d.MaDauSach) TongBan,
            (SELECT COUNT(*) FROM BanSao b WHERE b.MaDauSach=d.MaDauSach AND b.TrangThai=N'SanCo') SanCo
            FROM DauSach d JOIN TheLoai t ON t.MaTheLoai=d.MaTheLoai WHERE d.TenSach LIKE @k OR d.TacGia LIKE @k ORDER BY d.MaDauSach",
            ("@k", "%" + txtTim.Text.Trim() + "%"));
        dgvSach.Columns["MaTheLoai"].Visible = false; dgvSach.Columns["MaDauSach"].Visible = false;
        UI.Headers(dgvSach, "MaSach=Mã sách", "TenSach=Tên sách", "TacGia=Tác giả", "TenTheLoai=Thể loại", "NhaXuatBan=NXB", "GiaBia=Giá bìa", "HoatDong=Đang dùng", "TongBan=Tổng bản", "SanCo=Sẵn có");
        Pick();
    }

    void Pick()
    {
        if (dgvSach.CurrentRow?.DataBoundItem is not DataRowView v) { dgvBanSao.DataSource = null; return; }
        var r = v.Row; id = (int)r["MaDauSach"]; title = (string)r["TenSach"];
        txtTen.Text = title; txtTG.Text = (string)r["TacGia"]; cboTL.SelectedValue = r["MaTheLoai"];
        txtNXB.Text = r["NhaXuatBan"] as string ?? ""; txtGia.Text = ((decimal)r["GiaBia"]).ToString("0");
        lblCopy.Text = "Bản sao của: " + title; ShowCover();
        dgvBanSao.DataSource = Db.Query("SELECT MaVach,TrangThai FROM BanSao WHERE MaDauSach=@d ORDER BY MaVach", ("@d", id));
        UI.Headers(dgvBanSao, "MaVach=Mã vạch bản sao", "TrangThai=Trạng thái (SanCo/DangMuon/Hong/Mat)");
    }
}
