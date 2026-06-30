using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace TiendaProductos.Aplicacion.Utilidades.Mediador
{
    public class MediadorSimple(IServiceProvider sp) : IMediador
    {
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            var tipoHandler = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var casoDeUso = sp.GetRequiredService(tipoHandler);
            var metodo = tipoHandler.GetMethod("Handle");
            return await (Task<TResponse>)metodo.Invoke(casoDeUso, new object[] { request });
        }

        public Task Send(IRequest request)
        {
            var tipoHandler = typeof(IRequestHandler<>).MakeGenericType(request.GetType());
            var casoDeUso = sp.GetRequiredService(tipoHandler);
            var metodo = tipoHandler.GetMethod("Handle");
            return (Task)metodo.Invoke(casoDeUso, new object[] { request });    
        }
    }
}
