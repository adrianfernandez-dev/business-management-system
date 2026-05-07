using System;
using System.Collections.Generic;

namespace TopCabinetsCorpWeb.Models;

public partial class Factura
{
    public int Id { get; set; }

    public int OrdenId { get; set; }

    public string NumeroFactura { get; set; } = null!;

    public DateTime? FechaEmision { get; set; }

    public decimal MontoTotal { get; set; }

    public string? Estado { get; set; }

    public virtual Ordene Orden { get; set; } = null!;
}
