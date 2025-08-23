using EvaluacionGRestaurante.Data;
using EvaluacionGRestaurante.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionGRestaurante.Controllers
{
    [Authorize]
    public class OrdenesController : Controller
    {
        private readonly AppDbContext _context;

        public OrdenesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ordenes = await _context.Ordenes.Include(o => o.Cliente).Include(o => o.Usuario).ToListAsync();
            return View(ordenes);
        }

        public IActionResult Create()
        {
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Menus = _context.Menus.Where(m=>m.Disponible).ToList();
            return PartialView("_CreateEdit", new Orden());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Orden orden, int[] menuId, int[] cantidad)
        {
            orden.UsuarioId = await GetCurrentUserId();
            if (ModelState.IsValid)
            {
                for (int i=0; i<menuId.Length; i++)
                {
                    var menu = await _context.Menus.FindAsync(menuId[i]);
                    if (menu != null)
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
                _context.Add(orden);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Menus = _context.Menus.Where(m=>m.Disponible).ToList();
            return PartialView("_CreateEdit", orden);
        }

        public async Task<IActionResult> Edit(long id)
        {
            var orden = await _context.Ordenes.Include(o=>o.Items).FirstOrDefaultAsync(o=>o.OrdenId==id);
            if (orden == null) return NotFound();
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Menus = _context.Menus.Where(m=>m.Disponible).ToList();
            return PartialView("_CreateEdit", orden);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(long id, Orden orden, int[] menuId, int[] cantidad)
        {
            if (id != orden.OrdenId) return NotFound();
            var dbOrden = await _context.Ordenes.Include(o=>o.Items).FirstOrDefaultAsync(o=>o.OrdenId==id);
            if (dbOrden == null) return NotFound();
            dbOrden.ClienteId = orden.ClienteId;
            dbOrden.Estado = orden.Estado;
            dbOrden.Notas = orden.Notas;
            dbOrden.Items.Clear();
            for (int i=0; i<menuId.Length; i++)
            {
                var menu = await _context.Menus.FindAsync(menuId[i]);
                if (menu != null)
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
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(long id)
        {
            var orden = await _context.Ordenes.Include(o=>o.Cliente).FirstOrDefaultAsync(o=>o.OrdenId==id);
            if (orden == null) return NotFound();
            return PartialView("_Delete", orden);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var orden = await _context.Ordenes.FindAsync(id);
            if (orden != null)
            {
                _context.Ordenes.Remove(orden);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<int> GetCurrentUserId()
        {
            var username = User.Identity?.Name;
            var user = await _context.Usuarios.FirstAsync(u=>u.Username==username!);
            return user.UsuarioId;
        }
    }
}
