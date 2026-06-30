using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TiendaProductos.Dominio.Entidades;

namespace TiendaProductos.Infraestructura.Persistencia.Configuraciones
{
    internal class ProductoConfig : IEntityTypeConfiguration<Producto>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Producto> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
            builder.HasIndex(p => p.Nombre).IsUnique();
            builder.Property(p => p.Descripcion).HasMaxLength(2000);

            builder.ComplexProperty(p => p.Precio, precio =>
            {
                precio.Property(p => p.Monto).HasColumnName("Precio").HasPrecision(18, 2);
                precio.Property(p => p.Moneda).HasColumnName("Moneda");
            });

            builder.ComplexProperty(p => p.CantidadInventario, cantidad =>
            {
                cantidad.Property(c => c.valor).HasColumnName("Inventario");
            });
        }
    }
}
