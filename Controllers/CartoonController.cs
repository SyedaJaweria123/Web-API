using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Web_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartoonController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartoonController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/cartoon
        [HttpPost]
        public async Task<ActionResult<Cartoon>> AddCartoon(Cartoon cartoon)
        {
            if (cartoon == null)
                return BadRequest("Invalid data");

            await _context.Cartoons.AddAsync(cartoon);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCartoon), new { id = cartoon.Id }, cartoon);
        }

        // GET: api/cartoon
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cartoon>>> GetCartoons()
        {
            var cartoons = await _context.Cartoons.ToListAsync();
            return Ok(cartoons);
        }

        // GET: api/cartoon/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cartoon>> GetCartoon(int id)
        {
            var cartoon = await _context.Cartoons.FindAsync(id);

            if (cartoon == null)
                return NotFound($"Cartoon with ID {id} not found");

            return Ok(cartoon);
        }

        // PUT: api/cartoon/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCartoon(int id, Cartoon cartoon)
        {
            if (id != cartoon.Id)
                return BadRequest("ID mismatch");

            var existingCartoon = await _context.Cartoons.FindAsync(id);

            if (existingCartoon == null)
                return NotFound();

            // Safe update
            existingCartoon.Title = cartoon.Title;
            existingCartoon.Genre = cartoon.Genre;
            existingCartoon.ReleaseYear = cartoon.ReleaseYear;

            await _context.SaveChangesAsync();

            return Ok(existingCartoon);
        }

        // DELETE: api/cartoon/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCartoon(int id)
        {
            var cartoon = await _context.Cartoons.FindAsync(id);

            if (cartoon == null)
                return NotFound();

            _context.Cartoons.Remove(cartoon);
            await _context.SaveChangesAsync();

            return Ok("Cartoon deleted successfully");
        }
    }
}
