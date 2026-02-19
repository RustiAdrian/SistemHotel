using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelApp.Web.Models;
using HotelApp.web.Data;

namespace HotelApp.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiRezervariController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ApiRezervariController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ApiRezervari
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rezervare>>> GetRezervari()
        {
            return await _context.Rezervari.ToListAsync();
        }

        // GET: api/ApiRezervari/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Rezervare>> GetRezervare(int id)
        {
            var rezervare = await _context.Rezervari.FindAsync(id);

            if (rezervare == null)
            {
                return NotFound();
            }

            return rezervare;
        }

        // PUT: api/ApiRezervari/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRezervare(int id, Rezervare rezervare)
        {
            if (id != rezervare.ID)
            {
                return BadRequest();
            }

            _context.Entry(rezervare).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RezervareExists(id))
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

        // POST: api/ApiRezervari
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Rezervare>> PostRezervare(Rezervare rezervare)
        {
            _context.Rezervari.Add(rezervare);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRezervare", new { id = rezervare.ID }, rezervare);
        }

        // DELETE: api/ApiRezervari/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRezervare(int id)
        {
            var rezervare = await _context.Rezervari.FindAsync(id);
            if (rezervare == null)
            {
                return NotFound();
            }

            _context.Rezervari.Remove(rezervare);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RezervareExists(int id)
        {
            return _context.Rezervari.Any(e => e.ID == id);
        }
    }
}
