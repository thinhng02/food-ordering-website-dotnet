using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebDatMuaThucAnNhanh.Data;
using WebDatMuaThucAnNhanh.Models;

namespace WebDatMuaThucAnNhanh.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ThucAnController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ThucAnController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            IEnumerable<ThucAn> thucan = _db.ThucAn.Include("Loai").ToList();
            return View(thucan);
        }

        [HttpGet]
        public IActionResult Upsert(int id)
        {
            ThucAn thucan = new ThucAn();
            IEnumerable<SelectListItem> lstloai = _db.Loai
                .Select(thucan => new SelectListItem
                {
                    Text = thucan.Name,
                    Value = thucan.Id.ToString()
                });
            ViewBag.LSTLoai = lstloai;

            if (id == 0)
            {
                return View(thucan);
            }
            else
            {
                thucan = _db.ThucAn.FirstOrDefault(ta => ta.Id == id);
                return View(thucan);
            }



        }

        [HttpPost]
        public IActionResult Upsert(ThucAn thucan)
        {
            if (ModelState.IsValid)
            {
                if (thucan.Id == 0)
                {
                    _db.ThucAn.Add(thucan);
                }
                else
                {
                    _db.ThucAn.Update(thucan);
                }
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Delete(int id)
        {
            var thucan = _db.ThucAn.FirstOrDefault(thucan => thucan.Id == id);
            if (thucan == null)
            {
                return NotFound();
            }
            else
            {
                _db.ThucAn.Remove(thucan);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }



    }
}
