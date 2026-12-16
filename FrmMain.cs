partial class FrmMain : Form
{
    public bool LoggedOut;
    Button cur;
    readonly List<Button> navButtons = new();

    public FrmMain()
    {
        InitializeComponent();
        if (UI.IsDesign) return;
        Icon = UI.AppIcon();
        lblUser.Text = $"{Session.Name}\n{Session.RoleName}";
        var all = new[] { Role.ThuThu, Role.BoSung, Role.ThongKe };
        Nav(btnTongQuan, all, () => new UcTongQuan(Go));
        Nav(btnMuonTra, new[] { Role.ThuThu }, () => new UcMuonTra());
        Nav(btnDocGia, new[] { Role.ThuThu }, () => UcDanhMuc.DocGia());
        Nav(btnDauSach, new[] { Role.BoSung, Role.ThuThu }, () => new UcDauSach());
        Nav(btnTheLoai, new[] { Role.BoSung }, () => UcDanhMuc.TheLoai());
        Nav(btnMucPhat, Array.Empty<int>(), () => UcDanhMuc.MucPhat());
        Nav(btnThongKe, new[] { Role.ThongKe }, () => new UcThongKe());
        Nav(btnTaiKhoan, Array.Empty<int>(), () => UcDanhMuc.TaiKhoan());
        Nav(btnNhatKy, Array.Empty<int>(), () => new UcNhatKy());
        navButtons.FirstOrDefault(b => b.Visible)?.PerformClick();
    }

    void Nav(Button b, int[] roles, Func<Control> make)
    {
        b.Visible = Session.Can(roles);
        var col = UI.Palette[navButtons.Count % UI.Palette.Length];
        b.Tag = col; b.ForeColor = UI.Tint(col, 0.55);
        b.Click += (s, e) => UI.Try(() => { UI.Accent = col; Show(b, make()); });
        navButtons.Add(b);
    }

    void Go(string title)
    {
        foreach (var b in navButtons) if (b.Visible && b.Text.Trim() == title) { b.PerformClick(); return; }
        UI.Info("Tài khoản của bạn không có quyền truy cập mục này.");
    }

    void Show(Button b, Control page)
    {
        foreach (Control c in pnlContent.Controls) c.Dispose();
        pnlContent.Controls.Clear(); page.Dock = DockStyle.Fill; pnlContent.Controls.Add(page);
        if (cur != null) { cur.BackColor = UI.Side; cur.ForeColor = UI.Tint((Color)cur.Tag, 0.55); }
        cur = b; b.BackColor = UI.Primary; b.ForeColor = Color.White;
    }

    void btnDoiMK_Click(object sender, EventArgs e)
    {
        using var f = new FrmDoiMatKhau();
        if (f.ShowDialog(this) == DialogResult.OK) UI.Info("Đổi mật khẩu thành công. Lần đăng nhập sau hãy dùng mật khẩu mới.");
    }

    void btnDangXuat_Click(object sender, EventArgs e) { Lib.LogSimple("Đăng xuất", Session.Name, Session.RoleName); LoggedOut = true; Close(); }
}
