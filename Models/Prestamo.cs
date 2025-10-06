using System;
using System.ComponentModel.DataAnnotations;

public class Prestamo
{
    public int Id { get; set; }

  
 
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;


   
    public int LibroId { get; set; }
    public Libro Libro { get; set; } = null!;

    public DateTime FechaPrestamo { get; set; } = DateTime.UtcNow;

   
    public DateTime FechaDevolucion { get; set; } 

    public DateTime? FechaDevolucionReal { get; set; } 
}