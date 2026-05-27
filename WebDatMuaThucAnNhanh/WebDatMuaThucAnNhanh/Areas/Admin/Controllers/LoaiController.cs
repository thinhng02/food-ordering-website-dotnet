using Microsoft.AspNetCore.Mvc;
using WebDatMuaThucAnNhanh.Data;
using WebDatMuaThucAnNhanh.Models;

namespace WebDatMuaThucAnNhanh.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoaiController : Controller
    {
        private readonly ApplicationDbContext _db;
        public LoaiController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var loai = _db.Loai.ToList();
            ViewBag.Loai = loai;
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Create(Loai loai)
        {
            if (ModelState.IsValid)
            {
                _db.Loai.Add(loai);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var loai = _db.Loai.Find(id);
            return View(loai);
        }

        [HttpPost]
        public IActionResult Edit(Loai loai)
        {
            if (ModelState.IsValid)
            {
                _db.Loai.Update(loai);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(loai);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var loai = _db.Loai.Find(id);
            return View(loai);
        }

        [HttpPost]
        public IActionResult DeleteConfirm(int id)
        {
            var loai = _db.Loai.Find(id);
            if (loai == null)
            {
                return NotFound();
            }
            _db.Loai.Remove(loai);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
