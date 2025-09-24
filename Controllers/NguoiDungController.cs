using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QuanLiThuVien.Data;
using QuanLiThuVien.Models;

namespace QuanLiThuVien.Controllers
{
    public class NguoiDungController : Controller
    {
        private LibraryContext db = new LibraryContext();

        public ActionResult Index()
        {
            return View(db.NguoiDung.Where(nd => !nd.DaXoa).ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            NguoiDung nguoiDung = db.NguoiDung.Find(id);
            if (nguoiDung == null) return HttpNotFound();
            return View(nguoiDung);
        }

        public ActionResult Create()
        {
            ViewBag.DanhSachTinh = LayDanhSachTinh();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaNguoiDung,TaiKhoan,MatKhau,HoTen,Email,SoDienThoai,DiaChi,LoaiNguoiDung,NgayDangKy,TrangThai")] NguoiDung nguoiDung)
        {
            if (ModelState.IsValid)
            {
                db.NguoiDung.Add(nguoiDung);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(nguoiDung);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            NguoiDung nguoiDung = db.NguoiDung.Find(id);
            if (nguoiDung == null) return HttpNotFound();

            ViewBag.DanhSachTinh = LayDanhSachTinh();
            return View(nguoiDung);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NguoiDung nguoiDung, HttpPostedFileBase fileAnhDaiDien)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Tìm người dùng trong database
                    var nguoiDungTrongDb = db.NguoiDung.Find(nguoiDung.MaNguoiDung);
                    if (nguoiDungTrongDb == null)
                    {
                        return HttpNotFound();
                    }

                    // Cập nhật thông tin cơ bản
                    nguoiDungTrongDb.HoTen = nguoiDung.HoTen;
                    nguoiDungTrongDb.Email = nguoiDung.Email;
                    nguoiDungTrongDb.SoDienThoai = nguoiDung.SoDienThoai;
                    nguoiDungTrongDb.DiaChi = nguoiDung.DiaChi;

                    // Xử lý ảnh đại diện
                    if (fileAnhDaiDien != null && fileAnhDaiDien.ContentLength > 0)
                    {
                        // Xóa ảnh cũ nếu có
                        if (!string.IsNullOrEmpty(nguoiDungTrongDb.AnhDaiDien))
                        {
                            DeleteImage(nguoiDungTrongDb.AnhDaiDien);
                        }

                        // Lưu ảnh mới
                        string newFileName = SaveImage(fileAnhDaiDien);
                        if (!string.IsNullOrEmpty(newFileName))
                        {
                            nguoiDungTrongDb.AnhDaiDien = newFileName; // Cập nhật tên file mới vào database
                        }
                    }

                    // Đánh dấu entity đã được sửa đổi
                    db.Entry(nguoiDungTrongDb).State = EntityState.Modified;

                    // Lưu thay đổi vào database
                    int result = db.SaveChanges();
                    if (result > 0)
                    {
                        // Đồng bộ thông tin sang DocGia
                        var docGia = db.DocGia.FirstOrDefault(dg => dg.TaiKhoan == nguoiDungTrongDb.TaiKhoan);
                        if (docGia != null)
                        {
                            docGia.HoTen = nguoiDungTrongDb.HoTen;
                            docGia.Email = nguoiDungTrongDb.Email;
                            docGia.SoDienThoai = nguoiDungTrongDb.SoDienThoai;
                            docGia.DiaChi = nguoiDungTrongDb.DiaChi;
                            db.Entry(docGia).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                        // Cập nhật session với thông tin mới
                        Session["NguoiDung"] = nguoiDungTrongDb;
                        TempData["ThongBao"] = "Cập nhật thông tin thành công!";
                        return RedirectToAction("ThongTin");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không thể cập nhật thông tin. Vui lòng thử lại.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật thông tin: " + ex.Message);
                }
            }

            ViewBag.DanhSachTinh = LayDanhSachTinh();
            return View(nguoiDung);
        }

        private readonly string uploadPath = "~/Uploads/AnhDaiDien";

        private string SaveImage(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
                return null;

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            string extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("AnhDaiDien", "Định dạng ảnh không được hỗ trợ. Vui lòng chọn ảnh có định dạng: JPG, JPEG, PNG, GIF hoặc WEBP.");
                return null;
            }

            if (file.ContentLength > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("AnhDaiDien", "Kích thước ảnh không được vượt quá 5MB.");
                return null;
            }

            try
            {
                string fileName = Guid.NewGuid().ToString() + extension;
                string serverPath = Server.MapPath(uploadPath);

                // Tạo thư mục nếu chưa tồn tại
                if (!Directory.Exists(serverPath))
                {
                    Directory.CreateDirectory(serverPath);
                }

                string fullPath = Path.Combine(serverPath, fileName);
                file.SaveAs(fullPath);

                return fileName;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("AnhDaiDien", "Lỗi khi lưu ảnh: " + ex.Message);
                return null;
            }
        }

        private void DeleteImage(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
                return;

            string filePath = Path.Combine(Server.MapPath(uploadPath), imageName);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            NguoiDung nguoiDung = db.NguoiDung.Find(id);
            if (nguoiDung == null) return HttpNotFound();
            return View(nguoiDung);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            NguoiDung nguoiDung = db.NguoiDung.Find(id);
            if (nguoiDung != null)
            {
                // Tìm DocGia tương ứng (nếu cần đồng bộ trạng thái xóa)
                var docGia = db.DocGia.FirstOrDefault(dg => dg.TaiKhoan == nguoiDung.TaiKhoan);
                int? maDocGia = docGia?.MaDocGia;

                // Thay vì xóa cứng NguoiDung, đánh dấu đã xóa mềm
                nguoiDung.DaXoa = true;
                db.Entry(nguoiDung).State = EntityState.Modified; // Đánh dấu là đã sửa đổi
                // db.SaveChanges(); // Tạm thời chưa lưu

                // Đồng bộ trạng thái xóa mềm sang DocGia nếu tìm thấy
                if (docGia != null)
                {
                    docGia.DaXoa = true;
                    db.Entry(docGia).State = EntityState.Modified; // Đánh dấu là đã sửa đổi
                    // db.SaveChanges(); // Tạm thời chưa lưu

                    // Đánh dấu xóa các bản ghi MuonSach liên quan đến DocGia
                    var muonSachs = db.MuonSach.Where(m => m.MaDocGia == maDocGia && !m.DaXoa).ToList();
                    foreach (var muon in muonSachs)
                    {
                        muon.DaXoa = true;
                        db.Entry(muon).State = EntityState.Modified; // Đánh dấu là đã sửa đổi
                    }

                    // Đánh dấu xóa các bản ghi LichSuMuon liên quan đến DocGia
                    var lichSuMuons = db.LichSuMuon.Where(l => l.MaDocGia == maDocGia && !l.DaXoa).ToList();
                    foreach (var lichSu in lichSuMuons)
                    {
                        lichSu.DaXoa = true;
                        db.Entry(lichSu).State = EntityState.Modified; // Đánh dấu là đã sửa đổi
                    }
                }
                // Lưu tất cả các thay đổi (NguoiDung, DocGia, MuonSach, LichSuMuon) cùng lúc
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string TaiKhoan, string MatKhau)
        {
            var user = db.NguoiDung.FirstOrDefault(x => x.TaiKhoan == TaiKhoan && x.MatKhau == MatKhau && x.TrangThai != false);
            if (user != null)
            {
                Session["NguoiDung"] = user;
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ThongBao = "Tài khoản hoặc mật khẩu không đúng.";
            return View();
        }

        public ActionResult Register()
        {
            ViewBag.DanhSachTinh = LayDanhSachTinh();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(NguoiDung model, string XacNhanMatKhau)
        {
            if (db.NguoiDung.Any(x => x.TaiKhoan == model.TaiKhoan))
            {
                ModelState.AddModelError("", "Tên tài khoản đã tồn tại.");
                return View(model);
            }

            if (model.MatKhau != XacNhanMatKhau)
            {
                ViewBag.ConfirmPasswordError = "Mật khẩu xác nhận không khớp.";
                ViewBag.DanhSachTinh = LayDanhSachTinh();
                return View(model);
            }

            model.TrangThai = true;
            model.NgayDangKy = DateTime.Now;
            model.LoaiNguoiDung = "User";

            db.NguoiDung.Add(model);
            db.SaveChanges();

            // Tạo bản ghi DocGia tương ứng
            var docGia = new QuanLiThuVien.Models.DocGia
            {
                HoTen = model.HoTen,
                DiaChi = model.DiaChi,
                SoDienThoai = model.SoDienThoai,
                Email = model.Email,
                TaiKhoan = model.TaiKhoan,
                MatKhau = model.MatKhau,
                LoaiDocGia = "User"
            };
            db.DocGia.Add(docGia);
            db.SaveChanges();

            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        public ActionResult ThongTin()
        {
            try
            {
                var user = Session["NguoiDung"] as NguoiDung;
                if (user == null) return RedirectToAction("Login");

                // Kiểm tra kết nối database
                if (db.Database.Connection.State != System.Data.ConnectionState.Open)
                {
                    db.Database.Connection.Open();
                }

                // Lấy thông tin mới nhất từ database
                var userInDb = db.NguoiDung.Find(user.MaNguoiDung);
                if (userInDb == null) return HttpNotFound();

                // Cập nhật session với thông tin mới nhất
                Session["NguoiDung"] = userInDb;
                return View(userInDb);
            }
            catch (Exception ex)
            {
                // Log lỗi
                System.Diagnostics.Debug.WriteLine("Lỗi lấy thông tin: " + ex.Message);
                TempData["ThongBao"] = "Có lỗi xảy ra khi lấy thông tin: " + ex.Message;
                return RedirectToAction("Login");
            }
            finally
            {
                // Đảm bảo đóng kết nối
                if (db.Database.Connection.State == System.Data.ConnectionState.Open)
                {
                    db.Database.Connection.Close();
                }
            }
        }

        private List<string> LayDanhSachTinh()
        {
            return new List<string>()
            {
                "An Giang", "Bà Rịa - Vũng Tàu", "Bạc Liêu", "Bắc Giang", "Bắc Kạn", "Bắc Ninh",
                "Bến Tre", "Bình Dương", "Bình Định", "Bình Phước", "Bình Thuận", "Cà Mau",
                "Cao Bằng", "Cần Thơ", "Đà Nẵng", "Đắk Lắk", "Đắk Nông", "Điện Biên", "Đồng Nai",
                "Đồng Tháp", "Gia Lai", "Hà Giang", "Hà Nam", "Hà Nội", "Hà Tĩnh", "Hải Dương",
                "Hải Phòng", "Hậu Giang", "Hòa Bình", "Hưng Yên", "Khánh Hòa", "Kiên Giang",
                "Kon Tum", "Lai Châu", "Lạng Sơn", "Lào Cai", "Lâm Đồng", "Long An", "Nam Định",
                "Nghệ An", "Ninh Bình", "Ninh Thuận", "Phú Thọ", "Phú Yên", "Quảng Bình",
                "Quảng Nam", "Quảng Ngãi", "Quảng Ninh", "Quảng Trị", "Sóc Trăng", "Sơn La",
                "Tây Ninh", "Thái Bình", "Thái Nguyên", "Thanh Hóa", "Thừa Thiên Huế",
                "Tiền Giang", "TP Hồ Chí Minh", "Trà Vinh", "Tuyên Quang", "Vĩnh Long",
                "Vĩnh Phúc", "Yên Bái"
            };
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
