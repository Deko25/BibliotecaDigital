using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class LibrosController : Controller
{
    private readonly AppDbContext _context;

    public LibrosController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var usuarios = _context.Usuarios.ToList();
        return View(usuarios);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Libro libro)
    {
        if (_context.Libros.Any(l => l.Codigo == libro.Codigo))
        {
            ModelState.AddModelError(nameof(libro.Codigo), "El código ya existe.");
        }

        if (!ModelState.IsValid) return View(libro);

        try
        {
            _context.Libros.Add(libro);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Error guardando el libro. ¿El código ya existe?");
            return View(libro);
        }
    }
}
