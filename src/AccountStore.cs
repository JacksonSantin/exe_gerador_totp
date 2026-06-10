using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace TotpAuthenticator
{
    /// <summary>
    /// Lê/grava as contas em %APPDATA%\TotpAuthenticator\accounts.dat.
    /// O conteúdo é criptografado com o DPAPI do Windows, atrelado ao usuário atual,
    /// de modo que outro usuário (ou outra máquina) não consegue ler os secrets.
    /// </summary>
    public static class AccountStore
    {
        private static readonly string Dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TotpAuthenticator");

        private static readonly string FilePath = Path.Combine(Dir, "accounts.dat");

        public static List<Account> Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new List<Account>();

                byte[] encrypted = File.ReadAllBytes(FilePath);
                if (encrypted.Length == 0)
                    return new List<Account>();

                byte[] plain = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
                string json = Encoding.UTF8.GetString(plain);

                var list = JsonSerializer.Deserialize<List<Account>>(json);
                return list ?? new List<Account>();
            }
            catch
            {
                // Arquivo corrompido ou ilegível: começa do zero em vez de quebrar o app.
                return new List<Account>();
            }
        }

        public static void Save(List<Account> accounts)
        {
            Directory.CreateDirectory(Dir);

            string json = JsonSerializer.Serialize(accounts);
            byte[] plain = Encoding.UTF8.GetBytes(json);
            byte[] encrypted = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);

            File.WriteAllBytes(FilePath, encrypted);
        }
    }
}
