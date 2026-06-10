using System;
using System.Collections.Generic;

namespace TotpAuthenticator
{
    /// <summary>
    /// Faz o parse de URIs no formato otpauth://totp/... (o conteúdo padrão dos QR codes de 2FA).
    /// </summary>
    public static class OtpAuthUri
    {
        public static Account Parse(string uriText)
        {
            var uri = new Uri(uriText);

            if (!uri.Scheme.Equals("otpauth", StringComparison.OrdinalIgnoreCase))
                throw new FormatException("O URI não começa com otpauth://");

            string type = uri.Host; // totp ou hotp
            if (!type.Equals("totp", StringComparison.OrdinalIgnoreCase))
                throw new FormatException("Apenas TOTP é suportado (recebido: " + type + ").");

            string label = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));
            string issuer = null;
            string account = label;

            int colon = label.IndexOf(':');
            if (colon >= 0)
            {
                issuer = label.Substring(0, colon).Trim();
                account = label.Substring(colon + 1).Trim();
            }

            var q = ParseQuery(uri.Query);

            string secret = q.TryGetValue("secret", out var s) ? s : null;
            if (string.IsNullOrWhiteSpace(secret))
                throw new FormatException("Parâmetro 'secret' ausente no URI.");

            if (q.TryGetValue("issuer", out var iss) && !string.IsNullOrWhiteSpace(iss))
                issuer = iss;

            int digits = q.TryGetValue("digits", out var d) && int.TryParse(d, out var di) ? di : 6;
            int period = q.TryGetValue("period", out var p) && int.TryParse(p, out var pe) ? pe : 30;
            string algo = q.TryGetValue("algorithm", out var a) && !string.IsNullOrWhiteSpace(a)
                ? a.ToUpperInvariant()
                : "SHA1";

            return new Account
            {
                Issuer = issuer ?? "",
                Name = account ?? "",
                Secret = secret.Replace(" ", ""),
                Digits = digits,
                Period = period,
                Algorithm = algo
            };
        }

        private static Dictionary<string, string> ParseQuery(string query)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(query))
                return dict;

            query = query.TrimStart('?');
            foreach (var pair in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                int eq = pair.IndexOf('=');
                if (eq < 0)
                {
                    dict[Uri.UnescapeDataString(pair)] = "";
                    continue;
                }

                string k = Uri.UnescapeDataString(pair.Substring(0, eq));
                string v = Uri.UnescapeDataString(pair.Substring(eq + 1));
                dict[k] = v;
            }

            return dict;
        }
    }
}
