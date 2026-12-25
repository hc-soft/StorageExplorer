using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Updater
{
    public class Updater
    {
        private string _Url = Environment.GetEnvironmentVariable("STORAGEEXPLORER_UPDATE_URL") ?? "";
        private ProgramVersion _ProgramVersion = null;
        private class ProgramVersion
        {
            public string Filename { get; set; }
            public BlobContainerClient Container { get; set; }

            public string Version { get; set; }

            public async Task<string> Download()
            {
                var blob = Container.GetBlobClient(Filename);
                string tempFile = Path.GetTempFileName();

                using (var output = File.OpenWrite(tempFile))
                {
                    blob.DownloadToAsync(output);
                }

                return tempFile;
            }

            public async Task Replace(string exePath)
            {
                var blob = Container.GetBlobClient(Filename);
                string tempFile = Path.GetTempFileName();

                using (var inputStream = await blob.OpenReadAsync())
                using (var zip = new ZipArchive(inputStream))
                {
                    zip.ExtractToDirectory(exePath, true);
                }

            }

        }

        public Updater(string url)
        {
            if (url!="")
                _Url = url;
        }

        public async Task<string> HasNewVersionAsync()
        {
            // No update source configured: nothing to check
            if (string.IsNullOrEmpty(_Url)) return null;

            var ver = await GetAvailableVersion();
            if (ver == null)
                return null;
            else
            {
                if( CurrentVersion!=ver.Version)
                    return ver.Version;
                
            }
            return null;
        }

        public static string CurrentVersion
        {
            get
            {
                return Assembly.GetEntryAssembly().GetName().Version.ToString();

            }
        }

        public static string GetProgramVersion(string pathToExe="")
        {
            
                var versionInfo = FileVersionInfo.GetVersionInfo(pathToExe);
                return versionInfo.FileVersion; // Will typically return "1.0.0.0" in your case
            
        }

        private BlobContainerClient GetContainer()
        {
            Uri sas = new Uri(_Url);


            var client = new BlobServiceClient(sas);
            return client.GetBlobContainerClient("");
        }

        private async Task<ProgramVersion> GetAvailableVersion()
        {
            ProgramVersion programVersion = null;
            string newVersion = "";
            var container = GetContainer();
            var fileRegex = new Regex(@"StorageExplorer_(?<version>[\d\.]+).zip");

            await foreach (BlobItem file in container.GetBlobsAsync())
            {
                var m = fileRegex.Match(file.Name);
                if (m.Success)
                {
                    newVersion = m.Groups["version"].ToString();
                    programVersion = new ProgramVersion()
                    {
                        Version = newVersion,
                        Container = container,
                        Filename = file.Name
                    };
                    break;
                }
            }
            _ProgramVersion = programVersion;
            return programVersion;
        }

        public async Task UpdateAsync()
        {
            string currentPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ;
                    
            // Unzip Updater 
            string updaterFolder = Path.Combine(currentPath, "Updater");
            using (var stream = File.OpenRead("updater.zip"))
            {
                if (!Directory.Exists(updaterFolder) ) Directory.CreateDirectory(updaterFolder);
                using (System.IO.Compression.ZipArchive zip = new ZipArchive(stream, ZipArchiveMode.Read))
                {
                    zip.ExtractToDirectory(updaterFolder,true);
                }
            }
            
            var updaterExe = Path.Combine(updaterFolder,"Updater.exe");
            var storageExe = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
            var pInfo = new ProcessStartInfo();
            pInfo.FileName = updaterExe;

            if (!File.Exists(updaterExe))
                throw new FileNotFoundException($"Updater program not found");

            pInfo.Arguments = $"\"{storageExe}\" \"{_Url}\"";

            Process.Start(pInfo);

        }
    }
}
