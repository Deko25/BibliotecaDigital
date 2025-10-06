using System;
using System.ComponentModel.DataAnnotations;

public class Prestamo
{
    public int Id { get; set; }

  
    [Required]
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;


    [Required]
    public int LibroId { get; set; }
    public Libro Libro { get; set; } = null!;

    public DateTime FechaPrestamo { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime FechaDevolucion { get; set; } 

    public DateTime? FechaDevolucionReal { get; set; } 
}