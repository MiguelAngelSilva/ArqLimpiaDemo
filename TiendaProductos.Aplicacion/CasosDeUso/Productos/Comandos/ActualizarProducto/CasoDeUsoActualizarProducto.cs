using System;
using System.Collections.Generic;
using System.Text;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Aplicacion.Excepciones;
using TiendaProductos.Aplicacion.Utilidades.Mediador;
using TiendaProductos.Dominio.Entidades.ObjetosDeValor;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.ActualizarProducto
{
    public class CasoDeUsoActualizarProducto(IRepositorioProducto repositorio) : IRequestHandler<ComandoActualizarProducto>
    {
        public async Task Handle(ComandoActualizarProducto comando)
        {
            var producto = await repositorio.ObtenerPorId(comando.Id);
            if (producto == null)
            {
                throw new ExcepcionNoEncontrado();
            }

            var dinero = Dinero.Crear(comando.Precio, comando.Moneda);
            producto.Actualizar(comando.Nombre, comando.Descripcion, dinero, comando.Activo);

            await repositorio.Actualizar(producto);
        }
    }
}
