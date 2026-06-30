using System;
using System.Collections.Generic;
using System.Text;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Aplicacion.Excepciones;
using TiendaProductos.Aplicacion.Utilidades.Mediador;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.AjusteInventario
{
    public class CasoDeUsoAjusteInventario(IRepositorioProducto repositorioProducto) : IRequestHandler<ComandoAjusteInventario>
    {
        public async Task Handle(ComandoAjusteInventario request)
        {
            var producto = await repositorioProducto.ObtenerPorId(request.IdProducto);

            if (producto is null)
            {
                throw new ExcepcionNoEncontrado();
            }

            producto.AjustarInventario(request.Delta);
            await repositorioProducto.Actualizar(producto);
        }
    }
}
