using System;
using System.Collections.Generic;
using System.Text;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Dominio.Entidades;
using TiendaProductos.Dominio.Entidades.ObjetosDeValor;
using TiendaProductos.Dominio.Excepciones;
using TiendaProductos.Aplicacion.Utilidades.Mediador;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.CrearProducto
{
    public class CasoDeUsoCrearProducto(IRepositorioProducto repositorioProducto)
            : IRequestHandler<ComandoCrearProducto, Guid>
    {
        public async Task<Guid> Handle(ComandoCrearProducto comando)
        {

            var existe = await repositorioProducto.Existe(comando.Nombre);
            if (existe)
                throw new ExcepcionDeReglaDeNegocio($"Un producto con ese nombre ya existe {comando.Nombre}.");
            // Aquí iría la lógica para crear el producto, por ejemplo, validaciones y persistencia en la base de datos.
            // Por simplicidad, vamos a simular la creación del producto y devolver una respuesta.
            // Validaciones básicas
            //if (string.IsNullOrWhiteSpace(comando.Nombre))
            //    throw new ArgumentException("El nombre del producto no puede estar vacío.");
            //if (comando.Precio < 0)
            //    throw new ArgumentException("El precio del producto no puede ser negativo.");
            //if (comando.InventarioInicial < 0)
            //    throw new ArgumentException("La cantidad de inventario no puede ser negativa.");
            var dinero = Dinero.Crear(comando.Precio, comando.Moneda);
            var inventario = CantidadInventario.Crear(comando.InventarioInicial);
            // Simulación de creación del producto
            var producto = Producto.Crear(
                nombre: comando.Nombre,
                descripcion: comando.Descripcion,
                precio: dinero,
                cantidadInventario: inventario
            );

            await repositorioProducto.Agregar(producto);
            return producto.Id;
        }
    }
}
