using EvaluacionGRestaurante.Data;
using EvaluacionGRestaurante.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionGRestaurante.Controllers
{
    [Authorize]
    public class MenusController : Controller
    {
        private readonly AppDbContext _context;
        public MenusController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var menus = await _context.Menus.AsNoTracking().ToListAsync();
            return View(menus);
        }

        private async Task<PartialViewResult> TablePartialAsync()
        {
            var menus = await _context.Menus.AsNoTracking().ToListAsync();
            return PartialView("_Table", menus);
        }

        public IActionResult Create() => PartialView("_CreateEdit", new Menu());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Menu menu)
        {
            if (!ModelState.IsValid) return PartialView("_CreateEdit", menu);

            _context.Add(menu);
            await _context.SaveChangesAsync();
            return await TablePartialAsync();
        }

        public async Task<IActionResult> Edit(int id)
        {
            var menu = await _context.Menus.FindAsync(id);
            if (menu == null) return NotFound();
            return PartialView("_CreateEdit", menu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Menu menu)
        {
            if (id != menu.MenuId) return NotFound();
            if (!ModelState.IsValid) return PartialView("_CreateEdit", menu);

            _context.Update(menu);
            await _context.SaveChangesAsync();
            return await TablePartialAsync();
        }

        public async Task<IActionResult> Delete(int id)
        {
            var menu = await _context.Menus.FindAsync(id);
            if (menu == null) return NotFound();
            return PartialView("_Delete", menu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int MenuId)
        {
            var menu = await _context.Menus.FindAsync(MenuId);
            if (menu != null)
            {
                _context.Menus.Remove(menu);
                await _context.SaveChangesAsync();
            }
            return await TablePartialAsync();
        }
    }
}
