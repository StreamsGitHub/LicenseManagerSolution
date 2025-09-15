using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace StreamLicenseManager.Models.ViewModels
{
    public class StreamsLicenseRecordViewModel
    {
        public int Id { get; set; }

    
        public int ProductId { get; set; }
        [ValidateNever]
        public string productName { get; set; }


        public int CustomerId { get; set; }
        [ValidateNever]
        public string CustomerName { get; set; }

        public string Description { get; set; }




        // License Information
       
        public DateTime LicenseExpirationDate { get; set; }
      
        public DateTime LicenseCreationDate { get; set; }

        [ValidateNever]
        public string LicenseKey { get; set; }


        // Admin - User -  Participant
     
        public int NumberOfAdmins { get; set; }

 
        public int NumberOfUsers { get; set; }

 
        public int NumberOfParticipants { get; set; }


        //Key Information
      
        [Display(Name = "Private Key Name")]
        [ValidateNever]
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

       
        [Display(Name = "License Version")]
        [ValidateNever]
        public string LicenseVersion { get; set; }
       
        [Display(Name = "License Status")]
        [ValidateNever]
        public string LicenseStatus { get; set; }
        //License Type
        public licensetype licensetype { get; set; }

        [Required]
        

        public int NumberQutaYears { get; set; } = 0;

    }
}
