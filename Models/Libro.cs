using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Libro
{
    public int Id { get; set; }

    [Required]
    public string Titulo { get; set; } = null!;

    [Required]
    public string Autor { get; set; } = null!;

    [Required, StringLength(50)]
    public string Codigo { get; set; } = null!; 

    public int EjemplaresDisponibles { get; set; } = 0;

    public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}