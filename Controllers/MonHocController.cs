using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab6.Services;
using Lab6.Models;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonHocController : ControllerBase
    {
        private readonly IMonHocRepository _monHocRepository;

        public MonHocController(IMonHocRepository monHocRepository)
        {
            _monHocRepository = monHocRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_monHocRepository.GetAll());
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{maMonHoc}")]
        public IActionResult GetByID(string maMonHoc)
        {
            try
            {
                var result = _monHocRepository.GetByID(maMonHoc);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public IActionResult Add(MonHocVM monHoc)
        {
            try
            {
                return Ok(_monHocRepository.Add(monHoc));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{maMonHoc}")]
        public IActionResult Update(string maMonHoc, MonHocVM monHoc)
        {
            if (maMonHoc != monHoc.MaMonHoc) return BadRequest();

            try
            {
                var result = _monHocRepository.Update(monHoc);
                if (result == null) return NotFound();
                return NoContent();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{maMonHoc}")]
        public IActionResult Delete(string maMonHoc)
        {
            try
            {
                var result = _monHocRepository.Delete(maMonHoc);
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
