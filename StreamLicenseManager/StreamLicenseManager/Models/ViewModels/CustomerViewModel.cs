namespace StreamLicenseManager.Models.ViewModels
{
    public class CustomerViewModel
    {
        public Customer customer { get; set; }
        public List<StreamsLicense> Licenses { get; set; } = new List<StreamsLicense>();

    }
}
