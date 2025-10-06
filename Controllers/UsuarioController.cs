using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class UsuarioController : Controller
{
    private readonly AppDbContext _context;
    public UsuarioController(AppDbContext context) { _context = context; }

    public IActionResult Index()
    {
        var usuarios = _context.Usuarios.ToList();
        return View(usuarios);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Usuario usuario)
    {
        if (_context.Usuarios.Any(u => u.Documento == usuario.Documento))
        {
            ModelState.AddModelError(nameof(usuario.Documento), "El documento ya está registrado.");
        }

        if (!ModelState.IsValid) return View(usuario);

        try
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
           
            ModelState.AddModelError(string.Empty, "Error guardando el usuario. ¿El documento ya existe?");
            return View(usuario);
        }
    }
}