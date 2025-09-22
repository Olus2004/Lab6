using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab6.Models;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhoaHocController : Controller
    {
        private readonly IKhoaHocRepository _khoaHocRepository;

        public KhoaHocController(IKhoaHocRepository khoaHocRepository)
        {
            _khoaHocRepository = khoaHocRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_khoaHocRepository.GetAll());
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{maKhoaHoc}")]
        public IActionResult GetByID(string maKhoaHoc)
        {
            try
            {
                var result = _khoaHocRepository.GetByID(maKhoaHoc);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public IActionResult Add(KhoaHocVM khoaHoc)
        {
            try
            {
                return Ok(_khoaHocRepository.Add(khoaHoc));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{maKhoaHoc}")]
        public IActionResult Update(string maKhoaHoc, KhoaHocVM khoaHoc)
        {
            if (maKhoaHoc != khoaHoc.MaKhoaHoc) return BadRequest();

            try
            {
                var result = _khoaHocRepository.Update(khoaHoc);
                if (result == null) return NotFound();
                return NoContent();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{maKhoaHoc}")]
        public IActionResult Delete(string maKhoaHoc)
        {
            try
            {
                var result = _khoaHocRepository.Delete(maKhoaHoc);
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
