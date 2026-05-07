using System;
using System.Collections.Generic;

namespace TopCabinetsCorpWeb.Models;

public partial class Cliente
{
    public int Id { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Ordene> Ordenes { get; set; } = new List<Ordene>();
}
