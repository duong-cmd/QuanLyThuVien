using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

static class Db
{
    static readonly string CfgFile = Path.Combine(AppContext.BaseDirectory, "ketnoi.txt");
    const string Default = @"Server=.\SQLEXPRESS;Database=QuanLyThuVien;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;";
    public static string Conn = Load();

    static string Load()
    {
        try
        {
            if (File.Exists(CfgFile))
            {
                var l = File.ReadAllLines(CfgFile);
                if (l.Length >= 2 && l[0].Trim() != "" && l[1].Trim() != "")
                    return $"Server={l[0].Trim()};Database={l[1].Trim()};Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;";
            }
        }
        catch { }
        return Default;
    }

    public static void SaveTarget(string server, string database)
    { try { File.WriteAllLines(CfgFile, new[] { server, database }); } catch { } }

    public static string Hash(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));

    public static SqlCommand Cmd(SqlConnection c, SqlTransaction t, string sql, params (string, object)[] p)
    { var cmd = new SqlCommand(sql, c, t); foreach (var (n, v) in p) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value); return cmd; }

    public static DataTable Table(SqlConnection c, SqlTransaction t, string sql, params (string, object)[] p)
    { var dt = new DataTable(); new SqlDataAdapter(Cmd(c, t, sql, p)).Fill(dt); return dt; }

    public static DataTable Query(string sql, params (string, object)[] p)
    { using var c = new SqlConnection(Conn); return Table(c, null, sql, p); }

    public static int Exec(string sql, params (string, object)[] p)
    { using var c = new SqlConnection(Conn); c.Open(); return Cmd(c, null, sql, p).ExecuteNonQuery(); }

    public static object Scalar(string sql, params (string, object)[] p)
    { using var c = new SqlConnection(Conn); c.Open(); return Cmd(c, null, sql, p).ExecuteScalar(); }

    public static void EnsureAudit()
    {
        using var c = new SqlConnection(Conn); c.Open();
        using var cmd = Cmd(c, null, @"IF OBJECT_ID(N'dbo.NhatKy') IS NULL
            CREATE TABLE dbo.NhatKy(
              MaNK INT IDENTITY PRIMARY KEY,
              ThoiGian DATETIME NOT NULL DEFAULT GETDATE(),
              MaTK INT NULL REFERENCES TaiKhoan(MaTK),
              HanhDong NVARCHAR(40) NOT NULL,
              DoiTuong NVARCHAR(100) NULL,
              ChiTiet NVARCHAR(400) NULL)");
        cmd.CommandTimeout = 15; cmd.ExecuteNonQuery();
    }

    public static void Tx(Action<SqlConnection, SqlTransaction> work)
    {
        using var c = new SqlConnection(Conn); c.Open(); using var t = c.BeginTransaction();
        try { work(c, t); t.Commit(); } catch { t.Rollback(); throw; }
    }
}

static class Lib
{
    static string Cut(string s, int n) => s == null ? null : (s.Length <= n ? s : s[..n]);

    public static void Log(SqlConnection c, SqlTransaction t, string action, string target, string detail)
    {
        Db.Cmd(c, t, "INSERT NhatKy(MaTK,HanhDong,DoiTuong,ChiTiet) VALUES(@u,@a,@t,@d)",
            ("@u", Session.UserId == 0 ? null : Session.UserId), ("@a", Cut(action, 40)), ("@t", Cut(target, 100)), ("@d", Cut(detail, 400))).ExecuteNonQuery();
    }

    public static void LogSimple(string action, string target, string detail)
    {
        try { Db.Tx((c, t) => Log(c, t, action, target, detail)); } catch { }
    }

    static int Do(string sql, string action, string target, string detail, params (string, object)[] p)
    {
        int n = 0;
        Db.Tx((c, t) => { n = Db.Cmd(c, t, sql, p).ExecuteNonQuery(); if (n > 0) Log(c, t, action, target, detail); });
        return n;
    }

    public static int ParseId(string text, string what)
    {
        var d = new string((text ?? "").Where(char.IsDigit).ToArray());
        if (d == "" || !int.TryParse(d, out var n) || n <= 0) throw new Exception($"{what} không hợp lệ.");
        return n;
    }

    public static decimal Rule(string k) => Convert.ToDecimal(Db.Scalar("SELECT GiaTri FROM MucPhat WHERE MaMuc=@k", ("@k", k)));

