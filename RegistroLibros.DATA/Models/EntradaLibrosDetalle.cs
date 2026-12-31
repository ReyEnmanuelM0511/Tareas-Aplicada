using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroLibros.DATA.Models;

public class EntradaLibrosDetalle
{
    [Key]
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int LibroId { get; set; }

    [Range(1, int.MaxValue)]
    public int EntradaId { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }

    public virtual Libros Libro { get; set; } = null!;

    public virtual EntradaLibros EntradaLibro { get; set; } = null!;
}
