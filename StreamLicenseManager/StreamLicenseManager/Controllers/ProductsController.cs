using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StreamLicenseManager.Data;
using StreamLicenseManager.Models;
using StreamLicenseManager.Models.ViewModels;
using StreamLicenseManager.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StreamLicenseManager.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly IProductService _context;
        private readonly ILicenseGeneration _licenseGeneration;

        public ProductsController(IProductService context, ILicenseGeneration licenseGeneration)
        {
            _context = context;
            _licenseGeneration = licenseGeneration;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            return View(await _context.GetAllAsync());
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var Product = await _context.GetByIdAsync(id.Value);
            var Licenses = await _licenseGeneration.GetProductLicensesAsync(id.Value);
            ProductViewModel model = new ProductViewModel
            {
                Product = Product,
                Licenses = Licenses.ToList()

            };

            return View(model);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductName,Version,ProductType")] SoftwareProduct softwareProduct)
        {
            if (ModelState.IsValid)
            {
                _context.AddAsync(softwareProduct);
                return RedirectToAction(nameof(Index));
            }
            return View(softwareProduct);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var softwareProduct = await _context.GetByIdAsync(id.Value);
            if (softwareProduct == null)
            {
                return NotFound();
            }
            return View(softwareProduct);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductName,Version,ProductType")] SoftwareProduct softwareProduct)
        {
            if (id != softwareProduct.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.UpdateAsync(softwareProduct);
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(softwareProduct);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var softwareProduct = await _context.GetByIdAsync(id.Value);
            if (softwareProduct == null)
            {
                return NotFound();
            }

            return View(softwareProduct);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var softwareProduct = await _context.GetByIdAsync(id);
            if (softwareProduct != null)
            {
                _context.DeleteAsync(softwareProduct);
            }

            return RedirectToAction(nameof(Index));
        }


    }
}
