using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using TermProject.Models;

namespace TermProject.Controllers
{
    [Authorize]
    public class SportsActivityPlayersController : Controller
    {
        private readonly WinterContext _context;

        public SportsActivityPlayersController(WinterContext context)
        {
            _context = context;
        }

        // GET: SportsActivityPlayers
        public async Task<IActionResult> Index()
        {
            var winterContext = _context.SportsActivityPlayers.Include(s => s.Player).Include(s => s.SportsActivity);
            return View(await winterContext.ToListAsync());
        }

        // GET: SportsActivityPlayers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivityPlayer = await _context.SportsActivityPlayers
                .Include(s => s.Player)
                .Include(s => s.SportsActivity)
                .FirstOrDefaultAsync(m => m.SportsActivityID == id);
            if (sportsActivityPlayer == null)
            {
                return NotFound();
            }

            return View(sportsActivityPlayer);
        }

        // GET: SportsActivityPlayers/Create
        public IActionResult Create()
        {
            ViewData["PlayerID"] = new SelectList(_context.Players, "Id", "Id");
            ViewData["SportsActivityID"] = new SelectList(_context.SportsActivity, "Id", "SportActivity");
            return View();
        }

        // POST: SportsActivityPlayers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SportsActivityID,PlayerID")] SportsActivityPlayer sportsActivityPlayer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sportsActivityPlayer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PlayerID"] = new SelectList(_context.Players, "Id", "Id", sportsActivityPlayer.PlayerID);
            ViewData["SportsActivityID"] = new SelectList(_context.SportsActivity, "Id", "SportActivity", sportsActivityPlayer.SportsActivityID);
            return View(sportsActivityPlayer);
        }

        // GET: SportsActivityPlayers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivityPlayer = await _context.SportsActivityPlayers.FindAsync(id);
            if (sportsActivityPlayer == null)
            {
                return NotFound();
            }
            ViewData["PlayerID"] = new SelectList(_context.Players, "Id", "Id", sportsActivityPlayer.PlayerID);
            ViewData["SportsActivityID"] = new SelectList(_context.SportsActivity, "Id", "SportActivity", sportsActivityPlayer.SportsActivityID);
            return View(sportsActivityPlayer);
        }

        // POST: SportsActivityPlayers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SportsActivityID,PlayerID")] SportsActivityPlayer sportsActivityPlayer)
        {
            if (id != sportsActivityPlayer.SportsActivityID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sportsActivityPlayer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SportsActivityPlayerExists(sportsActivityPlayer.SportsActivityID))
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
            ViewData["PlayerID"] = new SelectList(_context.Players, "Id", "Id", sportsActivityPlayer.PlayerID);
            ViewData["SportsActivityID"] = new SelectList(_context.SportsActivity, "Id", "SportActivity", sportsActivityPlayer.SportsActivityID);
            return View(sportsActivityPlayer);
        }

        // GET: SportsActivityPlayers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivityPlayer = await _context.SportsActivityPlayers
                .Include(s => s.Player)
                .Include(s => s.SportsActivity)
                .FirstOrDefaultAsync(m => m.SportsActivityID == id);
            if (sportsActivityPlayer == null)
            {
                return NotFound();
            }

            return View(sportsActivityPlayer);
        }

        // POST: SportsActivityPlayers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sportsActivityPlayer = await _context.SportsActivityPlayers.FindAsync(id);
            if (sportsActivityPlayer != null)
            {
                _context.SportsActivityPlayers.Remove(sportsActivityPlayer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SportsActivityPlayerExists(int id)
        {
            return _context.SportsActivityPlayers.Any(e => e.SportsActivityID == id);
        }
    }
}