    static string Slug(string s)
    {
        var sb = new StringBuilder();
        foreach (var ch in s.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
        return string.Concat(System.Text.RegularExpressions.Regex.Split(sb.ToString(), "[^A-Za-z0-9]+")
            .Where(w => w.Length > 0).Select(w => char.ToUpper(w[0]) + w[1..]));
    }

    public static void SaveBook(int id, string ten, string tg, int tl, string nxb, decimal gia)
    {
        Session.Require(Role.BoSung);
        if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(tg)) throw new Exception("Tên sách và tác giả không được để trống.");
        if (gia < 0) throw new Exception("Giá bìa không hợp lệ.");
        var p = new (string, object)[] { ("@a", ten.Trim()), ("@b", tg.Trim()), ("@c", tl), ("@d", nxb), ("@e", gia), ("@id", id) };
        if (id == 0) Do("INSERT DauSach(TenSach,TacGia,MaTheLoai,NhaXuatBan,GiaBia) VALUES(@a,@b,@c,@d,@e)", "Thêm sách", ten.Trim(), "Tác giả " + tg.Trim(), p);
        else Do("UPDATE DauSach SET TenSach=@a,TacGia=@b,MaTheLoai=@c,NhaXuatBan=@d,GiaBia=@e WHERE MaDauSach=@id", "Sửa sách", ten.Trim(), $"Đầu sách #{id}, giá bìa {gia:N0}", p);
    }

    public static void SetCover(int id, byte[] data)
    {
        Session.Require(Role.BoSung);
        if (data == null) Do("UPDATE DauSach SET AnhBia=NULL WHERE MaDauSach=@i", "Đổi ảnh bìa", $"Đầu sách #{id}", "Xóa ảnh bìa", ("@i", id));
        else Do("UPDATE DauSach SET AnhBia=@a WHERE MaDauSach=@i", "Đổi ảnh bìa", $"Đầu sách #{id}", "Cập nhật ảnh bìa", ("@a", data), ("@i", id));
    }

    public static void DeleteBook(int id)
    {
        Session.Require(Role.BoSung);
        Db.Tx((c, t) =>
        {
            int used = (int)Db.Cmd(c, t, "SELECT COUNT(*) FROM ChiTietMuon m JOIN BanSao b ON b.MaVach=m.MaVach WHERE b.MaDauSach=@d", ("@d", id)).ExecuteScalar();
            if (used > 0) throw new Exception("Đầu sách đã có lịch sử mượn nên không thể xóa. Hãy dùng 'Ngừng / Bật dùng'.");
            Db.Cmd(c, t, "DELETE FROM BanSao WHERE MaDauSach=@d", ("@d", id)).ExecuteNonQuery();
            Db.Cmd(c, t, "DELETE FROM DauSach WHERE MaDauSach=@d", ("@d", id)).ExecuteNonQuery();
            Log(c, t, "Xóa đầu sách", $"Đầu sách #{id}", "Xóa kèm toàn bộ bản sao");
        });
    }

    public static void MarkCopy(string code, string status)
    {
        Session.Require(Role.BoSung);
        if (status != "Hong" && status != "Mat") throw new Exception("Trạng thái không hợp lệ.");
        int n = Do("UPDATE BanSao SET TrangThai=@s WHERE MaVach=@v AND TrangThai=N'SanCo'", status == "Hong" ? "Đánh dấu hỏng" : "Đánh dấu mất", code, "Bản sao chuyển sang " + status, ("@s", status), ("@v", code));
        if (n == 0) throw new Exception("Chỉ đánh dấu được bản sao đang 'SanCo' (không đang được mượn).");
    }

