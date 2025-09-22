using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab6.Models;
using Lab6.Services;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DangKyController : Controller
    {
        private readonly IDangKyRepository _dangKyRepository;

        public DangKyController(IDangKyRepository dangKyRepository)
        {
            _dangKyRepository = dangKyRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_dangKyRepository.GetAll());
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
                var dk = _dangKyRepository.GetByID(id);
                if (dk == null) return NotFound();
                return Ok(dk);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public IActionResult Add(DangKyVM dk)
        {
            try
            {
                return Ok(_dangKyRepository.Add(dk));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, DangKyVM dk)
        {
            if (id != dk.MaDangKy) return BadRequest();
            try
            {
                var result = _dangKyRepository.Update(dk);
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
                var result = _dangKyRepository.Delete(id);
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
