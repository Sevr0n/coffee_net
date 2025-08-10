using coffee_net.Data;
using coffee_net.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace coffee_net.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoffeesController : ControllerBase
    {
        private readonly CoffeeContext _context;

        public CoffeesController(CoffeeContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Coffee>>> GetAll()
        {
            return await _context.Coffees.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Coffee>> GetById(long id)
        {
            var coffee = await _context.Coffees.FindAsync(id);
            if (coffee == null)
                return NotFound();

            return coffee;
        }

        [HttpGet("search")]
        public async Task<ActionResult<Coffee>> GetByName([FromQuery] string name)
        {
            var coffee = await _context.Coffees
                .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());

            if (coffee == null)
                return NotFound();

            return coffee;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCoffee(Coffee coffee)
        {
            if (await _context.Coffees.AnyAsync(c => c.Id == coffee.Id))
            {
                return Conflict($"Coffee with ID {coffee.Id} already exists.");
            }

            _context.Coffees.Add(coffee);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = coffee.Id }, coffee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCoffee(long id, Coffee coffee)
        {
            if (id != coffee.Id)
            {
                return BadRequest("ID mismatch");
            }

            var existingCoffee = await _context.Coffees.FindAsync(id);
            if (existingCoffee == null)
            {
                _context.Coffees.Add(coffee);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = coffee.Id }, coffee);
            }

            existingCoffee.Name = coffee.Name;
            await _context.SaveChangesAsync();
            return Ok("Updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoffee(long id)
        {
            var coffee = await _context.Coffees.FindAsync(id);
            if (coffee == null)
                return NotFound("Not found");

            _context.Coffees.Remove(coffee);
            await _context.SaveChangesAsync();
            return Ok("Deleted");
        }
    }
}
