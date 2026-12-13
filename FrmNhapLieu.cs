partial class FrmNhapLieu : Form
{
    public Action OnSave;
    public FlowLayoutPanel Fields => flowFields;
    public FrmNhapLieu() { InitializeComponent(); }
    void btnLuu_Click(object sender, EventArgs e) => UI.Try(() => { OnSave?.Invoke(); DialogResult = DialogResult.OK; });
}
