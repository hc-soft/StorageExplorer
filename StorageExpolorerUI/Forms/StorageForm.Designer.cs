

using StorageExplorer.Helper;

namespace StorageExplorer.Forms
{
    partial class StorageForm
    {

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;



        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }





        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StorageForm));
            this.ContentView = new System.Windows.Forms.ListView();
            this.columnName = new System.Windows.Forms.ColumnHeader();
            this.columnDate = new System.Windows.Forms.ColumnHeader();
            this.columnSize = new System.Windows.Forms.ColumnHeader();
            this.columnType = new System.Windows.Forms.ColumnHeader();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDownload = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPaste = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRename = new System.Windows.Forms.ToolStripMenuItem();
            this.menuClone = new System.Windows.Forms.ToolStripMenuItem();
            this.menuVersion = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSasUrl = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCopyToClipboard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCopyNameToClipboard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCopyPathToClipboard = new System.Windows.Forms.ToolStripMenuItem();
            this.ContentImages = new System.Windows.Forms.ImageList(this.components);
            this.panelTop = new System.Windows.Forms.Panel();
            this.searchTextbox = new System.Windows.Forms.TextBox();
            this.ResetFilterButton = new System.Windows.Forms.Button();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.searchModeButton = new System.Windows.Forms.Button();
            this.buttonImageList = new System.Windows.Forms.ImageList(this.components);
            this.createFolderButton = new System.Windows.Forms.Button();
            this.uploadButton = new System.Windows.Forms.Button();
            this.SearchButton = new System.Windows.Forms.Button();
            this.filterButton = new System.Windows.Forms.Button();
            this.panelBreadcrumb = new System.Windows.Forms.Panel();
            this.breadcrumbControl1 = new StorageExplorer.BreadcrumbControl();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.ElementCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.contextMenuStrip1.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.panelSearch.SuspendLayout();
            this.panelBreadcrumb.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ContentView
            // 
            this.ContentView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnName,
            this.columnDate,
            this.columnSize,
            this.columnType});
            this.ContentView.ContextMenuStrip = this.contextMenuStrip1;
            this.ContentView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ContentView.FullRowSelect = true;
            this.ContentView.GridLines = true;
            this.ContentView.Location = new System.Drawing.Point(0, 56);
            this.ContentView.Name = "ContentView";
            this.ContentView.Size = new System.Drawing.Size(800, 372);
            this.ContentView.SmallImageList = this.ContentImages;
            this.ContentView.TabIndex = 2;
            this.ContentView.UseCompatibleStateImageBehavior = false;
            this.ContentView.View = System.Windows.Forms.View.Details;
            this.ContentView.VirtualMode = true;
            this.ContentView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ContentView_ColumnClick);
            this.ContentView.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(this.ContentView_RetrieveVirtualItem);
            this.ContentView.DragDrop += new System.Windows.Forms.DragEventHandler(this.ContentView_DragDrop);
            this.ContentView.DoubleClick += new System.EventHandler(this.ContentView_DoubleClick);
            this.ContentView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.ContentView_KeyUp);
            this.ContentView.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ContentView_MouseDown);
            // 
            // columnName
            // 
            this.columnName.Tag = "name";
            this.columnName.Text = "Name";
            this.columnName.Width = 400;
            // 
            // columnDate
            // 
            this.columnDate.Tag = "date";
            this.columnDate.Text = "Date";
            this.columnDate.Width = 120;
            // 
            // columnSize
            // 
            this.columnSize.Tag = "length";
            this.columnSize.Text = "Size";
            this.columnSize.Width = 80;
            // 
            // columnType
            // 
            this.columnType.Tag = "type";
            this.columnType.Text = "Type";
            this.columnType.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnType.Width = 100;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOpen,
            this.menuDownload,
            this.menuDelete,
            this.menuCopy,
            this.menuPaste,
            this.menuRename,
            this.menuClone,
            this.menuVersion,
            this.menuSasUrl,
            this.menuCopyToClipboard});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 246);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            this.contextMenuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.contextMenuStrip1_ItemClicked);
            this.contextMenuStrip1.Click += new System.EventHandler(this.contextMenuStrip1_Click);
            // 
            // menuOpen
            // 
            this.menuOpen.Image = global::StorageExplorer.Properties.Resources.open16;
            this.menuOpen.Name = "menuOpen";
            this.menuOpen.Size = new System.Drawing.Size(180, 22);
            this.menuOpen.Tag = "open";
            this.menuOpen.Text = "&Open";
            this.menuOpen.ToolTipText = "Open selected item";
            // 
            // menuDownload
            // 
            this.menuDownload.Image = global::StorageExplorer.Properties.Resources.download16;
            this.menuDownload.Name = "menuDownload";
            this.menuDownload.Size = new System.Drawing.Size(180, 22);
            this.menuDownload.Tag = "down";
            this.menuDownload.Text = "&Download";
            this.menuDownload.ToolTipText = "Download selected item";
            // 
            // menuDelete
            // 
            this.menuDelete.Image = global::StorageExplorer.Properties.Resources.delete16;
            this.menuDelete.Name = "menuDelete";
            this.menuDelete.Size = new System.Drawing.Size(180, 22);
            this.menuDelete.Tag = "del";
            this.menuDelete.Text = "&Delete";
            this.menuDelete.ToolTipText = "Delete selected item";
            // 
            // menuCopy
            // 
            this.menuCopy.Image = global::StorageExplorer.Properties.Resources.copy16;
            this.menuCopy.Name = "menuCopy";
            this.menuCopy.Size = new System.Drawing.Size(180, 22);
            this.menuCopy.Tag = "copy";
            this.menuCopy.Text = "Copy";
            this.menuCopy.ToolTipText = "Copy selected item in clipboard";
            // 
            // menuPaste
            // 
            this.menuPaste.Image = global::StorageExplorer.Properties.Resources.paste16;
            this.menuPaste.Name = "menuPaste";
            this.menuPaste.Size = new System.Drawing.Size(180, 22);
            this.menuPaste.Tag = "paste";
            this.menuPaste.Text = "Paste";
            this.menuPaste.ToolTipText = "Paste copied item";
            // 
            // menuRename
            // 
            this.menuRename.Image = global::StorageExplorer.Properties.Resources.rename16;
            this.menuRename.Name = "menuRename";
            this.menuRename.Size = new System.Drawing.Size(180, 22);
            this.menuRename.Tag = "ren";
            this.menuRename.Text = "Rename";
            this.menuRename.ToolTipText = "Rename selected item";
            // 
            // menuClone
            // 
            this.menuClone.Image = global::StorageExplorer.Properties.Resources.clone16;
            this.menuClone.Name = "menuClone";
            this.menuClone.Size = new System.Drawing.Size(180, 22);
            this.menuClone.Tag = "clone";
            this.menuClone.Text = "Clone";
            this.menuClone.ToolTipText = "Clone selected item";
            // 
            // menuVersion
            // 
            this.menuVersion.Enabled = false;
            this.menuVersion.Image = global::StorageExplorer.Properties.Resources.clock16;
            this.menuVersion.Name = "menuVersion";
            this.menuVersion.Size = new System.Drawing.Size(180, 22);
            this.menuVersion.Tag = "versions";
            this.menuVersion.Text = "Show Versions";
            // 
            // menuSasUrl
            // 
            this.menuSasUrl.Image = global::StorageExplorer.Properties.Resources.link16;
            this.menuSasUrl.Name = "menuSasUrl";
            this.menuSasUrl.Size = new System.Drawing.Size(180, 22);
            this.menuSasUrl.Tag = "sas";
            this.menuSasUrl.Text = "Create SAS URL";
            // 
            // menuCopyToClipboard
            // 
            this.menuCopyToClipboard.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCopyNameToClipboard,
            this.menuCopyPathToClipboard});
            this.menuCopyToClipboard.Image = global::StorageExplorer.Properties.Resources.copyname_clipboard_16;
            this.menuCopyToClipboard.Name = "menuCopyToClipboard";
            this.menuCopyToClipboard.Size = new System.Drawing.Size(180, 22);
            this.menuCopyToClipboard.Text = "Copy  to Clipboard";
            this.menuCopyToClipboard.Click += new System.EventHandler(this.contextMenuStrip1_Click);
            // 
            // menuCopyNameToClipboard
            // 
            this.menuCopyNameToClipboard.Image = global::StorageExplorer.Properties.Resources.copyname_clipboard_16;
            this.menuCopyNameToClipboard.Name = "menuCopyNameToClipboard";
            this.menuCopyNameToClipboard.Size = new System.Drawing.Size(106, 22);
            this.menuCopyNameToClipboard.Tag = "copyname";
            this.menuCopyNameToClipboard.Text = "Name";
            this.menuCopyNameToClipboard.ToolTipText = "Copy File/Folder name to Clipboard";
            this.menuCopyNameToClipboard.Click += new System.EventHandler(this.contextMenuStrip1_Click);
            // 
            // menuCopyPathToClipboard
            // 
            this.menuCopyPathToClipboard.Image = global::StorageExplorer.Properties.Resources.copypath_clipboard_16;
            this.menuCopyPathToClipboard.Name = "menuCopyPathToClipboard";
            this.menuCopyPathToClipboard.Size = new System.Drawing.Size(106, 22);
            this.menuCopyPathToClipboard.Tag = "copypath";
            this.menuCopyPathToClipboard.Text = "Path";
            this.menuCopyPathToClipboard.ToolTipText = "Copy File/Folder path to Clipboard";
            this.menuCopyPathToClipboard.Click += new System.EventHandler(this.contextMenuStrip1_Click);
            // 
            // ContentImages
            // 
            this.ContentImages.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.ContentImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ContentImages.ImageStream")));
            this.ContentImages.TransparentColor = System.Drawing.Color.Black;
            this.ContentImages.Images.SetKeyName(0, "Document-Blank-icon.png");
            this.ContentImages.Images.SetKeyName(1, "Folder-icon.png");
            this.ContentImages.Images.SetKeyName(2, "search.png");
            this.ContentImages.Images.SetKeyName(3, "filter.png");
            this.ContentImages.Images.SetKeyName(4, "upload.png");
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.searchTextbox);
            this.panelTop.Controls.Add(this.ResetFilterButton);
            this.panelTop.Controls.Add(this.panelSearch);
            this.panelTop.Controls.Add(this.SearchButton);
            this.panelTop.Controls.Add(this.filterButton);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(800, 32);
            this.panelTop.TabIndex = 3;
            this.panelTop.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTop_Paint);
            // 
            // searchTextbox
            // 
            this.searchTextbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchTextbox.Location = new System.Drawing.Point(97, 0);
            this.searchTextbox.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.searchTextbox.MaxLength = 150;
            this.searchTextbox.Name = "searchTextbox";
            this.searchTextbox.Size = new System.Drawing.Size(616, 23);
            this.searchTextbox.TabIndex = 5;
            this.searchTextbox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.searchTextbox_KeyUp);
            // 
            // ResetFilterButton
            // 
            this.ResetFilterButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.ResetFilterButton.Image = global::StorageExplorer.Properties.Resources.delete16;
            this.ResetFilterButton.Location = new System.Drawing.Point(713, 0);
            this.ResetFilterButton.Name = "ResetFilterButton";
            this.ResetFilterButton.Size = new System.Drawing.Size(29, 32);
            this.ResetFilterButton.TabIndex = 7;
            this.ResetFilterButton.UseVisualStyleBackColor = true;
            this.ResetFilterButton.Click += new System.EventHandler(this.ResetFilterButton_Click);
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.searchModeButton);
            this.panelSearch.Controls.Add(this.createFolderButton);
            this.panelSearch.Controls.Add(this.uploadButton);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSearch.Location = new System.Drawing.Point(0, 0);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(97, 32);
            this.panelSearch.TabIndex = 6;
            // 
            // searchModeButton
            // 
            this.searchModeButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.searchModeButton.ImageKey = "search_start_16.png";
            this.searchModeButton.ImageList = this.buttonImageList;
            this.searchModeButton.Location = new System.Drawing.Point(67, 0);
            this.searchModeButton.Name = "searchModeButton";
            this.searchModeButton.Size = new System.Drawing.Size(30, 32);
            this.searchModeButton.TabIndex = 6;
            this.searchModeButton.UseVisualStyleBackColor = true;
            this.searchModeButton.Click += new System.EventHandler(this.searchModeButton_Click);
            // 
            // buttonImageList
            // 
            this.buttonImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.buttonImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("buttonImageList.ImageStream")));
            this.buttonImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.buttonImageList.Images.SetKeyName(0, "search_start_16.png");
            this.buttonImageList.Images.SetKeyName(1, "search_contain_16.png");
            // 
            // createFolderButton
            // 
            this.createFolderButton.Image = global::StorageExplorer.Properties.Resources.newfolder16;
            this.createFolderButton.Location = new System.Drawing.Point(29, 0);
            this.createFolderButton.Name = "createFolderButton";
            this.createFolderButton.Size = new System.Drawing.Size(30, 32);
            this.createFolderButton.TabIndex = 5;
            this.createFolderButton.UseVisualStyleBackColor = true;
            this.createFolderButton.Click += new System.EventHandler(this.createFolderButton_Click);
            // 
            // uploadButton
            // 
            this.uploadButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.uploadButton.Image = global::StorageExplorer.Properties.Resources.upload;
            this.uploadButton.Location = new System.Drawing.Point(0, 0);
            this.uploadButton.Name = "uploadButton";
            this.uploadButton.Size = new System.Drawing.Size(29, 32);
            this.uploadButton.TabIndex = 4;
            this.uploadButton.UseVisualStyleBackColor = true;
            this.uploadButton.Click += new System.EventHandler(this.UploadButton_Click);
            // 
            // SearchButton
            // 
            this.SearchButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.SearchButton.Image = global::StorageExplorer.Properties.Resources.search;
            this.SearchButton.Location = new System.Drawing.Point(742, 0);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(29, 32);
            this.SearchButton.TabIndex = 4;
            this.SearchButton.UseVisualStyleBackColor = true;
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // filterButton
            // 
            this.filterButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.filterButton.Image = global::StorageExplorer.Properties.Resources.filter;
            this.filterButton.Location = new System.Drawing.Point(771, 0);
            this.filterButton.Name = "filterButton";
            this.filterButton.Size = new System.Drawing.Size(29, 32);
            this.filterButton.TabIndex = 3;
            this.filterButton.UseVisualStyleBackColor = true;
            // 
            // panelBreadcrumb
            // 
            this.panelBreadcrumb.Controls.Add(this.breadcrumbControl1);
            this.panelBreadcrumb.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBreadcrumb.Location = new System.Drawing.Point(0, 32);
            this.panelBreadcrumb.Name = "panelBreadcrumb";
            this.panelBreadcrumb.Size = new System.Drawing.Size(800, 24);
            this.panelBreadcrumb.TabIndex = 4;
            // 
            // breadcrumbControl1
            // 
            this.breadcrumbControl1.Container = "";
            this.breadcrumbControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.breadcrumbControl1.Location = new System.Drawing.Point(0, 0);
            this.breadcrumbControl1.Name = "breadcrumbControl1";
            this.breadcrumbControl1.Path = "";
            this.breadcrumbControl1.Size = new System.Drawing.Size(800, 24);
            this.breadcrumbControl1.TabIndex = 0;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ElementCount});
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);
            this.statusStrip1.TabIndex = 5;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // ElementCount
            // 
            this.ElementCount.Name = "ElementCount";
            this.ElementCount.Size = new System.Drawing.Size(93, 17);
            this.ElementCount.Text = "0 files / 0 folders";
            // 
            // StorageForm
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ContentView);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panelBreadcrumb);
            this.Controls.Add(this.panelTop);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "StorageForm";
            this.Text = "StorageForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.StorageForm_FormClosed);
            this.Load += new System.EventHandler(this.StorageForm_Load);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.StorageForm_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.StorageForm_DragEnter);
            this.DragOver += new System.Windows.Forms.DragEventHandler(this.StorageForm_DragOver);
            this.DragLeave += new System.EventHandler(this.StorageForm_DragLeave);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.StorageForm_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.StorageForm_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.StorageForm_KeyUp);
            this.contextMenuStrip1.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelSearch.ResumeLayout(false);
            this.panelBreadcrumb.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ListView ContentView;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.ColumnHeader columnName;
        private System.Windows.Forms.ColumnHeader columnDate;
        private System.Windows.Forms.ColumnHeader columnSize;
        private System.Windows.Forms.ImageList ContentImages;
        private System.Windows.Forms.Panel panelBreadcrumb;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuOpen;
        private System.Windows.Forms.ToolStripMenuItem menuDownload;
        private System.Windows.Forms.ToolStripMenuItem menuDelete;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem menuCopy;
        private System.Windows.Forms.ToolStripMenuItem menuPaste;
        private System.Windows.Forms.ToolStripMenuItem menuRename;
        private System.Windows.Forms.TextBox searchTextbox;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Button filterButton;
        private System.Windows.Forms.Button uploadButton;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel ElementCount;
        private BreadcrumbControl breadcrumbControl;
        private System.Windows.Forms.Button createFolderButton;
        private System.Windows.Forms.ToolStripMenuItem menuClone;
        private System.Windows.Forms.ColumnHeader columnType;
        private System.Windows.Forms.ToolStripMenuItem menuVersion;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ToolStripMenuItem menuSasUrl;
        private System.Windows.Forms.Button ResetFilterButton;
        private BreadcrumbControl breadcrumbControl1;
        private System.Windows.Forms.Button searchModeButton;
        private System.Windows.Forms.ImageList buttonImageList;
        private System.Windows.Forms.ToolStripMenuItem menuCopyToClipboard;
        private System.Windows.Forms.ToolStripMenuItem menuCopyNameToClipboard;
        private System.Windows.Forms.ToolStripMenuItem menuCopyPathToClipboard;
    }
}