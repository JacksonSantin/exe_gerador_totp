using System;
using System.Collections.Generic;

namespace TotpAuthenticator
{
    /// <summary>
    /// Codificação/decodificação Base32 conforme RFC 4648, usada para os "secrets" do TOTP.
    /// </summary>
    public static class Base32
    {
        private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

        public static byte[] Decode(string input)
        {
            if (string.IsNullOrEmpty(input))
                return Array.Empty<byte>();

            input = input.Trim()
                         .Replace(" ", "")
                         .Replace("-", "")
                         .TrimEnd('=')
                         .ToUpperInvariant();

            if (input.Length == 0)
                return Array.Empty<byte>();

            int bits = 0;
            int value = 0;
            var output = new List<byte>(input.Length * 5 / 8 + 1);

            foreach (char c in input)
            {
                int idx = Alphabet.IndexOf(c);
                if (idx < 0)
                    throw new FormatException("Caractere Base32 inválido: '" + c + "'");

                value = (value << 5) | idx;
                bits += 5;

                if (bits >= 8)
                {
                    output.Add((byte)((value >> (bits - 8)) & 0xFF));
                    bits -= 8;
                }
            }

            return output.ToArray();
        }
    }
}
