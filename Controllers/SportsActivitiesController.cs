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
    public class SportsActivitiesController : Controller
    {
        private readonly WinterContext _context;

        public SportsActivitiesController(WinterContext context)
        {
            _context = context;
        }

        // GET: SportsActivities
        /*
        public async Task<IActionResult> Index()
        {
            return View(await _context.SportsActivity.ToListAsync());
        }

        */
        public async Task< IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;


                var sportsActivities = from e in _context.SportsActivity
                                       select e;

            if (!String.IsNullOrEmpty(searchString))
            {
                sportsActivities = sportsActivities.Where(s => s.SportActivity.Contains(searchString));
            }

            
                    switch (sortOrder)
            {
                case "name_desc":
                    sportsActivities = sportsActivities.OrderByDescending(s => s.SportActivity);
                    break;
                default:
                    sportsActivities = sportsActivities.OrderBy(s => s.SportActivity);
                    break;
            }

            int pageSize = 3;

            return View(await PaginatedList<SportsActivity>.CreateAsync(sportsActivities.AsNoTracking(), pageNumber ?? 1, pageSize) );
        }


        // GET: SportsActivities/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivity = await _context.SportsActivity
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sportsActivity == null)
            {
                return NotFound();
            }

            return View(sportsActivity);
        }

        // GET: SportsActivities/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SportsActivities/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SportActivity,EquipmentType,EquipmentAmount,NumberOfPlayers,NumberOfTeams,Organizations,PracticeTime")] SportsActivity sportsActivity)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sportsActivity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sportsActivity);
        }

        // GET: SportsActivities/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivity = await _context.SportsActivity.FindAsync(id);
            if (sportsActivity == null)
            {
                return NotFound();
            }
            return View(sportsActivity);
        }

        // POST: SportsActivities/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SportActivity,EquipmentType,EquipmentAmount,NumberOfPlayers,NumberOfTeams,Organizations,PracticeTime")] SportsActivity sportsActivity)
        {
            if (id != sportsActivity.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sportsActivity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SportsActivityExists(sportsActivity.Id))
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
            return View(sportsActivity);
        }

        // GET: SportsActivities/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivity = await _context.SportsActivity
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sportsActivity == null)
            {
                return NotFound();
            }

            return View(sportsActivity);
        }

        // POST: SportsActivities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sportsActivity = await _context.SportsActivity.FindAsync(id);
            if (sportsActivity != null)
            {
                _context.SportsActivity.Remove(sportsActivity);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SportsActivityExists(int id)
        {
            return _context.SportsActivity.Any(e => e.Id == id);
        }
    }
}
