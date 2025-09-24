using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.ComponentModel.DataAnnotations;


namespace QuanLiThuVien.Models
{
    public class Sach
    {
        [Key]
        public int MaSach { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống.")]
        public string TenSach { get; set; }

        public string TacGia { get; set; }
        public string TheLoai { get; set; }

        [Range(1000, 2100, ErrorMessage = "Năm xuất bản phải nằm trong khoảng từ 1000 đến 2100.")]
        public int NamXuatBan { get; set; }

        public string TinhTrang { get; set; }
        public string HinhAnh { get; set; }
        public string MoTa { get; set; }
        public bool DaXoa { get; set; } = false;

    }
}
