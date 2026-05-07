using System;
using System.Collections.Generic;

namespace TopCabinetsCorpWeb.Models;

public partial class DetallesOrden
{
    public int Id { get; set; }

    public int OrdenId { get; set; }

    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }

    public virtual Ordene Orden { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
