using Azure.Storage.Queues;

using StorageExplorer.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer
{
    public class AzureQueueItem : IQueueItem
    {
        QueueClient _QueueClient = null;
        public AzureQueueItem(QueueClient queueItem)
        {
            _QueueClient = queueItem;
            
        }

        public string Name { get { return _QueueClient.Name; } }

        public async Task AddMessage(string message)
        {
            if (_QueueClient == null) throw new NullReferenceException($"No queue information available for queue {Name}");
            _QueueClient.SendMessageAsync(message);
        }
        
        public async Task<IEnumerable<string>> GetMessages()
        {
            if (_QueueClient == null) throw new NullReferenceException($"No queue information available for queue {Name}");
            var list = await _QueueClient.ReceiveMessagesAsync();
            return list.Value.Select(x => x.Body.ToString());
            
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
