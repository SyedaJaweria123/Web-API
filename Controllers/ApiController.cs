using Microsoft.AspNetCore.Mvc;
using Web_Api.Models;

namespace Web_Api.Controllers
{
    public class ApiController : Controller
    {
        private readonly AppDbContext _context;

        public ApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(Movie mov)
        {
            _context.Movies.Add(mov);
            await _context.SaveChangesAsync();
            return Ok(mov);
        }

    }
}
