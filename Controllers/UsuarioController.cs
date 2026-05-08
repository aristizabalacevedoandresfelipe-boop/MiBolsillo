using Microsoft.AspNetCore.Mvc;
using MiBolsillo.Api.Services.Interfaces;
using MiBolsillo.Api.Models;

namespace MiBolsillo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var usuarios = await _service.GetAll();
            return Ok(usuarios);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Usuario usuario)
        {
            var result = await _service.Add(usuario);
            return Ok(result);
        }
    }
}