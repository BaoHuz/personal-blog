using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Data.Entity;
using QuanLiThuVien.Models;

namespace QuanLiThuVien.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext() : base("LibraryDB") { }

        public DbSet<Sach> Sach { get; set; }
        public DbSet<DocGia> DocGia { get; set; }
        public DbSet<MuonSach> MuonSach { get; set; }
        public DbSet<LichSuMuon> LichSuMuon { get; set; }
        public DbSet<NguoiDung> NguoiDung { get; set; }  // Thêm dòng này

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.PluralizingTableNameConvention>();
        }
    }
}



