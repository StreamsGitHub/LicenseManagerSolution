using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StreamLicenseManager.Models
{
    public enum licensetype
    {
        OnPrime=0,
        Cloud=1,
        Subscription=2,
        Quta=3
    }
    public class StreamsLicenseRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("SoftwareProduct")]
        [Display(Name = "Product Name")]
        [Range(1, int.MaxValue, ErrorMessage = "Select Product ")]
        public int ProductId { get; set; }
        [ValidateNever]
        public SoftwareProduct SoftwareProduct { get; set; }


        [Required]
        [ForeignKey("Customer")]
        [Display(Name = "Customer Name")]
        [Range(1, int.MaxValue, ErrorMessage = "Select Customer  ")]
        public int CustomerId { get; set; }
        [ValidateNever]
        public Customer Customer { get; set; }

        public string Description { get; set; }




        // License Information
        [Required]
        [Display(Name = " Expiration Date")]
        public DateTime LicenseExpirationDate { get; set; }
        [Required]
        [Display(Name = " Creation Date")]
        public DateTime LicenseCreationDate { get; set; }
        [ValidateNever]
        [Required]
        [Display(Name = "License Key")]
        public string LicenseKey { get; set; }


        // Admin - User -  Participant
        [Required]
        [Range(1, 10, ErrorMessage = "Value for Admin must be between 1 and 10.")]

        [Display(Name = "Number Of Admins")]
        public int NumberOfAdmins { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Value for User must be between 1 and 100.")]
        [Display(Name = "Number Of Users")]
        public int NumberOfUsers { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Value for Participants must be between 1 and 1000.")]
        [Display(Name = "Number Of Participants")]
        public int NumberOfParticipants { get; set; }


        //Key Information
        [ValidateNever]
        [Display(Name = "Private Key Name")]
        public string PrivateKeyName { get; set; }
        [Display(Name = "Private Key  Path")]
        [ValidateNever]
        public string PrivateKeyPath { get; set; }


        [Display(Name = "Public Key Name")]
        [ValidateNever]
        public string PublicKeyName { get; set; }
        [Display(Name = "Public Key Path")]
        [ValidateNever]
        public string PublicKeyPath { get; set; }


        // License File Information
        [Display(Name = "License File")]
        [ValidateNever]
        public string LicenseFile { get; set; }
        [Display(Name = "License File Path")]
        [ValidateNever]
        public string LicenseFilePath { get; set; }

        [ValidateNever]
        [Display(Name = "License Version")]

        public string LicenseVersion { get; set; }
        [ValidateNever]
        [Display(Name = "License Status")]

        public string LicenseStatus { get; set; }
        //License Type
        public licensetype licensetype { get; set; }

        [Required]
        [Range(0, 3, ErrorMessage = "Stock quantity must be between {1} and {2}.")]

        public int NumberOfYears { get; set; }=0;

        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be between {1} and {2}.")]

        public int NumberOfQuote { get; set; } =0;






    }

}
