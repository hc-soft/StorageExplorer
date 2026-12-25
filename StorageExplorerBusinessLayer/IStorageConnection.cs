using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer.Helper
{
    public interface IStorageConnection
    {
        public string Name { get; set; }
        public string ConnectionString { get; set; }

        public string DisplayName { get; set; }

        public string Type { get; set; }
        public bool ReadOnly { get; set; }
        public string Key { get;  }

        public int Id { get; set; }
        public List<IStorageContainer> Containers { get; }

        public List<IQueueItem> Queues { get; }
        public void Open();



        public Task RefreshAsync();

        
        

    }
}
