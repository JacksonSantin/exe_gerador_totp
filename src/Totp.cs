using System;
using System.Security.Cryptography;

namespace TotpAuthenticator
{
    /// <summary>
    /// Geração de códigos TOTP conforme RFC 6238 (baseado em HOTP / RFC 4226).
    /// </summary>
    public static class Totp
    {
        public static string Generate(string base32Secret, long unixTimeSeconds, int digits = 6, int period = 30, string algorithm = "SHA1")
        {
            if (period <= 0) period = 30;
            if (digits < 6) digits = 6;
            if (digits > 8) digits = 8;

            byte[] key = Base32.Decode(base32Secret);
            if (key.Length == 0)
                throw new FormatException("Secret vazio ou inválido.");

            long counter = unixTimeSeconds / period;

            byte[] counterBytes = BitConverter.GetBytes(counter);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(counterBytes); // big-endian de 8 bytes

            byte[] hash;
            using (HMAC hmac = CreateHmac(algorithm, key))
            {
                hash = hmac.ComputeHash(counterBytes);
            }

            int offset = hash[hash.Length - 1] & 0x0F;
            int binCode = ((hash[offset] & 0x7F) << 24)
                        | ((hash[offset + 1] & 0xFF) << 16)
                        | ((hash[offset + 2] & 0xFF) << 8)
                        | (hash[offset + 3] & 0xFF);

            int modulo = (int)Math.Pow(10, digits);
            int otp = binCode % modulo;

            return otp.ToString().PadLeft(digits, '0');
        }

        public static int SecondsRemaining(long unixTimeSeconds, int period = 30)
        {
            if (period <= 0) period = 30;
            return period - (int)(unixTimeSeconds % period);
        }

        private static HMAC CreateHmac(string algorithm, byte[] key)
        {
            switch ((algorithm ?? "SHA1").ToUpperInvariant())
            {
                case "SHA256": return new HMACSHA256(key);
                case "SHA512": return new HMACSHA512(key);
                default: return new HMACSHA1(key);
            }
        }
    }
}
