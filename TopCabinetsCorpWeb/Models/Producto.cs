using System;
using System.Collections.Generic;

namespace TopCabinetsCorpWeb.Models;

public partial class Producto
{
    public int Id { get; set; }

    public int CategoriaId { get; set; }

    public string CodigoProducto { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public decimal PrecioUnitario { get; set; }

    public int StockActual { get; set; }

    public int StockMinimo { get; set; }

    public bool? Activo { get; set; }

    public virtual Categoria Categoria { get; set; } = null!;

    public virtual ICollection<DetallesOrden> DetallesOrdens { get; set; } = new List<DetallesOrden>();
}
