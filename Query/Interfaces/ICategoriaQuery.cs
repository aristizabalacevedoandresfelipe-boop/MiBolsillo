using MiBolsillo.Api.Models;

namespace MiBolsillo.Api.Query.Interfaces
{
    public interface ICategoriaQuery
    {
        Task<IEnumerable<Categoria>> GetAll();
        Task<int> Add(Categoria categoria);
    }
}