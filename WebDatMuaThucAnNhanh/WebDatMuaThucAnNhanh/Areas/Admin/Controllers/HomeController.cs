using Microsoft.AspNetCore.Mvc;
using WebDatMuaThucAnNhanh.Data;
using WebDatMuaThucAnNhanh.Models;

namespace WebDatMuaThucAnNhanh.Areas.Admin.Controllers
{
    [Area("Admin")]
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
            return View();
        }
    }
}
