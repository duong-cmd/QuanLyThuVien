using System.Data;

static class Role { public const int Admin = 1, ThuThu = 2, BoSung = 3, ThongKe = 4; }

static class Session
{
    public static int UserId, RoleId; public static string Name = "";
    public static string RoleName => new[] { "", "Admin", "Thủ thư", "NV bổ sung sách", "Cán bộ thống kê" }[RoleId];
    public static bool Can(params int[] roles) => RoleId == Role.Admin || roles.Contains(RoleId);
    public static void Require(params int[] roles)
    { if (!Can(roles)) throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này."); }
}

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using (var k = new FrmKetNoi()) { if (k.ShowDialog() != DialogResult.OK) return; }
        while (true)
        {
            using (var l = new FrmDangNhap()) { if (l.ShowDialog() != DialogResult.OK) return; }
            var m = new FrmMain(); Application.Run(m);
            if (!m.LoggedOut) return;
        }
    }
}
