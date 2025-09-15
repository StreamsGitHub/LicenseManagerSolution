using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting.Internal;
using StreamLicenseManager.Data;
using StreamLicenseManager.Models;
using StreamLicenseManager.Models.ViewModels;
using StreamLicenseManager.Services;
using System.Security.Principal;



namespace StreamLicenseManager.Controllers
{
    [Authorize]
    public class CustomersController : Controller
    {
        private readonly ICustomerService _context;
        private readonly ILicenseGeneration _licenseGeneration;
        public CustomersController(ICustomerService customerService, ILicenseGeneration licenseGeneration)
        {
            _context = customerService;
            _licenseGeneration = licenseGeneration;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            return View(await _context.GetAllAsync());
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var customer = await _context.GetByIdAsync(id.Value);
            var Licenses = await _licenseGeneration.GetCustomertLicensesAsync(id.Value);
            CustomerViewModel model = new CustomerViewModel
            {
                customer = customer,
                Licenses = Licenses.ToList(),

            };


            return View(model);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CompanyName,ContactName,Mobile,Mail,SalesPerson")] Customer customer)
        {
         
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            try
            {
                await _context.AddAsync(customer);
               

               
                string folderRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "CustomerFiles");
                string customerFolder = Path.Combine(folderRoot, customer.Id.ToString());

                if (!Directory.Exists(customerFolder))
                {
                    Directory.CreateDirectory(customerFolder);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
           
                ModelState.AddModelError("", "error: " + ex.Message);
                return View(customer);
            }
        }


        

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.GetByIdAsync(id.Value);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CompanyName,ContactName,Mobile,Mail,SalesPerson")] Customer customer)
        {
            if (id != customer.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var update = _context.UpdateAsync(customer);
                   
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.GetByIdAsync(id.Value);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.GetByIdAsync(id);
            if (customer != null)
            {
                _context.DeleteAsync(customer);
                
            }

            return RedirectToAction(nameof(Index));
        }


    }
}
