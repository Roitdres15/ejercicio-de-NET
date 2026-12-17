using System;
using System.Collections.Generic;

namespace EjercicioM3NET1.Models;

public partial class Nota
{
    public int Id { get; set; }

    public int CategoriaId { get; set; }

    public string Titulo { get; set; } = null!;

    public string Contenido { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string Estado { get; set; } = null!;

 
}
