using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web;

namespace QuanLiThuVien.Models
{
    public class NguoiDung
    {
        [Key]
        public int MaNguoiDung { get; set; }

        [Required(ErrorMessage = "Tài khoản không được để trống")]
        [StringLength(50)]
        public string TaiKhoan { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [StringLength(255)]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; }

        [StringLength(100)]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(15)]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; }

        [Display(Name = "Địa chỉ")]
        public string DiaChi { get; set; }

        [StringLength(50)]
        [Display(Name = "Loại người dùng")]
        public string LoaiNguoiDung { get; set; } // Admin, ThuThu, DocGia

        [DataType(DataType.Date)]
        [Display(Name = "Ngày đăng ký")]
        public DateTime NgayDangKy { get; set; } = DateTime.Now;

        [Display(Name = "Trạng thái")]
        public bool TrangThai { get; set; } = true; // true = hoạt động, false = khóa

        [StringLength(255)]
        [Display(Name = "Ảnh đại diện")]
        public string AnhDaiDien { get; set; } // Tên file ảnh đại diện

        // Không lưu vào CSDL - dùng khi upload ảnh đại diện mới
        [NotMapped]
        [Display(Name = "Tệp ảnh đại diện")]
        public HttpPostedFileBase FileAnhDaiDien { get; set; }
        public bool DaXoa { get; set; }
    }
}
