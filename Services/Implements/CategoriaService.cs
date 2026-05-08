using MiBolsillo.Api.Models;
using MiBolsillo.Api.Query.Interfaces;
using MiBolsillo.Api.Services.Interfaces;

namespace MiBolsillo.Api.Services.Implements
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaQuery _query;

        public CategoriaService(ICategoriaQuery query)
        {
            _query = query;
        }

        public async Task<IEnumerable<Categoria>> GetAll()
        {
            return await _query.GetAll();
        }

        public async Task<Categoria> Add(Categoria categoria)
        {
            await _query.Add(categoria);
            return categoria;
        }
    }
}