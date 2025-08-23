using EvaluacionGRestaurante.Data;
using EvaluacionGRestaurante.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionGRestaurante.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<Usuario> _hasher = new();

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            return View(usuarios);
        }

        public IActionResult Create()
        {
            return PartialView("_CreateEdit", new Usuario());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Usuario usuario, string password)
        {
            if (ModelState.IsValid)
            {
                usuario.PasswordHash = _hasher.HashPassword(usuario, password);
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return PartialView("_CreateEdit", usuario);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            return PartialView("_CreateEdit", usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Usuario usuario, string? password)
        {
            if (id != usuario.UsuarioId) return NotFound();
            var dbUser = await _context.Usuarios.FindAsync(id);
            if (dbUser == null) return NotFound();
            if (ModelState.IsValid)
            {
                dbUser.Username = usuario.Username;
                dbUser.Rol = usuario.Rol;
                if (!string.IsNullOrWhiteSpace(password))
                {
                    dbUser.PasswordHash = _hasher.HashPassword(dbUser, password);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return PartialView("_CreateEdit", usuario);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            return PartialView("_Delete", usuario);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
