using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QuanLiThuVien.Data;
using QuanLiThuVien.Models;

namespace QuanLiThuVien.Controllers
{
    public class MuonSachController : Controller
    {
        private LibraryContext db = new LibraryContext();

        // Helper: kiểm tra quyền Admin
        private bool IsAdmin()
        {
            var nguoiDung = Session["NguoiDung"] as NguoiDung;
            return nguoiDung != null && nguoiDung.LoaiNguoiDung == "Admin";
        }

        // Helper: Cập nhật tình trạng mượn sách
        private void CapNhatTinhTrangMuonSach()
        {
            var ngayHienTai = DateTime.Now;
            var muonSachQuaHan = db.MuonSach
                .Where(m => !m.DaXoa && m.TinhTrang == "Đang mượn" && m.NgayTra < ngayHienTai)
                .ToList();

            foreach (var muonSach in muonSachQuaHan)
            {
                muonSach.TinhTrang = "Chưa trả";
            }
            db.SaveChanges();
        }

        // GET: MuonSach
        public ActionResult Index()
        {
            // Cập nhật tình trạng trước khi hiển thị
            CapNhatTinhTrangMuonSach();

            var muonSaches = db.MuonSach
                .Include(m => m.DocGia)
                .Include(m => m.Sach)
                .Where(m => !m.Sach.DaXoa && !m.DaXoa)
                .ToList();
            return View(muonSaches);
        }

        // GET: MuonSach/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            MuonSach muonSach = db.MuonSach.Find(id);
            if (muonSach == null || muonSach.Sach.DaXoa || muonSach.DaXoa)
                return HttpNotFound();

            return View(muonSach);
        }

        // GET: MuonSach/Create (chỉ Admin dùng)
        public ActionResult Create()
        {
            if (!IsAdmin())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            ViewBag.MaDocGia = new SelectList(db.DocGia, "MaDocGia", "HoTen");
            ViewBag.MaSach = new SelectList(db.Sach.Where(s => !s.DaXoa), "MaSach", "TenSach");
            return View();
        }

        // POST: MuonSach/Create (chỉ Admin dùng)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaMuon,MaSach,MaDocGia,SoLuong,NgayMuon,NgayTra,TinhTrang,GhiChu")] MuonSach muonSach)
        {
            if (!IsAdmin())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (ModelState.IsValid)
            {
                db.MuonSach.Add(muonSach);
                db.SaveChanges(); // Lưu MuonSach trước để có MaMuon nếu nó tự tăng

                return RedirectToAction("Index");
            }

            ViewBag.MaDocGia = new SelectList(db.DocGia, "MaDocGia", "HoTen", muonSach.MaDocGia);
            ViewBag.MaSach = new SelectList(db.Sach.Where(s => !s.DaXoa), "MaSach", "TenSach", muonSach.MaSach);
            return View(muonSach);
        }

        // GET: MuonSach/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!IsAdmin())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            MuonSach muonSach = db.MuonSach.Find(id);
            if (muonSach == null || muonSach.Sach.DaXoa || muonSach.DaXoa)
                return HttpNotFound();

