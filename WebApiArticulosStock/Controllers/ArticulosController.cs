using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiArticulosStock.Data;
using WebApiArticulosStock.DTOs;
using WebApiArticulosStock.Models;

namespace WebApiArticulosStock.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticulosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ArticulosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: https://localhost:7000/api/Productos        
        [HttpGet]
        public async Task<ActionResult<List<ProductoDto>>> GetProductos()
        {
            var productos = await _context.Productos
                .Include(p => p.Lotes)
                .ToListAsync();

            // Aquí está el mapeo Entidad -> DTO
            var dtos = productos.Select(p => new ProductoDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Categoria = p.Categoria,
                Lotes = p.Lotes.Select(l => new LoteDto
                {
                    Id = l.Id,
                    NumeroLote = l.NumeroLote,
                    PrecioVenta = l.PrecioVenta,
                    CantidadStock = l.StockActual,
                    CantidadInicial = l.StockInicial,
                    FechaIngreso = l.FechaIngreso
                }).ToList()
            }).ToList();

            return dtos;
        }

        [HttpPost]
        public async Task<ActionResult> CrearProducto(ProductoDto dto)
        {
            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Categoria = dto.Categoria,
                Lotes = dto.Lotes.Select(l => new Lote
                {
                    NumeroLote = l.NumeroLote,
                    PrecioVenta = l.PrecioVenta,
                    StockActual = l.CantidadStock,
                    StockInicial = l.CantidadInicial,
                    FechaIngreso = l.FechaIngreso
                }).ToList()
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return Ok(producto.Id);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarProducto(int id, ProductoDto dto)
        {
            
            var producto = await _context.Productos
                .Include(p => p.Lotes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
                return NotFound($"No existe el producto con id {id}");

            if (id != dto.Id)
                return BadRequest("El id de la ruta no coincide con el del cuerpo");

            producto.Nombre = dto.Nombre;
            producto.Categoria = dto.Categoria;

            // ELIMINO lotes que están en la base pero ya no vienen en el DTO
            var idsQueVienen = dto.Lotes.Select(l => l.Id).ToList();
            var lotesAEliminar = producto.Lotes
                .Where(l => !idsQueVienen.Contains(l.Id))
                .ToList();

            foreach (var lote in lotesAEliminar)
            {
                _context.Lotes.Remove(lote);
            }

            // 4. ACTUALIZAR o CREAR: recorres los lotes que vienen
            foreach (var loteDto in dto.Lotes)
            {
                if (loteDto.Id == 0)
                {
                    // no existe
                    producto.Lotes.Add(new Lote
                    {
                        StockActual = loteDto.CantidadStock,
                        StockInicial = loteDto.CantidadInicial,
                        FechaIngreso = loteDto.FechaIngreso
                    });
                }
                else
                {
                    //si existe
                    var loteExistente = producto.Lotes.FirstOrDefault(l => l.Id == loteDto.Id);

                    if (loteExistente != null)
                    {
                        loteExistente.StockActual = loteDto.CantidadStock;
                        loteExistente.StockInicial = loteDto.CantidadInicial;
                        loteExistente.FechaIngreso = loteDto.FechaIngreso;
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Ok(producto.Id);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarProducto(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Lotes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null) return NotFound();

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
