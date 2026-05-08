
using MiBolsillo.Api.Repository;
using MiBolsillo.Api.Services.Implements;
using MiBolsillo.Api.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using MiBolsillo.Api.Query.Interfaces;
using MiBolsillo.Api.Query.Implementations;


namespace MiBolsillo.Api;
public class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        builder.Services.AddControllers();

        builder.Services.AddScoped<IDbConnection>(sp =>
        {
            string connectionString = "Server=.;Database=MiBolsillo;User Id=sa;Password=Lfernando2013*;TrustServerCertificate=True;";
            SqlConnection conection = new SqlConnection(connectionString);
            return conection;
        });
   


        builder.Services.AddScoped<IUsuarioService, UsuarioService>();
        builder.Services.AddScoped<IUsuarioQuery, UsuarioQuery>();
        builder.Services.AddScoped<IUsuarioService, UsuarioService>();
        builder.Services.AddScoped<ITransaccionQuery, TransaccionQuery>();
        builder.Services.AddScoped<ITransaccionService, TransaccionService>();
        builder.Services.AddScoped<ICategoriaQuery, CategoriaQuery>();
        builder.Services.AddScoped<ICategoriaService, CategoriaService>();
        builder.Services.AddScoped<IPresupuestoQuery, PresupuestoQuery>();
        builder.Services.AddScoped<IPresupuestoService, PresupuestoService>();



        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // Configure the HTTP request pipeline
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}