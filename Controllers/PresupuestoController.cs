using Microsoft.AspNetCore.Mvc;
using MiBolsillo.Api.Models;
using MiBolsillo.Api.Services.Interfaces;

namespace MiBolsillo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PresupuestoController : ControllerBase
    {
        private readonly IPresupuestoService _service;

        public PresupuestoController(IPresupuestoService service)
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
        public async Task<IActionResult> Add([FromBody] Presupuesto p)
        {
            var result = await _service.Add(p);
            return Ok(result);
        }
    }
}