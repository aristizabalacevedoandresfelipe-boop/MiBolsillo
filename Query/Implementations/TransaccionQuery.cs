using Dapper;
using MiBolsillo.Api.Models;
using MiBolsillo.Api.Query.Interfaces;
using System.Data;

namespace MiBolsillo.Api.Query.Implementations
{
    public class TransaccionQuery : ITransaccionQuery
    {
        private readonly IDbConnection _db;

        public TransaccionQuery(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Transaccion>> GetAll()
        {
            string sql = "SELECT * FROM Transaccion";
            return await _db.QueryAsync<Transaccion>(sql);
        }

        public async Task<int> Add(Transaccion t)
        {
            string sql = @"INSERT INTO Transaccion 
                          (IdUsuario, IdCategoria, Monto, Tipo, Fecha, Descripcion)
                          VALUES (@IdUsuario, @IdCategoria, @Monto, @Tipo, @Fecha, @Descripcion)";

            return await _db.ExecuteAsync(sql, t);
        }
    }
}
