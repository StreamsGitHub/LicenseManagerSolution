using System.ComponentModel.DataAnnotations;

namespace StreamLicenseManager.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; }

        [Required]
        [Display(Name = "Contact Name")]
        public string ContactName { get; set; }

        [Required]
        [Phone]
        public string Mobile { get; set; }

        [Required]
        [EmailAddress]
        public string Mail { get; set; }

        [Display(Name = "Sales Person")]
        public string SalesPerson { get; set; }

        public ICollection<StreamsLicense> Licenses { get; set; } = new List<StreamsLicense>();
    }
}
