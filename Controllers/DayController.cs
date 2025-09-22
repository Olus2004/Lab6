using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab6.Models;
using Lab6.Services;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DayController : Controller
    {
        private readonly IDayRepository _dayRepository;

        public DayController(IDayRepository dayRepository)
        {
            _dayRepository = dayRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_dayRepository.GetAll());
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{maGiaoVien}/{maLop}")]
        public IActionResult GetByID(string maGiaoVien, string maLop)
        {
            try
            {
                var d = _dayRepository.GetByID(maGiaoVien, maLop);
                if (d == null) return NotFound();
                return Ok(d);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public IActionResult Add(DayVM day)
        {
            try
            {
                return Ok(_dayRepository.Add(day));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{maGiaoVien}/{maLop}")]
        public IActionResult Update(string maGiaoVien, string maLop, DayVM day)
        {
            if (maGiaoVien != day.MaGiaoVien || maLop != day.MaLop) return BadRequest();

            try
            {
                var result = _dayRepository.Update(day);
                if (result == null) return NotFound();
                return NoContent();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{maGiaoVien}/{maLop}")]
        public IActionResult Delete(string maGiaoVien, string maLop)
        {
            try
            {
                var result = _dayRepository.Delete(maGiaoVien, maLop);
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
