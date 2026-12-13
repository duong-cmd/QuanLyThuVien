partial class FrmDangNhap : Form
{
    public FrmDangNhap()
    {
        InitializeComponent();
        if (UI.IsDesign) return;
        Icon = UI.AppIcon(); picLogo.Image = UI.Logo();
    }

    void btnLogin_Click(object sender, EventArgs e) => UI.Try(DoLogin);

    void DoLogin()
    {
        var r = Db.Query("SELECT MaTK,HoTen,MaVaiTro FROM TaiKhoan WHERE TenDangNhap=@u AND MatKhauHash=@h AND HoatDong=1",
            ("@u", txtUser.Text.Trim()), ("@h", Db.Hash(txtPass.Text)));
        if (r.Rows.Count == 0) { UI.Error("Sai tên đăng nhập, mật khẩu hoặc tài khoản đã bị khóa."); return; }
        Session.UserId = (int)r.Rows[0]["MaTK"]; Session.Name = (string)r.Rows[0]["HoTen"]; Session.RoleId = (int)r.Rows[0]["MaVaiTro"];
        Lib.LogSimple("Đăng nhập", Session.Name, Session.RoleName);
        DialogResult = DialogResult.OK;
    }
}
