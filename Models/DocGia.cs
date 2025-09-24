using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.ComponentModel.DataAnnotations;

namespace QuanLiThuVien.Models
{
    public class DocGia
    {
        [Key]
        public int MaDocGia { get; set; }

        [Required]
        public string HoTen { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string TaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public string LoaiDocGia { get; set; }
        public bool DaXoa { get; set; }
    }
}
