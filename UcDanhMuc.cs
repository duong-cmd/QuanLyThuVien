using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

partial class UcDanhMuc : UserControl
{
    public Dictionary<string, DataTable> Lookups = new();
    public Func<DataRow, string> DeleteGuard;
    string title = "", sql = ""; int[] roles = Array.Empty<int>(); Action<DataTable, DataGridView> setup;
    DataTable dt; SqlDataAdapter da;

    public UcDanhMuc() { InitializeComponent(); }

    public UcDanhMuc Setup(string title, string sql, int[] roles, Action<DataTable, DataGridView> setup)
    {
        this.title = title; this.sql = sql; this.roles = roles; this.setup = setup;
        lblTitle.Text = title; UI.Header(pnlHeader); UI.StyleGrid(dgv);
        bool can = Session.Can(roles);
        btnThem.Visible = btnSua.Visible = btnXoa.Visible = btnTaiLai.Visible = can; lblQuyen.Visible = !can;
        if (can) dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) UI.Try(() => Edit(Current())); };
        UI.Try(Reload);
        return this;
    }

    public static UcDanhMuc DocGia() => new UcDanhMuc().Setup("Quản lý độc giả", "SELECT MaDG,MaDocGia,HoTen,SoDienThoai,NgayHetHan,HoatDong FROM DocGia",
        new[] { Role.ThuThu }, (dt, g) =>
        {
            dt.Columns["NgayHetHan"].DefaultValue = DateTime.Today.AddYears(1); dt.Columns["HoatDong"].DefaultValue = true;
            g.Columns["MaDG"].Visible = false;
            UI.Headers(g, "MaDocGia=Mã độc giả", "HoTen=Họ tên", "SoDienThoai=Điện thoại", "NgayHetHan=Hết hạn thẻ", "HoatDong=Đang dùng");
        });

    public static UcDanhMuc TheLoai() => new UcDanhMuc().Setup("Quản lý thể loại", "SELECT MaTheLoai,MaTL,TenTheLoai FROM TheLoai",
        new[] { Role.BoSung }, (dt, g) => { g.Columns["MaTheLoai"].Visible = false; UI.Headers(g, "MaTL=Mã thể loại", "TenTheLoai=Tên thể loại"); });

    public static UcDanhMuc MucPhat()
    {
        var p = new UcDanhMuc().Setup("Mức phạt & quy định", "SELECT MaMuc,MoTa,GiaTri FROM MucPhat", Array.Empty<int>(),
            (dt, g) => UI.Headers(g, "MaMuc=Mã", "MoTa=Mô tả", "GiaTri=Giá trị"));
        p.btnXoa.Visible = false; return p;
    }

    public static UcDanhMuc TaiKhoan()
    {
        var p = new UcDanhMuc().Setup("Tài khoản & Phân quyền", "SELECT MaTK,MaTaiKhoan,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,HoatDong FROM TaiKhoan",
            Array.Empty<int>(), (dt, g) =>
            {
                dt.Columns["HoatDong"].DefaultValue = true; dt.Columns["MatKhauHash"].DefaultValue = Db.Hash("123456");
                g.Columns["MatKhauHash"].Visible = false; g.Columns["MaTK"].Visible = false;
                int i = g.Columns["MaVaiTro"].Index; g.Columns.RemoveAt(i);
                g.Columns.Insert(i, new DataGridViewComboBoxColumn { DataPropertyName = "MaVaiTro", HeaderText = "Vai trò", DataSource = Db.Query("SELECT * FROM VaiTro"),
                    ValueMember = "MaVaiTro", DisplayMember = "TenVaiTro", FlatStyle = FlatStyle.Flat });
                UI.Headers(g, "MaTaiKhoan=Mã TK", "TenDangNhap=Tên đăng nhập", "HoTen=Họ tên", "HoatDong=Hoạt động");
            });
        p.Lookups["MaVaiTro"] = Db.Query("SELECT MaVaiTro,TenVaiTro FROM VaiTro");
        p.DeleteGuard = r => (int)r["MaTK"] == Session.UserId ? "Không thể xóa tài khoản đang đăng nhập." : null;
        p.btnDatLai.Visible = true; return p;
    }

    void Reload()
    {
        dt = new DataTable(); da = new SqlDataAdapter(sql, Db.Conn) { MissingSchemaAction = MissingSchemaAction.AddWithKey };
        new SqlCommandBuilder(da); da.Fill(dt);
        dgv.Columns.Clear(); dgv.DataSource = dt; setup?.Invoke(dt, dgv);
    }

    DataRow Current() => dgv.CurrentRow?.DataBoundItem is DataRowView v ? v.Row : throw new Exception("Hãy chọn một dòng trong bảng.");

    void btnThem_Click(object sender, EventArgs e) => UI.Try(() => Edit(null));
    void btnSua_Click(object sender, EventArgs e) => UI.Try(() => Edit(Current()));
    void btnTaiLai_Click(object sender, EventArgs e) => UI.Try(Reload);

    void btnXoa_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        Session.Require(roles);
        var r = Current(); var guard = DeleteGuard?.Invoke(r);
        if (guard != null) throw new Exception(guard);
        if (!UI.Confirm("Xóa dòng đang chọn? Thao tác này không thể hoàn tác.")) return;
        var desc = string.Join(" | ", r.ItemArray.Take(3).Select(v => Convert.ToString(v)));
        r.Delete();
        try { da.Update(dt); } catch { dt.RejectChanges(); throw; }
        Lib.LogSimple("Xóa danh mục", title, desc);
        Reload();
    });

    void btnDatLai_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        Session.Require();
        var r = Current();
        Db.Exec("UPDATE TaiKhoan SET MatKhauHash=@h WHERE MaTK=@i", ("@h", Db.Hash("123456")), ("@i", r["MaTK"]));
        Lib.LogSimple("Đặt lại mật khẩu", Convert.ToString(r["TenDangNhap"]), "Về mặc định 123456");
        UI.Info("Đã đặt lại mật khẩu thành 123456.");
    });

    void Edit(DataRow row)
    {
        Session.Require(roles);
        bool isNew = row == null;
        var cols = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible && c.DataPropertyName != "" && dt.Columns.Contains(c.DataPropertyName)
            && !dt.Columns[c.DataPropertyName].AutoIncrement && !dt.Columns[c.DataPropertyName].ReadOnly).ToList();
        using var f = new FrmNhapLieu { Text = (isNew ? "Thêm mới" : "Sửa") + " - " + title };
        f.ClientSize = new Size(420, cols.Count * 62 + 90);
        var inputs = new Dictionary<string, Control>(); var hdr = new Dictionary<string, string>();
        foreach (var c in cols)
        {
            var dc = dt.Columns[c.DataPropertyName]; Control ctl;
            if (Lookups.TryGetValue(dc.ColumnName, out var lk))
            {
                var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 370, Font = UI.F(10.5f),
                    DisplayMember = lk.Columns[1].ColumnName, ValueMember = lk.Columns[0].ColumnName, DataSource = lk };
                if (!isNew) cb.SelectedValue = row[dc]; ctl = cb;
            }
            else if (dc.DataType == typeof(bool))
                ctl = new CheckBox { Text = "Có / Đang sử dụng", AutoSize = true, Checked = isNew ? dc.DefaultValue is true : (bool)row[dc] };
            else if (dc.DataType == typeof(DateTime))
                ctl = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 370, Value = isNew ? (dc.DefaultValue is DateTime dv ? dv : DateTime.Today) : (DateTime)row[dc] };
            else
            {
                var t = UI.Txt(370);
                if (!isNew) { if (row[dc] != DBNull.Value) t.Text = Convert.ToString(row[dc]); }
                else if (dc.DefaultValue != DBNull.Value && dc.DefaultValue != null) t.Text = Convert.ToString(dc.DefaultValue);
                ctl = t;
            }
            if (!isNew && dt.PrimaryKey.Contains(dc)) ctl.Enabled = false;
            inputs[dc.ColumnName] = ctl; hdr[dc.ColumnName] = c.HeaderText; f.Fields.Controls.Add(UI.Field(c.HeaderText, ctl));
        }
        f.OnSave = () =>
        {
            var target = row ?? dt.NewRow();
            foreach (var (name, ctl) in inputs)
            {
                var dc = dt.Columns[name]; object v;
                switch (ctl)
                {
                    case ComboBox cb: v = cb.SelectedValue; break;
                    case CheckBox ck: v = ck.Checked; break;
                    case DateTimePicker dp: v = dp.Value.Date; break;
                    default:
                        var s = ((TextBox)ctl).Text.Trim();
                        if (s == "") { if (!dc.AllowDBNull) throw new Exception($"'{hdr[name]}' không được để trống."); v = DBNull.Value; }
                        else try { v = Convert.ChangeType(s, dc.DataType, CultureInfo.CurrentCulture); }
                        catch { throw new Exception($"'{hdr[name]}' không hợp lệ."); }
                        break;
                }
                target[dc] = v ?? DBNull.Value;
            }
            if (row == null) dt.Rows.Add(target);
            try { da.Update(dt); } catch { dt.RejectChanges(); throw; }
            string Val(Control c) => c switch { CheckBox ck => ck.Checked ? "Có" : "Không", DateTimePicker dp => dp.Value.ToString("dd/MM/yyyy"), _ => c.Text };
            Lib.LogSimple(isNew ? "Thêm danh mục" : "Sửa danh mục", title, string.Join("; ", inputs.Select(kv => $"{hdr[kv.Key]}={Val(kv.Value)}")));
        };
        if (f.ShowDialog() == DialogResult.OK) Reload();
    }
}
