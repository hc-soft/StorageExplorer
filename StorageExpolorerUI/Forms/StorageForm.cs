using Microsoft.Win32;
using StorageExplorer.Forms;
using StorageExplorer.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static StorageExplorer.Helper.StorageItemComparer;

namespace StorageExplorer.Forms
{
    public partial class StorageForm : ChildForm
    {
        private long _OperationStartTime = 0;
        private Helper.IStorageContainer _Container = null;
        private SortOrderItem[] _Sort = null;
        private bool _SearchInProgress = false;
        private bool _ShiftDown = false;
        private static Dictionary<string, string> _FileTypes = null;
        private Dictionary<int,ListViewItem> _ItemCache = new Dictionary<int,ListViewItem>();
        public delegate void RefreshContainerDelegate();
        public RefreshContainerDelegate ExecuteRefreshContainer;
        

        public static async Task<StorageForm> Create(IStorageContainer container, Form mdiParent) 
        {
            StorageForm storageForm=null;
            try
            {
                
                storageForm = new StorageForm(container);
                //await container.RefreshAsync();
                
                
                storageForm.Show();
                storageForm.MdiParent = mdiParent;
                await storageForm.RefreshContainerAsync(true);
                return storageForm;
            }
            catch(Exception err)
            {
                if (storageForm != null)
                {
                    storageForm.Close();
                    storageForm.Dispose();
                }
                throw err;
            }
            finally
            {
                
            }
        }

        public StorageForm(Helper.IStorageContainer container) : base()
        {
            InitializeComponent();
            _Container = container.Clone();
            
            _Container.AssociatedFormId = Id;
            Text = $"{_Container.Connection.Name} > {_Container.Name}";
            SearchStartWith = true;
            _Container.Refreshed += _Container_Refreshed;
            _Container.TempFileExists += _Container_TempFileExists;
            breadcrumbControl1.Change += BreadcrumbControl1_Change;
            if (_FileTypes==null)
                _FileTypes = GetRegistryFileTypes();
            EnableDisableBttons();
            _Sort = _Container.SortOrder;
            SetSortArrow();
            ExecuteRefreshContainer = new RefreshContainerDelegate(ExecuteRefreshContainerMethode);

            SetControlTooltip(SearchButton, "Filter List", "Click here to filter list with filter defined in box");
            SetControlTooltip(uploadButton, "Upload File", "Click here to upload a file in this folder");
            SetControlTooltip(createFolderButton, "Create new folder", "Click here to create a new subfolder in this folder");
            SetControlTooltip(ResetFilterButton, "Remove Filter", "Click here to clear the filter");
            SetControlTooltip(searchTextbox, "Filter List", "Enter text to filter");

            foreach(ToolStripMenuItem i in contextMenuStrip1.Items)
            {
               if (i.DropDownItems.Count>0)
                {
                    i.DropDownItemClicked += SubItem_DropDownItemClicked;
                    foreach(ToolStripMenuItem subItem in i.DropDownItems)
                    {
                        subItem.DropDownItemClicked += SubItem_DropDownItemClicked;
                    }
                }
            }
        }

        private async void SubItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            var tag = (e.ClickedItem as ToolStripMenuItem).Tag;
            contextMenuStrip1.Hide();
            var action = tag == null ? "" : tag.ToString();
            await ContextMenuClick(action);
        }

        private async void ExecuteRefreshContainerMethode()
        {
            await RefreshContainerAsync();
        }

        private void  SetControlTooltip(Control control, string title,string tip)
        {
            ToolTip buttonToolTip = new ToolTip();
            buttonToolTip.ToolTipTitle = title;
            buttonToolTip.UseFading = true;
            buttonToolTip.UseAnimation = true;
            buttonToolTip.IsBalloon = true;
            buttonToolTip.ShowAlways = true;
            buttonToolTip.AutoPopDelay = 5000;
            buttonToolTip.InitialDelay = 1000;
            buttonToolTip.ReshowDelay = 500;
            buttonToolTip.SetToolTip(control, tip);
        }

        private void EnableDisableBttons()
        {
            
            uploadButton.Enabled = !_Container.Readonly && !_SearchInProgress;
            SearchButton.Enabled = !_SearchInProgress;

            menuPaste.Enabled = !_Container.Readonly && !_SearchInProgress;
            menuDelete.Enabled = !_Container.Readonly && !_SearchInProgress;
            menuRename.Enabled = !_Container.Readonly && !_SearchInProgress;

        }

