using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static StorageExplorer.Helper.StorageItemComparer;

namespace StorageExplorer.Helper
{
    public interface IStorageContainer
    {
        public delegate Task RefreshedDelegate(StorageContainer container, string folder);
        public event RefreshedDelegate Refreshed;
        public delegate bool TempFileExistsDelegate(string name);
        public event TempFileExistsDelegate TempFileExists;

        public IStorageContainer Clone();
        public string AssociatedFormId { get; set; }
        
        public string Name { get; set; }

        public string Key { get;  }

        public string DisplayName { get; set; }
        public string Filter { get; set; }

        public bool Readonly { get; set; }
        public IStorageConnection Connection { get; }
        public List<StorageItem> Items { get; }

        public string CurrentFolder { get; }

        public Task ChangeDirectory(string folder, bool relative = true);

        public Task RefreshAsync();
        public string GetFullPath(string name);

        public string GetFileKey(string name);
        public void Sort(SortOrderItem[] sort = null);

        public bool IsRefreshInProgress { get; }
        public Task<EditedItem> DownloadTempAsync(string name, bool uncompress = false);

        public Task DeleteAsync(string name);

        public Task DeleteFolderAsync(string name);

        public Task CopyAsync(string oldname, string newname);
        public Task RenameAsync(string oldname, string newname);

        public Task RenameFolderAsync(string oldname, string newname);

        public bool IsCompressedFileSupported(string name);
        public Task<bool> FileExistsAsync(string name);

        public Task DownloadAsync(string name, string local, bool overwrite = true);

        public Task DownloadFolderAsync(string name, string local, bool overwrite = true);
        public Task UploadAsync(string local, string name,string path=null, bool compress=false);

        public Task OpenAsync(string name, bool uncompress = false, object form=null);

        public Task CreateFolder(string folderName);

        public Task<List<StorageItem>> GetVersionsAsync(string name);
        public Task DownloadVersionAsync(StorageItem versionItem, string local, bool overwrite = true);
        public static void OpenWithDefaultProgram(string path)
        {
            Process fileopener = new Process();
            fileopener.StartInfo.FileName = "explorer";
            fileopener.StartInfo.Arguments = "\"" + path + "\"";
            fileopener.Start();
        }
        public Task<List<string>> GetSASContainerPoliciesAsync();
        public Uri GetServiceSasUriForContainer(SASContainerPolicy policy);
        public Uri GetServiceSasUriForBlob(string name, SASContainerPolicy policy);

        public Task<string> GetItemObjectNameAsync(string name);
        public SortOrderItem[] SortOrder { get; }

        public bool FilterModeStartsWith { get; set; }
    }

    public class SASContainerPolicy
    {
        public enum SASPermissions
        {
            Read = 1, Write = 8, All=-1, Create=4, Delete=16, List=32,Add=2,None=0
        }
        public string Name { get; set; }
        public DateTime? ExpiresOn { get; set; }
        public SASPermissions Permissions { get; set; }
    }

}
