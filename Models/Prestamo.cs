using System;
using System.ComponentModel.DataAnnotations;

public class Prestamo
{
    public int Id { get; set; }

    // FK a Usuario
    [Required]
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    // FK a Libro
    [Required]
    public int LibroId { get; set; }
    public Libro Libro { get; set; } = null!;

    public DateTime FechaPrestamo { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime FechaDevolucion { get; set; } // fecha esperada de devolución

    public DateTime? FechaDevolucionReal { get; set; } // si es null => aún no devuelto
}