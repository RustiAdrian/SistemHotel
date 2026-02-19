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
    public class ApiCamereController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ApiCamereController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ApiCamere
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Camera>>> GetCamere()
        {
            return await _context.Camere.ToListAsync();
        }

        // GET: api/ApiCamere/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Camera>> GetCamera(int id)
        {
            var camera = await _context.Camere.FindAsync(id);

            if (camera == null)
            {
                return NotFound();
            }

            return camera;
        }

        // PUT: api/ApiCamere/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCamera(int id, Camera camera)
        {
            if (id != camera.ID)
            {
                return BadRequest();
            }

            _context.Entry(camera).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CameraExists(id))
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

        // POST: api/ApiCamere
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Camera>> PostCamera(Camera camera)
        {
            _context.Camere.Add(camera);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCamera", new { id = camera.ID }, camera);
        }

        // DELETE: api/ApiCamere/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCamera(int id)
        {
            var camera = await _context.Camere.FindAsync(id);
            if (camera == null)
            {
                return NotFound();
            }

            _context.Camere.Remove(camera);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CameraExists(int id)
        {
            return _context.Camere.Any(e => e.ID == id);
        }
    }
}
