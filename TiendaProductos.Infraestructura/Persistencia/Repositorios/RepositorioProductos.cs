using System;
using System.Collections.Generic;
using System.Text;
using TiendaProductos.Dominio.Entidades;
using TiendaProductos.Aplicacion.Contratos;
using Microsoft.EntityFrameworkCore;

namespace TiendaProductos.Infraestructura.Persistencia.Repositorios
{
    internal class RepositorioProductos(ApplicationDbContext context) : IRepositorioProducto
    {
        public async Task Actualizar(Producto producto)
        {
            context.Update(producto);
            await context.SaveChangesAsync();
        }

        public async Task Agregar(Producto producto)
        {
            context.Add(producto);
            await context.SaveChangesAsync();
        }

        public async Task<bool> Existe(string nombre)
        {
          return await context.Productos.AnyAsync(p => p.Nombre.ToLower() == nombre.ToLower());
        }

        public async Task<List<Producto>> ObtenerFiltrado(string? nombre, bool? activo)
        {
            var queryable = context.Productos.AsQueryable();

            if (nombre is not null)
            {
                queryable = queryable.Where(x => x.Nombre.Contains(nombre));
            }

            if (activo is not null)
            {
                queryable = queryable.Where(x => x.Activo == activo);
            }

            return await queryable.ToListAsync();
        }

        public async Task<Producto?> ObtenerPorId(Guid id)
        {
           return await context.Productos.FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
