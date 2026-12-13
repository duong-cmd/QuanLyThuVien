/* ========== QUẢN LÝ THƯ VIỆN - SQL SERVER ========== */
USE master;
GO
IF DB_ID(N'QuanLyThuVien') IS NOT NULL
BEGIN
  ALTER DATABASE QuanLyThuVien SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
  DROP DATABASE QuanLyThuVien;
END
GO
CREATE DATABASE QuanLyThuVien;
GO
USE QuanLyThuVien;
GO
CREATE TABLE VaiTro(MaVaiTro INT PRIMARY KEY, TenVaiTro NVARCHAR(50) NOT NULL);
CREATE TABLE TaiKhoan(
  MaTK INT IDENTITY PRIMARY KEY,
  MaTaiKhoan AS ('TK'+RIGHT('0000000000'+CAST(MaTK AS VARCHAR(10)),CASE WHEN MaTK<100 THEN 2 ELSE LEN(CAST(MaTK AS VARCHAR(10))) END)) PERSISTED,   -- TK01, TK02...
  TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
  MatKhauHash CHAR(64) NOT NULL,                       -- SHA-256 (hex hoa)
  HoTen NVARCHAR(100) NOT NULL,
  MaVaiTro INT NOT NULL REFERENCES VaiTro,
  HoatDong BIT NOT NULL DEFAULT 1);
CREATE TABLE TheLoai(
  MaTheLoai INT IDENTITY PRIMARY KEY,
  MaTL AS ('TL'+RIGHT('0000000000'+CAST(MaTheLoai AS VARCHAR(10)),CASE WHEN MaTheLoai<100 THEN 2 ELSE LEN(CAST(MaTheLoai AS VARCHAR(10))) END)) PERSISTED,   -- TL01, TL02...
  TenTheLoai NVARCHAR(100) NOT NULL UNIQUE);
-- ĐẦU SÁCH = tựa sách chung
CREATE TABLE DauSach(
  MaDauSach INT IDENTITY PRIMARY KEY,
  MaSach AS ('DS'+RIGHT('0000000000'+CAST(MaDauSach AS VARCHAR(10)),CASE WHEN MaDauSach<1000 THEN 3 ELSE LEN(CAST(MaDauSach AS VARCHAR(10))) END)) PERSISTED,   -- DS001, DS002...
  TenSach NVARCHAR(200) NOT NULL, TacGia NVARCHAR(100) NOT NULL,
  MaTheLoai INT NOT NULL REFERENCES TheLoai,
  NhaXuatBan NVARCHAR(100) NULL,
  GiaBia DECIMAL(12,0) NOT NULL CHECK(GiaBia>=0),
  HoatDong BIT NOT NULL DEFAULT 1);
-- BẢN SAO = từng cuốn vật lý, mã vạch riêng
CREATE TABLE BanSao(
  MaVach VARCHAR(60) PRIMARY KEY,   -- dạng DS001-01 (mã sách + số thứ tự bản sao)
  MaDauSach INT NOT NULL REFERENCES DauSach,
  TrangThai NVARCHAR(20) NOT NULL DEFAULT N'SanCo'
    CHECK(TrangThai IN (N'SanCo',N'DangMuon',N'Hong',N'Mat')),
  CONSTRAINT CK_BanSao_MaVach CHECK(MaVach LIKE 'DS[0-9][0-9][0-9]%-[0-9][0-9]%'));
CREATE TABLE DocGia(
  MaDG INT IDENTITY PRIMARY KEY,
  MaDocGia AS ('DG'+RIGHT('0000000000'+CAST(MaDG AS VARCHAR(10)),CASE WHEN MaDG<10000 THEN 4 ELSE LEN(CAST(MaDG AS VARCHAR(10))) END)) PERSISTED,   -- DG0001, DG0002...
  HoTen NVARCHAR(100) NOT NULL, SoDienThoai VARCHAR(15) NULL,
  NgayHetHan DATE NOT NULL, HoatDong BIT NOT NULL DEFAULT 1);
