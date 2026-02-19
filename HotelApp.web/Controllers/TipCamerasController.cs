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
    public class TipCamerasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TipCamerasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TipCameras
        public async Task<IActionResult> Index()
        {
            return View(await _context.TipuriCamere.ToListAsync());
        }

        // GET: TipCameras/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipCamera = await _context.TipuriCamere
                .FirstOrDefaultAsync(m => m.ID == id);
            if (tipCamera == null)
            {
                return NotFound();
            }

            return View(tipCamera);
        }

        // GET: TipCameras/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipCameras/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Denumire,PretPeNoapte")] TipCamera tipCamera)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tipCamera);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tipCamera);
        }

        // GET: TipCameras/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipCamera = await _context.TipuriCamere.FindAsync(id);
            if (tipCamera == null)
            {
                return NotFound();
            }
            return View(tipCamera);
        }

        // POST: TipCameras/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Denumire,PretPeNoapte")] TipCamera tipCamera)
        {
            if (id != tipCamera.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipCamera);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipCameraExists(tipCamera.ID))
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
            return View(tipCamera);
        }

        // GET: TipCameras/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipCamera = await _context.TipuriCamere
                .FirstOrDefaultAsync(m => m.ID == id);
            if (tipCamera == null)
            {
                return NotFound();
            }

            return View(tipCamera);
        }

        // POST: TipCameras/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipCamera = await _context.TipuriCamere.FindAsync(id);
            if (tipCamera != null)
            {
                _context.TipuriCamere.Remove(tipCamera);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TipCameraExists(int id)
        {
            return _context.TipuriCamere.Any(e => e.ID == id);
        }
    }
}
