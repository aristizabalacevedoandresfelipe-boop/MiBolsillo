using MiBolsillo.Api.Models;

namespace MiBolsillo.Api.Services.Interfaces
{
    public interface IPresupuestoService
    {
        Task<IEnumerable<Presupuesto>> GetAll();
        Task<Presupuesto> Add(Presupuesto presupuesto);
    }
}