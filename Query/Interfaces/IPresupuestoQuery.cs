using MiBolsillo.Api.Models;

namespace MiBolsillo.Api.Query.Interfaces
{
    public interface IPresupuestoQuery
    {
        Task<IEnumerable<Presupuesto>> GetAll();
        Task<int> Add(Presupuesto presupuesto);
    }
}