    public static void CancelLoan(List<int> cts)
    {
        Session.Require(Role.ThuThu);
        Db.Tx((c, t) =>
        {
            foreach (var ct in cts)
            {
                var r = Db.Table(c, t, "SELECT MaPhieu,MaVach,DaTra FROM ChiTietMuon WITH(UPDLOCK) WHERE MaCT=@c", ("@c", ct));
                if (r.Rows.Count == 0) continue; var x = r.Rows[0];
                if ((bool)x["DaTra"]) throw new Exception("Lượt mượn đã trả, không thể hủy.");
                Db.Cmd(c, t, "DELETE FROM ChiTietMuon WHERE MaCT=@c", ("@c", ct)).ExecuteNonQuery();
                Db.Cmd(c, t, "UPDATE BanSao SET TrangThai=N'SanCo' WHERE MaVach=@v", ("@v", (string)x["MaVach"])).ExecuteNonQuery();
                Db.Cmd(c, t, "DELETE FROM PhieuMuon WHERE MaPhieu=@p AND NOT EXISTS(SELECT 1 FROM ChiTietMuon WHERE MaPhieu=@p)", ("@p", x["MaPhieu"])).ExecuteNonQuery();
                Log(c, t, "Hủy lượt mượn", (string)x["MaVach"], "Hủy lượt mượn nhập nhầm, bản sao trở về sẵn có");
            }
        });
    }

    public static void ToggleBook(int id)
    { Session.Require(Role.BoSung); Do("UPDATE DauSach SET HoatDong=CASE WHEN HoatDong=1 THEN 0 ELSE 1 END WHERE MaDauSach=@i", "Ngừng/Bật sách", $"Đầu sách #{id}", "Đổi trạng thái sử dụng", ("@i", id)); }

    static void MakeCopies(SqlConnection c, SqlTransaction t, int maDS, string prefix, int qty)
    {
        int n = 0;
        for (int i = 0; i < qty; i++)
        {
            string code;
            do { n++; code = $"{prefix}-{n:D2}"; }
            while ((int)Db.Cmd(c, t, "SELECT COUNT(*) FROM BanSao WHERE MaVach=@v", ("@v", code)).ExecuteScalar() > 0);
            Db.Cmd(c, t, "INSERT BanSao(MaVach,MaDauSach) VALUES(@v,@d)", ("@v", code), ("@d", maDS)).ExecuteNonQuery();
        }
    }

    public static void AddCopies(int maDS, string title, int qty)
    {
        Session.Require(Role.BoSung);
        if (qty < 1 || qty > 50) throw new Exception("Số lượng bản sao phải từ 1 đến 50.");
        var prefix = (string)Db.Scalar("SELECT MaSach FROM DauSach WHERE MaDauSach=@d", ("@d", maDS));
        Db.Tx((c, t) => { MakeCopies(c, t, maDS, prefix, qty); Log(c, t, "Thêm bản sao", prefix, $"Thêm {qty} bản sao"); });
    }

