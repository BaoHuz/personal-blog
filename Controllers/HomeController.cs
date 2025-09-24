using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using QuanLiThuVien.Data;
using QuanLiThuVien.Models;

namespace QuanLiThuVien.Controllers
{
    public class HomeController : Controller
    {
        private LibraryContext db = new LibraryContext(); 

        public ActionResult Index()
        {
            var books = db.Sach.Where(s => !s.DaXoa).ToList();
            return View(books);
        }
    }
}

