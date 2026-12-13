partial class FrmDoiMatKhau : Form
{
    public FrmDoiMatKhau() { InitializeComponent(); }

    void btnLuu_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        if (txtMoi.Text != txtNhapLai.Text) throw new Exception("Mật khẩu mới và phần nhập lại không khớp.");
        Lib.ChangePassword(txtCu.Text, txtMoi.Text);
        DialogResult = DialogResult.OK;
    });
}
