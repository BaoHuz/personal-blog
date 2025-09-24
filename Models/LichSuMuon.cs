using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLiThuVien.Models
{
    public class LichSuMuon
    {
        [Key]
        public int MaLichSuMuon { get; set; }

        [ForeignKey("MuonSach")]
        public int MaMuon { get; set; }
        public virtual MuonSach MuonSach { get; set; }

        [ForeignKey("Sach")]
        public int MaSach { get; set; }
        public virtual Sach Sach { get; set; }

        [ForeignKey("DocGia")]
        public int MaDocGia { get; set; }
        public virtual DocGia DocGia { get; set; }

        public DateTime NgayMuon { get; set; }
        public DateTime NgayTra { get; set; }
        public DateTime? NgayTraThucTe { get; set; }
        public decimal PhiPhat { get; set; }
        public string TinhTrang { get; set; }
        public bool DaXoa { get; set; }
    }
}
