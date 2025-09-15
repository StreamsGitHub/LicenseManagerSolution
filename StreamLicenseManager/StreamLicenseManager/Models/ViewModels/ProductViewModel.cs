
namespace StreamLicenseManager.Models.ViewModels
{
    public class ProductViewModel
    {
        public SoftwareProduct Product { get; set; }

        public List<StreamsLicense> Licenses { get; set; } = new List<StreamsLicense>();
    }
}
