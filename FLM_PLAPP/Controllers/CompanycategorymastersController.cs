using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FLM_PLAPP.Models;

namespace FLM_PLAPP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanycategorymastersController : ControllerBase
    {
        private readonly PlappContext _context;

        public CompanycategorymastersController(PlappContext context)
        {
            _context = context;
        }

        // GET: api/Companycategorymasters
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Companycategorymaster>>> GetCompanycategorymasters()
        {
            return await _context.Companycategorymasters.ToListAsync();
        }

        // GET: api/Companycategorymasters/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Companycategorymaster>> GetCompanycategorymaster(int id)
        {
            var companycategorymaster = await _context.Companycategorymasters.FindAsync(id);

            if (companycategorymaster == null)
            {
                return NotFound();
            }

            return companycategorymaster;
        }

        // PUT: api/Companycategorymasters/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCompanycategorymaster(int id, Companycategorymaster companycategorymaster)
        {
            if (id != companycategorymaster.Id)
            {
                return BadRequest();
            }

            _context.Entry(companycategorymaster).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CompanycategorymasterExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Companycategorymasters
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Companycategorymaster>> PostCompanycategorymaster(Companycategorymaster companycategorymaster)
        {
            _context.Companycategorymasters.Add(companycategorymaster);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCompanycategorymaster", new { id = companycategorymaster.Id }, companycategorymaster);
        }

        // DELETE: api/Companycategorymasters/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompanycategorymaster(int id)
        {
            var companycategorymaster = await _context.Companycategorymasters.FindAsync(id);
            if (companycategorymaster == null)
            {
                return NotFound();
            }

            _context.Companycategorymasters.Remove(companycategorymaster);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CompanycategorymasterExists(int id)
        {
            return _context.Companycategorymasters.Any(e => e.Id == id);
        }
    }
}
