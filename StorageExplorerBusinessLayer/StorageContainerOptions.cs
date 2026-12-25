using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer
{
    public class StorageContainerOptions
    {

        public StorageContainerOptions()
        {
            SearchFileOnly = false;
            DirectoryPosition = DirectoryPositions.top;
        }

        public bool SearchFileOnly { get; set; }

        public enum DirectoryPositions { top,bottom}

        public DirectoryPositions DirectoryPosition { get; set; }
    }
}
