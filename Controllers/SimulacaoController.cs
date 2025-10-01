using Microsoft.AspNetCore.Mvc;
using SimulacaoIoT.Models;
using SimulacaoIoT.Services;

namespace SimulacaoIoT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SimulacaoController : ControllerBase
    {
        private readonly SimulacaoService _service;

        public SimulacaoController(SimulacaoService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<MotoSensor>> Get() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public ActionResult<MotoSensor> Get(int id)
        {
            var moto = _service.GetById(id);
            if (moto == null) return NotFound();
            return Ok(moto);
        }

        [HttpPost]
        public ActionResult<MotoSensor> Post([FromBody] MotoSensor moto)
        {
            var added = _service.Add(moto);
            return CreatedAtAction(nameof(Get), new { id = added.IdMoto }, added);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] MotoSensor moto)
        {
            if (id != moto.IdMoto) return BadRequest();
            _service.Update(moto);
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var moto = _service.GetById(id);
            if (moto == null) return NotFound();

            _service.Delete(id); 
            return NoContent();
        }
    }
}