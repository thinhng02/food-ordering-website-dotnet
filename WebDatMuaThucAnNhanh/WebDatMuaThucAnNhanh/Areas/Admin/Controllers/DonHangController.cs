using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebDatMuaThucAnNhanh.Data;
using WebDatMuaThucAnNhanh.Data.Migrations;
using WebDatMuaThucAnNhanh.Models;

namespace WebDatMuaThucAnNhanh.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DonHangController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DonHangController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            IEnumerable<HoaDon> hoadon = _db.HoaDon.Include(x=>x.ApplicationUser).ToList();
            return View(hoadon);
        }


        [HttpPost]
        public IActionResult UpdateOrderStatus(int id)
        {
            var hoadon = _db.HoaDon.FirstOrDefault(h => h.Id == id);
            if (hoadon == null)
            {
                return NotFound();
            }

            // Chuyển đổi trạng thái đơn hàng
            if (hoadon.OrderStatus == "Đang xác nhận")
            {
                hoadon.OrderStatus = "Đã nhận hàng";
            }
            else if (hoadon.OrderStatus == "Đã nhận hàng")
            {
                hoadon.OrderStatus = "Đang xác nhận";
            }

            _db.HoaDon.Update(hoadon);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var hoadon = _db.HoaDon.FirstOrDefault(h => h.Id == id);
            if (hoadon == null)
            {
                return NotFound();
            }

            _db.HoaDon.Remove(hoadon);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }




    }
}
