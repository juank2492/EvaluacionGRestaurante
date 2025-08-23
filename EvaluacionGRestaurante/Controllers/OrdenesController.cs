using EvaluacionGRestaurante.Data;
using EvaluacionGRestaurante.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace EvaluacionGRestaurante.Controllers
{
    [Authorize]
    public class OrdenesController : Controller
    {
        private readonly AppDbContext _context;
        public OrdenesController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var ordenes = await _context.Ordenes
                .Include(o => o.Cliente)
                .Include(o => o.Usuario)
                .Include(o => o.Items)
                .AsNoTracking()
                .ToListAsync();
            return View(ordenes);
        }

        private async Task<PartialViewResult> TablePartialAsync()
        {
            var ordenes = await _context.Ordenes
                .Include(o => o.Cliente)
                .Include(o => o.Usuario)
                .Include(o => o.Items)
                .AsNoTracking()
                .ToListAsync();
            return PartialView("_Table", ordenes);
        }

        public IActionResult Create()
        {
            ViewBag.Clientes = _context.Clientes.AsNoTracking().ToList();
            ViewBag.Menus = _context.Menus.AsNoTracking().Where(m => m.Disponible).ToList();
            return PartialView("_CreateEdit", new Orden());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Orden orden, int[] menuId, int[] cantidad)
        {
            orden.UsuarioId = await GetCurrentUserId();

            if (menuId == null || cantidad == null || menuId.Length == 0 || menuId.Length != cantidad.Length)
                ModelState.AddModelError(string.Empty, "Debe agregar al menos un ítem válido.");

            if (!ModelState.IsValid)
            {
                ViewBag.Clientes = _context.Clientes.AsNoTracking().ToList();
                ViewBag.Menus = _context.Menus.AsNoTracking().Where(m => m.Disponible).ToList();
                return PartialView("_CreateEdit", orden);
            }

            for (int i = 0; i < menuId.Length; i++)
            {
                var menu = await _context.Menus.FindAsync(menuId[i]);
                if (menu != null && cantidad[i] > 0)
                {
                    orden.Items.Add(new OrdenItem
                    {
                        MenuId = menu.MenuId,
                        NombreMenu = menu.Nombre,
                        PrecioUnit = menu.Precio,
                        Cantidad = cantidad[i]
                    });
                }
            }

            if (!orden.Items.Any())
            {
                ModelState.AddModelError(string.Empty, "Debe agregar al menos un ítem.");
                ViewBag.Clientes = _context.Clientes.AsNoTracking().ToList();
                ViewBag.Menus = _context.Menus.AsNoTracking().Where(m => m.Disponible).ToList();
                return PartialView("_CreateEdit", orden);
            }

            _context.Add(orden);
            await _context.SaveChangesAsync();
            return await TablePartialAsync();
        }

        public async Task<IActionResult> Edit(long id)
        {
            var orden = await _context.Ordenes
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrdenId == id);
            if (orden == null) return NotFound();

            ViewBag.Clientes = _context.Clientes.AsNoTracking().ToList();
            ViewBag.Menus = _context.Menus.AsNoTracking().Where(m => m.Disponible).ToList();
            return PartialView("_CreateEdit", orden);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, Orden orden, int[] menuId, int[] cantidad)
        {
            if (id != orden.OrdenId) return NotFound();

            var dbOrden = await _context.Ordenes
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrdenId == id);
            if (dbOrden == null) return NotFound();

            if (menuId == null || cantidad == null || menuId.Length == 0 || menuId.Length != cantidad.Length)
                ModelState.AddModelError(string.Empty, "Debe agregar al menos un ítem válido.");

            if (!ModelState.IsValid)
            {
                ViewBag.Clientes = _context.Clientes.AsNoTracking().ToList();
                ViewBag.Menus = _context.Menus.AsNoTracking().Where(m => m.Disponible).ToList();
                return PartialView("_CreateEdit", orden);
            }

            dbOrden.ClienteId = orden.ClienteId;
            dbOrden.Estado = orden.Estado;
            dbOrden.Notas = orden.Notas;

            _context.RemoveRange(dbOrden.Items);
            dbOrden.Items.Clear();

            for (int i = 0; i < menuId.Length; i++)
            {
                var menu = await _context.Menus.FindAsync(menuId[i]);
                if (menu != null && cantidad[i] > 0)
                {
                    dbOrden.Items.Add(new OrdenItem
                    {
                        MenuId = menu.MenuId,
                        NombreMenu = menu.Nombre,
                        PrecioUnit = menu.Precio,
                        Cantidad = cantidad[i]
                    });
                }
            }

            if (!dbOrden.Items.Any())
            {
                ModelState.AddModelError(string.Empty, "Debe agregar al menos un ítem.");
                ViewBag.Clientes = _context.Clientes.AsNoTracking().ToList();
                ViewBag.Menus = _context.Menus.AsNoTracking().Where(m => m.Disponible).ToList();
                return PartialView("_CreateEdit", orden);
            }

            await _context.SaveChangesAsync();
            return await TablePartialAsync();
        }

        public async Task<IActionResult> Delete(long id)
        {
            var orden = await _context.Ordenes
                .Include(o => o.Cliente)
                .FirstOrDefaultAsync(o => o.OrdenId == id);
            if (orden == null) return NotFound();
            return PartialView("_Delete", orden);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long OrdenId)
        {
            var orden = await _context.Ordenes
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrdenId == OrdenId);

            if (orden != null)
            {
                _context.RemoveRange(orden.Items);
                _context.Ordenes.Remove(orden);
                await _context.SaveChangesAsync();
            }
            return await TablePartialAsync();
        }

        private async Task<int> GetCurrentUserId()
        {
            var username = User.Identity?.Name;
            var user = await _context.Usuarios.FirstAsync(u => u.Username == username!);
            return user.UsuarioId;
        }
        public async Task<IActionResult> Factura(long id)
        {
            var orden = await _context.Ordenes
                .Include(o => o.Cliente)
                .Include(o => o.Usuario)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrdenId == id);

            if (orden == null) return NotFound();
            return View("Factura", orden); // Vista de impresión
        }
    }
}
