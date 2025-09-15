
using Microsoft.EntityFrameworkCore;
using StreamLicenseManager.Data;
using StreamLicenseManager.Models;
using StreamLicenseManager.Models.ViewModels;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace StreamLicenseManager.Services
{
    public class LicenseGeneration : ILicenseGeneration
    {
        private readonly ApplicationDbContext _context;


        public LicenseGeneration(ApplicationDbContext context)
        {
            _context = context;
        }
        public Task DeleteLicenseAsync(int licenseId)
        {
            throw new NotImplementedException();
        }

        public Task<RSAKeyViewModel> RSAKeyGenerator(int id)
        {
            var rsa = RSA.Create(2048);
            var privateKey = rsa.ToXmlString(true);
            var publicKey = rsa.ToXmlString(false);
            DateTime currentDate = DateTime.Now;
            string currentDateString = currentDate.ToString("yyyyMMdd-" + id.ToString());
            string folderRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "CustomerFiles");
            folderRoot += "/" + id.ToString();

            string rsa_private = folderRoot + "/rsa_private-" + currentDateString + ".xml";
            string rsa_public = folderRoot + "/rsa_public" + currentDateString + ".xml";



            var directory = Path.GetDirectoryName(folderRoot);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(rsa_private, privateKey);
            File.WriteAllText(rsa_public, publicKey);

            RSAKeyViewModel rSAKeyViewModel = new RSAKeyViewModel()
            {
                RASPrivate = rsa_private,
                RASPublic = rsa_public,
            };

            return Task.FromResult(rSAKeyViewModel);

        }

        public async Task<string> GenerateLicenseAsync(StreamsLicenseRecordViewModel streamsLicenseRecord) //, int NumberOfUsers
        {
            var customer = await _context.Customer.FirstOrDefaultAsync(c => c.Id == streamsLicenseRecord.CustomerId);
            if (customer == null)
            {
                throw new InvalidOperationException($"Customer with ID {streamsLicenseRecord.CustomerId} not found.");
            }
            var product = await _context.SoftwareProduct.FindAsync(streamsLicenseRecord.ProductId);
            if (product == null)
            {
                throw new InvalidOperationException($"Product with ID {streamsLicenseRecord.ProductId} not found.");
            }
            // Add Record to the database

            var streamlicencerecordnew = new StreamsLicenseRecord
            {
                ProductId = product.Id,
                CustomerId = customer.Id,
                LicenseFile = "-",
                LicenseFilePath = "-",

                PrivateKeyName = "-",
                PrivateKeyPath = "-",
                PublicKeyName = "-",
                PublicKeyPath = "-",


                LicenseVersion = product.Version,
                LicenseKey = Guid.NewGuid().ToString(),
                LicenseStatus = "padding",
                Description = streamsLicenseRecord.Description,
                LicenseCreationDate = DateTime.Now,

                licensetype = streamsLicenseRecord.licensetype, // Assuming this is an enum
                NumberOfUsers = streamsLicenseRecord.NumberOfUsers,
                NumberOfAdmins = streamsLicenseRecord.NumberOfAdmins, // Assuming at least one admin
                NumberOfParticipants = streamsLicenseRecord.NumberOfParticipants, // Assuming no participants for now



            };
            _context.StreamsLicenseRecord.Add(streamlicencerecordnew);
            await _context.SaveChangesAsync();
            if (Enum.TryParse<licensetype>(streamsLicenseRecord.licensetype.ToString(), true, out var parsedType))
            {
                if (parsedType == licensetype.Quta)
                {
                    streamlicencerecordnew.NumberOfQuote = streamsLicenseRecord.NumberQutaYears;
                    streamlicencerecordnew.NumberOfYears = 0;
                }
            }
            else
            {
                streamlicencerecordnew.NumberOfYears = streamsLicenseRecord.NumberQutaYears;
                streamlicencerecordnew.NumberOfQuote = 0;
                streamlicencerecordnew.LicenseExpirationDate = streamlicencerecordnew.LicenseCreationDate.AddYears(streamsLicenseRecord.NumberQutaYears);
            }
            _context.StreamsLicenseRecord.Update(streamlicencerecordnew);
            await _context.SaveChangesAsync();

            // Generate KAS Key ( Praivet and Public Key )
            /*
             RSAKeyGenerator 
                * This method generates a pair of RSA keys (private and public) for the license.
             */
            //var rSAKeyViewModel = await RSAKeyGenerator(streamsLicenseRecord.CustomerId);


            //for (int i = 0; i < NumberOfUsers; i++)
            //{

            //var license = new LicenseInfo
            //{
            //    LicensedTo = customer.CompanyName,
            //    ExpiryDate = expirationDate,
            //    MachineId = Environment.MachineName,
            //    ContactName = customer.ContactName,
            //    CustomerId = customer.Id,
            //    ProductId = product.Id,
            //    ProductName = product.ProductName,
            //    NumberOfUsers = i + 1,
            //    ProductType = product.ProductType,
            //    Version = product.Version,
            //    Description = Description

            //};
            // Create License Key
            /*
             CreateLicenseAsync
                * This method creates a license file based on the provided StreamsLicenseRecord and SoftwareProduct.
                * It generates a license key, encrypts the license data, and saves it to a file.
                * 
             */

            RSAKeyViewModel rSAKeyViewModel = await RSAKeyGenerator(streamlicencerecordnew.CustomerId);
            //streamsLicenseRecord.PrivateKeyPath = rSAKeyViewModel.RASPrivate;
            //streamsLicenseRecord.PublicKeyPath = rSAKeyViewModel.RASPublic;
            var license = new LicenseInfo
            {

                LicenseCreationDate = DateTime.Now,
                LicenseExpirationDate = DateTime.Now.AddYears(1),
                MachineId = Environment.MachineName,
                ProductId = product.Id,
                ProductName = product.ProductName,
                CompanyName = customer.CompanyName,
                CompanyId = customer.Id,
                NumberOfAdmins = streamlicencerecordnew.NumberOfAdmins,
                NumberOfUsers = streamlicencerecordnew.NumberOfUsers,
                NumberOfParticipants = streamlicencerecordnew.NumberOfParticipants,
                ProductType = product.ProductType,
                Version = product.Version,
                Description = streamlicencerecordnew.Description,
                LicenseStatus = "Padding",
                NumberOfQuote = streamlicencerecordnew.NumberOfQuote,

            };
            var json = JsonSerializer.Serialize(license);
            var encrypted = EncryptionHelper.Encrypt(license);
            var privateKey = File.ReadAllText(rSAKeyViewModel.RASPrivate); //rsa_private
            var publicKey = File.ReadAllText(rSAKeyViewModel.RASPublic);
            var signature = SignatureHelper.Sign(json, privateKey);


            var licenseObject = new
            {
                LicenseData = encrypted,
                Signature = signature,
            };
            DateTime currentDate = DateTime.Now;
            string currentDateString = currentDate.ToString("yyyyMMdd");
            string folderRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "CustomerFiles");
            folderRoot += "/" + streamsLicenseRecord.CustomerId.ToString();
            string licensefile = folderRoot + "/license" + currentDateString + ".lic";

            File.WriteAllText(licensefile, JsonSerializer.Serialize(licenseObject));


            // update the StreamsLicenseRecord with the generated LicenseKey
            /*
             * This method updates the StreamsLicenseRecord with the generated LicenseKey.
             * It also sets the LicenseCreationDate to the current date and time.
             * Add ProductId and CustomerId to the StreamsLicenseRecord.
             * Add Private and Public Key to the StreamsLicenseRecord.
             */

            streamlicencerecordnew.LicenseFile = Path.GetFileName(licensefile);
            streamlicencerecordnew.LicenseFilePath = licensefile;
            streamlicencerecordnew.PrivateKeyName = Path.GetFileName(rSAKeyViewModel.RASPrivate);
            streamlicencerecordnew.PrivateKeyPath = rSAKeyViewModel.RASPrivate;
            streamlicencerecordnew.PublicKeyName = Path.GetFileName(rSAKeyViewModel.RASPublic);
            streamlicencerecordnew.PublicKeyPath = rSAKeyViewModel.RASPublic;

            // streamlicencerecordnew.LicenseKey = Guid.NewGuid().ToString(); // Generate a unique license key
            streamlicencerecordnew.LicenseStatus = "Padding"; // Set the initial status of the license
            _context.Update(streamlicencerecordnew);
            _context.SaveChanges();




            //_context.StreamsLicenseRecord.Update(streamlicencerecord);
            // await _context.SaveChangesAsync();
            //  }




            return licensefile;
        }

        public async Task<IEnumerable<StreamsLicenseRecord>> GetAllLicensesAsync()
        {
            var licenses = await _context.StreamsLicenseRecord
                .Include(l => l.Customer)
                .Include(l => l.SoftwareProduct)
                 .ToListAsync();
            return licenses;
        }

        public async Task<string> CreateLicenseAsync(StreamsLicenseRecord streamsLicenserecord, SoftwareProduct product)
        {
            for (int i = 0; i < streamsLicenserecord.NumberOfUsers; i++)
            {
                var streamsLicense = new StreamsLicense
                {
                    ProductId = streamsLicenserecord.ProductId,
                    CustomerId = streamsLicenserecord.CustomerId,
                    LicenseFile = "-",
                    LicenseFilePath = "-",
                    LicenseFileSize = 0,
                    LicenseKey = Guid.NewGuid().ToString(),
                    MachineId = "-",
                    LicenseStatus = "Padding",
                    StreamsLicenseRecordId = streamsLicenserecord.Id,
                    LicenseVersion = product.Version
                };
                _context.StreamsLicense.Add(streamsLicense);
                await _context.SaveChangesAsync();
            }

            return "Done";
        }

        public async Task<IEnumerable<StreamsLicense>> GetProductLicensesAsync(int ProductId)
        {
            var licenses = await _context.StreamsLicense
                 .Where(l => l.ProductId == ProductId)
                  .Include(l => l.Customer)
                 .ToListAsync();
            return licenses;
        }
        public async Task<IEnumerable<StreamsLicense>> GetCustomertLicensesAsync(int CustomerId)
        {
            var licenses = await _context.StreamsLicense
                 .Where(l => l.CustomerId == CustomerId)
                  .Include(l => l.SoftwareProduct)
                 .ToListAsync();
            return licenses;
        }

        public async Task<LicenseInfo> GetLicenseByIdAsync(int licenseId)
        {
            var streamsLicense = await _context.StreamsLicense
                .Where(f => f.Id == licenseId)
                .FirstOrDefaultAsync();
            var licenseText = System.IO.File.ReadAllText(streamsLicense.LicenseFile);
            var json = JsonSerializer.Deserialize<Dictionary<string, string>>(licenseText);
            var encrypted = json["LicenseData"];
            var license = EncryptionHelper.Decrypt<LicenseInfo>(encrypted);
            return license;
        }

        public async Task<IEnumerable<StreamsLicense>> GetLicensesKesAsync(int licenseId)
        {
            var _licenses = await _context.StreamsLicense
                  .Where(l => l.StreamsLicenseRecordId == licenseId)
                  .Include(l => l.Customer)
                  .Include(l => l.SoftwareProduct)
                  .ToListAsync();
            return _licenses;
        }


        public Task ExportLicenseAsync(int licenseId, string filePath)
        {
            throw new NotImplementedException();
        }

        public Task GetLicenseStatusAsync(int CustomerId, int productId)
        {
            throw new NotImplementedException();
        }

        public Task RevokeLicenseAsync(int CustomerId, int productId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateLicenseAsync(int licenseId, DateTime newExpirationDate)
        {
            throw new NotImplementedException();
        }

        public Task ValidateLicenseAsync(int CustomerId, int productId, DateTime expirationDate)
        {
            throw new NotImplementedException();
        }


    }
}
