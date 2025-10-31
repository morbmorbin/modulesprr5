using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Lib
    {
        public string Hash(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] sourceBytePassw = Encoding.UTF8.GetBytes(password);

                byte[] hashSourceBytePassw = sha256Hash.ComputeHash(sourceBytePassw);

                string hashPassw = BitConverter.ToString(hashSourceBytePassw).Replace("-", string.Empty);

                return hashPassw;
            }
        }
    }
}
