using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static StorageExplorer.Helper.StorageContainer;

namespace StorageExplorer.Helper
{
    public class StorageItemComparer : IComparer<StorageItem>
    {
        public enum StorageItemColumn
        {
            name , length, date, type, itemtype
        }
        public enum StorageSortOrder { none = 0, asc = 1, desc = -1 }
        public class SortOrderItem 
        { 
            public SortOrderItem(StorageItemColumn column, StorageSortOrder order) 
            { 
                Column = column; 
                Order =order; 
            } 
            public StorageItemColumn Column { get; set; } 
            public StorageSortOrder Order { get; set; } 

            

        }
        private SortOrderItem[] _Sort = new SortOrderItem[] { new SortOrderItem(StorageItemColumn.itemtype, StorageSortOrder.asc), new SortOrderItem( StorageItemColumn.name,  StorageSortOrder.asc) };
        
        public int Compare(StorageItem x, StorageItem y)
        {
            try
            {
                int coef = 1;
                if (_Sort == null) return x.CompareTo(y);
                long ret = 0;
                foreach (var c in _Sort)
                {
                    coef = c.Order == StorageSortOrder.asc ? 1 : -1;
                    switch (c.Column)
                    {
                        case StorageItemColumn.name:
                            ret = x.Directory.CompareTo(y.Directory) * -1;
                            if (ret == 0) ret = string.Compare(x.Name, y.Name) * coef;
                            break;
                        case StorageItemColumn.date:
                            if (!x.ModificationDate.HasValue && !x.ModificationDate.HasValue) ret = 0;
                            else if (x.ModificationDate.HasValue && !y.ModificationDate.HasValue) ret = -1 * coef;
                            else if (!x.ModificationDate.HasValue && y.ModificationDate.HasValue) ret = 1 * coef;
                            else ret = x.ModificationDate.Value.CompareTo(y.ModificationDate.Value) * coef;
                            break;
                        case StorageItemColumn.length:
                            ret = (y.Length - x.Length) * coef;
                            break;
                        case StorageItemColumn.type:

                            ret = x.FileType.CompareTo(y.FileType);
                            break;
                        case StorageItemColumn.itemtype:
                            ret = x.Directory.CompareTo(y.Directory)*-1;
                            break;
                    }
                    if (ret != 0)
                    {
                        if (ret < 0) return -1;
                        else return 1;
                    }
                }
                return 0;
            }
            catch(Exception err)
            {
                throw err;
            }
        }
        public static StorageItemComparer GetComparer(SortOrderItem[] sort)
        {
            var comparer = new StorageItemComparer()
            { _Sort = sort };
            return comparer;
        }
    }
    public class StorageItem : IComparable<StorageItem>
    {
        private StorageContainer _Container = null;
        
        public StorageItem(StorageContainer container, string name)
        {
            _Container = container;
            Name = name;
            ModificationDate = null;
            CreationDate = null;
            VersionId = "";
            FileType = "";
        }

        public string VersionId { get; set; }
        public string Name { get; private set; }
        public bool Directory { get; set; }
        public DateTime? ModificationDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public long Length { get; set; }
        public string FileType { get; set; }
 
        public override string ToString()
        {
            return Name;
        }

       

        public int CompareTo(StorageItem other)
        {
            return string.Compare(Name, other.Name);
        }
    }
}
