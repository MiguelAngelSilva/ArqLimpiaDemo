using Microsoft.AspNetCore.Mvc;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.ActualizarProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.AjusteInventario;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.CrearProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorId;
using TiendaProductos.Aplicacion.Utilidades.Mediador;
using TiendaProductos.WebApi.DTOs;

namespace TiendaProductos.WebApi.Controllers
{
    [Route("api/productos")]
    public class ProductosController(IMediador mediador) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoDetalleDTO>> Get(Guid id)
        {
            // Lógica para obtener el producto por ID
            var consulta = new ConsultaObtenerProductoPorId(id);
            return await mediador.Send(consulta);
        }

        [HttpGet("filtrado")]
        public async Task<ActionResult<List<ProductoFiltradoDTO>>> GetFiltered(string? nombre,bool? activo)
        {
            // Lógica para obtener productos filtrados
            var consulta = new ConsultaFiltrarProdutos(nombre, activo);
            return await mediador.Send(consulta);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Create([FromBody] CrearProductoDTO model)
        {
            // Lógica para crear el producto
            var comando = new ComandoCrearProducto(
                Nombre: model.Nombre,
                Descripcion: model.Descripcion,
                Precio: model.Precio,
                Moneda: model.Moneda,
                InventarioInicial: model.InventarioInicial
            );

            var id = await mediador.Send(comando);
            return CreatedAtAction(nameof(Get), new { id }, id);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ActualizarProductoDTO model)
        {
            // Lógica para actualizar el producto
            var comando = new ComandoActualizarProducto(
                Id: id,
                Nombre: model.Nombre,
                Descripcion: model.Descripcion,
                Precio: model.Precio,
                Moneda: model.Moneda,
                Activo: model.Activo
            );

            await mediador.Send(comando);
            return NoContent();
        }

        [HttpPost("{id}/inventario")]
        public async Task<ActionResult> AdjustInventory(Guid id, [FromBody] AjusteInventarioDTO model)
        {
            // Lógica para ajustar el inventario del producto
            var comando = new ComandoAjusteInventario(
                IdProducto: id,
                Delta: model.Delta
            );
            await mediador.Send(comando);
            return NoContent();
        }
}
}
