using System;

namespace TotpAuthenticator
{
    public class Account
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Issuer { get; set; } = "";
        public string Name { get; set; } = "";
        public string Secret { get; set; } = "";
        public int Digits { get; set; } = 6;
        public int Period { get; set; } = 30;
        public string Algorithm { get; set; } = "SHA1";

        [System.Text.Json.Serialization.JsonIgnore]
        public string DisplayName
        {
            get
            {
                bool hasIssuer = !string.IsNullOrWhiteSpace(Issuer);
                bool hasName = !string.IsNullOrWhiteSpace(Name);
                if (hasIssuer && hasName) return Issuer + " (" + Name + ")";
                if (hasIssuer) return Issuer;
                if (hasName) return Name;
                return "Conta sem nome";
            }
        }
    }
}
