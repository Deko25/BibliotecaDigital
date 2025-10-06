using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class PrestamosController : Controller
{
    private readonly AppDbContext _context;

    public PrestamosController(AppDbContext context) { _context = context; }

    public IActionResult Index()
    {
    
        var prestamos = _context.Prestamos
            .Include(p => p.Usuario)
            .Include(p => p.Libro)
            .OrderByDescending(p => p.FechaPrestamo)
            .ToList();
        return View(prestamos);
    }

    public IActionResult Create()
    {
        ViewBag.Usuarios = new SelectList(_context.Usuarios.ToList(), "Id", "Nombre");

        ViewBag.Libros = new SelectList(_context.Libros.Where(l => l.EjemplaresDisponibles > 0).ToList(), "Id", "Titulo");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Prestamo prestamo)
    {
    
        if (!_context.Usuarios.Any(u => u.Id == prestamo.UsuarioId))
            ModelState.AddModelError(nameof(prestamo.UsuarioId), "Usuario no válido.");

        var libro = _context.Libros.FirstOrDefault(l => l.Id == prestamo.LibroId);
        if (libro == null)
            ModelState.AddModelError(nameof(prestamo.LibroId), "Libro no válido.");
        else if (libro.EjemplaresDisponibles <= 0)
            ModelState.AddModelError(string.Empty, "No hay ejemplares disponibles para prestar.");

        if (!ModelState.IsValid)
        {
            ViewBag.Usuarios = new SelectList(_context.Usuarios.ToList(), "Id", "Nombre", prestamo.UsuarioId);
            ViewBag.Libros = new SelectList(_context.Libros.Where(l => l.EjemplaresDisponibles > 0).ToList(), "Id", "Titulo", prestamo.LibroId);
            return View(prestamo);
        }

       
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            libro.EjemplaresDisponibles -= 1;
            _context.Prestamos.Add(prestamo);
            _context.SaveChanges();
            transaction.Commit();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            transaction.Rollback();
            ModelState.AddModelError(string.Empty, "Error al crear el préstamo. Intenta de nuevo.");
            ViewBag.Usuarios = new SelectList(_context.Usuarios.ToList(), "Id", "Nombre", prestamo.UsuarioId);
            ViewBag.Libros = new SelectList(_context.Libros.Where(l => l.EjemplaresDisponibles > 0).ToList(), "Id", "Titulo", prestamo.LibroId);
            return View(prestamo);
        }
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Devolver(int id)
    {
        var prestamo = _context.Prestamos.Include(p => p.Libro).FirstOrDefault(p => p.Id == id);
        if (prestamo == null) return NotFound();

        if (prestamo.FechaDevolucionReal != null)
        {
            TempData["Error"] = "El préstamo ya fue devuelto.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            prestamo.FechaDevolucionReal = DateTime.UtcNow;
            prestamo.Libro.EjemplaresDisponibles += 1;
            _context.SaveChanges();
            TempData["Success"] = "Libro devuelto correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Error al procesar la devolución.";
            return RedirectToAction(nameof(Index));
        }
    }

 
    public IActionResult HistorialUsuario(int usuarioId)
    {
        var historial = _context.Prestamos
            .Include(p => p.Libro)
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.FechaPrestamo)
            .ToList();
        ViewBag.Usuario = _context.Usuarios.Find(usuarioId);
        return View(historial);
    }

   
    public IActionResult PrestamosActivosPorLibro(int libroId)
    {
        var activos = _context.Prestamos
            .Include(p => p.Usuario)
            .Where(p => p.LibroId == libroId && p.FechaDevolucionReal == null)
            .ToList();
        ViewBag.Libro = _context.Libros.Find(libroId);
        return View(activos);
    }
}
