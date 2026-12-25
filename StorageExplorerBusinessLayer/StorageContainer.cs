using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using ICSharpCode.SharpZipLib.GZip;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static StorageExplorer.Helper.StorageItemComparer;

namespace StorageExplorer.Helper
{
    public class StorageContainer : IStorageContainer
    {
       

        private IStorageConnection _Connection = null;
        private BlobContainerClient _Container = null;
        private List<StorageItem> _Items = null;
        private string _CurrentFolder = "";
        private string _Filter = "";
        private bool _NewFolder = false;
        private bool _RefreshInProgress = false;
        private SortOrderItem[] _Sort = new SortOrderItem[] { new SortOrderItem(StorageItemColumn.itemtype, StorageSortOrder.asc),new SortOrderItem(StorageItemColumn.name,StorageSortOrder.asc) };

        public StorageContainer(IStorageConnection connection, string name, bool readOnly=false)
        {
            Name = name;
            _Connection = connection;
            Readonly=readOnly;
            AssociatedFormId = null;
        }
        //public delegate Task RefreshedDelegate(StorageContainer container, string folder);
        public event IStorageContainer.RefreshedDelegate Refreshed;
        //public delegate bool TempFileExistsDelegate(string name);
        public event IStorageContainer.TempFileExistsDelegate TempFileExists;
        
        public bool IsRefreshInProgress { get { return _RefreshInProgress; } }

        public StorageContainer(IStorageConnection connection, BlobContainerClient container, bool readOnly = false)
        {
            Name = container.Name;
            _Container = container;
            _Connection = connection;
            Readonly = readOnly;
        }

       

        public string Name { get; set; }

        public string DisplayName { get; set; }
        public string Filter { get { return _Filter; } 
            set { 
                _Filter = value; 
                RefreshAsync(); 
            } 
        }
        public IStorageConnection Connection { get { return _Connection; } }
        public List<StorageItem> Items { get { return _Items; } }

        public string CurrentFolder {  get { return _CurrentFolder; }  }

        public string Key => $"{_Connection.Key}-{Name}";

        public bool Readonly { get ; set ; }

        public async Task ChangeDirectory(string folder, bool relative=true)
        {
            if (folder == "..")
            {
                if (CurrentFolder == "") return;
                var folderPaths = CurrentFolder.Split('/');
                _CurrentFolder = string.Join("/",folderPaths.Take(folderPaths.Length - 1));
            }
            else
            {
                if (_CurrentFolder == "" || !relative)
                    _CurrentFolder = folder;
                else
                    _CurrentFolder = _CurrentFolder+"/"+ folder;
            }
            await RefreshAsync();

        }
        
        public static string ReplaceCharsForPathRegexPattern(string pattern)
        {
            return pattern.Replace(".", "\\.").Replace("*", ".*").Replace("?", ".").Replace("[", "\\[").Replace("]", "\\]").Replace("(", "\\(").Replace(")", "\\)").Replace("-", "\\-");
        }

