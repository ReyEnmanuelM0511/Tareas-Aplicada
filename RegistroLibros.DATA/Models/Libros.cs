using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroLibros.DATA.Models;

public class Libros
{
    [Key]
    public int LibroID { get; set; }

    [Required]
    public string? Titulo { get; set; }

    [Required]
    public string? Autor { get; set; }

    public int AnoPublicacion { get; set; }

    public bool Disponible { get; set; } = true;

    public int CantidadLibros { get; set; }

    public virtual ICollection<EntradaLibrosDetalle> EntradasDetalles { get; set; } = new List<EntradaLibrosDetalle>();

    public virtual ICollection<PrestamoLibros> Prestamos { get; set; } = new List<PrestamoLibros>();
}
