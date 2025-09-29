using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AT.Data;
using AT.Models;

namespace AT.Controllers
{
    public class PacoteTuristicoController : Controller
    {
        private readonly TurismoContext _context;

        public PacoteTuristicoController(TurismoContext context)
        {
            _context = context;
        }

        // GET: PacoteTuristico
        public async Task<IActionResult> Index()
        {
            var pacotesAtivos = await _context.PacotesTuristicos
                .Where(p => p.DeletedAt == null)
                .ToListAsync();
            
            return View(pacotesAtivos);
        }

        // GET: PacoteTuristico/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteTuristico = await _context.PacotesTuristicos
                .Where(p => p.DeletedAt == null)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (pacoteTuristico == null)
            {
                return NotFound();
            }

            return View(pacoteTuristico);
        }

        // GET: PacoteTuristico/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Logado") != "Sim")
                return RedirectToAction("Login", "Auth");
            
            return View();
        }

        // POST: PacoteTuristico/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Titulo,DataInicio,CapacidadeMaxima,Preco")] PacoteTuristico pacoteTuristico)
        {
            if (HttpContext.Session.GetString("Logado") != "Sim")
                return RedirectToAction("Login", "Auth");
            
            if (ModelState.IsValid)
            {
                _context.Add(pacoteTuristico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(pacoteTuristico);
        }

        // GET: PacoteTuristico/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("Logado") != "Sim")
                return RedirectToAction("Login", "Auth");
            
            if (id == null)
            {
                return NotFound();
            }

            var pacoteTuristico = await _context.PacotesTuristicos
                .Where(p => p.DeletedAt == null)
                .FirstOrDefaultAsync(p => p.Id == id);
            
            if (pacoteTuristico == null)
            {
                return NotFound();
            }
            return View(pacoteTuristico);
        }

        // POST: PacoteTuristico/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,DataInicio,CapacidadeMaxima,Preco")] PacoteTuristico pacoteTuristico)
        {
            if (HttpContext.Session.GetString("Logado") != "Sim")
                return RedirectToAction("Login", "Auth");
            
            if (id != pacoteTuristico.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pacoteTuristico);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PacoteTuristicoExists(pacoteTuristico.Id))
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
            return View(pacoteTuristico);
        }

        // GET: PacoteTuristico/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("Logado") != "Sim")
                return RedirectToAction("Login", "Auth");
            
            if (id == null)
            {
                return NotFound();
            }

            var pacoteTuristico = await _context.PacotesTuristicos
                .Where(p => p.DeletedAt == null)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (pacoteTuristico == null)
            {
                return NotFound();
            }

            return View(pacoteTuristico);
        }

        // POST: PacoteTuristico/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("Logado") != "Sim")
                return RedirectToAction("Login", "Auth");
            
            var pacoteTuristico = await _context.PacotesTuristicos.FindAsync(id);
            
            if (pacoteTuristico != null)
            {
                pacoteTuristico.DeletedAt = DateTime.Now;
                _context.Update(pacoteTuristico);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PacoteTuristicoExists(int id)
        {
            return _context.PacotesTuristicos
                .Where(p => p.DeletedAt == null)
                .Any(e => e.Id == id);
        }
    }
}