CREATE TABLE MucPhat(MaMuc VARCHAR(20) PRIMARY KEY, MoTa NVARCHAR(120) NOT NULL, GiaTri DECIMAL(12,0) NOT NULL CHECK(GiaTri>=0));
CREATE TABLE PhieuMuon(
  MaPhieu INT IDENTITY PRIMARY KEY,
  SoPhieu AS ('PM'+RIGHT('0000000000'+CAST(MaPhieu AS VARCHAR(10)),CASE WHEN MaPhieu<100000 THEN 5 ELSE LEN(CAST(MaPhieu AS VARCHAR(10))) END)) PERSISTED,   -- PM00001...
  MaDG INT NOT NULL REFERENCES DocGia, MaTK INT NOT NULL REFERENCES TaiKhoan,
  NgayMuon DATETIME NOT NULL DEFAULT GETDATE());
CREATE TABLE ChiTietMuon(
  MaCT INT IDENTITY PRIMARY KEY,
  MaPhieu INT NOT NULL REFERENCES PhieuMuon,
  MaVach VARCHAR(60) NOT NULL REFERENCES BanSao,
  HanTra DATE NOT NULL,
  SoLanGiaHan INT NOT NULL DEFAULT 0 CHECK(SoLanGiaHan BETWEEN 0 AND 2),
  DaTra BIT NOT NULL DEFAULT 0);
-- Chốt chặn cuối ở CSDL: một bản sao chỉ có tối đa 1 lượt mượn chưa trả
CREATE UNIQUE INDEX UX_BanSao_DangMuon ON ChiTietMuon(MaVach) WHERE DaTra=0;
CREATE TABLE PhieuTra(
  MaPT INT IDENTITY PRIMARY KEY,
  SoPhieuTra AS ('PT'+RIGHT('0000000000'+CAST(MaPT AS VARCHAR(10)),CASE WHEN MaPT<100000 THEN 5 ELSE LEN(CAST(MaPT AS VARCHAR(10))) END)) PERSISTED,   -- PT00001...
  MaCT INT NOT NULL UNIQUE REFERENCES ChiTietMuon,
  MaTK INT NOT NULL REFERENCES TaiKhoan,
  NgayTra DATETIME NOT NULL DEFAULT GETDATE(),
  TinhTrang NVARCHAR(10) NOT NULL CHECK(TinhTrang IN (N'Tot',N'Hong',N'Mat')));
CREATE TABLE TienPhat(
  MaPhat INT IDENTITY PRIMARY KEY,
  MaPT INT NOT NULL REFERENCES PhieuTra,
  LyDo NVARCHAR(120) NOT NULL, SoTien DECIMAL(12,0) NOT NULL);
-- Nhật ký hoạt động (ai làm gì, lúc nào)
CREATE TABLE NhatKy(
  MaNK INT IDENTITY PRIMARY KEY,
  ThoiGian DATETIME NOT NULL DEFAULT GETDATE(),
  MaTK INT NULL REFERENCES TaiKhoan(MaTK),
  HanhDong NVARCHAR(40) NOT NULL,
  DoiTuong NVARCHAR(100) NULL,
  ChiTiet NVARCHAR(400) NULL);
GO
/* ---------- DỮ LIỆU MẪU (mật khẩu tất cả: 123456) ---------- */
INSERT VaiTro VALUES (1,N'Admin'),(2,N'Thủ thư'),(3,N'Nhân viên bổ sung sách'),(4,N'Cán bộ thống kê');
DECLARE @h CHAR(64)=CONVERT(CHAR(64),HASHBYTES('SHA2_256','123456'),2);
INSERT TaiKhoan(TenDangNhap,MatKhauHash,HoTen,MaVaiTro) VALUES
 ('admin',@h,N'Quản trị viên',1),('thuthu',@h,N'Nguyễn Thị Thủ Thư',2),
 ('bosung',@h,N'Trần Văn Bổ Sung',3),('thongke',@h,N'Lê Thống Kê',4);
INSERT MucPhat VALUES
 ('TreHan',N'Phạt trả trễ (VNĐ / ngày / cuốn)',5000),
 ('Hong',N'Phạt làm hỏng sách (% giá bìa)',50),
 ('Mat',N'Phạt làm mất sách (% giá bìa)',100),
 ('MaxSach',N'Số cuốn mượn tối đa cùng lúc',5);
