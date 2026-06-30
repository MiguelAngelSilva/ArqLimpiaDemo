using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.ActualizarProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.AjusteInventario;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.CrearProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorId;
using TiendaProductos.Aplicacion.Utilidades.Mediador;

namespace TiendaProductos.Aplicacion
{
    public static class InyeccionDeDependencia
    {
        public static IServiceCollection AgregaAplicacion(this IServiceCollection services)
        {
            // Implementación para agregar servicios de la capa de aplicación
            services.AddTransient<IMediador, MediadorSimple>();

            services.AddScoped<IRequestHandler<ComandoCrearProducto, Guid>, CasoDeUsoCrearProducto>();
            services.AddScoped<IRequestHandler<ComandoActualizarProducto>, CasoDeUsoActualizarProducto>();
            services.AddScoped<IRequestHandler<ComandoAjusteInventario>, CasoDeUsoAjusteInventario>();
            services.AddScoped<IRequestHandler<ConsultaObtenerProductoPorId, ProductoDetalleDTO>, CasoDeUsoObtenerProductoPorId>();
            services.AddScoped<IRequestHandler<ConsultaFiltrarProdutos, List<ProductoFiltradoDTO>>, CasoDeUsoFiltrarProductos>();

            return services;
        }
    }
}
