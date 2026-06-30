using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaProductos.Dominio.Entidades.ObjetosDeValor
{
    public class CantidadInventario
    {
        public int valor { get; private set; }

        private CantidadInventario(int valor)
        {
            this.valor = valor;
        }

        public static CantidadInventario Crear(int valor)
        {
            if (valor < 0)
                throw new Excepciones.ExcepcionDeReglaDeNegocio("La cantidad de inventario no puede ser negativa.");

            return new CantidadInventario(valor);
        }
}
}