        public async Task RefreshAsync()
        {
            if (_RefreshInProgress) return;
            _RefreshInProgress = true;
            try
            {
                string filterString = "";
                string prefix= _CurrentFolder != "" ? _CurrentFolder + "/" : "";
                Regex filter = null;
                bool fileSearch = false;
                // Start with search mode
                if ((FilterModeStartsWith || _Filter.StartsWith("^")) && !_Filter.StartsWith("*"))
                {
                    if (_Filter != null && _Filter != "")
                    {
                        // Search first generaic char * or ? to use prefix with all what was before and regex with remaining
                        int[] indexes = new int[] { _Filter.IndexOf("*"), _Filter.IndexOf("?")};
                        
                        if (indexes.Max() >= 0)  // One of the char found
                        {
                            int regexCharIndex = indexes.Where(i=>i>0).Min();  // Take smaller
                            filterString = _Filter;
                            if (_Filter.Substring(regexCharIndex).Length > 1)
                            {
                                filterString= ReplaceCharsForPathRegexPattern(filterString);
                                prefix += prefix!=""?"/":""+ $"{_Filter.Substring(0, regexCharIndex)}";

                                filter = new Regex(filterString, RegexOptions.IgnoreCase); // Get rest of the filter
                            }


                        }
                        else
                        {
                            prefix = prefix+_Filter;
                        }

                    }
                }
                else
                {
                    if (_Filter != null && _Filter != "")
                    {
                        filterString = _Filter;
                        if (_Filter.ToLower().StartsWith("file:"))
                        {

                            fileSearch = true;
                            filterString = _Filter.Substring(5);
                        }
                        filter = new Regex(ReplaceCharsForPathRegexPattern(filterString), RegexOptions.IgnoreCase);
                    }
                }
                _Items = new List<StorageItem>();
               
                StorageItem item = null;
                string name;
                try
                {

                    await foreach (var storage in _Container.GetBlobsByHierarchyAsync(BlobTraits.Metadata, prefix: prefix, delimiter: "/"))
                    {

                        if (storage.IsBlob)
                        {
                            name = storage.Blob.Name.Split('/').TakeLast(1).FirstOrDefault();

                            if (filter != null && !filter.IsMatch(name)) continue;
                            item = new StorageItem(this, name);
                            var blob = storage.Blob;
                            if (blob != null)
                            {
                                item.Length = blob.Properties.ContentLength.HasValue ? blob.Properties.ContentLength.Value : -1;
                                item.ModificationDate = blob.Properties.LastModified.HasValue ? blob.Properties.LastModified.Value.UtcDateTime : null;
                                item.CreationDate = blob.Properties.CreatedOn.HasValue ? blob.Properties.CreatedOn.Value.UtcDateTime : null;
                            }
                            item.Directory = false;

                        }
                        else
                        {
                            name = storage.Prefix.TrimEnd('/').Split('/').TakeLast(1).FirstOrDefault();
                            if (!fileSearch && filter != null && !filter.IsMatch(name)) continue;
                            item = new StorageItem(this, name);
                            item.Directory = true;
                        }
                        _Items.Add(item);
                    }

                    Sort();


                    if (Refreshed != null) Refreshed(this, _CurrentFolder);
                }
                catch (Exception err)
                {
                    throw err;
                }
            } catch(Exception err)
            {
                throw new ApplicationException($"Error refreshing folder {err.Message}");
            }
            finally
            {
                _RefreshInProgress = false;
            }
        }
        public string GetFullPath(string name)
        {
            if (name.StartsWith("/"))
                return name.Substring(1);
            else if (_CurrentFolder == "" )
                return name;
            else return $"{_CurrentFolder}/{name}";
        }

        public string GetFileKey(string name)
        {
            return $"{_Connection.Name}-{Name}-{GetFullPath(name)}";
        }

        public void Sort(SortOrderItem[] sort=null)
        {
            if (sort != null) _Sort = sort;
            if (_Items == null || _Items.Count == 0) return;
            if (_Sort != null && _Sort.Where(x => x.Order != StorageSortOrder.none).Count() > 0)
            {
                var comparer = StorageItemComparer.GetComparer(_Sort);

                _Items.Sort(comparer);

            }
        }

        public SortOrderItem[] SortOrder { get { return _Sort; } }

        public string AssociatedFormId { get; set; }
        public bool FilterModeStartsWith { get; set; }

        public async Task<EditedItem> DownloadTempAsync(string name, bool uncompress = false)
        {
            string fullName = GetFullPath(name);
            string key = GetFileKey(name);
            string tempFolder = "";
            string tempFile = "";
            var edited = StorageWatcher.EditedFile(key);
            if (edited!=null)
            {
                bool ret = false;
                if (TempFileExists != null) ret = TempFileExists(name);
                if (ret)
                {
                    File.Delete(edited.TempFile);
                    StorageWatcher.RemoveEditedFile(key);
                    tempFile = edited.TempFile;
                    tempFolder = Path.GetDirectoryName(edited.TempFile);
                }
                else
                    return null;
            }
            else
            {
                tempFolder = Path.Combine(StorageWatcher.GetTempFolder(), Guid.NewGuid().ToString());
                var tempName = name;
                if(uncompress)
                    tempName = Path.GetFileNameWithoutExtension(tempName);
                tempFile = Path.Combine(tempFolder, tempName);
            }
            var blob = _Container.GetBlobClient(fullName);
            var ext = Path.GetExtension(name);
            if (!Directory.Exists(tempFolder)) Directory.CreateDirectory(tempFolder);
            
            try
            {
                using (var stream = File.OpenWrite(tempFile))
                {
                    if (uncompress)
                    {
                        byte[] buffer = new byte[1024 * 1024 * 1024];
                        using (var rawInputStream = await blob.OpenReadAsync())
                        {
                            Stream input = rawInputStream;
                            switch (ext.ToLower())
                            {
                                case ".lz4":
                                    using (input = new LZ4.LZ4Stream(rawInputStream, LZ4.LZ4StreamMode.Decompress))
                                    {
                                        await input.CopyToAsync(stream);
                                    }
                                    break;
                                default:
                                    throw new ApplicationException($"Compression format for {ext} files not supported");
                            }
                            
                        } 
                    }
                    else
                        await blob.DownloadToAsync(stream);
                }
            }catch (Exception err)
            {
                throw err;
            }

            return new EditedItem() { TempFile = tempFile, RemoteFile = name, RemotePath = this.CurrentFolder, Container = this, Key=key, Uncompressed=uncompress };
        }
        public async Task DeleteAsync(string name)
        {
            var blob = _Container.GetBlobClient(GetFullPath(name));
            if (await blob.ExistsAsync())
            {
                await blob.DeleteAsync();
            }
        }

