using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Data.SqlClient;

partial class FrmKetNoi : Form
{
    int countdown;

    public FrmKetNoi()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        Icon = UI.AppIcon(); picLogo.Image = UI.Logo();
        var b = new SqlConnectionStringBuilder(Db.Conn);
        txtServer.Text = b.DataSource; txtDatabase.Text = b.InitialCatalog;
    }

    async void FrmKetNoi_Shown(object sender, EventArgs e) => await TestAsync();
    async void btnRetry_Click(object sender, EventArgs e) => await TestAsync();

    void txtTarget_TextChanged(object sender, EventArgs e)
    {
        timerAuto.Stop(); btnContinue.Enabled = false; btnContinue.Text = "Tiếp tục";
    }

    void timerAuto_Tick(object sender, EventArgs e)
    {
        countdown--;
        if (countdown <= 0) { timerAuto.Stop(); DialogResult = DialogResult.OK; return; }
        btnContinue.Text = $"Tiếp tục ({countdown})";
    }

    void SetState(string status, Color color, string detail, bool busy)
    {
        lblStatus.Text = status; lblStatus.ForeColor = color; lblDetail.Text = detail;
        progress.Visible = busy; btnRetry.Enabled = !busy; txtServer.Enabled = txtDatabase.Enabled = !busy;
    }

    async Task TestAsync()
    {
        timerAuto.Stop(); btnContinue.Enabled = false; btnContinue.Text = "Tiếp tục";
        SetState("Đang kết nối...", Color.FromArgb(55, 65, 81), "Đang kiểm tra máy chủ " + txtServer.Text.Trim() + " ...", true);
        var b = new SqlConnectionStringBuilder(Db.Conn)
        { DataSource = txtServer.Text.Trim(), InitialCatalog = txtDatabase.Text.Trim(), ConnectTimeout = 30, Encrypt = false };
        var sw = Stopwatch.StartNew();
        try
        {
            var info = await Task.Run(() =>
            {
                using var c = new SqlConnection(b.ConnectionString); c.Open();
                using var cmd = new SqlCommand("SELECT CAST(SERVERPROPERTY('ProductVersion') AS NVARCHAR(50)), CASE WHEN OBJECT_ID(N'dbo.TaiKhoan') IS NULL THEN 0 ELSE 1 END", c) { CommandTimeout = 20 };
                using var r = cmd.ExecuteReader(); r.Read();
                return (Version: r.GetString(0), Ready: r.GetInt32(1) == 1);
            });
            sw.Stop();
            if (!info.Ready)
            {
                SetState("⚠ Đã kết nối nhưng database còn trống", Color.FromArgb(217, 119, 6),
                    "Hãy chạy file QuanLyThuVien.sql trong SSMS để tạo bảng và dữ liệu mẫu, rồi bấm Kiểm tra lại.", false);
                return;
            }
            Db.Conn = b.ConnectionString; Db.SaveTarget(b.DataSource, b.InitialCatalog);
            try { Db.EnsureAudit(); } catch { }
            SetState("✔ Kết nối thành công", Color.FromArgb(39, 174, 96),
                $"Máy chủ: {b.DataSource}   •   Database: {b.InitialCatalog}\nSQL Server {info.Version}   •   đã có bảng dữ liệu   •   {sw.ElapsedMilliseconds} ms", false);
            btnContinue.Enabled = true; countdown = 3; btnContinue.Text = $"Tiếp tục ({countdown})"; timerAuto.Start();
        }
        catch (SqlException ex)
        {
            var msg = ex.Number switch
            {
                4060 => $"Không tìm thấy database '{b.InitialCatalog}'. Hãy chạy file QuanLyThuVien.sql trong SSMS trước.",
                -2 => "SQL Server không phản hồi (hết thời gian chờ). Thường do một cửa sổ query trong SSMS đang mở giao dịch dở và khóa database: hãy đóng các tab query trong SSMS (chọn No khi hỏi lưu/commit) rồi bấm Kiểm tra lại.",
                18456 => "Đăng nhập SQL Server bị từ chối (sai quyền Windows Authentication).",
                53 or -1 or 2 or 40 or 1231 => $"Không tìm thấy máy chủ '{b.DataSource}'. Kiểm tra tên server (ví dụ .\\SQLEXPRESS hoặc DAT\\SQLEXPRESS) và dịch vụ SQL Server đã chạy chưa.",
                _ => ex.Message
            };
            SetState("✖ Kết nối thất bại", Color.FromArgb(220, 38, 38), msg, false);
        }
        catch (Exception ex) { SetState("✖ Kết nối thất bại", Color.FromArgb(220, 38, 38), ex.Message, false); }
    }
}
