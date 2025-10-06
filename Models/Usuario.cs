using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Usuario
{
    public int Id { get; set; }

 
    public string Nombre { get; set; } = null!;

   
    public string Documento { get; set; } = null!; 

   
    public string Correo { get; set; } = null!;


    public string? Telefono { get; set; }

    
    public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}