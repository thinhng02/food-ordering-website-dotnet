using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;
using WebDatMuaThucAnNhanh.Data;
using WebDatMuaThucAnNhanh.Models;
using PagedList;
using System.Linq;
using X.PagedList;


namespace WebDatMuaThucAnNhanh.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _db;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public IActionResult Index()
        {
            IEnumerable<ThucAn> thucan = _db.ThucAn.Include(ta => ta.Loai).ToList();
            return View(thucan);
        }

        public IActionResult Details(int thucanId)
        {
            GioHang giohang = new GioHang()
            {
                ThucAnId = thucanId,
                ThucAn =_db.ThucAn.Include(ta => ta.Loai).FirstOrDefault(ta=>ta.Id == thucanId),
                Quantity = 1
            };
            
            return View(giohang);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Details(GioHang giohang)
        {
            var identity = (ClaimsIdentity)User.Identity;
            var claim = identity.FindFirst(ClaimTypes.NameIdentifier);
            giohang.ApplicationUserId = claim.Value;

            var giohangdb = _db.GioHang.FirstOrDefault(ta => ta.ThucAnId == giohang.ThucAnId
            && ta.ApplicationUserId == giohang.ApplicationUserId);
            if (giohangdb == null)
            {
                _db.GioHang.Add(giohang);
            }
            else
            {
                giohangdb.Quantity += giohang.Quantity;
            }
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Cart()
        {
            return View();
        }

        public IActionResult Food(string searchTerm)
        {
            var thucan = _db.ThucAn.Include(ta => ta.Loai).AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                thucan = thucan.Where(ta => ta.Name.Contains(searchTerm));
            }

            return View(thucan.ToList());
        }

        public IActionResult DatHangThanhCong()
        {
            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}