using System;
using System.Collections.Generic;
using System.Text;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Aplicacion.Utilidades.Mediador;
using TiendaProductos.Dominio.Entidades;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos
{
    internal class CasoDeUsoFiltrarProductos(IRepositorioProducto repositorioProducto) :
        IRequestHandler<ConsultaFiltrarProdutos, List<ProductoFiltradoDTO>>
    {
        public async Task<List<ProductoFiltradoDTO>> Handle(ConsultaFiltrarProdutos request)
        {
            List<Producto> productos = await repositorioProducto.ObtenerFiltrado(request.Nombre, request.Activo);
            var productosFiltrados = productos.Select(p => p.ADto()).ToList();
            return productosFiltrados;
        }
    }
}
