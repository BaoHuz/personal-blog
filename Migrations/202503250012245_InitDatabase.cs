namespace QuanLiThuVien.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitDatabase : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DocGia",
                c => new
                    {
                        MaDocGia = c.Int(nullable: false, identity: true),
                        HoTen = c.String(nullable: false),
                        DiaChi = c.String(),
                        SoDienThoai = c.String(),
                        Email = c.String(),
                        TaiKhoan = c.String(),
                        MatKhau = c.String(),
                        LoaiDocGia = c.String(),
                    })
                .PrimaryKey(t => t.MaDocGia);
            
            CreateTable(
                "dbo.LichSuMuon",
                c => new
                    {
                        MaLichSuMuon = c.Int(nullable: false, identity: true),
                        MaMuon = c.Int(nullable: false),
                        NgayMuon = c.DateTime(nullable: false),
                        NgayTra = c.DateTime(nullable: false),
                        NgayTraThucTe = c.DateTime(),
                        PhiPhat = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TinhTrang = c.String(),
                    })
                .PrimaryKey(t => t.MaLichSuMuon)
                .ForeignKey("dbo.MuonSach", t => t.MaMuon, cascadeDelete: true)
                .Index(t => t.MaMuon);
            
            CreateTable(
                "dbo.MuonSach",
                c => new
                    {
                        MaMuon = c.Int(nullable: false, identity: true),
                        MaSach = c.Int(nullable: false),
                        MaDocGia = c.Int(nullable: false),
                        NgayMuon = c.DateTime(nullable: false),
                        NgayTra = c.DateTime(nullable: false),
                        TinhTrang = c.String(),
                        GhiChu = c.String(),
                    })
                .PrimaryKey(t => t.MaMuon)
                .ForeignKey("dbo.DocGia", t => t.MaDocGia, cascadeDelete: true)
                .ForeignKey("dbo.Sach", t => t.MaSach, cascadeDelete: true)
                .Index(t => t.MaSach)
                .Index(t => t.MaDocGia);
            
            CreateTable(
                "dbo.Sach",
                c => new
                    {
                        MaSach = c.Int(nullable: false, identity: true),
                        TenSach = c.String(nullable: false),
                        TacGia = c.String(),
                        TheLoai = c.String(),
                        NamXuatBan = c.Int(nullable: false),
                        TinhTrang = c.String(),
                        HinhAnh = c.String(),
                    })
                .PrimaryKey(t => t.MaSach);
            
            CreateTable(
                "dbo.NguoiDung",
                c => new
                    {
                        MaNguoiDung = c.Int(nullable: false, identity: true),
                        TaiKhoan = c.String(nullable: false, maxLength: 50),
                        MatKhau = c.String(nullable: false, maxLength: 255),
                        HoTen = c.String(maxLength: 100),
                        Email = c.String(),
                        SoDienThoai = c.String(maxLength: 15),
                        DiaChi = c.String(),
                        LoaiNguoiDung = c.String(maxLength: 50),
                        NgayDangKy = c.DateTime(nullable: false),
                        TrangThai = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.MaNguoiDung);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.LichSuMuon", "MaMuon", "dbo.MuonSach");
            DropForeignKey("dbo.MuonSach", "MaSach", "dbo.Sach");
            DropForeignKey("dbo.MuonSach", "MaDocGia", "dbo.DocGia");
            DropIndex("dbo.MuonSach", new[] { "MaDocGia" });
            DropIndex("dbo.MuonSach", new[] { "MaSach" });
            DropIndex("dbo.LichSuMuon", new[] { "MaMuon" });
            DropTable("dbo.NguoiDung");
            DropTable("dbo.Sach");
            DropTable("dbo.MuonSach");
            DropTable("dbo.LichSuMuon");
            DropTable("dbo.DocGia");
        }
    }
}
