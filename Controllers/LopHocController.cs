using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab6.Services;
using Lab6.Models;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LopHocController : ControllerBase
    {
        private readonly ILopHocRepository _lopHocRepository;

        public LopHocController(ILopHocRepository lopHocRepository)
        {
            _lopHocRepository = lopHocRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_lopHocRepository.GetAll());
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{maLop}")]
        public IActionResult GetByID(string maLop)
        {
            try
            {
                var result = _lopHocRepository.GetByID(maLop);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public IActionResult Add(LopHocVM lopHoc)
        {
            try
            {
                return Ok(_lopHocRepository.Add(lopHoc));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{maLop}")]
        public IActionResult Update(string maLop, LopHocVM lopHoc)
        {
            if (maLop != lopHoc.MaLop) return BadRequest();

            try
            {
                var result = _lopHocRepository.Update(lopHoc);
                if (result == null) return NotFound();
                return NoContent();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{maLop}")]
        public IActionResult Delete(string maLop)
        {
            try
            {
                var result = _lopHocRepository.Delete(maLop);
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
