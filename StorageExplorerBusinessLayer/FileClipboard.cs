using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer.Helper
{
    public class FileClipboard
    {
        public static EditedItem _Copy = null;


        public static void Copy(EditedItem item) { _Copy = item; }
        public static EditedItem Copied {  get { return _Copy; } }
        public static void Clear() { _Copy = null; }
    }
}
