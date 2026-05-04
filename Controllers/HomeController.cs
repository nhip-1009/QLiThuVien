using Microsoft.AspNetCore.Mvc;
using QLiThuVien.Models;
using System.Diagnostics;

namespace QLiThuVien.Controllers
{
    public class HomeController : Controller
    {
        private readonly QLThuVienContext _context;

        public HomeController(QLThuVienContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DangKy(NguoiDung user)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra trùng Email
                var checkEmail = _context.NguoiDungs.FirstOrDefault(s => s.Email == user.Email);
                if (checkEmail != null)
                {
                    TempData["Message"] = "Email này đã được đăng ký rồi!";
                    TempData["MessageType"] = "danger";
                    return View(user);
                }

                try
                {
                    user.MaVaiTro = 2; 
                    _context.NguoiDungs.Add(user);
                    _context.SaveChanges();

                    TempData["Message"] = "Đăng ký tài khoản thành công!";
                    TempData["MessageType"] = "success";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    var innerException = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    TempData["Message"] = "Lỗi Database: " + innerException;
                    TempData["MessageType"] = "danger";
                }
            }
            return View(user);
        }
[AcceptVerbs("GET", "POST")]
public IActionResult DangNhap(string Email, string MatKhau)
{
    if (string.IsNullOrEmpty(Email) && string.IsNullOrEmpty(MatKhau))
    {
        return View();
    }
    var user = _context.Set<NguoiDung>().FirstOrDefault(u => u.Email == Email && u.MatKhau == MatKhau);

    if (user != null)
    {
        if (user.MaVaiTro == 1) return RedirectToAction("Index", "QuanLy");
        return RedirectToAction("Index", "Home");
    }
    else
    {
        ViewBag.Error = "Email hoặc mật khẩu không chính xác!";
        return View();
    }
}
    }
}