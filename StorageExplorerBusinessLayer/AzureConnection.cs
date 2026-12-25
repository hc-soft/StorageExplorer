using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Queues;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading.Tasks;

namespace StorageExplorer.Helper
{
    public class AzureConnection : BaseStorageConnection
    {
        private bool _RefreshInProgress = false;
        public class SasUriItem
        {
            public string SasUri { get; set; }
            public bool Readonly { get; set; }
        }
        // Create a BlobServiceClient object which will be used to create a container client
        private BlobServiceClient _Client = null;
        private QueueServiceClient _QueueClient = null;
        public enum AzureConnectionType {  accountkey, sasuri }
        public AzureConnectionType Method { get; set; }
        public SasUriItem[] SasUriList { get; set; }
        public AzureConnection() : base("", "") { Method = AzureConnectionType.accountkey; }
        public AzureConnection(string name, string connectionString, string displayName = "") : base(name, connectionString, displayName) { Method = AzureConnectionType.accountkey; }

        public AzureConnection(string name, SasUriItem[] sasUri, string displayName = "") : base(name, "", displayName) { SasUriList = sasUri; Method = AzureConnectionType.sasuri; }
        [JsonIgnore]
        public override string Key { get { return $"{Type}-{Method}-{Name}"; } }
        public override void Open()
        {
            if (ConnectionString=="")
            {
                _Containers = new List<IStorageContainer>();
                foreach (var sasUri in SasUriList)
                {
                    if (sasUri != null)
                    {
                        Uri sas = new Uri(sasUri.SasUri);

                        Method = AzureConnectionType.sasuri;
                        _Client = new BlobServiceClient(sas);
                        var azContainer = _Client.GetBlobContainerClient("");

                        var container = new StorageContainer(this, azContainer, sasUri.Readonly);
                        _Containers.Add(container);
                    }
                }
                _QueueClient = null;
                _Queues = new List<IQueueItem>();
            }
            else
            {
                _Client = new BlobServiceClient(ConnectionString);
                if (!ConnectionString.StartsWith("SharedAccessSignature"))
                {
                    try
                    {
                        _QueueClient = new QueueServiceClient(ConnectionString);
                    }
                    catch { }
                }
                Method = AzureConnectionType.accountkey;
            }
        }
        [JsonIgnore]
        public BlobServiceClient Client { get { return _Client; } }

        [JsonIgnore]
        public QueueServiceClient QueueClient { get { return _QueueClient; } }

        public override string Type { get { return this.GetType().Name; } set { } }

        public override async Task RefreshAsync()
        {
            if (_RefreshInProgress) return;
            _RefreshInProgress = true;
            try
            {
                if (Method == AzureConnectionType.accountkey)
                {
                    _Containers = new List<IStorageContainer>();
                    if (_Client != null)
                    {
                        await foreach (var containerInfo in _Client.GetBlobContainersAsync())
                        {
                            var azContainer = _Client.GetBlobContainerClient(containerInfo.Name);
                            var container = new StorageContainer(this, azContainer, this.ReadOnly);
                            _Containers.Add(container);
                        }
                    }
                    _Queues = new List<IQueueItem>();
                    if (_QueueClient != null)
                    {
                     
                        await foreach (var queue in _QueueClient.GetQueuesAsync())
                        {
                            _Queues.Add(new AzureQueueItem(_QueueClient.GetQueueClient(queue.Name)));
                        }
                    }
                }
            }
            catch(Exception err)
            {
                throw new ApplicationException($"Error refreshing Container list : {err.Message}",err);
            }
            finally
            {
                _RefreshInProgress = false;
            }
        }

        
    
        
    }
}
