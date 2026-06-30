using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaProductos.Aplicacion.Utilidades.Mediador
{
    public interface IMediador
    {
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request);
        Task Send(IRequest request);
    }
}