        private bool _Container_TempFileExists(string name)
        {
            if (MessageBox.Show($"File '{name}' already exists do you want to overwrite and loose changes?", "Open File", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
                return true;
            else
                return false;
        }

        private async void BreadcrumbControl1_Change(string path)
        {
            this.UseWaitCursor = true;
            ElementCount.Text = $"Refreshing folder...";
            _OperationStartTime = Environment.TickCount;
            await _Container.ChangeDirectory(path, false);
        }

        private async Task _Container_Refreshed(StorageContainer container, string folder)
        {
            if (ContentView.VirtualMode)
                await RefreshListVirtual();
            else
                await RefreshList();
        }

        private async void ContentView_DoubleClick(object sender, EventArgs e)
        {
            await ChangeDir();

        }


        private async Task ChangeDir()
        {
            try
            {
                
                this.UseWaitCursor = true;
                
              
                var item = SelectedItem.Item;
                ElementCount.Text = $"Refreshing folder...";
                _OperationStartTime = Environment.TickCount;
                if (SelectedItem.Type == SelectionItem.ItemType.root)
                {

                    ContentView.VirtualListSize = 0;
                   
                    await _Container.ChangeDirectory("..");
                }
                else if  (SelectedItem.Type == SelectionItem.ItemType.directory)
                    {
                    ContentView.VirtualListSize = 0;
                   
                    await _Container.ChangeDirectory(item.Name);
                }
                else if (SelectedItem.Type == SelectionItem.ItemType.file)
                {
                    await OpenAsync(item);
                }

            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message, "Change Folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ContentView_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            try
            {
                int index = _Container.CurrentFolder==""?e.ItemIndex:e.ItemIndex-1;
                if (e.ItemIndex==0 && _Container.CurrentFolder!="")
                {
                    e.Item = new ListViewItem("..");
                    e.Item.ImageIndex = 1;
                    e.Item.Tag = null;
                    e.Item.SubItems.Add("");
                    e.Item.SubItems.Add("");
                    e.Item.SubItems.Add("");
                    
                }
                else if (index >= _Container.Items.Count)
                {
                    e.Item = new ListViewItem();
                    e.Item.SubItems.Add("");
                    e.Item.SubItems.Add("");
                    e.Item.SubItems.Add("");
                    return;
                }
                else if (_ItemCache.ContainsKey(index))
                    e.Item = _ItemCache[index];
                else
                {
                    var item = _Container.Items[index];
                    e.Item = new ListViewItem(item.Name);
                    ImageList imageList = ContentView.SmallImageList;
                    if (!item.Directory)
                    {
                        var fileType = "";
                        var ext = Path.GetExtension(item.Name);
                        if (ext == "")
                            e.Item.ImageIndex = 0;
                        else if (!imageList.Images.ContainsKey(ext))
                        {
                            var finfo = GetFileInfo(item.Name, true, true);

                            if (finfo.Icon == null)
                                e.Item.ImageIndex = 0;
                            else
                            {
                                var bm = finfo.Icon.ToBitmap();
                                bm.MakeTransparent(Color.Black);
                                imageList.Images.Add(ext, bm);
                            }
                            fileType = finfo.Type;
                        }
                        if (e.Item.ImageIndex != 0)
                            e.Item.ImageIndex = imageList.Images.IndexOfKey(ext);

                        if (_FileTypes.ContainsKey(ext))
                            fileType = _FileTypes[ext];
                        else if (ext.Length > 1)
                            fileType = $"{ext.ToUpper().Substring(1)} File";
                        else
                            fileType = "Unknown";
                        e.Item.SubItems.Add(item.ModificationDate.Value.ToLocalTime().ToString());
                        e.Item.SubItems.Add(item.Length.FormatFileLength());
                        e.Item.SubItems.Add(fileType.FirstCharToUpper());

                    }
                    else
                    {

                        e.Item.ImageIndex = 1;
                        e.Item.SubItems.Add("");
                        e.Item.SubItems.Add("");
                        e.Item.SubItems.Add("");
                    }
                    e.Item.Tag = item;
                    //_ItemCache[index] = e.Item;
                }
            }
            catch(Exception err)
            {
                var er = err.Message;
            }
        }

        private string GetOperationDuration()
        {
            if (_OperationStartTime == 0) return "";
            var diff = (Environment.TickCount - _OperationStartTime);
            
            _OperationStartTime = 0;
            return $"{diff} ms";
            
        }
        private void SetSortArrow(ColumnHeader head, StorageSortOrder order)
        {
            const string ascArrow = " ▲";
            const string descArrow = " ▼";

            // remove arrow
            if (head.Text.EndsWith(ascArrow) || head.Text.EndsWith(descArrow))
                head.Text = head.Text.Substring(0, head.Text.Length - 2);

            // add arrow
            switch (order)
            {
                case StorageSortOrder.asc: head.Text += ascArrow; break;
                case StorageSortOrder.desc: head.Text += descArrow; break;
            }
        }

        private void SetSortArrow()
        {
            const string ascArrow = " ▲";
            const string descArrow = " ▼";
            foreach (ColumnHeader col in ContentView.Columns)
            {
                if (col.Text.EndsWith(ascArrow) || col.Text.EndsWith(descArrow))
                    col.Text = col.Text.Substring(0, col.Text.Length - 2);
            }
            // add arrow
            foreach (var sort in _Sort)
            {
                switch(sort.Column)
                {
                    case StorageItemColumn.name:
                        SetSortArrow(ContentView.Columns[0], sort.Order);
                        break;
                    case StorageItemColumn.date:
                        SetSortArrow(ContentView.Columns[1], sort.Order);
                        break;
                    case StorageItemColumn.length:
                        SetSortArrow(ContentView.Columns[2], sort.Order);
                        break;
                    case StorageItemColumn.type:
                        SetSortArrow(ContentView.Columns[3], sort.Order);
                        break;

                }

            }
        }

        public async Task RefreshListVirtual()
        {
            try
            {
                ContentView.VirtualListSize = 0;
                _ItemCache.Clear();
                if (_SearchInProgress) return;
                _SearchInProgress = true;
                EnableDisableBttons();
                this.UseWaitCursor = true;
                breadcrumbControl1.InitPath(_Container.Name, _Container.CurrentFolder);
                int fileCount = _Container.Items.Where(x => !x.Directory).Count();
                int folderCount = _Container.Items.Where(x => x.Directory).Count();

                ElementCount.Text = $"{fileCount} File(s) / {folderCount} Folder(s) ({GetOperationDuration()})";
                ContentView.VirtualListSize = _Container.CurrentFolder == "" ? _Container.Items.Count : _Container.Items.Count + 1;
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Refresh List", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _SearchInProgress = false;
                EnableDisableBttons();
            }
        }

        public async Task RefreshList()
        {
            try
            {
                if (_SearchInProgress) return;
                _SearchInProgress = true;
                EnableDisableBttons();
                int folderCount = 0; int fileCount = 0;
                this.UseWaitCursor = true;
                ContentView.Items.Clear();

                if (_Container.CurrentFolder != "")
                {
                    var back = ContentView.Items.Add("..", 1);
                    back.Tag = null;
                }
                ImageList imageList = ContentView.SmallImageList;
                foreach (var item in _Container.Items)
                {
                    var newItem = ContentView.Items.Add(item.Name);

                    if (!item.Directory)
                    {
                        var fileType = "";
                        var ext = Path.GetExtension(item.Name);
                        if (ext == "")
                            newItem.ImageIndex = 0;
                        else if (!imageList.Images.ContainsKey(ext))
                        {
                            var finfo = GetFileInfo(item.Name, true, true);

                            if (finfo.Icon == null)
                                newItem.ImageIndex = 0;
                            else
                            {
                                var bm = finfo.Icon.ToBitmap();
                                bm.MakeTransparent(Color.Black);
                              imageList.Images.Add(ext,bm);
                            }
                            fileType = finfo.Type;
                        }
                        if (newItem.ImageIndex!=0)
                            newItem.ImageIndex = imageList.Images.IndexOfKey(ext);

                        if (_FileTypes.ContainsKey(ext))
                            fileType = _FileTypes[ext];
                        else if (ext.Length > 1)
                            fileType = $"{ext.ToUpper().Substring(1)} File";
                        else
                            fileType = "Unknown";
                        newItem.SubItems.Add(item.ModificationDate.Value.ToLocalTime().ToString());
                        newItem.SubItems.Add(item.Length.FormatFileLength());
                        newItem.SubItems.Add(fileType.FirstCharToUpper());
                        fileCount++;
                    }
                    else
                    {
                        
                        newItem.ImageIndex = 1;
                        folderCount++;
                    }
                    newItem.Tag = item;
                }
                breadcrumbControl1.InitPath(_Container.Name, _Container.CurrentFolder);
                ElementCount.Text = $"{fileCount} File(s) / {folderCount} Folder(s) ({GetOperationDuration()})";
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message, "Refresh List", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _SearchInProgress = false;
                EnableDisableBttons();
            }
        }

        

        private async void StorageForm_Load(object sender, EventArgs e)
        {
            //UseWaitCursor = true;
        }


        private void DoSearch()
        {
            if (_Container.IsRefreshInProgress || _SearchInProgress) return;
            UseWaitCursor = true;
            _OperationStartTime = Environment.TickCount;
            ElementCount.Text = $"Refreshing folder...";
            _Container.FilterModeStartsWith = SearchStartWith;
            _Container.Filter = searchTextbox.Text;
            
        }
        private async void SearchButton_Click(object sender, EventArgs e)
        {
            DoSearch();
            
        }
        private async void UploadButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (await UploadFile(openFileDialog1.FileName))
                {
                    UseWaitCursor = true;
                    await RefreshContainerAsync();
                }
               
            }
        }

       public string CurrentFolder
        {
            get
            {
                if (_Container != null)
                    return _Container.CurrentFolder;
                else
                    return "";
            }
        }

        private async void contextMenuStrip1_Click(object sender, EventArgs e)
        {

        }

        public async Task OpenAsync(StorageItem item)
        {
            try
            {
                bool uncompress = _Container.IsCompressedFileSupported(item.Name);
                await _Container.OpenAsync(item.Name, uncompress,this);
            }
            catch(Exception err)
            {
                MessageBox.Show($"Error opening file {item.Name} {err.Message}", "Open a file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        public async Task Download(StorageItem item)
        {
            saveFileDialog1.Title = "Download a file";
            saveFileDialog1.FileName = item.Name;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    await _Container.DownloadAsync(item.Name, saveFileDialog1.FileName);

                }
                catch (Exception err)
                {
                    MessageBox.Show(err.Message, "Download file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        public async Task DownloadFiles(StorageItem[] items)
        {
            folderBrowserDialog1.Description = "Download files";

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    UseWaitCursor = true;
                    foreach (var item in items)
                    {

                        var destFile = Path.Join(folderBrowserDialog1.SelectedPath,  item.Name.Split('/').TakeLast(1).FirstOrDefault());
                        await _Container.DownloadAsync(item.Name, destFile);
                    }
                }
                catch (Exception err)
                {
                    MessageBox.Show(err.Message, "Download file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    UseWaitCursor = false;
                }
            }

        }

        public async Task DownloadFolder(StorageItem item)
        {
            folderBrowserDialog1.Description = "Download files";
            
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    UseWaitCursor = true;
                    await _Container.DownloadFolderAsync(item.Name, folderBrowserDialog1.SelectedPath);

                }
                catch (Exception err)
                {
                    MessageBox.Show(err.Message, "Download folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    UseWaitCursor = false;
                }
            }

        }


        public async Task Delete(StorageItem[] items)
        {
            DialogResult res;
            if (items.Length == 0) return;
            int folders = items.Count(x => x.Directory);
            int files = items.Count(x => !x.Directory);

            if (files == 1 && folders==0)
                res = MessageBox.Show($"Do you want to Delete file '{items[0].Name}'?", "Delete File/Folder", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
            else if (files == 0 && folders==1)
                res = MessageBox.Show($"Do you want to Delete folder '{items[0].Name}'?", "Delete File/Folder", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
            else if (files>1 && folders==0)
                res = MessageBox.Show($"Do you want to Delete {files} selected files?", "Delete File/Folder", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
            else if (files ==0 && folders >1)
                res = MessageBox.Show($"Do you want to Delete {folders} selected folders?", "Delete File/Folder", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
            else
                res = MessageBox.Show($"Do you want to Delete {files} selected files and {folders} selected folders?", "Delete File/Folder", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
            
            if (res == DialogResult.OK)
            {
                try
                {
                    UseWaitCursor = true;
                    
                    foreach (var item in items)
                    {
                        if (item.Directory)
                            await _Container.DeleteFolderAsync(item.Name);
                        else
                            await _Container.DeleteAsync(item.Name);
                    }
                    await RefreshContainerAsync();
                }
                catch (Exception err)
                {
                    UseWaitCursor = false;
                    MessageBox.Show(err.Message, "Delete file/folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    
                }
            }

        }

        public async Task DeleteFolder(StorageItem item)
        {
            if (MessageBox.Show($"Do you want to Delete folder '{item.Name}'", "Delete Folder", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
            {
                try
                {
                    UseWaitCursor = true;
                    await _Container.DeleteFolderAsync(item.Name);
                    await RefreshContainerAsync();
                }
                catch (Exception err)
                {
                    MessageBox.Show(err.Message, "Download file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    UseWaitCursor = true;
                }
            }

        }
        public async Task Clone(StorageItem item)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("New name", "Clone File", item.Name, 0, 0);

            if (input != "")
            {
                await _Container.CopyAsync(item.Name, input);
                await RefreshContainerAsync();
            }

        }

        public async Task RefreshContainerAsync(bool throwError=false)
        {
            try
            {
                ElementCount.Text = $"Refreshing folder...";
                _OperationStartTime = Environment.TickCount;
                UseWaitCursor = true;
                await _Container.RefreshAsync();
            }
            catch (Exception err)
            {
                UseWaitCursor = false ;
                ElementCount.Text = $"Error refreshing folder";
                if (throwError) throw err;
                else MessageBox.Show(err.Message, "Refresh Folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                
            }
        }
        public async Task Rename(StorageItem item)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("New name", "Rename File", item.Name, 0, 0);

            if (input != "")
            {
                await _Container.RenameAsync(item.Name, input);
                _Container.RefreshAsync();
            }

        }

        public async Task RenameFolder(StorageItem item)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("New name", "Rename Folder", item.Name, 0, 0);

            if (input != "")
            {
                await _Container.RenameFolderAsync(item.Name, input);
                await RefreshContainerAsync();
            }

        }
        private async Task ShowVersions(StorageItem item)
        {
            try
            {


                var versions = await _Container.GetVersionsAsync(item.Name);
                var versionToRestore = VersionForm.ShowDialog(item.Name, versions);
                if (versionToRestore != null)
                {
                    var ext = Path.GetExtension(item.Name);
                    saveFileDialog1.FileName = $"{Path.GetFileNameWithoutExtension(item.Name)}_{versionToRestore.ModificationDate.Value.ToString("yyyyMMddHHmmss")}{ext}";
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        await _Container.DownloadVersionAsync(versionToRestore, saveFileDialog1.FileName);
                    }
                }
            }
            catch(Exception err)
            {
                MessageBox.Show($"Error getting version : {err.Message}", "Get previous version", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private async Task CreateSasUrl(StorageItem item)
        {
            CreateSASDialog.ShowDialog(_Container, item.Name);



        }

        public async Task Paste()
        {
            if (FileClipboard.Copied != null)
            {
                string destFile = "";
                if (SelectedItem.Type == SelectionItem.ItemType.directory) destFile = SelectedItem.Item.Name + "/";
                destFile += FileClipboard.Copied.RemoteFile.Split('/').Last();

                if (FileClipboard.Copied.Container.Key != this._Container.Key)
                {
                    string tempFile = "";
                    try
                    {
                        
                        tempFile = Path.GetTempFileName();
                        await FileClipboard.Copied.Container.DownloadAsync("/"+FileClipboard.Copied.FullPath, tempFile);
                        await _Container.UploadAsync(tempFile, destFile);
                    }
                    catch(Exception err)
                    {
                        throw new IOException($"Error Copy/Paste from different containers : {err.Message}", err);
                    }
                    finally
                    {
                        if (File.Exists(tempFile)) File.Delete(tempFile);
                    }
                }
                else
                    await _Container.CopyAsync("/"+FileClipboard.Copied.FullPath, destFile);
                await RefreshContainerAsync();
            }

        }

        public class SelectionItem
        {
            public StorageItem Item { get; set; }
            public enum ItemType { file, directory, root, none, multi, multifile, multidir  }
            public ItemType Type {get;set;}
        }

        private int SelectionCount
        {
            get
            {
                return ContentView.SelectedIndices.Count;
            }
        }

        private SelectionItem[] SelectedItems
        {
            get
            {
                List<SelectionItem> items = new List<SelectionItem>();
                foreach(int si in ContentView.SelectedIndices)
                {
                    var sitem = ContentView.Items[si];
                    var sel = new SelectionItem();
                    if (sitem.Text != "..")
                        
                    {
                        sel.Item = sitem.Tag as StorageItem;
                        if (sel.Item != null)
                            sel.Type = sel.Item.Directory ? SelectionItem.ItemType.directory : SelectionItem.ItemType.file;
                        items.Add(sel);
                    }
                    
                }


                return items.ToArray();
            }
        }
       
        private SelectionItem SelectedItem
        {
            get
            {
                var sel = new SelectionItem();
                if (ContentView.SelectedIndices.Count == 1)
                {
                    var selectedIndex = ContentView.SelectedIndices[0];
                    var selected = ContentView.Items[selectedIndex];
                    
                    if (selected.Text == "..")
                        sel.Type = SelectionItem.ItemType.root;
                    else
                    {
                        sel.Item = selected.Tag as StorageItem;
                        if (sel.Item != null)
                            sel.Type = sel.Item.Directory ? SelectionItem.ItemType.directory : SelectionItem.ItemType.file;

                    }

                }
                else
                {
                    bool onlyFile = true;bool onlyDir = true;
                    foreach(int index in  ContentView.SelectedIndices)
                    {
                        var i = ContentView.Items[index];
                        if (i.Text == "..")
                        {
                            sel.Type = SelectionItem.ItemType.root;
                            break;
                        }
                        var item = i.Tag as StorageItem;
                        
                        if (item.Directory) onlyFile = false;
                        else onlyDir = false;
                    }
                    if (onlyFile) sel.Type = SelectionItem.ItemType.multifile;
                    else if (onlyDir) sel.Type = SelectionItem.ItemType.multidir;
                    else sel.Type = SelectionItem.ItemType.multi;
                }
                return sel;
            }
        }
        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            var sel = SelectedItem;
            if (SelectedItem.Type == SelectionItem.ItemType.root || _SearchInProgress)
                e.Cancel = true;
            else
                e.Cancel = false;
            if (SelectedItems.Length > 1)
            {
                menuOpen.Enabled = false;
                menuDownload.Enabled = true;
                menuCopy.Enabled = false;
                menuPaste.Enabled = FileClipboard.Copied != null;
                menuRename.Enabled = false;
                menuDelete.Enabled = true;
                menuClone.Enabled = false;
                menuVersion.Enabled = false;
                menuSasUrl.Enabled = false;
                menuCopyToClipboard.Enabled = true;
            }
            else
            {
                if (SelectedItems.Length==1)
                {
                    menuCopyToClipboard.Enabled = true;
                }
                if (sel.Type == SelectionItem.ItemType.directory)
                {
                    menuOpen.Enabled = true;
                    menuDownload.Enabled = SelectedItems.Length == 1;
                    menuCopy.Enabled = false;
                    menuPaste.Enabled = FileClipboard.Copied != null;
                    menuRename.Enabled = !_Container.Readonly && SelectedItems.Length == 1;
                    menuDelete.Enabled = !_Container.Readonly && SelectedItems.Length == 1;
                    menuClone.Enabled = false;
                    menuVersion.Enabled = false;
                    menuSasUrl.Enabled = false;
                }
                else if (sel.Type == SelectionItem.ItemType.file)
                {
                    menuOpen.Enabled = SelectedItems.Length == 1;
                    menuDownload.Enabled = SelectedItems.Length == 1;
                    menuDelete.Enabled = !_Container.Readonly && SelectedItems.Length == 1;
                    menuPaste.Enabled = false;
                    menuRename.Enabled = !_Container.Readonly && SelectedItems.Length == 1;
                    menuCopy.Enabled = !_Container.Readonly && SelectedItems.Length == 1;
                    menuClone.Enabled = !_Container.Readonly && SelectedItems.Length == 1;
                    menuVersion.Enabled = true;
                    menuSasUrl.Enabled = true;
                }
                else
                {
                    menuOpen.Enabled = true;
                    menuDownload.Enabled = false;
                    menuCopy.Enabled = false;
                    menuPaste.Enabled = FileClipboard.Copied != null;
                    menuRename.Enabled = false;
                    menuDelete.Enabled = !_Container.Readonly && SelectedItems.Length == 1;
                    menuClone.Enabled = false;
                    menuVersion.Enabled = false;
                    menuSasUrl.Enabled = false;
                }
            }
        }
        private async Task ContextMenuClick(string action)
        {
            var selected = SelectedItem;
            var item = selected.Item;
            var items = SelectedItems.Where(x => x.Type != SelectionItem.ItemType.root).Select(x => x.Item).ToArray();
            if (selected.Type == SelectionItem.ItemType.root)
            {
                return;
            }
            switch (action)
            {
                case "open":
                    if (selected.Type == SelectionItem.ItemType.directory)
                        ChangeDir();
                    else if (selected.Type == SelectionItem.ItemType.file)
                        await OpenAsync(item);
                    break;
                case "down":
                    if (selected.Type == SelectionItem.ItemType.directory)
                        await DownloadFolder(item);
                    else if (selected.Type == SelectionItem.ItemType.file)
                        Download(item);
                    else
                        DownloadFiles(SelectedItems.Where(x => x.Type == SelectionItem.ItemType.file).Select(x => x.Item).ToArray());
                    break;
                case "del":
                    Delete(items);
                    break;
                case "ren":
                    if (selected.Type == SelectionItem.ItemType.directory)
                        await RenameFolder(item);
                    else if (selected.Type == SelectionItem.ItemType.file)
                        await Rename(item);

                    break;
                case "copy":
                    if (selected.Type == SelectionItem.ItemType.file)
                        FileClipboard.Copy(new EditedItem() { Container = _Container, RemoteFile = item.Name, TempFile = "", RemotePath = _Container.CurrentFolder });
                    break;
                case "paste":
                    Paste();
                    break;
                case "clone":
                    if (selected.Type == SelectionItem.ItemType.file)
                        Clone(item);
                    break;
                case "versions":
                    if (selected.Type == SelectionItem.ItemType.file)
                        ShowVersions(item);
                    break;
                case "sas":
                    if (selected.Type == SelectionItem.ItemType.file)
                        CreateSasUrl(item);
                    break;
                case "copyname":
                    Clipboard.SetText(SelectedItem.Item.Name);
                    break;
                case "copypath":
                    Clipboard.SetText(SelectedItem.Item.Directory + "/" + SelectedItem.Item.Name);
                    break;
            }

        }
        private async void contextMenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            var tag = (e.ClickedItem as ToolStripMenuItem).Tag;
            contextMenuStrip1.Hide();
            var action = tag == null ? "" : tag.ToString();
            await ContextMenuClick(action);
          
        }


        

        private async void ContentView_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            var column = StorageItemColumn.name;
            var columnInfo = ContentView.Columns[e.Column];
            switch(columnInfo.Tag.ToString().ToLower())
            {
                case "name":
                    column = StorageItemColumn.name;
                    break;
                case "date":
                    column = StorageItemColumn.date;
                    break;
                case "length":
                    column = StorageItemColumn.length;
                    break;
                case "type":
                    column = StorageItemColumn.type;
                    break;
            }
            var ord = StorageItemComparer.StorageSortOrder.asc;
            if (_Sort!=null)
            {
                var prev = _Sort.FirstOrDefault(x => x.Column == column);
                if (prev!=null)
                {
                    ord = prev.Order == StorageItemComparer.StorageSortOrder.asc ? StorageItemComparer.StorageSortOrder.desc : StorageItemComparer.StorageSortOrder.asc;
                }
            }
            SetSortArrow();
            _Sort = new SortOrderItem[] { new SortOrderItem(StorageItemColumn.itemtype, StorageSortOrder.asc), new SortOrderItem(column, ord) };
            _Container.Sort(_Sort);
            if (ContentView.VirtualMode)
                await RefreshListVirtual();
            else
                await RefreshList();
        }

        private void searchTextbox_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            
        }

        private void searchTextbox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DoSearch();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                searchTextbox.Text = "";
                DoSearch();
            }
        }

        private void ContentView_DragDrop(object sender, DragEventArgs e)
        {

        }

        private void StorageForm_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Link;
            }
            else
                e.Effect = DragDropEffects.None;
        }

        private void StorageForm_DragEnter(object sender, DragEventArgs e)
        {

        }

        public class SHFileInfo
        {
            public Icon Icon { get; set; }
            public string Name { get; set; }
            public string Type { get; set; }
        }

        /// <summary>
        /// Returns an icon for a given file - indicated by the name parameter.
        /// </summary>
        /// <param name="name">Pathname for file.</param>
        /// <param name="size">Large or small</param>
        /// <param name="linkOverlay">Whether to include the link icon</param>
        /// <returns>System.Drawing.Icon</returns>
        public static SHFileInfo GetFileInfo(string name, bool small, bool linkOverlay)
        {

            SHFileInfo info = new SHFileInfo();

            var shfi = new Shell32.Shfileinfo();
            var flags = Shell32.ShgfiIcon | Shell32.ShgfiUsefileattributes|Shell32.ShgfiTypename;
            
            if (linkOverlay) flags += Shell32.ShgfiLinkoverlay;
            /* Check the size specified for return. */
            if (small)
                flags += Shell32.ShgfiSmallicon;
            else
                flags += Shell32.ShgfiLargeicon;
            Shell32.SHGetFileInfo(name,
                Shell32.FileAttributeNormal,
                ref shfi,
                (uint)Marshal.SizeOf(shfi),
                flags);
            // Copy (clone) the returned icon to a new object, thus allowing us to clean-up properly
            
            var icon = (Icon)Icon.FromHandle(shfi.hIcon).Clone();
          
            User32.DestroyIcon(shfi.hIcon);     // Cleanup
            info.Icon = icon;
            info.Name = shfi.szDisplayName;
            info.Type = shfi.szTypeName;
            return info;
        }
        private Dictionary<string, string> GetRegistryFileTypes()
        {
            Dictionary<string, string> results = new Dictionary<string, string>();

            using (RegistryKey rootKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Explorer\KindMap"))
                if (rootKey != null)
                    foreach (string currSubKey in rootKey.GetValueNames())
                        results.Add(currSubKey, rootKey.GetValue(currSubKey).ToString());

            return results;
        }
        private async Task<bool> UploadFile(string localFile)
        {
            var filename = Path.GetFileName(localFile);
            bool toUpload = true;
            if (await _Container.FileExistsAsync(filename))
            {
                toUpload = MessageBox.Show($"File '{filename}' already exists. Do you want to overwrite it?", "Upload File", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            }
            if (toUpload)
            {
                try
                {
                    await _Container.UploadAsync(localFile, filename,null,false);
                    return true;
                }
                catch (Exception err)
                {
                    MessageBox.Show($"Error upload file '{filename}' : {err.Message}", "Upload File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return false;
        }
        private async void StorageForm_DragDrop(object sender, DragEventArgs e)
        {
            int count = 0;
            string[] files = e.Data.GetData(DataFormats.FileDrop) as string[]; // get all files droppeds  
            if (files != null && files.Any())
            {
                foreach (var f in files)
                {
                    if (await UploadFile(f))
                        count++;


                }
                // Don't use await as no need to wait...
                if (count > 0)
                {
                    UseWaitCursor = true;
                    _Container.RefreshAsync();
                }
            }
            
        }
        public string Key { get { return _Container.Key; } }
        private void StorageForm_DragLeave(object sender, EventArgs e)
        {

        }

        private void StorageForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            (MdiParent as MainForm).OnCloseStorage(this);
        }

        /// <summary>
        /// Handle Drag to Explorer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void ContentView_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.Clicks == 1 && Control.ModifierKeys== Keys.Shift)
            {
                string tempFolder = Path.Join(StorageWatcher.GetTempFolder(), "draggedFiles");
                var sel = ContentView.GetItemAt(e.X, e.Y);

                System.Collections.Specialized.StringCollection filePath = new System.Collections.Specialized.StringCollection();
                if (SelectionCount > 0)
                {
                    try
                    {
                        foreach (SelectionItem f in SelectedItems)
                        {

                            if (!Directory.Exists(tempFolder)) Directory.CreateDirectory(tempFolder);
                            var destFile = Path.Combine(tempFolder, f.Item.Name);
                            if (File.Exists(destFile))
                            {
                                var fInfo = new FileInfo(destFile);
                                if (fInfo.Length == f.Item.Length && fInfo.LastWriteTimeUtc >= f.Item.ModificationDate) return;
                            }
                            await _Container.DownloadAsync(f.Item.Name, destFile);
                            filePath.Add(destFile);

                        }

                        DataObject dataObject = new DataObject();
                        dataObject.SetFileDropList(filePath);
                        dataObject.SetData(DataFormats.StringFormat, filePath);
                        ContentView.DoDragDrop(dataObject, DragDropEffects.Move);
                    }
                    catch (Exception err)
                    {
                        MessageBox.Show($"Error Drag File: {err.Message}", "Drag/Drop file(s)", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void createFolderButton_Click(object sender, EventArgs e)
        {
            var newFolder= AddFolderForm.ShowFolderDialog();
            if (newFolder!=null && newFolder!="")
            {
                _Container.CreateFolder(newFolder);
            }
        }

        private void StorageForm_KeyDown(object sender, KeyEventArgs e)
        {
            _ShiftDown=e.Shift;
        }

        private void StorageForm_KeyUp(object sender, KeyEventArgs e)
        {
            _ShiftDown = false;

            

        }

        private void StorageForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void ContentView_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && SelectedItems.Length > 0)
                Delete(SelectedItems.Where(x => x.Type != SelectionItem.ItemType.root).Select(x => x.Item).ToArray());
            else if (e.KeyCode == Keys.A)
                Helper.NativeMethods.SelectAllItems(ContentView);
        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ResetFilterButton_Click(object sender, EventArgs e)
        {
            searchTextbox.Text = "";
            DoSearch();
        }
        public bool SearchStartWith { get { return searchModeButton.ImageKey != "search_contain_16.png"; } set { if (value) searchModeButton.ImageKey = "search_start_16.png"; else searchModeButton.ImageKey = "search_contain_16.png"; } }
        private void searchModeButton_Click(object sender, EventArgs e)
        {
            SearchStartWith = !SearchStartWith;
        }
    }
}
