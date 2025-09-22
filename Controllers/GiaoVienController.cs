using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab6;
using Lab6.Models;
using Lab6.Services;
using Microsoft.AspNetCore.Http.HttpResults;


namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GiaoVienController : Controller
    {
        private readonly IGiaoVienRepository _giaovienRepository;

        public GiaoVienController(IGiaoVienRepository giaovienRepository)
        {
            _giaovienRepository = giaovienRepository;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_giaovienRepository.GetAll());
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
                var value_gv = _giaovienRepository.GetByID(id);
                if (value_gv != null)
                {
                    return Ok(value_gv);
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
        public IActionResult Update(string id, GiaoVienVM gv)
        {
            if (id != gv.MaGiaoVien)
            {
                return BadRequest();
            }
            try
            {
                _giaovienRepository.Update(gv);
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
                _giaovienRepository.Delete(id);
                return Ok();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        [HttpPost]
        public IActionResult Add (GiaoVienVM gv)
        {
            try
            {
                return Ok(_giaovienRepository.Add(gv));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