INSERT TheLoai VALUES (N'Văn học'),(N'Kỹ năng sống'),(N'Thiếu nhi'),(N'Công nghệ');
INSERT DauSach(TenSach,TacGia,MaTheLoai,NhaXuatBan,GiaBia) VALUES
 (N'Nhà Giả Kim',N'Paulo Coelho',1,N'NXB Văn Học',79000),
 (N'Đắc Nhân Tâm',N'Dale Carnegie',2,N'NXB Tổng Hợp',86000),
 (N'Dế Mèn Phiêu Lưu Ký',N'Tô Hoài',3,N'NXB Kim Đồng',65000),
 (N'Clean Code',N'Robert C. Martin',4,N'Prentice Hall',350000);
INSERT BanSao(MaVach,MaDauSach) VALUES
 ('DS001-01',1),('DS001-02',1),('DS001-03',1),
 ('DS002-01',2),('DS002-02',2),
 ('DS003-01',3),('DS003-02',3),
 ('DS004-01',4);
INSERT DocGia(HoTen,SoDienThoai,NgayHetHan) VALUES
 (N'Nguyễn Văn A','0901000001',DATEADD(YEAR,1,GETDATE())),
 (N'Trần Thị B','0901000002',DATEADD(YEAR,1,GETDATE())),
 (N'Lê Văn C (thẻ hết hạn)','0901000003',DATEADD(DAY,-30,GETDATE()));
-- Đang mượn: A mượn Nhà Giả Kim 01 (còn hạn); B mượn Clean Code (quá hạn 6 ngày)
INSERT PhieuMuon(MaDG,MaTK,NgayMuon) VALUES (1,2,DATEADD(DAY,-7,GETDATE()));
INSERT ChiTietMuon(MaPhieu,MaVach,HanTra) VALUES (SCOPE_IDENTITY(),'DS001-01',DATEADD(DAY,7,CAST(GETDATE() AS DATE)));
INSERT PhieuMuon(MaDG,MaTK,NgayMuon) VALUES (2,2,DATEADD(DAY,-20,GETDATE()));
INSERT ChiTietMuon(MaPhieu,MaVach,HanTra) VALUES (SCOPE_IDENTITY(),'DS004-01',DATEADD(DAY,-6,CAST(GETDATE() AS DATE)));
UPDATE BanSao SET TrangThai=N'DangMuon' WHERE MaVach IN ('DS001-01','DS004-01');
-- Lịch sử đã trả (để có số liệu thống kê theo tháng)
DECLARE @i INT=1, @p INT;
WHILE @i<=6 BEGIN
  INSERT PhieuMuon(MaDG,MaTK,NgayMuon) VALUES (1,2,DATEADD(MONTH,-@i,GETDATE()));
  SET @p=SCOPE_IDENTITY();
  INSERT ChiTietMuon(MaPhieu,MaVach,HanTra,DaTra) VALUES (@p,'DS002-01',DATEADD(DAY,14,CAST(DATEADD(MONTH,-@i,GETDATE()) AS DATE)),1);
  INSERT PhieuTra(MaCT,MaTK,NgayTra,TinhTrang) VALUES (SCOPE_IDENTITY(),2,DATEADD(DAY,10,DATEADD(MONTH,-@i,GETDATE())),N'Tot');
  SET @i+=1;
END
GO

GO
/* ===== NÂNG CẤP: thêm cột ảnh bìa + thêm nhiều sách mẫu (chạy được nhiều lần) ===== */
USE QuanLyThuVien;
GO
IF COL_LENGTH('DauSach','AnhBia') IS NULL ALTER TABLE DauSach ADD AnhBia VARBINARY(MAX) NULL;
GO
INSERT TheLoai(TenTheLoai) SELECT v FROM (VALUES (N'Lịch sử'),(N'Khoa học'),(N'Kinh tế'),(N'Tâm lý'),(N'Trinh thám'),(N'Ngoại ngữ')) t(v)
WHERE NOT EXISTS (SELECT 1 FROM TheLoai WHERE TenTheLoai=v);

