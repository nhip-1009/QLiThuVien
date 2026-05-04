using Microsoft.AspNetCore.Mvc;
using QLiThuVien.Models;
using QLThuVien;
namespace QLThuVien.Controllers
{
    public class QuanLyController : Controller
    {
        private readonly QLThuVienContext _context;

        public QuanLyController(QLThuVienContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TongSach = _context.Set<Sach>().Count();
            ViewBag.DocGia = _context.Set<NguoiDung>().Count(u => u.MaVaiTro == 2);
            ViewBag.PhieuMuon = _context.Set<PhieuMuon>().Count();
            ViewBag.DangMuon = _context.Set<PhieuMuon>().Count();

            return View();
        }
    }
}