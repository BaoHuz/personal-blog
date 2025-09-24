using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QuanLiThuVien.Data;
using QuanLiThuVien.Models;

namespace QuanLiThuVien.Controllers
{
    public class LichSuMuonController : Controller
    {
        private LibraryContext db = new LibraryContext();

        // Helper: kiểm tra quyền Admin (Copy from MuonSachController)
        private bool IsAdmin()
        {
            var nguoiDung = Session["NguoiDung"] as NguoiDung;
            return nguoiDung != null && nguoiDung.LoaiNguoiDung == "Admin";
        }

        // GET: LichSuMuon
        public ActionResult Index(string searchString, string statusFilter, DateTime? fromDate, DateTime? toDate)
        {
            // Store current filter values in ViewBag
            ViewBag.CurrentFilter = searchString;
            ViewBag.CurrentStatus = statusFilter;
            ViewBag.CurrentFromDate = fromDate?.ToString("yyyy-MM-dd"); // Format for HTML date input
            ViewBag.CurrentToDate = toDate?.ToString("yyyy-MM-dd");   // Format for HTML date input

            var lichSuMuons = db.LichSuMuon
                .Include(l => l.MuonSach)
                .Where(l => !l.DaXoa && !l.MuonSach.DaXoa && !l.MuonSach.Sach.DaXoa)
                .GroupBy(l => l.MaMuon)
                .Select(g => g.FirstOrDefault());

            // Apply search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                lichSuMuons = lichSuMuons.Where(l =>
                    l.MuonSach.Sach.TenSach.Contains(searchString) ||
                    l.MaMuon.ToString().Contains(searchString) ||
                    l.MuonSach.DocGia.HoTen.Contains(searchString));
            }

            // Apply status filter
            if (!string.IsNullOrEmpty(statusFilter))
            {
                lichSuMuons = lichSuMuons.Where(l => l.MuonSach.TinhTrang == statusFilter);
            }

            // Apply date filters
            if (fromDate.HasValue)
            {
                lichSuMuons = lichSuMuons.Where(l => l.NgayMuon >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                // Add one day to include the end date
                var endOfDayToDate = toDate.Value.AddDays(1);
                lichSuMuons = lichSuMuons.Where(l => l.NgayMuon < endOfDayToDate);
            }

            // Order the results (optional but good practice)
            lichSuMuons = lichSuMuons.OrderBy(l => l.MaMuon);

            return View(lichSuMuons.ToList());
        }

        // GET: LichSuMuon/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            LichSuMuon lichSuMuon = db.LichSuMuon
                .Include(l => l.MuonSach)
                .FirstOrDefault(l => l.MaLichSuMuon == id);

            if (lichSuMuon == null || lichSuMuon.MuonSach.Sach.DaXoa)
                return HttpNotFound();

            return View(lichSuMuon);
        }

        // GET: LichSuMuon/Create
        public ActionResult Create()
        {
            ViewBag.MaMuon = new SelectList(
                db.MuonSach.Where(m => !m.Sach.DaXoa), "MaMuon", "TinhTrang");

            // Thêm danh sách sách và độc giả cho dropdowns
            ViewBag.MaSachList = new SelectList(db.Sach.Where(s => !s.DaXoa), "MaSach", "TenSach");
            ViewBag.MaDocGiaList = new SelectList(db.DocGia, "MaDocGia", "HoTen");

            return View();
        }

        // POST: LichSuMuon/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaLichSuMuon,MaMuon,NgayMuon,NgayTra,NgayTraThucTe,PhiPhat,TinhTrang")] LichSuMuon lichSuMuon)
        {
            if (ModelState.IsValid)
            {
                db.LichSuMuon.Add(lichSuMuon);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaMuon = new SelectList(
                db.MuonSach.Where(m => !m.Sach.DaXoa), "MaMuon", "TinhTrang", lichSuMuon.MaMuon);
            return View(lichSuMuon);
        }

        // GET: LichSuMuon/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            LichSuMuon lichSuMuon = db.LichSuMuon.Find(id);
            if (lichSuMuon == null)
                return HttpNotFound();

            ViewBag.MaMuon = new SelectList(
                db.MuonSach.Where(m => !m.Sach.DaXoa), "MaMuon", "TinhTrang", lichSuMuon.MaMuon);
            return View(lichSuMuon);
        }

        // POST: LichSuMuon/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaLichSuMuon,MaMuon,NgayMuon,NgayTra,NgayTraThucTe,PhiPhat,TinhTrang")] LichSuMuon lichSuMuon)
        {
            if (ModelState.IsValid)
            {
                db.Entry(lichSuMuon).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaMuon = new SelectList(
                db.MuonSach.Where(m => !m.Sach.DaXoa), "MaMuon", "TinhTrang", lichSuMuon.MaMuon);
            return View(lichSuMuon);
        }

        // GET: LichSuMuon/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            LichSuMuon lichSuMuon = db.LichSuMuon
                .Include(l => l.MuonSach)
                .FirstOrDefault(l => l.MaLichSuMuon == id);

            if (lichSuMuon == null || lichSuMuon.MuonSach.Sach.DaXoa)
                return HttpNotFound();

            return View(lichSuMuon);
        }

        // POST: LichSuMuon/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            LichSuMuon lichSuMuon = db.LichSuMuon.Find(id);
            if (lichSuMuon != null)
            {
                lichSuMuon.DaXoa = true;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Lịch sử Mượn của tôi (cá nhân hóa)
        public ActionResult LichSuMuonCuaToi()
        {
            var user = Session["NguoiDung"] as NguoiDung;
            if (user == null)
                return RedirectToAction("Login", "NguoiDung");

            var lichSu = db.LichSuMuon
                .Include(l => l.MuonSach)
                .Include(l => l.Sach)
                .Include(l => l.DocGia)
                .Where(l => l.DocGia.TaiKhoan == user.TaiKhoan && !l.DaXoa)
                .GroupBy(l => l.MaMuon)
                .Select(g => g.FirstOrDefault())
                .OrderByDescending(l => l.NgayMuon);

            return View("Index", lichSu.ToList());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
