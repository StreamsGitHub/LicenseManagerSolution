using System.Security.Cryptography;

namespace StreamLicenseManager.Services
{
    public class RSAKeyGenerator
    {
        public RSAKeyGenerator()
        {
            var rsa = RSA.Create(2048);
            var privateKey = rsa.ToXmlString(true);
            var publicKey = rsa.ToXmlString(false);

            File.WriteAllText("rsa_private.xml", privateKey);
            File.WriteAllText("rsa_public.xml", publicKey);

            Console.WriteLine("Keys generated.");
        }
    }
}
