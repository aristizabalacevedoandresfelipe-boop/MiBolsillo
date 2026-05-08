using Dapper;
using MiBolsillo.Api.Models;
using MiBolsillo.Api.Query.Interfaces;
using System.Data;

namespace MiBolsillo.Api.Query.Implementations
{
    public class UsuarioQuery : IUsuarioQuery
    {
        private readonly IDbConnection _db;

        public UsuarioQuery(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Usuario>> GetAll()
        {
            string sql = "SELECT * FROM Usuario";
            return await _db.QueryAsync<Usuario>(sql);
        }

        public async Task<Usuario?> GetById(int id)
        {
            string sql = "SELECT * FROM Usuario WHERE IdUsuario = @id";
            return await _db.QueryFirstOrDefaultAsync<Usuario>(sql, new { id });
        }

        public async Task<int> Add(Usuario usuario)
        {
            string sql = @"INSERT INTO Usuario 
                          (NombreUsuario, Email, FechaRegistro, Contrasena)
                          VALUES (@NombreUsuario, @Email, @FechaRegistro, @Contrasena)";

            return await _db.ExecuteAsync(sql, usuario);
        }

        public async Task<int> Update(Usuario usuario)
        {
            string sql = @"UPDATE Usuario 
                           SET NombreUsuario = @NombreUsuario,
                               Email = @Email,
                               Contrasena = @Contrasena
                           WHERE IdUsuario = @IdUsuario";

            return await _db.ExecuteAsync(sql, usuario);
        }

        public async Task<int> Delete(int id)
        {
            string sql = "DELETE FROM Usuario WHERE IdUsuario = @id";
            return await _db.ExecuteAsync(sql, new { id });
        }
    }
}
