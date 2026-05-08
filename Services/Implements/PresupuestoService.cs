using MiBolsillo.Api.Models;
using MiBolsillo.Api.Query.Interfaces;
using MiBolsillo.Api.Services.Interfaces;

namespace MiBolsillo.Api.Services.Implements
{
    public class PresupuestoService : IPresupuestoService
    {
        private readonly IPresupuestoQuery _query;

        public PresupuestoService(IPresupuestoQuery query)
        {
            _query = query;
        }

        public async Task<IEnumerable<Presupuesto>> GetAll()
        {
            return await _query.GetAll();
        }

        public async Task<Presupuesto> Add(Presupuesto presupuesto)
        {
            await _query.Add(presupuesto);
            return presupuesto;
        }
    }
}