    public static void AddBook(string ten, string tg, int tl, string nxb, decimal gia, int qty, byte[] cover)
    {
        Session.Require(Role.BoSung);
        if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(tg)) throw new Exception("Tên sách và tác giả không được để trống.");
        if (gia < 0) throw new Exception("Giá bìa không hợp lệ.");
        if (qty < 0 || qty > 50) throw new Exception("Số bản sao ban đầu phải từ 0 đến 50.");
        Db.Tx((c, t) =>
        {
            int id = (int)Db.Cmd(c, t, "INSERT DauSach(TenSach,TacGia,MaTheLoai,NhaXuatBan,GiaBia) OUTPUT INSERTED.MaDauSach VALUES(@a,@b,@c,@d,@e)",
                ("@a", ten.Trim()), ("@b", tg.Trim()), ("@c", tl), ("@d", nxb), ("@e", gia)).ExecuteScalar();
            if (cover != null) Db.Cmd(c, t, "UPDATE DauSach SET AnhBia=@a WHERE MaDauSach=@i", ("@a", cover), ("@i", id)).ExecuteNonQuery();
            var ms = (string)Db.Cmd(c, t, "SELECT MaSach FROM DauSach WHERE MaDauSach=@i", ("@i", id)).ExecuteScalar();
            MakeCopies(c, t, id, ms, qty);
            Log(c, t, "Thêm sách", ten.Trim(), $"Mã {ms}, {qty} bản sao" + (cover != null ? ", có ảnh bìa" : ""));
        });
    }

    public static void ChangePassword(string oldPw, string newPw)
    {
        if (string.IsNullOrEmpty(oldPw)) throw new Exception("Hãy nhập mật khẩu hiện tại.");
        if (newPw == null || newPw.Length < 6) throw new Exception("Mật khẩu mới phải có ít nhất 6 ký tự.");
        if (newPw == oldPw) throw new Exception("Mật khẩu mới phải khác mật khẩu hiện tại.");
        int n = Do("UPDATE TaiKhoan SET MatKhauHash=@n WHERE MaTK=@i AND MatKhauHash=@o", "Đổi mật khẩu", Session.Name, "Tự đổi mật khẩu",
            ("@n", Db.Hash(newPw)), ("@i", Session.UserId), ("@o", Db.Hash(oldPw)));
        if (n == 0) throw new Exception("Mật khẩu hiện tại không đúng.");
    }

    public static void DeleteCopy(string code)
    {
        Session.Require(Role.BoSung);
        int n = Do("DELETE FROM BanSao WHERE MaVach=@v AND TrangThai=N'SanCo' AND NOT EXISTS(SELECT 1 FROM ChiTietMuon WHERE MaVach=@v)", "Xóa bản sao", code, "", ("@v", code));
        if (n == 0) throw new Exception("Chỉ xóa được bản sao 'SanCo' chưa từng được mượn.");
    }

    public static void RestoreCopy(string code)
    {
        Session.Require(Role.BoSung);
        int n = Do("UPDATE BanSao SET TrangThai=N'SanCo' WHERE MaVach=@v AND TrangThai IN (N'Hong',N'Mat')", "Khôi phục bản sao", code, "Hỏng/Mất → sẵn có", ("@v", code));
        if (n == 0) throw new Exception("Chỉ khôi phục được bản sao đang ở trạng thái Hỏng/Mất.");
    }

    public static int Borrow(int maDG, List<string> codes, int days)
    {
        Session.Require(Role.ThuThu);
        if (codes.Count == 0) throw new Exception("Chưa chọn bản sao nào để mượn.");
        if (days < 1) throw new Exception("Ngày hẹn trả phải sau ngày mượn (số ngày mượn ≥ 1).");
        int max = (int)Rule("MaxSach"), phieu = 0;
        Db.Tx((c, t) =>
        {
            var r = Db.Table(c, t, "SELECT NgayHetHan,HoatDong FROM DocGia WITH(UPDLOCK) WHERE MaDG=@d", ("@d", maDG));
            if (r.Rows.Count == 0) throw new Exception("Không tìm thấy độc giả.");
            if (!(bool)r.Rows[0]["HoatDong"]) throw new Exception("Thẻ độc giả đã bị ngừng sử dụng.");
            if ((DateTime)r.Rows[0]["NgayHetHan"] < DateTime.Today) throw new Exception("Thẻ độc giả đã hết hạn.");
            var cnt = Db.Table(c, t, @"SELECT COUNT(*) Dang, ISNULL(SUM(CASE WHEN m.HanTra<CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END),0) QuaHan
                FROM ChiTietMuon m JOIN PhieuMuon p ON p.MaPhieu=m.MaPhieu WHERE p.MaDG=@d AND m.DaTra=0", ("@d", maDG)).Rows[0];
            if ((int)cnt["QuaHan"] > 0) throw new Exception("Độc giả đang giữ sách quá hạn, phải trả trước khi mượn tiếp.");
            if ((int)cnt["Dang"] + codes.Count > max) throw new Exception($"Vượt giới hạn {max} cuốn mượn cùng lúc (đang mượn {cnt["Dang"]}).");
            phieu = (int)Db.Cmd(c, t, "INSERT PhieuMuon(MaDG,MaTK) OUTPUT INSERTED.MaPhieu VALUES(@d,@u)", ("@d", maDG), ("@u", Session.UserId)).ExecuteScalar();
            foreach (var v in codes)
            {
                int n = Db.Cmd(c, t, @"UPDATE BanSao SET TrangThai=N'DangMuon' WHERE MaVach=@v AND TrangThai=N'SanCo'
                    AND MaDauSach IN (SELECT MaDauSach FROM DauSach WHERE HoatDong=1)", ("@v", v)).ExecuteNonQuery();
                if (n == 0) throw new Exception($"Bản sao {v} không thể cho mượn (đang được mượn, hỏng/mất hoặc ngừng sử dụng). Hãy chọn bản sao khác còn trống.");
                Db.Cmd(c, t, "INSERT ChiTietMuon(MaPhieu,MaVach,HanTra) VALUES(@p,@v,DATEADD(DAY,@n,CAST(GETDATE() AS DATE)))",
                    ("@p", phieu), ("@v", v), ("@n", days)).ExecuteNonQuery();
            }
            var soPhieu = (string)Db.Cmd(c, t, "SELECT SoPhieu FROM PhieuMuon WHERE MaPhieu=@p", ("@p", phieu)).ExecuteScalar();
            var maDocGia = (string)Db.Cmd(c, t, "SELECT MaDocGia FROM DocGia WHERE MaDG=@d", ("@d", maDG)).ExecuteScalar();
            Log(c, t, "Lập phiếu mượn", soPhieu, $"Độc giả {maDocGia}, {codes.Count} cuốn: {string.Join(", ", codes)}, {days} ngày");
        });
        return phieu;
    }

    public static decimal Return(List<int> cts, string tinhTrang)
    {
        Session.Require(Role.ThuThu);
        if (cts.Count == 0) throw new Exception("Chưa chọn sách để trả.");
        decimal late = Rule("TreHan"), hong = Rule("Hong"), mat = Rule("Mat"), total = 0;
        string status = tinhTrang switch { "Hong" => "Hong", "Mat" => "Mat", _ => "SanCo" };
        Db.Tx((c, t) =>
        {
            foreach (var ct in cts)
            {
                var r = Db.Table(c, t, @"SELECT m.MaVach,m.HanTra,m.DaTra,d.GiaBia FROM ChiTietMuon m WITH(UPDLOCK)
                    JOIN BanSao b ON b.MaVach=m.MaVach JOIN DauSach d ON d.MaDauSach=b.MaDauSach WHERE m.MaCT=@c", ("@c", ct));
                if (r.Rows.Count == 0) throw new Exception("Không tìm thấy chi tiết mượn.");
                var x = r.Rows[0];
                if ((bool)x["DaTra"]) throw new Exception($"Bản sao {x["MaVach"]} đã được trả trước đó.");
                int pt = (int)Db.Cmd(c, t, "INSERT PhieuTra(MaCT,MaTK,TinhTrang) OUTPUT INSERTED.MaPT VALUES(@c,@u,@s)",
                    ("@c", ct), ("@u", Session.UserId), ("@s", tinhTrang)).ExecuteScalar();
                Db.Cmd(c, t, "UPDATE ChiTietMuon SET DaTra=1 WHERE MaCT=@c", ("@c", ct)).ExecuteNonQuery();
                Db.Cmd(c, t, "UPDATE BanSao SET TrangThai=@s WHERE MaVach=@v", ("@s", status), ("@v", (string)x["MaVach"])).ExecuteNonQuery();
                int days = Math.Max(0, (DateTime.Today - (DateTime)x["HanTra"]).Days);
                decimal price = (decimal)x["GiaBia"], before = total;
                void Fine(string why, decimal amt)
                {
                    amt = Math.Round(amt); if (amt <= 0) return; total += amt;
                    Db.Cmd(c, t, "INSERT TienPhat(MaPT,LyDo,SoTien) VALUES(@p,@l,@s)", ("@p", pt), ("@l", why), ("@s", amt)).ExecuteNonQuery();
                }
                Fine($"Trả trễ {days} ngày ({x["MaVach"]})", days * late);
                if (tinhTrang == "Hong") Fine($"Làm hỏng sách ({x["MaVach"]})", price * hong / 100);
                if (tinhTrang == "Mat") Fine($"Làm mất sách ({x["MaVach"]})", price * mat / 100);
                Log(c, t, "Trả sách", (string)x["MaVach"], $"Tình trạng {tinhTrang}, trễ {days} ngày, tiền phạt {total - before:N0} đ");
            }
        });
        return total;
    }

    public static void Extend(int ct)
    {
        Session.Require(Role.ThuThu);
        int n = Do(@"UPDATE ChiTietMuon SET HanTra=DATEADD(DAY,7,HanTra), SoLanGiaHan=SoLanGiaHan+1
            WHERE MaCT=@c AND DaTra=0 AND SoLanGiaHan<2 AND HanTra>=CAST(GETDATE() AS DATE)", "Gia hạn", $"Chi tiết mượn #{ct}", "Gia hạn thêm 7 ngày", ("@c", ct));
        if (n == 0) throw new Exception("Không thể gia hạn: sách đã trả, đã quá hạn hoặc đã gia hạn tối đa 2 lần.");
    }
}
