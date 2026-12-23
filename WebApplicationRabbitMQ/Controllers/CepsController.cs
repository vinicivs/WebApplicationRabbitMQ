using WebApplicationRabbitMQ.Data;
using WebApplicationRabbitMQ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationRabbitMQ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CepsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CepsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ceps
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cep>>> GetCeps()
        {
            return await _context.Cep.ToListAsync();
        }

        // GET: api/ceps/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cep>> GetCep(int id)
        {
            var cep = await _context.Cep.FindAsync(id);
            if (cep == null) return NotFound();
            return cep;
        }

        // POST: api/ceps
        [HttpPost]
        public async Task<ActionResult<Cep>> PostCep(Cep cep)
        {
            _context.Cep.Add(cep);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCep), new { id = cep.Id }, cep);
        }

        // PUT: api/ceps/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCep(int id, Cep cep)
        {
            if (id != cep.Id) return BadRequest();

            _context.Entry(cep).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CepExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // DELETE: api/ceps/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCep(int id)
        {
            var cep = await _context.Cep.FindAsync(id);
            if (cep == null) return NotFound();

            _context.Cep.Remove(cep);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CepExists(int id)
        {
            return _context.Cep.Any(e => e.Id == id);
        }
    }
}
