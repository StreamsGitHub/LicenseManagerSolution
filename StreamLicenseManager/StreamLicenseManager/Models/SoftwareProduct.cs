using System.ComponentModel.DataAnnotations;

namespace StreamLicenseManager.Models
{
    public class SoftwareProduct
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Required]
        public string Version { get; set; }

        [Required]
        [Display(Name = "Product Type")]
        public string ProductType { get; set; }
        public ICollection<StreamsLicense> Licenses { get; set; } = new List<StreamsLicense>();
    }
}
