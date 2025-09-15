using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using NuGet.Common;
using StreamLicenseManager.Data;
using StreamLicenseManager.Models;
using StreamLicenseManager.Models.ViewModels;
using StreamLicenseManager.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace StreamLicenseManager.Controllers
{
    [Authorize]
    public class LicensesController : Controller
    {
       private readonly ApplicationDbContext _context;
        private readonly ILicenseGeneration _license;
        private readonly IProductService _product;
        private readonly ICustomerService _customer;


        public LicensesController(ApplicationDbContext context, ILicenseGeneration license , IProductService product, ICustomerService customer)
        {
            _context = context;
            _license = license;
            _product = product;
            _customer = customer;
        }

        // GET: Licenses
        public async Task<IActionResult> Index()
        {
            var licenses = _license.GetAllLicensesAsync();
            return View(await licenses);
        }

        // GET: Licenses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var streamsLicense = await _license.GetLicensesKesAsync(id.Value);

            
            ViewData["id"] = id;
            return View(streamsLicense);
        }

        // GET: Licenses/Create
        public IActionResult Create()
        {
            var products = _context.SoftwareProduct
                         .Select(s => new
                         {
                             Id = s.Id,
                             ProductName = string.Format("{0} - Version {1}", s.ProductName, s.Version)
                         })
                         .ToList();

           // ViewBag.StandID = new SelectList(stands, "StandID", "Description")
            ViewData["CustomerId"] = new SelectList(_context.Customer, "Id", "CompanyName");
            ViewData["ProductId"] = new SelectList(products, "Id", "ProductName");
            ViewBag.LicenseTypes = Enum.GetValues(typeof(licensetype)).Cast<licensetype>().Select(e => new { Id = (int)e, Name = e.ToString() });
            return View();
        }

        // POST: Licenses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Bind("Id,ProductId,CustomerId,Description,LicenseExpirationDate,LicenseCreationDate,NumberOfAdmins,NumberOfUsers,NumberOfParticipants,licensetype")]
        public async Task<IActionResult> Create( StreamsLicenseRecordViewModel streamsLicenserecord)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.LicenseTypes = Enum.GetValues(typeof(licensetype)).Cast<licensetype>().Select(e => new { Id = (int)e, Name = e.ToString() });

                ViewData["CustomerId"] = new SelectList(_context.Customer, "Id", "CompanyName", streamsLicenserecord.CustomerId);
                ViewData["ProductId"] = new SelectList(_context.SoftwareProduct, "Id", "ProductName", streamsLicenserecord.ProductId);

                return View(streamsLicenserecord);
            }

            //var product = await _product.GetByIdAsync(streamsLicenserecord.ProductId);
            //var customer = await _customer.GetByIdAsync(streamsLicenserecord.CustomerId);


            await _license.GenerateLicenseAsync(streamsLicenserecord);
             


           

                // var createLicenseAsync = await _license.CreateLicenseAsync(streamsLicenserecord, product);

                return RedirectToAction(nameof(Index));
            
            //ViewData["CustomerId"] = new SelectList(_context.Customer, "Id", "CompanyName", streamsLicenserecord.CustomerId);
            //ViewData["ProductId"] = new SelectList(_context.SoftwareProduct, "Id", "ProductName", streamsLicenserecord.ProductId);
            //return View(streamsLicenserecord);
        }


        public async Task<IActionResult> GenerateLicense(int id)
        {
            var streamsLicense = await _context.StreamsLicense.FindAsync(id);

            string generateLicenseAsync = streamsLicense.LicenseFile;

            if (System.IO.File.Exists(generateLicenseAsync))
            {
                return File(System.IO.File.OpenRead(generateLicenseAsync), "application/octet-stream", Path.GetFileName(streamsLicense.LicenseKey + ".lic"));
            }
            return RedirectToAction(nameof(Index));
        }



        // GET: Licenses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var streamsLicense = await _context.StreamsLicense.FindAsync(id);
            if (streamsLicense == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customer, "Id", "CompanyName", streamsLicense.CustomerId);
            var products = _context.SoftwareProduct
                         .Select(s => new
                         {
                             Id = s.Id,
                             ProductName = string.Format("{0} - Version {1}", s.ProductName, s.Version)
                         })
                         .ToList();
            ViewData["ProductId"] = new SelectList(products, "Id", "ProductName", streamsLicense.ProductId);
            return View(streamsLicense);
        }

        // POST: Licenses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,CustomerId,LicenseKey,LicenseFile")] StreamsLicense streamsLicense)
        {
            if (id != streamsLicense.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(streamsLicense);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StreamsLicenseExists(streamsLicense.Id))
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
            ViewData["CustomerId"] = new SelectList(_context.Customer, "Id", "CompanyName", streamsLicense.CustomerId);
            ViewData["ProductId"] = new SelectList(_context.SoftwareProduct, "Id", "ProductName", streamsLicense.ProductId);
            return View(streamsLicense);
        }

        // GET: Licenses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var streamsLicense = await _context.StreamsLicense
                .Include(s => s.Customer)
                .Include(s => s.SoftwareProduct)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (streamsLicense == null)
            {
                return NotFound();
            }

            return View(streamsLicense);
        }

        // POST: Licenses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var streamsLicense = await _context.StreamsLicense.FindAsync(id);
            if (streamsLicense != null)
            {
                _context.StreamsLicense.Remove(streamsLicense);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StreamsLicenseExists(int id)
        {
            return _context.StreamsLicense.Any(e => e.Id == id);
        }
    }
}
