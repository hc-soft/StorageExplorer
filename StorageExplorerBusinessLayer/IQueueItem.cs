using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer
{
    public interface IQueueItem
    {
        public string Name { get;  }

        public Task AddMessage(string message);
    }
}
