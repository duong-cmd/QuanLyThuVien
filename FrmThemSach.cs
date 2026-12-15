partial class FrmThemSach : Form
{
    byte[] cover;
    public string TenSach => txtTen.Text.Trim();
    public bool CoAnh => cover != null;

    public FrmThemSach()
    {
        InitializeComponent();
        if (UI.IsDesign) return;
        cboTL.DisplayMember = "TenTheLoai"; cboTL.ValueMember = "MaTheLoai"; cboTL.DataSource = Db.Query("SELECT * FROM TheLoai");
        txtSL.Text = "1";
    }

    void btnChonAnh_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        using var dlg = new OpenFileDialog { Filter = "Ảnh (jpg, png, bmp, gif)|*.jpg;*.jpeg;*.jfif;*.png;*.bmp;*.gif|Tất cả tệp (*.*)|*.*" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        cover = UI.ReadImage(dlg.FileName); picBia.Image?.Dispose(); picBia.Image = Image.FromStream(new MemoryStream(cover));
    });

    void btnLuu_Click(object sender, EventArgs e) => UI.Try(() =>
    {
        if (!decimal.TryParse(txtGia.Text.Trim() == "" ? "0" : txtGia.Text, out var gia)) throw new Exception("Giá bìa phải là số.");
        if (!int.TryParse(txtSL.Text, out var sl)) throw new Exception("Số bản sao phải là số nguyên.");
        Lib.AddBook(txtTen.Text, txtTacGia.Text, (int)cboTL.SelectedValue, txtNXB.Text, gia, sl, cover);
        DialogResult = DialogResult.OK;
    });
}
