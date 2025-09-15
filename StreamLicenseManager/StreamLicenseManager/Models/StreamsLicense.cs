using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StreamLicenseManager.Models
{
    public class StreamsLicense
    {
        public int Id { get; set; }

        [Display(Name = "Streams License Record ")]
        public int StreamsLicenseRecordId { get; set; }

        [Required]
        [ForeignKey("SoftwareProduct")]
        [Display(Name = "Product Name")]

        public int ProductId { get; set; }
        public SoftwareProduct SoftwareProduct { get; set; }


        [Required]
        [ForeignKey("Customer")]
        [Display(Name = "Customer Name")]

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        // License Information
        [Required]
        [Display(Name = "License Key")]
        public string LicenseKey { get; set; }
        [Required]
        [Display(Name = "License Version")]
        public string LicenseVersion { get; set; }
        [Required]
        [Display(Name = "License Status")]
        public string LicenseStatus { get; set; }


        // File Information
        [Required]
        [Display(Name = "License File ")]
        public string LicenseFile { get; set; }

        [Required]
        [Display(Name = "License File Path")]
        public string LicenseFilePath { get; set; }
        [Required]
        [Display(Name = "License File Size")]
        public long LicenseFileSize { get; set; }

        public string MachineId { get; set; }


    }
}