        public async Task CopyAsync(string oldname, string newname)
        {
            var oldBlob = _Container.GetBlobClient(GetFullPath(oldname));
            var newBlob = _Container.GetBlobClient(GetFullPath(newname));
            using (var oldStream = await oldBlob.OpenReadAsync())
            {
                await newBlob.UploadAsync(oldStream);
            }
        }
        public async Task RenameAsync(string oldname, string newname)
        {
            await CopyAsync(oldname, newname);
            await DeleteAsync(oldname);
        }
        public async Task<bool> FileExistsAsync(string name)
        {
            var blob = _Container.GetBlobClient(GetFullPath(name));
            return await blob.ExistsAsync();
        }

        public async Task DownloadAsync(string name, string local, bool overwrite=true)
        {
            string fullName = name.StartsWith("/") ? name.Substring(1) : GetFullPath(name);
            var blob = _Container.GetBlobClient(GetFullPath(name));
            if (File.Exists(local))
            {
                if (overwrite) File.Delete(local);
                else throw new IOException($"File {local} already exists");
            }
            try
            {
                using (var stream = File.OpenWrite(local))
                {
                    await blob.DownloadToAsync(stream);
                }
            }
            catch (Exception err)
            {
                throw err;
            }
            
        }
        public bool IsCompressedFileSupported(string name)
        {
            string[] compressedExtensions = new[] { ".lz4" };
            var ext = Path.GetExtension(name);
            return compressedExtensions.Any(x => string.Compare(x, ext, true) == 0);
        }
        public async Task UploadAsync(string local, string name,string path=null, bool compress = false)
        {
            if (path != null)
            {
                if (path == "") path = "/";
                else if (!path.StartsWith("/")) path = "/" + path;
                if (!path.EndsWith("/")) path += "/";

                if (path != "") name = $"{path}{name}";
            }

            var blob = _Container.GetBlobClient(GetFullPath(name));
            
            try
            {

                if (!compress)
                {
                    using (var stream = File.OpenRead(local))
                    {
                        await blob.UploadAsync(stream, true);
                    }
                }
                else
                {
                    
                    string tempFile = Path.GetTempFileName();
                    try
                    {
                        using (var stream = File.OpenRead(local))
                        using (var outStream = File.Create(tempFile))
                        {
                            var ext = Path.GetExtension(name);
                            byte[] buffer = new byte[1024 * 1024 * 1024];

                            Stream compressedStream = null;
                            switch (ext.ToLower())
                            {
                                case ".lz4":
                                    using (compressedStream = new LZ4.LZ4Stream(outStream, LZ4.LZ4StreamMode.Compress))
                                    {
                                        await stream.CopyToAsync(outStream);
                                    }
                                    break;

                                default:
                                    throw new ApplicationException($"Compression format for {ext} files not supported");
                            }

                        }
                        using (var stream = File.OpenRead(tempFile))
                        {
                            await blob.UploadAsync(stream, true);
                        }
                    }
                    catch(Exception err)
                    {
                        throw err;
                    }
                    finally
                    {
                        if (File.Exists(tempFile)) File.Delete(tempFile);
                    }
                }
                    
                
            }
            catch (Exception err)
            {
                throw err;
            }
            
        }

        public async Task OpenAsync(string name, bool uncompress=false, object form=null)
        {
           
            var file = await DownloadTempAsync(name, uncompress);
            if (file == null) return;
            file.SourceForm = form;
            file.LastModificationDate = File.GetLastWriteTime(file.TempFile);
            OpenWithDefaultProgram(file.TempFile);
            StorageWatcher.AddEditedFile(file);
        }
        public static void OpenWithDefaultProgram(string path)
        {
            Process fileopener = new Process();
            fileopener.StartInfo.FileName = "explorer";
            fileopener.StartInfo.Arguments = "\"" + path + "\"";
            fileopener.Start();
            
        }

