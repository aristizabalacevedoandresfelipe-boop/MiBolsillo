using MiBolsillo.Api.Models;
using MiBolsillo.Api.Query.Interfaces;
using MiBolsillo.Api.Services.Interfaces;

namespace MiBolsillo.Api.Services.Implements
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioQuery _query;

        public UsuarioService(IUsuarioQuery query)
        {
            _query = query;
        }

        public async Task<IEnumerable<Usuario>> GetAll()
        {
            return await _query.GetAll();
        }

        public async Task<Usuario?> GetById(int id)
        {
            return await _query.GetById(id);
        }

        public async Task<Usuario> Add(Usuario usuario)
        {
            await _query.Add(usuario);
            return usuario;
        }

        public async Task<Usuario> Update(Usuario usuario)
        {
            await _query.Update(usuario);
            return usuario;
        }

        public async Task<int> Delete(int id)
        {
            return await _query.Delete(id);
        }
    }
}