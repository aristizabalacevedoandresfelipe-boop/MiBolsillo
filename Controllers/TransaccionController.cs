using Microsoft.AspNetCore.Mvc;
using MiBolsillo.Api.Models;
using MiBolsillo.Api.Services.Interfaces;

namespace MiBolsillo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransaccionController : ControllerBase
    {
        private readonly ITransaccionService _service;

        public TransaccionController(ITransaccionService service)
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
        public async Task<IActionResult> Add([FromBody] Transaccion t)
        {
            var result = await _service.Add(t);
            return Ok(result);
        }
    }
}