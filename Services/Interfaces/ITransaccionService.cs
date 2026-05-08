using MiBolsillo.Api.Models;

namespace MiBolsillo.Api.Services.Interfaces
{
    public interface ITransaccionService
    {
        Task<IEnumerable<Transaccion>> GetAll();
        Task<Transaccion> Add(Transaccion transaccion);
    }
}
