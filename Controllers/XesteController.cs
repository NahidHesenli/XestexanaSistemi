using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XestexanaSistemi.Data;
using XestexanaSistemi.Dtos.XesteDtos;
using XestexanaSistemi.Mappers;

namespace XestexanaSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class XesteController : ControllerBase
    {
        private readonly AppDbContext _context;
        public XesteController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var xestes = await _context.Xestes.Select(x=>x.toXesteResponse()).ToListAsync();
            return Ok(xestes);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var xeste = await _context.Xestes.FindAsync(id);
            if (xeste == null)
                return NotFound();
            return Ok(xeste.toXesteResponse());
        }
        [HttpPost]
        public async Task<IActionResult> CreateXeste(XesteRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var adding = req.toXesteRequest();
        }
    }
}
