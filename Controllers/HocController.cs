using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab6.Models;
using Lab6.Services;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HocController : Controller
    {
        private readonly IHocRepository _hocRepository;

        public HocController(IHocRepository hocRepository)
        {
            _hocRepository = hocRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_hocRepository.GetAll());
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{maHocVien}/{maMonHoc}")]
        public IActionResult GetByID(string maHocVien, string maMonHoc)
        {
            try
            {
                var result = _hocRepository.GetByID(maHocVien, maMonHoc);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public IActionResult Add(HocVM hoc)
        {
            try
            {
                return Ok(_hocRepository.Add(hoc));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{maHocVien}/{maMonHoc}")]
        public IActionResult Update(string maHocVien, string maMonHoc, HocVM hoc)
        {
            if (maHocVien != hoc.MaHocVien || maMonHoc != hoc.MaMonHoc)
                return BadRequest();

            try
            {
                var result = _hocRepository.Update(hoc);
                if (result == null) return NotFound();
                return NoContent();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{maHocVien}/{maMonHoc}")]
        public IActionResult Delete(string maHocVien, string maMonHoc)
        {
            try
            {
                var result = _hocRepository.Delete(maHocVien, maMonHoc);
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
