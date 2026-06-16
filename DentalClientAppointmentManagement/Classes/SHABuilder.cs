using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace DentalClientAppointmentManagement.Classes
{
    public static class SHABuilder
    {
        public static string ConvertToHash(string value)
        {
            SHA256 sHA256 = SHA256.Create();
            byte[] bytes = Encoding.ASCII.GetBytes(value);
            byte[] hash =  sHA256.ComputeHash(bytes);
            StringBuilder stringBuilder = new StringBuilder();
            foreach (byte b in hash)
                stringBuilder.Append(b.ToString("X2"));
            return stringBuilder.ToString();
        }
    }
}
