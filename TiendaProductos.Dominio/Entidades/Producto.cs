using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using TiendaProductos.Dominio.Entidades.ObjetosDeValor;
using TiendaProductos.Dominio.Excepciones;

namespace TiendaProductos.Dominio.Entidades
{
    public class Producto
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public string Nombre { get; private set; } = default!;
        public string? Descripcion { get; private set; } = string.Empty;
        public Dinero Precio { get; private set; } = Dinero.Crear(0);
        public CantidadInventario CantidadInventario { get; private set; } = CantidadInventario.Crear(0);
        public bool Activo { get; private set; } = true;

        public static Producto Crear(string nombre, string? descripcion, Dinero precio, CantidadInventario cantidadInventario)
        {
           ValidarNombre(nombre);
            if (descripcion != null && descripcion.Trim().Length > 200)
                throw new Excepciones.ExcepcionDeReglaDeNegocio("La longitud máxima de la descripción es de 200 caracteres.");
            if (precio == null)
                throw new Excepciones.ExcepcionDeReglaDeNegocio("El precio del producto no puede ser nulo.");
            if (cantidadInventario == null)
                throw new Excepciones.ExcepcionDeReglaDeNegocio("La cantidad de inventario del producto no puede ser nula.");
            return new Producto
            {
                Nombre = nombre,
                Descripcion = descripcion,
                Precio = precio,
                CantidadInventario = cantidadInventario
            };
        }

        public void Actualizar(string nombre, string? descripcion, Dinero precio, bool activo)
        {
           ValidarNombre(nombre);
            
            Nombre = nombre;
            Descripcion = descripcion;
            Precio = precio;
            Activo = activo;
        }

        public void AjustarInventario(int delta)
        {
           var nuevoValor = CantidadInventario.valor + delta;

            if (nuevoValor < 0)
            {
                throw new ExcepcionDeReglaDeNegocio("La cantidad de inventario no puede ser negativa.");
            }

            CantidadInventario = CantidadInventario.Crear(nuevoValor);
        }

        private static void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Excepciones.ExcepcionDeReglaDeNegocio("El nombre del producto no puede estar vacío.");
            if (nombre.Trim().Length > 200)
                throw new Excepciones.ExcepcionDeReglaDeNegocio("La longitud máxima del nombre es de 200 caracteres.");
        }
    }
}
