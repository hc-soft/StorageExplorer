using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer.Helper
{
    public class ConnectionSettings
    {
        private static StorageConnections _Connections = new StorageConnections();
        private static byte[] _Entropy = { 12, 55, 68, 200, 15, 86, 51, 89, 125 };

        /// <summary>
        /// Encrypts the specified clear text.
        /// </summary>
        /// <param name="clearText">The clear text to encrypt</param>
        /// <param name="entropy">Optional entropy key</param>
        /// <returns>The encrypted text</returns>
        public static string Encrypt(string clearText, byte[] entropy)
        {
            if (clearText == null) throw new ArgumentNullException(nameof(clearText));

            byte[] clearBytes = Encoding.UTF8.GetBytes(clearText);
            byte[] encryptedBytes = ProtectedData.Protect(clearBytes, entropy, DataProtectionScope.LocalMachine);

            return Convert.ToBase64String(encryptedBytes);
        }

        /// <summary>
        /// Decrypts the specified clear text.
        /// </summary>
        /// <param name="encryptedText">The encrypted text to decrypt</param>
        /// <param name="entropy">Optional entropy key</param>
        /// <returns>The decrypted text</returns>
        public static string Decrypt(string encryptedText, byte[] entropy)
        {
            if (encryptedText == null) throw new ArgumentNullException(nameof(encryptedText));
            if (encryptedText == "") return "";
            byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
            byte[] clearBytes = ProtectedData.Unprotect(encryptedBytes, entropy, DataProtectionScope.LocalMachine);

            return Encoding.UTF8.GetString(clearBytes);
        }

        public static StorageConnections Load()
        {
            if (Properties.Settings.Default.Connections == "" && File.Exists("Connections.json"))
            {
                Properties.Settings.Default.Connections = Encrypt(File.ReadAllText("Connections.json"), _Entropy);
                Properties.Settings.Default.Save();
            }
            
            _Connections.Load(Decrypt(Properties.Settings.Default.Connections, _Entropy));
            return _Connections;
        }

        public static StorageConnections Connections {  get {  return _Connections; } }

        public static void Save()
        {
            var content = _Connections.GetConfig();
            Properties.Settings.Default.Connections = Encrypt(content, _Entropy);
            Properties.Settings.Default.Save();
        }

        public static void Import(string filename)
        {
            if (File.Exists(filename))
            {
                var content = File.ReadAllText(filename);
                _Connections.Import(content);
            }
        }

        public static void Export(string filename)
        {
            _Connections.Export(filename);
        }
    }
}
