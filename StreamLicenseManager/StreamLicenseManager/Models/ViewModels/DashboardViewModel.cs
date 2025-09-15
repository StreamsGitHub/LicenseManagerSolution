using System.ComponentModel.DataAnnotations;

namespace StreamLicenseManager.Models.ViewModels
{
    public class DashboardViewModel
    {
        public IEnumerable<StreamsLicenseRecord> streamsLicenseRecord { get; set; }

        [Display(Name = "Activated Customers ")]
        public int ActivatedCustomers { get; set; }

        [Display(Name = "Activated Licenses ")]
        public int ActivatedLicenses { get; set; }

        [Display(Name = "Expired Licenses ")]
        public int ExpiredLicenses { get; set; }


    }
}
