using Dapper;
using MiBolsillo.Api.Models;
using MiBolsillo.Api.Query.Interfaces;
using System.Data;

namespace MiBolsillo.Api.Query.Implementations
{
    public class PresupuestoQuery : IPresupuestoQuery
    {
        private readonly IDbConnection _db;

        public PresupuestoQuery(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Presupuesto>> GetAll()
        {
            string sql = "SELECT * FROM Presupuesto";
            return await _db.QueryAsync<Presupuesto>(sql);
        }

        public async Task<int> Add(Presupuesto p)
        {
            string sql = @"INSERT INTO Presupuesto (IdUsuario, Monto, Fecha)
                           VALUES (@IdUsuario, @Monto, @Fecha)";

            return await _db.ExecuteAsync(sql, p);
        }
    }
}