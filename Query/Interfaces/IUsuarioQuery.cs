using MiBolsillo.Api.Models;

namespace MiBolsillo.Api.Query.Interfaces
{
    public interface IUsuarioQuery
    {
        Task<IEnumerable<Usuario>> GetAll();
        Task<Usuario?> GetById(int id);
        Task<int> Add(Usuario usuario);
        Task<int> Update(Usuario usuario);
        Task<int> Delete(int id);
    }
}