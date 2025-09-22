using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab6.Models;
using Lab6.Services;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiemController : Controller
    {
        private readonly IDiemRepository _diemRepository;

        public DiemController(IDiemRepository diemRepository)
        {
            _diemRepository = diemRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_diemRepository.GetAll());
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
                var d = _diemRepository.GetByID(id);
                if (d == null) return NotFound();
                return Ok(d);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public IActionResult Add(DiemVM diem)
        {
            try
            {
                return Ok(_diemRepository.Add(diem));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, DiemVM diem)
        {
            if (id != diem.MaDiem) return BadRequest();

            try
            {
                var result = _diemRepository.Update(diem);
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
                var result = _diemRepository.Delete(id);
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
