using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer.Helper
{
    public class EditedItem
    {
        public EditedItem()
        {
            RemotePath = "";
            RemoteFile = "";
        }
        public string RemoteFile { get; set; }

        public string RemotePath { get; set; }
        public string TempFile { get; set; }
        public string Key { get; set; }
        public IStorageContainer Container { get; set; }

        public object SourceForm { get; set; }

        public bool Uncompressed { get; set; }
        public string FullPath {  
            get 
            {
                if (RemotePath == "")
                    return RemoteFile;
                else
                    return $"{RemotePath}/{RemoteFile}";
            } 
        }
        public override string ToString()
        {
            return FullPath;
        }
        public DateTime LastModificationDate
        {
            get;set;
        }
    }
    public class StorageWatcher : IDisposable
    {
        private static StorageWatcher _Instance = null;
        private string _TempFolder = "";
        private FileSystemWatcher _Watcher = null;
        private Dictionary<string,EditedItem> _EditedFiles = new Dictionary<string, EditedItem>();

        public delegate Task FileChangedDelegate(EditedItem item);
        public static event FileChangedDelegate EditedFileChange;

        private StorageWatcher(string tempFolder)
        {
            _TempFolder = Path.Combine(tempFolder, Guid.NewGuid().ToString());
            CleanTemp();
            Directory.CreateDirectory(_TempFolder);
        }
        public static void CleanTemp()
        {
            if (_Instance == null) return;
            if (Directory.Exists(_Instance._TempFolder)) Directory.Delete(_Instance._TempFolder, true);
        }
        public static void Start(string tempFolder)
        {
            _Instance = new StorageWatcher(tempFolder);
            _Instance.Watch();
            

        }
        public static string GetTempFolder()
        {
            return _Instance._TempFolder;
        }
        public void Dispose()
        {
            CleanTemp();
        }

        public static void AddEditedFile(EditedItem item)
        {
            _Instance._EditedFiles.Add(item.Key, item);
        }

        public static void RemoveEditedFile(string fullpath)
        {
            _Instance._EditedFiles.Remove(fullpath);
        }

        public static EditedItem EditedFile(string fullPath)
        {
            if (_Instance == null) return null;
            if (!_Instance._EditedFiles.ContainsKey(fullPath)) return null;
            var edited = _Instance._EditedFiles[fullPath];
            return edited;
        }

        public void Watch()
        {
            _Watcher = new FileSystemWatcher(_TempFolder);
            _Watcher.NotifyFilter = NotifyFilters.LastWrite
                                  | NotifyFilters.Size
                                  | NotifyFilters.CreationTime
                                  | NotifyFilters.LastAccess;

            _Watcher.Changed += Watcher_Change; ;

            _Watcher.IncludeSubdirectories = true;
            _Watcher.EnableRaisingEvents = true;
        }

        private void Watcher_Change(object sender, FileSystemEventArgs e)
        {
            var edited = _EditedFiles.Values.FirstOrDefault(x => string.Compare(x.TempFile, e.FullPath)==0);
            
            if (edited != null)
            {
                if (EditedFileChange != null) EditedFileChange(edited);
            }

        }
    }
}
