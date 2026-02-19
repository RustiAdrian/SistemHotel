using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotelApp.Web.Models;
using HotelApp.web.Data;

namespace HotelApp.web.Controllers
{
    [Authorize]
    public class RezervaresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RezervaresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Rezervares
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Rezervari.Include(r => r.Camera).Include(r => r.Client);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Rezervares/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rezervare = await _context.Rezervari
                .Include(r => r.Camera)
                .Include(r => r.Client)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (rezervare == null)
            {
                return NotFound();
            }

            return View(rezervare);
        }

        // GET: Rezervares/Create
        public IActionResult Create()
        {
            ViewData["CameraID"] = new SelectList(_context.Camere, "ID", "NumarCamera");
            ViewData["ClientID"] = new SelectList(_context.Clienti, "ID", "Email");
            return View();
        }

        // POST: Rezervares/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,DataCheckIn,DataCheckOut,ClientID,CameraID")] Rezervare rezervare)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rezervare);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CameraID"] = new SelectList(_context.Camere, "ID", "NumarCamera", rezervare.CameraID);
            ViewData["ClientID"] = new SelectList(_context.Clienti, "ID", "Email", rezervare.ClientID);
            return View(rezervare);
        }

        // GET: Rezervares/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rezervare = await _context.Rezervari.FindAsync(id);
            if (rezervare == null)
            {
                return NotFound();
            }
            ViewData["CameraID"] = new SelectList(_context.Camere, "ID", "NumarCamera", rezervare.CameraID);
            ViewData["ClientID"] = new SelectList(_context.Clienti, "ID", "Email", rezervare.ClientID);
            return View(rezervare);
        }

        // POST: Rezervares/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,DataCheckIn,DataCheckOut,ClientID,CameraID")] Rezervare rezervare)
        {
            if (id != rezervare.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rezervare);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RezervareExists(rezervare.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CameraID"] = new SelectList(_context.Camere, "ID", "NumarCamera", rezervare.CameraID);
            ViewData["ClientID"] = new SelectList(_context.Clienti, "ID", "Email", rezervare.ClientID);
            return View(rezervare);
        }

        // GET: Rezervares/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rezervare = await _context.Rezervari
                .Include(r => r.Camera)
                .Include(r => r.Client)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (rezervare == null)
            {
                return NotFound();
            }

            return View(rezervare);
        }

        // POST: Rezervares/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rezervare = await _context.Rezervari.FindAsync(id);
            if (rezervare != null)
            {
                _context.Rezervari.Remove(rezervare);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RezervareExists(int id)
        {
            return _context.Rezervari.Any(e => e.ID == id);
        }
    }
}
