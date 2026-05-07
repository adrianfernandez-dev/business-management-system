using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TopCabinetsCorpWeb.Models; // Reemplaza WebApplication1 con el nombre de tu proyecto

namespace TopCabinetsCorpWeb.Controllers
{
    public class InventarioController : Controller
    {
        private readonly TopCabinetsDbContext _context;

        // Inyectamos el contexto que creamos con el Scaffolding
        public InventarioController(TopCabinetsDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Consultamos los productos e incluimos su categoría
            var listaProductos = await _context.Productos.Include(p => p.Categoria).ToListAsync();
            return View(listaProductos);
        }
    }
}