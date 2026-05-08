using MiBolsillo.Api.Models;

namespace MiBolsillo.Api.Query.Interfaces
{
    public interface ITransaccionQuery
    {
        Task<IEnumerable<Transaccion>> GetAll();
        Task<int> Add(Transaccion transaccion);
    }
}
