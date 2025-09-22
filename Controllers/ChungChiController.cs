using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab6.Models;
using Lab6.Services;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChungChiController : Controller
    {
        private readonly IChungChiRepository _chungchiRepository;

        public ChungChiController(IChungChiRepository chungchiRepository)
        {
            _chungchiRepository = chungchiRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_chungchiRepository.GetAll());
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetByID(string id)
        {
            try
            {
                var cc = _chungchiRepository.GetByID(id);
                if (cc == null) return NotFound();
                return Ok(cc);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public IActionResult Add(ChungChiVM cc)
        {
            try
            {
                return Ok(_chungchiRepository.Add(cc));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, ChungChiVM cc)
        {
            if (id != cc.MaChungChi) return BadRequest();
            try
            {
                var result = _chungchiRepository.Update(cc);
                if (result == null) return NotFound();
                return NoContent();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            try
            {
                var result = _chungchiRepository.Delete(id);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
