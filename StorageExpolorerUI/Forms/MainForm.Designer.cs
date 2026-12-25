
namespace StorageExplorer
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuConnect = new System.Windows.Forms.ToolStripMenuItem();
            this.connection1MenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.connection2MenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDatabases = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWindows = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCloseAll = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWindowsHTile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWindoxsVTile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWindowsCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOptions = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.contentsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.indexToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.searchToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.aboutToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.openedWindows = new StorageExplorer.Forms.OpenedWindowsControl();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuConnect,
            this.mnuDatabases,
            this.menuWindows,
            this.menuOptions,
            this.menuHelp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.MdiWindowListItem = this.menuWindows;
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // menuConnect
            // 
            this.menuConnect.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.connection1MenuItem,
            this.connection2MenuItem});
            this.menuConnect.Image = global::StorageExplorer.Properties.Resources.connection16;
            this.menuConnect.Name = "menuConnect";
            this.menuConnect.Size = new System.Drawing.Size(80, 20);
            this.menuConnect.Tag = "Connect";
            this.menuConnect.Text = "&Connect";
            // 
            // connection1MenuItem
            // 
            this.connection1MenuItem.Name = "connection1MenuItem";
            this.connection1MenuItem.Size = new System.Drawing.Size(162, 22);
            this.connection1MenuItem.Text = "Connection 1";
            // 
            // connection2MenuItem
            // 
            this.connection2MenuItem.Name = "connection2MenuItem";
            this.connection2MenuItem.Size = new System.Drawing.Size(162, 22);
            this.connection2MenuItem.Text = "Connection 2";
            // 
            // mnuDatabases
            // 
            this.mnuDatabases.Name = "mnuDatabases";
            this.mnuDatabases.Size = new System.Drawing.Size(72, 20);
            this.mnuDatabases.Tag = "databases";
            this.mnuDatabases.Text = "Databases";
            this.mnuDatabases.Visible = false;
            // 
            // menuWindows
            // 
            this.menuWindows.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCloseAll,
            this.menuWindowsHTile,
            this.menuWindoxsVTile,
            this.menuWindowsCascade});
            this.menuWindows.Image = global::StorageExplorer.Properties.Resources.window16;
            this.menuWindows.Name = "menuWindows";
            this.menuWindows.Size = new System.Drawing.Size(84, 20);
            this.menuWindows.Text = "&Windows";
            // 
            // menuCloseAll
            // 
            this.menuCloseAll.Name = "menuCloseAll";
            this.menuCloseAll.Size = new System.Drawing.Size(150, 22);
            this.menuCloseAll.Tag = "closeall";
            this.menuCloseAll.Text = "&Close All";
            // 
            // menuWindowsHTile
            // 
            this.menuWindowsHTile.Image = global::StorageExplorer.Properties.Resources.htile32;
            this.menuWindowsHTile.Name = "menuWindowsHTile";
            this.menuWindowsHTile.Size = new System.Drawing.Size(150, 22);
            this.menuWindowsHTile.Tag = "htile";
            this.menuWindowsHTile.Text = "Horizontal Tile";
            // 
            // menuWindoxsVTile
            // 
            this.menuWindoxsVTile.Image = global::StorageExplorer.Properties.Resources.vtile32;
            this.menuWindoxsVTile.Name = "menuWindoxsVTile";
            this.menuWindoxsVTile.Size = new System.Drawing.Size(150, 22);
            this.menuWindoxsVTile.Text = "Vertical Tile";
            // 
            // menuWindowsCascade
            // 
            this.menuWindowsCascade.Image = global::StorageExplorer.Properties.Resources.cascade;
            this.menuWindowsCascade.Name = "menuWindowsCascade";
            this.menuWindowsCascade.Size = new System.Drawing.Size(150, 22);
            this.menuWindowsCascade.Text = "Cascade";
            // 
            // menuOptions
            // 
            this.menuOptions.Image = global::StorageExplorer.Properties.Resources.param32;
            this.menuOptions.Name = "menuOptions";
            this.menuOptions.Size = new System.Drawing.Size(77, 20);
            this.menuOptions.Tag = "options";
            this.menuOptions.Text = "&Options";
            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.contentsToolStripMenuItem1,
            this.indexToolStripMenuItem1,
            this.searchToolStripMenuItem1,
            this.toolStripSeparator6,
            this.aboutToolStripMenuItem1});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(44, 20);
            this.menuHelp.Text = "&Help";
            // 
            // contentsToolStripMenuItem1
            // 
            this.contentsToolStripMenuItem1.Name = "contentsToolStripMenuItem1";
            this.contentsToolStripMenuItem1.Size = new System.Drawing.Size(122, 22);
            this.contentsToolStripMenuItem1.Text = "&Contents";
            // 
            // indexToolStripMenuItem1
            // 
            this.indexToolStripMenuItem1.Name = "indexToolStripMenuItem1";
            this.indexToolStripMenuItem1.Size = new System.Drawing.Size(122, 22);
            this.indexToolStripMenuItem1.Text = "&Index";
            // 
            // searchToolStripMenuItem1
            // 
            this.searchToolStripMenuItem1.Name = "searchToolStripMenuItem1";
            this.searchToolStripMenuItem1.Size = new System.Drawing.Size(122, 22);
            this.searchToolStripMenuItem1.Text = "&Search";
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(119, 6);
            // 
            // aboutToolStripMenuItem1
            // 
            this.aboutToolStripMenuItem1.Name = "aboutToolStripMenuItem1";
            this.aboutToolStripMenuItem1.Size = new System.Drawing.Size(122, 22);
            this.aboutToolStripMenuItem1.Tag = "about";
            this.aboutToolStripMenuItem1.Text = "&About...";
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "azureconnection.png");
            this.imageList1.Images.SetKeyName(1, "azureblob.png");
            // 
            // openedWindows
            // 
            this.openedWindows.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.openedWindows.Location = new System.Drawing.Point(0, 424);
            this.openedWindows.Name = "openedWindows";
            this.openedWindows.Size = new System.Drawing.Size(800, 26);
            this.openedWindows.TabIndex = 3;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.openedWindows);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Storage Explorer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuConnect;
        private System.Windows.Forms.ToolStripMenuItem menuWindows;
        private System.Windows.Forms.ToolStripMenuItem connection1MenuItem;
        private System.Windows.Forms.ToolStripMenuItem connection2MenuItem;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripMenuItem menuCloseAll;
        private StorageExplorer.Forms.OpenedWindowsControl openedWindows;
        private System.Windows.Forms.ToolStripMenuItem menuWindowsHTile;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem contentsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem indexToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem searchToolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem menuWindoxsVTile;
        private System.Windows.Forms.ToolStripMenuItem menuWindowsCascade;
        private System.Windows.Forms.ToolStripMenuItem menuOptions;
        private System.Windows.Forms.ToolStripMenuItem mnuDatabases;
    }
}

