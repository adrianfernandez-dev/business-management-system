using System;
using System.Collections.Generic;

namespace TopCabinetsCorpWeb.Models;

public partial class Ordene
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public string NumeroOrden { get; set; } = null!;

    public DateTime? FechaOrden { get; set; }

    public decimal? TotalOrden { get; set; }

    public string? Estado { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<DetallesOrden> DetallesOrdens { get; set; } = new List<DetallesOrden>();

    public virtual Factura? Factura { get; set; }
}
