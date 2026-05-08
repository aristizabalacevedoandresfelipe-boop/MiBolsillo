using MiBolsillo.Api.Models;
using MiBolsillo.Api.Query.Interfaces;
using MiBolsillo.Api.Services.Interfaces;

namespace MiBolsillo.Api.Services.Implements
{
    public class TransaccionService : ITransaccionService
    {
        private readonly ITransaccionQuery _query;

        public TransaccionService(ITransaccionQuery query)
        {
            _query = query;
        }

        public async Task<IEnumerable<Transaccion>> GetAll()
        {
            return await _query.GetAll();
        }

        public async Task<Transaccion> Add(Transaccion t)
        {
            await _query.Add(t);
            return t;
        }
    }
}
