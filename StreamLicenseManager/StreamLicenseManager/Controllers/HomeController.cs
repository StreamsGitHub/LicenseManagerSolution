using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StreamLicenseManager.Models;
using StreamLicenseManager.Models.ViewModels;
using StreamLicenseManager.Services;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;

namespace StreamLicenseManager.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ILicenseGeneration _licenseGeneration;

        public HomeController(ILogger<HomeController> logger ,ILicenseGeneration licenseGeneration)
        {
            _logger = logger;
            _licenseGeneration = licenseGeneration;
        }

        //public IActionResult License()
        //{
        //    var licenseText = System.IO.File.ReadAllText("license.lic");
        //    var json = JsonSerializer.Deserialize<Dictionary<string, string>>(licenseText);
        //    var encrypted = json["LicenseData"];
        //    var license = EncryptionHelper.Decrypt<LicenseInfo>(encrypted);
        //    return View(license);
        //}
        public async Task<IActionResult> Index()
        {
            DashboardViewModel ViewModel = new DashboardViewModel();

            ViewModel.streamsLicenseRecord =await _licenseGeneration.GetAllLicensesAsync();



            return View(ViewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
