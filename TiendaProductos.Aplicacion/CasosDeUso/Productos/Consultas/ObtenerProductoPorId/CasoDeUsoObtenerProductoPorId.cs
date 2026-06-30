using System;
using System.Collections.Generic;
using System.Text;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Aplicacion.Excepciones;
using TiendaProductos.Aplicacion.Utilidades.Mediador;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorId
{
    public class CasoDeUsoObtenerProductoPorId(IRepositorioProducto repositorioProducto)
        : IRequestHandler<ConsultaObtenerProductoPorId, ProductoDetalleDTO>
    {
        public async Task<ProductoDetalleDTO> Handle(ConsultaObtenerProductoPorId request)
        {
            var producto = await repositorioProducto.ObtenerPorId(request.Id);

            if (producto is null)
            {
                throw new ExcepcionNoEncontrado();
            }

            return producto.ADto();
        }
    }
}
