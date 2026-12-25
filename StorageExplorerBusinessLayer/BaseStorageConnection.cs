using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer.Helper
{

    public class StorageConnectionType
    {
        public StorageConnectionType(Type type, string name)
        {
            Type = type;
            Name = name;
        }
        public Type Type { get; set; }
        public string Name { get; set; }
        public override string ToString()
        {
            return Name;
        }
    }

    public class BaseStorageConnection : IStorageConnection, IComparer<BaseStorageConnection>, IComparable<BaseStorageConnection>
    {
        protected List<IStorageContainer> _Containers = null;
        protected List<IQueueItem> _Queues = null;
        public string Name { get; set; }
        public string ConnectionString { get; set ; }
        public string DisplayName { get; set; }
        public virtual string Type { get; set ; }

        public BaseStorageConnection(string name, string connectionString, string displayName = "")
        {
            Name = name;
            ConnectionString = connectionString;
            DisplayName = displayName;
            ReadOnly = false;
            Id = 0;
        }
        [JsonIgnore]
        public List<IStorageContainer> Containers { get {  return _Containers; } }
        [JsonIgnore]
        public List<IQueueItem> Queues { get { return _Queues; } }

        [JsonIgnore]
        public virtual string Key { get { return $"{Type}-{Id}"; } }
        public int Id { get; set; }
        public bool ReadOnly { get; set; }

        public virtual void Open()
        {
            throw new NotImplementedException();
        }

        public virtual Task RefreshAsync()
        {
            throw new NotImplementedException();
        }

        public int Compare(BaseStorageConnection x, BaseStorageConnection y)
        {
            return x.DisplayName.CompareTo(y.DisplayName);
        }

        public int CompareTo(BaseStorageConnection other)
        {
            return DisplayName.CompareTo(other.DisplayName);
        }
    }
}