DECLARE @b TABLE(Ten NVARCHAR(200),TG NVARCHAR(100),TL NVARCHAR(100),NXB NVARCHAR(100),Gia DECIMAL(12,0),SL INT);
INSERT @b VALUES
 (N'Số Đỏ',N'Vũ Trọng Phụng',N'Văn học',N'NXB Văn Học',68000,3),
 (N'Tắt Đèn',N'Ngô Tất Tố',N'Văn học',N'NXB Văn Học',45000,2),
 (N'Truyện Kiều',N'Nguyễn Du',N'Văn học',N'NXB Văn Học',89000,3),
 (N'Chí Phèo',N'Nam Cao',N'Văn học',N'NXB Văn Học',52000,2),
 (N'Mắt Biếc',N'Nguyễn Nhật Ánh',N'Văn học',N'NXB Trẻ',110000,4),
 (N'Tôi Thấy Hoa Vàng Trên Cỏ Xanh',N'Nguyễn Nhật Ánh',N'Văn học',N'NXB Trẻ',98000,4),
 (N'Rừng Na Uy',N'Haruki Murakami',N'Văn học',N'NXB Hội Nhà Văn',135000,2),
 (N'Những Người Khốn Khổ',N'Victor Hugo',N'Văn học',N'NXB Văn Học',199000,2),
 (N'Ông Già Và Biển Cả',N'Ernest Hemingway',N'Văn học',N'NXB Văn Học',59000,3),
 (N'1984',N'George Orwell',N'Văn học',N'NXB Hội Nhà Văn',95000,3),
 (N'Giết Con Chim Nhại',N'Harper Lee',N'Văn học',N'NXB Văn Học',120000,2),
 (N'Hoàng Tử Bé',N'Antoine de Saint-Exupéry',N'Thiếu nhi',N'NXB Kim Đồng',55000,4),
 (N'Doraemon Tập 1',N'Fujiko F. Fujio',N'Thiếu nhi',N'NXB Kim Đồng',22000,5),
 (N'Harry Potter và Hòn Đá Phù Thủy',N'J.K. Rowling',N'Thiếu nhi',N'NXB Trẻ',150000,4),
 (N'Cho Tôi Xin Một Vé Đi Tuổi Thơ',N'Nguyễn Nhật Ánh',N'Thiếu nhi',N'NXB Trẻ',80000,3),
 (N'Đời Ngắn Đừng Ngủ Dài',N'Robin Sharma',N'Kỹ năng sống',N'NXB Trẻ',70000,3),
 (N'7 Thói Quen Của Người Thành Đạt',N'Stephen R. Covey',N'Kỹ năng sống',N'NXB Tổng Hợp',139000,3),
 (N'Tuổi Trẻ Đáng Giá Bao Nhiêu',N'Rosie Nguyễn',N'Kỹ năng sống',N'NXB Hội Nhà Văn',75000,3),
 (N'Nghĩ Giàu Làm Giàu',N'Napoleon Hill',N'Kỹ năng sống',N'NXB Tổng Hợp',98000,2),
 (N'Atomic Habits',N'James Clear',N'Kỹ năng sống',N'NXB Thế Giới',149000,4),
 (N'Introduction to Algorithms',N'Cormen, Leiserson, Rivest, Stein',N'Công nghệ',N'MIT Press',890000,2),
 (N'The Pragmatic Programmer',N'Andrew Hunt, David Thomas',N'Công nghệ',N'Addison-Wesley',420000,2),
 (N'Design Patterns',N'Gang of Four',N'Công nghệ',N'Addison-Wesley',480000,2),
 (N'C# in Depth',N'Jon Skeet',N'Công nghệ',N'Manning',560000,2),
 (N'Python Crash Course',N'Eric Matthes',N'Công nghệ',N'No Starch Press',390000,3),
 (N'Database System Concepts',N'Silberschatz, Korth, Sudarshan',N'Công nghệ',N'McGraw-Hill',750000,2),
 (N'Sapiens Lược Sử Loài Người',N'Yuval Noah Harari',N'Lịch sử',N'NXB Tổng Hợp',189000,4),
 (N'Đại Việt Sử Ký Toàn Thư',N'Ngô Sĩ Liên',N'Lịch sử',N'NXB Văn Hóa',320000,2),
 (N'Việt Nam Sử Lược',N'Trần Trọng Kim',N'Lịch sử',N'NXB Văn Học',145000,3),
 (N'Súng, Vi Trùng Và Thép',N'Jared Diamond',N'Lịch sử',N'NXB Thế Giới',210000,2),
 (N'Lược Sử Thời Gian',N'Stephen Hawking',N'Khoa học',N'NXB Trẻ',99000,3),
 (N'Vũ Trụ Trong Vỏ Hạt Dẻ',N'Stephen Hawking',N'Khoa học',N'NXB Trẻ',125000,2),
 (N'Nguồn Gốc Các Loài',N'Charles Darwin',N'Khoa học',N'NXB Thế Giới',175000,2),
 (N'Cosmos',N'Carl Sagan',N'Khoa học',N'NXB Thế Giới',160000,2),
 (N'Cha Giàu Cha Nghèo',N'Robert Kiyosaki',N'Kinh tế',N'NXB Trẻ',88000,4),
 (N'Nhà Đầu Tư Thông Minh',N'Benjamin Graham',N'Kinh tế',N'NXB Thế Giới',229000,2),
 (N'Từ Tốt Đến Vĩ Đại',N'Jim Collins',N'Kinh tế',N'NXB Trẻ',139000,3),
 (N'Khởi Nghiệp Tinh Gọn',N'Eric Ries',N'Kinh tế',N'NXB Thế Giới',119000,2),
 (N'Nghệ Thuật Tinh Tế Của Việc Đếch Quan Tâm',N'Mark Manson',N'Tâm lý',N'NXB Thế Giới',108000,3),
 (N'Tư Duy Nhanh Và Chậm',N'Daniel Kahneman',N'Tâm lý',N'NXB Thế Giới',199000,3),
 (N'Đi Tìm Lẽ Sống',N'Viktor Frankl',N'Tâm lý',N'NXB Tổng Hợp',76000,3),
 (N'Hiểu Về Trái Tim',N'Minh Niệm',N'Tâm lý',N'NXB Trẻ',118000,3),
 (N'Sherlock Holmes Toàn Tập',N'Arthur Conan Doyle',N'Trinh thám',N'NXB Văn Học',320000,3),
 (N'Án Mạng Trên Chuyến Tàu Tốc Hành Phương Đông',N'Agatha Christie',N'Trinh thám',N'NXB Trẻ',99000,3),
 (N'Mật Mã Da Vinci',N'Dan Brown',N'Trinh thám',N'NXB Văn Học',145000,3),
 (N'Cô Gái Mất Tích',N'Gillian Flynn',N'Trinh thám',N'NXB Văn Học',129000,2),
 (N'Giáo Trình Hán Ngữ 1',N'Dương Ký Châu',N'Ngoại ngữ',N'NXB Đại Học Quốc Gia',150000,3),
 (N'600 Essential Words for the TOEIC',N'Lin Lougheed',N'Ngoại ngữ',N'Barrons',210000,3),
 (N'Minna no Nihongo Sơ Cấp 1',N'3A Corporation',N'Ngoại ngữ',N'NXB Trẻ',180000,3),
 (N'Từ Điển Anh - Việt',N'Viện Ngôn Ngữ Học',N'Ngoại ngữ',N'NXB Khoa Học Xã Hội',250000,2);