            ViewBag.MaDocGia = new SelectList(db.DocGia, "MaDocGia", "HoTen", muonSach.MaDocGia);
            ViewBag.MaSach = new SelectList(db.Sach.Where(s => !s.DaXoa), "MaSach", "TenSach", muonSach.MaSach);
            return View(muonSach);
        }

        // POST: MuonSach/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaMuon,MaSach,MaDocGia,SoLuong,NgayMuon,NgayTra,TinhTrang,GhiChu,DaXoa")] MuonSach muonSach)
        {
            if (!IsAdmin())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (ModelState.IsValid)
            {
                db.Entry(muonSach).State = EntityState.Modified;
                // Nên tải bản gốc về để so sánh trước khi lưu nếu logic cập nhật phức tạp

                try
                {
                    db.SaveChanges(); // Lưu thay đổi cho MuonSach

                    // --- Đồng bộ: Cập nhật bản ghi LichSuMuon ---
                    var lichSuMuon = db.LichSuMuon.FirstOrDefault(ls => ls.MaMuon == muonSach.MaMuon);

                    if (lichSuMuon != null)
                    {
                        // Cập nhật các trường của LichSuMuon dựa trên MuonSach
                        // Bạn cần điều chỉnh logic cập nhật ở đây tùy thuộc vào trường nào thay đổi trong MuonSach
                        // và ảnh hưởng thế nào đến LichSuMuon
                        lichSuMuon.TinhTrang = muonSach.TinhTrang; // Đồng bộ TinhTrang
                        // Nếu logic là khi TinhTrang trong MuonSach chuyển sang 'Đã trả',
                        // thì cập nhật NgayTraThucTe trong LichSuMuon
                        // if (muonSach.TinhTrang == "Đã trả" && lichSuMuon.NgayTraThucTe == null)
                        // {
                        //     lichSuMuon.NgayTraThucTe = DateTime.Now;
                        // }
                        // Đồng bộ PhiPhat nếu trường này được quản lý ở MuonSach
                        // lichSuMuon.PhiPhat = muonSach.PhiPhat;


                        db.Entry(lichSuMuon).State = EntityState.Modified;
                        db.SaveChanges(); // Lưu thay đổi cho LichSuMuon
                    }
                    // --- Kết thúc đồng bộ ---

                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Xử lý lỗi concurrency cho MuonSach
                    // Cần tải lại dữ liệu, áp dụng lại thay đổi, và thử lưu lại
                    // Sau khi xử lý thành công lỗi concurrency cho MuonSach,
                    // logic đồng bộ với LichSuMuon cũng cần được thực hiện lại.
                    ModelState.AddModelError("", "Dữ liệu phiếu mượn đã bị thay đổi bởi người khác. Vui lòng thử lại.");
                    // Tải lại View với dữ liệu hiện tại
                    // ...
                    return View(muonSach); // Trả về view lỗi
                }
                catch (Exception ex)
                {
                    // Xử lý các lỗi khác
                    ModelState.AddModelError("", "Đã xảy ra lỗi khi lưu dữ liệu: " + ex.Message);
                    // ...
                    return View(muonSach); // Trả về view lỗi
                }
            }

            ViewBag.MaDocGia = new SelectList(db.DocGia, "MaDocGia", "HoTen", muonSach.MaDocGia);
            ViewBag.MaSach = new SelectList(db.Sach.Where(s => !s.DaXoa), "MaSach", "TenSach", muonSach.MaSach);
            return View(muonSach);
        }

        // GET: MuonSach/Delete/5
        public ActionResult Delete(int? id)
        {
            if (!IsAdmin())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            MuonSach muonSach = db.MuonSach.Find(id);
            if (muonSach == null || muonSach.Sach.DaXoa || muonSach.DaXoa)
                return HttpNotFound();

            return View(muonSach);
        }

        // POST: MuonSach/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            MuonSach muonSach = db.MuonSach.Find(id);
            if (muonSach != null)
            {
                muonSach.DaXoa = true;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ✅ NEW: Mượn sách từ trang Chi tiết Sách
        [HttpPost]
        public ActionResult Muon(int MaSach, int SoLuong)
        {
            var nguoiDung = Session["NguoiDung"] as NguoiDung;
            if (nguoiDung == null)
            {
                return RedirectToAction("DangNhap", "NguoiDung", new { returnUrl = Request.RawUrl });
            }

            // Gán dữ liệu cho MuonSach
            var muon = new MuonSach
            {
                MaSach = MaSach,
                MaDocGia = nguoiDung.MaNguoiDung,
                SoLuong = SoLuong,
                NgayMuon = DateTime.Now,
                NgayTra = DateTime.Now.AddDays(7),
                TinhTrang = "Đang mượn", // Trạng thái ban đầu
                DaXoa = false
            };

            db.MuonSach.Add(muon);
            db.SaveChanges(); // Lưu MuonSach để có MaMuon

            // --- Đồng bộ: Tạo bản ghi LichSuMuon ban đầu ---
            // Kiểm tra xem bản ghi LichSuMuon với MaMuon này đã tồn tại chưa
            var existingLichSuMuon = db.LichSuMuon.FirstOrDefault(ls => ls.MaMuon == muon.MaMuon);

            if (existingLichSuMuon == null)
            {
                var lichSuMuon = new LichSuMuon
                {
                    MaMuon = muon.MaMuon, // Sử dụng MaMuon từ bản ghi MuonSach vừa tạo
                    MaSach = muon.MaSach, // Copy từ MuonSach
                    MaDocGia = muon.MaDocGia, // Copy từ MuonSach
                    NgayMuon = muon.NgayMuon, // Copy từ MuonSach
                    NgayTra = muon.NgayTra, // Ngày Trả Dự Kiến (Copy từ MuonSach)
                    NgayTraThucTe = null,  // Chưa có ngày trả thực tế
                    TinhTrang = muon.TinhTrang, // Tình trạng ban đầu
                    PhiPhat = 0            // Phí phạt ban đầu
                    // Các trường khác của LichSuMuon nếu có
                };

                db.LichSuMuon.Add(lichSuMuon);
                db.SaveChanges(); // Lưu bản ghi LichSuMuon
            }
            // --- Kết thúc đồng bộ ---

            return RedirectToAction("Details", "Sach", new { id = MaSach });
        }

        // POST: MuonSach/CapNhatTinhTrang/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatTinhTrang(int id, string tinhTrang)
        {
            if (!IsAdmin())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            MuonSach muonSach = db.MuonSach.Find(id);
            if (muonSach == null || muonSach.DaXoa)
                return HttpNotFound();

            // Kiểm tra tình trạng hợp lệ
            var tinhTrangHopLe = new[] { "Đang mượn", "Đã trả", "Chưa trả" };
            if (!tinhTrangHopLe.Contains(tinhTrang))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            muonSach.TinhTrang = tinhTrang;
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Mượn Sách của tôi (cá nhân hóa - danh sách phiếu mượn)
        public ActionResult MuonSachCuaToi()
        {
            var user = Session["NguoiDung"] as NguoiDung;
            if (user == null)
                return RedirectToAction("Login", "NguoiDung");

            var muonSachCuaToi = db.MuonSach
                .Include(m => m.Sach)
                .Include(m => m.DocGia)
                .Where(m => m.DocGia.TaiKhoan == user.TaiKhoan && !m.DaXoa)
                .OrderByDescending(m => m.NgayMuon)
                .ToList();

            return View("Index", muonSachCuaToi);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
