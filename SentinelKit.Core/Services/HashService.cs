using System;
using System.Security.Cryptography;
using System.Text;

namespace SentinelKit.Core.Services
{
    public class HashService
    {
        public string GenerateHash(string input, string algorithm = "sha256")
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes;

            using (HashAlgorithm hasher = algorithm.ToLower() switch
            {
                "sha256" => SHA256.Create(),
                "sha512" => SHA512.Create(),
                "md5" => MD5.Create(),
                _ => SHA256.Create()
            })
            {
                hashBytes = hasher.ComputeHash(inputBytes);
            }

            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }

        public bool VerifyHash(string input, string hash, string algorithm = "sha256")
        {
            string generated = GenerateHash(input, algorithm);
            return string.Equals(generated, hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
