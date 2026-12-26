using Microsoft.AspNetCore.Mvc;
using MVCApp.Data;
using MVCApp.Models;

namespace MVCApp.Controllers
{
    public class ItemsController : Controller
    {
        private readonly MVCAppDataContext _context;

        public ItemsController(MVCAppDataContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("Name")] Item item)
        {
            if (!ModelState.IsValid)
                return View();
            _context.Items.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction("index");
        }
    }
}
