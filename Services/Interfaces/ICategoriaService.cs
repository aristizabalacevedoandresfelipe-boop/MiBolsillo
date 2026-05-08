using MiBolsillo.Api.Models;

namespace MiBolsillo.Api.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<Categoria>> GetAll();
        Task<Categoria> Add(Categoria categoria);
    }
}