        public async Task CreateFolder(string folderName)
        {
            bool relative = true;
            if (folderName.StartsWith("/"))
            {
                relative = false;
                folderName = folderName.Substring(1);
            }
            if (_CurrentFolder == "" || !relative)
                _CurrentFolder = folderName;
            else
                _CurrentFolder = _CurrentFolder + "/" + folderName;
            _NewFolder = true;
            _Items.Clear();
            if (Refreshed != null) Refreshed(this, _CurrentFolder);
        }

        public async Task DeleteFolderAsync(string name)
        {
            
            await foreach (BlobItem blobInfo in _Container.GetBlobsAsync(prefix:name))
            {
                var blob = _Container.GetBlobClient(blobInfo.Name);
                if (await blob.ExistsAsync())
                {
                    await blob.DeleteAsync();
                }
            }

        }

        public async Task RenameFolderAsync(string oldname, string newname)
        {

            await foreach (BlobItem blobInfo in _Container.GetBlobsAsync(prefix: oldname))
            {
                var oldBlob = _Container.GetBlobClient(blobInfo.Name);
                var oldFile = blobInfo.Name.Substring(oldname.Length);
                var newFile = newname + oldFile;
                
                var newBlob = _Container.GetBlobClient(GetFullPath(newFile));
                using (var oldStream = await oldBlob.OpenReadAsync())
                {
                    await newBlob.UploadAsync(oldStream);
                }
                await oldBlob.DeleteAsync();

            }

            
        }

        public async Task DownloadFolderAsync(string name, string localFolder, bool overwrite = true)
        {
            string fullName = name.StartsWith("/") ? name.Substring(1) : GetFullPath(name);

            await foreach (BlobItem blobInfo in _Container.GetBlobsAsync(prefix: name))
            {
                var blob = _Container.GetBlobClient(blobInfo.Name);
                var localFile = Path.Combine(localFolder, blobInfo.Name);
                if (File.Exists(localFile))
                {
                    if (overwrite) File.Delete(localFile);
                    else throw new IOException($"File {localFile} already exists");
                }
                try
                {
                    if (!Directory.Exists(Path.GetDirectoryName(localFile)))
                        Directory.CreateDirectory(Path.GetDirectoryName(localFile));
                    using (var stream = File.OpenWrite(localFile))
                    {
                        await blob.DownloadToAsync(stream);
                    }
                }
                catch (Exception err)
                {
                    throw err;
                }
            }

            
        }

        public async Task<List<StorageItem>> GetVersionsAsync(string name)
        {
            var list = new List<StorageItem>();
            await foreach (BlobItem blobInfo in _Container.GetBlobsAsync(prefix: GetFullPath (name),states: BlobStates.Version))
            {
                list.Add(new StorageItem(this, blobInfo.Name) { ModificationDate= blobInfo.Properties.LastModified.Value.UtcDateTime, Length=blobInfo.Properties.ContentLength.Value, VersionId=blobInfo.VersionId });
            }

            return list;

        }
      

        public async Task DownloadVersionAsync(StorageItem versionItem, string local, bool overwrite=true)
        {
            var blobClient = _Container.GetBlobClient(GetFullPath("/"+versionItem.Name));
            var blob = blobClient.WithVersion(versionItem.VersionId);

            if (File.Exists(local))
            {
                if (overwrite) File.Delete(local);
                else throw new IOException($"File {local} already exists");
            }
            try
            {
                if (await blob.ExistsAsync())
                {
                    using (var stream = File.OpenWrite(local))
                    {
                        await blob.DownloadToAsync(stream);
                    }
                }
                else
                    throw new FileNotFoundException($"Version {versionItem.VersionId} doesn't exists for {versionItem.Name}!");
            }
            catch (Exception err)
            {
                throw err;
            }

        }

