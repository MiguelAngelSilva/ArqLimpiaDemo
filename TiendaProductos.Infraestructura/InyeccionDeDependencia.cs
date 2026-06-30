using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Infraestructura.Persistencia;
using TiendaProductos.Infraestructura.Persistencia.Repositorios;

namespace TiendaProductos.Infraestructura
{
    public static class InyeccionDeDependencia
    {
        public static IServiceCollection AgregaInfraestructura(this IServiceCollection services)
        {
            // Implementación para agregar infraestructura
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer("name=DefaultConnection"));

            services.AddScoped<IRepositorioProducto, RepositorioProductos>();

            return services;
        }
    }
}
