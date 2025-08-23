using EvaluacionGRestaurante.Data;
using EvaluacionGRestaurante.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionGRestaurante.Controllers
{
    [Authorize]
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;
        public ClientesController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes.AsNoTracking().ToListAsync();
            return View(clientes);
        }

        // Helpers para devolver la tabla actualizada
        private async Task<PartialViewResult> TablePartialAsync()
        {
            var clientes = await _context.Clientes.AsNoTracking().ToListAsync();
            return PartialView("_Table", clientes);
        }

        public IActionResult Create() => PartialView("_CreateEdit", new Cliente());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            if (!ModelState.IsValid) return PartialView("_CreateEdit", cliente);

            _context.Add(cliente);
            await _context.SaveChangesAsync();
            return await TablePartialAsync();
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();
            return PartialView("_CreateEdit", cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.ClienteId) return NotFound();
            if (!ModelState.IsValid) return PartialView("_CreateEdit", cliente);

            _context.Update(cliente);
            await _context.SaveChangesAsync();
            return await TablePartialAsync();
        }

        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();
            return PartialView("_Delete", cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int ClienteId)
        {
            // FIX: El parámetro ahora coincide con el campo oculto del form.
            var cliente = await _context.Clientes.FindAsync(ClienteId);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }
            return await TablePartialAsync();
        }
    }
}