        public  Uri GetServiceSasUriForContainer(SASContainerPolicy policy)
        {
            // Check whether this BlobContainerClient object has been authorized with Shared Key.
            if (_Container.CanGenerateSasUri)
            {
                // Create a SAS token that's valid for one hour.
                BlobSasBuilder sasBuilder = new BlobSasBuilder()
                {
                    BlobContainerName = _Container.Name,
                    Resource = "c"
                };

                if (policy.Name == null)
                {
                    sasBuilder.ExpiresOn = policy.ExpiresOn.HasValue?policy.ExpiresOn.Value:DateTimeOffset.UtcNow.AddDays(1);
                    BlobAccountSasPermissions perms = 0;
                    if (policy.Permissions == SASContainerPolicy.SASPermissions.All) perms = BlobAccountSasPermissions.All;
                    else
                    {
                        if (policy.Permissions == SASContainerPolicy.SASPermissions.Read) perms |= BlobAccountSasPermissions.Read;
                        if (policy.Permissions == SASContainerPolicy.SASPermissions.Write) perms |= BlobAccountSasPermissions.Write;
                        if (policy.Permissions == SASContainerPolicy.SASPermissions.Add) perms |= BlobAccountSasPermissions.Add;
                        if (policy.Permissions == SASContainerPolicy.SASPermissions.List) perms |= BlobAccountSasPermissions.List;
                        if (policy.Permissions == SASContainerPolicy.SASPermissions.Delete) perms |= BlobAccountSasPermissions.Delete;
                        if (policy.Permissions == SASContainerPolicy.SASPermissions.Create) perms |= BlobAccountSasPermissions.Create;
                    }
                    sasBuilder.SetPermissions(perms);
                    
                }
                else
                {
                    sasBuilder.Identifier = policy.Name;
                }

                Uri sasUri = _Container.GenerateSasUri(sasBuilder);
                

                return sasUri;
            }
            else
            {
                throw new ApplicationException($"BlobContainerClient must be authorized with Shared Key credentials to create a service SAS.");
                
            }
        }

        public  Uri GetServiceSasUriForBlob(string name, SASContainerPolicy policy)
        {
            var blobClient = _Container.GetBlobClient(GetFullPath(name));
            // Check whether this BlobClient object has been authorized with Shared Key.
            if (blobClient.CanGenerateSasUri)
            {
                // Create a SAS token that's valid for one hour.
                BlobSasBuilder sasBuilder = new BlobSasBuilder()
                {
                    BlobContainerName = _Container.Name,
                    BlobName = blobClient.Name,
                    Resource = "b"
                };

                if (policy.Name == null)
                {
                    sasBuilder.ExpiresOn = policy.ExpiresOn.HasValue?policy.ExpiresOn.Value: DateTime.UtcNow.AddDays(1);
                    BlobAccountSasPermissions perms = 0;
                    if ((policy.Permissions & SASContainerPolicy.SASPermissions.All)== SASContainerPolicy.SASPermissions.All) perms = BlobAccountSasPermissions.All;
                    else
                    {
                        if ((policy.Permissions & SASContainerPolicy.SASPermissions.Read)==SASContainerPolicy.SASPermissions.Read) perms |= BlobAccountSasPermissions.Read;
                        if ((policy.Permissions & SASContainerPolicy.SASPermissions.Write)== SASContainerPolicy.SASPermissions.Write) perms |= BlobAccountSasPermissions.Write;
                        if ((policy.Permissions & SASContainerPolicy.SASPermissions.Add)== SASContainerPolicy.SASPermissions.Add) perms |= BlobAccountSasPermissions.Add;
                        if ((policy.Permissions & SASContainerPolicy.SASPermissions.List)== SASContainerPolicy.SASPermissions.List) perms |= BlobAccountSasPermissions.List;
                        if ((policy.Permissions & SASContainerPolicy.SASPermissions.Delete)== SASContainerPolicy.SASPermissions.Delete) perms |= BlobAccountSasPermissions.Delete;
                        if ((policy.Permissions & SASContainerPolicy.SASPermissions.Delete)== SASContainerPolicy.SASPermissions.Delete) perms |= BlobAccountSasPermissions.Create;
                    }
                    sasBuilder.SetPermissions(perms);
                }
                else
                {
                    sasBuilder.Identifier = policy.Name;
                }

                Uri sasUri = blobClient.GenerateSasUri(sasBuilder);
                

                return sasUri;
            }
            else
            {
                throw new ApplicationException(@"BlobClient must be authorized with Shared Key credentials to create a service SAS.");
                
            }
        }

     
        public async Task<List<string>> GetSASContainerPoliciesAsync()
        {
            var policy = await _Container.GetAccessPolicyAsync();
            return policy.Value.SignedIdentifiers.Select(x => x.Id).ToList();
        }

        public override string ToString()
        {
            return _Container.Uri.ToString();
        }
        public async Task<string>  GetItemObjectNameAsync(string name)
        {
            var blobClient = _Container.GetBlobClient(GetFullPath(name));
            if (!await blobClient.ExistsAsync())
            {
                throw new FileNotFoundException($"File {name} doesn't exists");
            }
            return blobClient.Uri.ToString();
        }

        public IStorageContainer Clone()
        {
            return new StorageContainer(_Connection,_Container,Readonly);
        }
    }
}
