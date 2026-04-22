using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web_Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AirBlueController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AirBlueController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<AirBlue>> AddFlight(AirBlue flight)
        {
            await _context.AirBlues.AddAsync(flight);
            await _context.SaveChangesAsync();
            return Ok(flight);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AirBlue>>> GetFlights()
        {
            return Ok(await _context.AirBlues.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AirBlue>> GetFlight(int id)
        {
            var data = await _context.AirBlues.FindAsync(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFlight(int id, AirBlue flight)
        {
            var data = await _context.AirBlues.FindAsync(id);
            if (data == null) return NotFound();

            data.Title = flight.Title;
            data.Genre = flight.Genre;
            data.ReleaseYear = flight.ReleaseYear;

            await _context.SaveChangesAsync();
            return Ok(data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlight(int id)
        {
            var data = await _context.AirBlues.FindAsync(id);
            if (data == null) return NotFound();

            _context.AirBlues.Remove(data);
            await _context.SaveChangesAsync();

            return Ok("Deleted");
        }
    }
}
