using Dapper;
using MiBolsillo.Api.Models;
using MiBolsillo.Api.Query.Interfaces;
using System.Data;

namespace MiBolsillo.Api.Query.Implementations
{
    public class CategoriaQuery : ICategoriaQuery
    {
        private readonly IDbConnection _db;

        public CategoriaQuery(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Categoria>> GetAll()
        {
            string sql = "SELECT * FROM Categoria";
            return await _db.QueryAsync<Categoria>(sql);
        }

        public async Task<int> Add(Categoria categoria)
        {
            string sql = @"INSERT INTO Categoria (NombreCategoria)
                           VALUES (@NombreCategoria)";

            return await _db.ExecuteAsync(sql, categoria);
        }
    }
}
