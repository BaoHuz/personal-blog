using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.IO;
using QuanLiThuVien.Data;
using QuanLiThuVien.Models;


namespace QuanLiThuVien.Controllers
{

    public class SachController : Controller
    {
        private LibraryContext db = new LibraryContext();
        private readonly string uploadPath = "~/Uploads/";

        // GET: Sach
        public ActionResult Index(string searchString)
        {
            var books = db.Sach.Where(s => !s.DaXoa);
            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(s =>
                    s.TenSach.Contains(searchString) ||
                    (s.TacGia != null && s.TacGia.Contains(searchString)) ||
                    (s.TheLoai != null && s.TheLoai.Contains(searchString))
                );
            }
            return View(books.ToList());
        }

        // GET: Sach/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Sach sach = db.Sach.Find(id);
            if (sach == null || sach.DaXoa) return HttpNotFound();

            return View(sach);
        }

        // GET: Sach/Create
        public ActionResult Create()
        {
            if (!IsAdmin()) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            return View();
        }

        // POST: Sach/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaSach,TenSach,TacGia,TheLoai,NamXuatBan,TinhTrang")] Sach sach, HttpPostedFileBase HinhAnhFile)
        {
            if (!IsAdmin()) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (ModelState.IsValid)
            {
                sach.HinhAnh = SaveImage(HinhAnhFile) ?? "default.jpg";
                sach.DaXoa = false;
                db.Sach.Add(sach);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(sach);
        }

        // GET: Sach/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!IsAdmin()) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Sach sach = db.Sach.Find(id);
            if (sach == null || sach.DaXoa) return HttpNotFound();

            return View(sach);
        }

        // POST: Sach/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaSach,TenSach,TacGia,TheLoai,NamXuatBan,TinhTrang,HinhAnh")] Sach sach, HttpPostedFileBase HinhAnhFile)
        {
            if (!IsAdmin()) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (ModelState.IsValid)
            {
                var sachDB = db.Sach.Find(sach.MaSach);
                if (sachDB == null || sachDB.DaXoa) return HttpNotFound();

                sachDB.TenSach = sach.TenSach;
                sachDB.TacGia = sach.TacGia;
                sachDB.TheLoai = sach.TheLoai;
                sachDB.NamXuatBan = sach.NamXuatBan;
                sachDB.TinhTrang = sach.TinhTrang;

                string newImage = SaveImage(HinhAnhFile);

                if (newImage != null)
                {
                    DeleteImage(sachDB.HinhAnh);
                    sachDB.HinhAnh = newImage;
                }

                db.Entry(sachDB).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(sach);
        }

        // GET: Sach/Delete/5
        public ActionResult Delete(int? id)
        {
            if (!IsAdmin()) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Sach sach = db.Sach.Find(id);
            if (sach == null || sach.DaXoa) return HttpNotFound();

            return View(sach);
        }

        // POST: Sach/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            Sach sach = db.Sach.Find(id);
            if (sach == null) return HttpNotFound();

            sach.DaXoa = true;
            db.Entry(sach).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Sách của tôi (cá nhân hóa)
        public ActionResult SachCuaToi()
        {
            var user = Session["NguoiDung"] as NguoiDung;
            if (user == null)
                return RedirectToAction("Login", "NguoiDung");

            var sachIds = db.MuonSach
                .Where(m => m.DocGia.TaiKhoan == user.TaiKhoan && !m.DaXoa)
                .Select(m => m.MaSach)
                .Distinct()
                .ToList();

            var sachCuaToi = db.Sach.Where(s => sachIds.Contains(s.MaSach) && !s.DaXoa).ToList();
            return View("Index", sachCuaToi);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }

        private string SaveImage(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0) return null;

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            string extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("HinhAnhFile", "Chỉ chấp nhận file JPG, JPEG, PNG, GIF.");
                return null;
            }

            if (file.ContentLength > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("HinhAnhFile", "Kích thước ảnh không được quá 5MB.");
                return null;
            }

            string fileName = $"{Guid.NewGuid()}{extension}";
            string path = Path.Combine(Server.MapPath(uploadPath), fileName);
            file.SaveAs(path);

            return fileName;
        }

        private void DeleteImage(string imageName)
        {
            if (string.IsNullOrEmpty(imageName) || imageName == "default.jpg") return;

            string path = Path.Combine(Server.MapPath(uploadPath), imageName);
            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }
        }

        // ✅ Hàm kiểm tra người dùng là Admin
        private bool IsAdmin()
        {
            var user = Session["NguoiDung"] as NguoiDung;
            return user != null && user.LoaiNguoiDung == "Admin";
        }
    }
}

