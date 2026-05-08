using Microsoft.AspNetCore.Mvc;
using MiBolsillo.Api.Models;
using MiBolsillo.Api.Services.Interfaces;

namespace MiBolsillo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriaController(ICategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAll();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Categoria categoria)
        {
            var result = await _service.Add(categoria);
            return Ok(result);
        }
    }
}