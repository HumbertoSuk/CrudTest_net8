using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CrudTest.Data;
using CrudTest.Models;

namespace CrudTest.Controllers
{
    public class OrdenItemsController : Controller
    {
        private readonly AppDBContext _context;

        public OrdenItemsController(AppDBContext context)
        {
            _context = context;
        }

        // GET: OrdenItems
        public async Task<IActionResult> Index()
        {
            var appDBContext = _context.OrdenItems.Include(o => o.Orden).Include(o => o.Producto);
            return View(await appDBContext.ToListAsync());
        }

        // GET: OrdenItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordenItem = await _context.OrdenItems
                .Include(o => o.Orden)
                .Include(o => o.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordenItem == null)
            {
                return NotFound();
            }

            return View(ordenItem);
        }

        // GET: OrdenItems/Create
        public IActionResult Create()
        {
            ViewData["OrdenId"] = new SelectList(_context.Ordenes, "Id", "NombreCliente");
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre");
            return View();
        }

        // POST: OrdenItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,OrdenId,ProductoId,Cantidad,PrecioUnitario")] OrdenItem ordenItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ordenItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["OrdenId"] = new SelectList(_context.Ordenes, "Id", "NombreCliente", ordenItem.OrdenId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", ordenItem.ProductoId);
            return View(ordenItem);
        }

        // GET: OrdenItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordenItem = await _context.OrdenItems.FindAsync(id);
            if (ordenItem == null)
            {
                return NotFound();
            }
            ViewData["OrdenId"] = new SelectList(_context.Ordenes, "Id", "NombreCliente", ordenItem.OrdenId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", ordenItem.ProductoId);
            return View(ordenItem);
        }

        // POST: OrdenItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,OrdenId,ProductoId,Cantidad,PrecioUnitario")] OrdenItem ordenItem)
        {
            if (id != ordenItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ordenItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrdenItemExists(ordenItem.Id))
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
            ViewData["OrdenId"] = new SelectList(_context.Ordenes, "Id", "NombreCliente", ordenItem.OrdenId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", ordenItem.ProductoId);
            return View(ordenItem);
        }

        // GET: OrdenItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordenItem = await _context.OrdenItems
                .Include(o => o.Orden)
                .Include(o => o.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordenItem == null)
            {
                return NotFound();
            }

            return View(ordenItem);
        }

        // POST: OrdenItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ordenItem = await _context.OrdenItems.FindAsync(id);
            if (ordenItem != null)
            {
                _context.OrdenItems.Remove(ordenItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrdenItemExists(int id)
        {
            return _context.OrdenItems.Any(e => e.Id == id);
        }
    }
}