INSERT DauSach(TenSach,TacGia,MaTheLoai,NhaXuatBan,GiaBia)
SELECT b.Ten,b.TG,t.MaTheLoai,b.NXB,b.Gia FROM @b b JOIN TheLoai t ON t.TenTheLoai=b.TL
WHERE NOT EXISTS (SELECT 1 FROM DauSach d WHERE d.TenSach=b.Ten);

-- Tạo bản sao (mã vạch <mã sách>-<số thứ tự>, ví dụ DS005-01) cho các đầu sách chưa có bản sao
INSERT BanSao(MaVach,MaDauSach)
SELECT d.MaSach+'-'+RIGHT('0'+CAST(n.n AS VARCHAR(2)),2), d.MaDauSach
FROM DauSach d JOIN @b b ON b.Ten=d.TenSach
JOIN (VALUES (1),(2),(3),(4),(5)) n(n) ON n.n<=b.SL
WHERE NOT EXISTS (SELECT 1 FROM BanSao x WHERE x.MaDauSach=d.MaDauSach);

INSERT DocGia(HoTen,SoDienThoai,NgayHetHan)
SELECT v.a,v.b,DATEADD(YEAR,1,GETDATE()) FROM (VALUES
 (N'Phạm Minh Đức','0912000004'),(N'Hoàng Thị Lan','0912000005'),(N'Vũ Quốc Bảo','0912000006'),(N'Đỗ Thùy Linh','0912000007')) v(a,b)
WHERE NOT EXISTS (SELECT 1 FROM DocGia WHERE SoDienThoai=v.b);
GO
