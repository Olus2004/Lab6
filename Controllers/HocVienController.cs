using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab6.Models;
using Lab6.Services;
using Microsoft.AspNetCore.Authorization;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HocVienController : ControllerBase
    {
        private readonly IHocVienRepository _hocvienRepository;

        public HocVienController(IHocVienRepository hocvienRepository)
        {
            _hocvienRepository = hocvienRepository;
        }
        [HttpGet]
        [Authorize]
        public IActionResult GetAllList()
        {
            try
            {
                return Ok(_hocvienRepository.GetAll());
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
                var value_hv = _hocvienRepository.GetByID(id);
                if (value_hv != null)
                {
                    return Ok(value_hv);
                }
                else
                {
                    return NotFound();
                }
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        [HttpPut("{id}")]
        public IActionResult UpdateByID(string id, HocVienVM hv)
        {
            if (id != hv.MaHocVien)
            {
                return BadRequest();
            }
            try
            {
                var result = _hocvienRepository.Update(hv);
                if (result == null)
                    return NotFound();
                return NoContent();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteByID(string id)
        {
            try
            {
                var result = _hocvienRepository.Delete(id);
                if (result == null)
                    return NotFound();
                return Ok(result);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        [HttpPost]
        public IActionResult CreateNew(HocVienVM hv)
        {
            try
            {
                return Ok(_hocvienRepository.Add(hv));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
