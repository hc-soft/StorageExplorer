using StorageExplorer.Forms;
using StorageExplorer.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StorageExplorer
{
    public partial class MainForm : Form
    {
       
        private Dictionary<string, StorageForm> _ContainerScreens = new Dictionary<string, StorageForm>();
        private ConnectionForm _ConnectionForm = null;
        private StorageConnections _Connections = null;

        public MainForm()
        {
            InitializeComponent();
            
            StorageWatcher.Start(Path.GetTempPath());
            StorageWatcher.EditedFileChange += StorageWatcher_EditedFileChange;

            _Connections = ConnectionSettings.Connections;

            menuCloseAll.Click += MenuCloseAll_Click;
            menuWindowsHTile.Click += MenuWindowsHTile_Click;
            menuWindoxsVTile.Click += MenuWindoxsVTile_Click;
            menuWindowsCascade.Click += MenuWindowsCascade_Click;
            openedWindows.CloseForm += OpenedWindows_CloseForm;
            _Connections.NeedToSave += _Connections_NeedToSave;
            aboutToolStripMenuItem1.Click += AboutToolStripMenuItem1_Click;
            
        }

        private void AboutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"StorageExplorer {Updater.Updater.CurrentVersion}", "About Storage Explorer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void _Connections_NeedToSave()
        {
            ConnectionSettings.Save();
            RefreshConnections();
        }

 

        private void OpenedWindows_CloseForm(Form form)
        {
            form.Close();
        }

        private void MenuWindowsCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void MenuCloseAll_Click(object sender, EventArgs e)
        {
            foreach (var f in MdiChildren)
            {
                f.Close();
            }
        }

        private void MenuWindowsHTile_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void MenuWindoxsVTile_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }


        private void EncryptConfigSection(string sectionKey)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            ConfigurationSection section = config.GetSection(sectionKey);
            if (section != null)
            {
                if (!section.SectionInformation.IsProtected)
                {
                    if (!section.ElementInformation.IsLocked)
                    {
                        // Protect (encrypt)the section.
                        section.SectionInformation.ProtectSection(
                            "RsaProtectedConfigurationProvider");

                        
                        section.SectionInformation.ForceSave = true;
                        config.Save(ConfigurationSaveMode.Full);
                    }
                }
            }
        }
  

        private async Task RefreshConnections()
        {
            ConnectionSettings.Load();
            menuConnect.DropDownItems.Clear();
            foreach (var conn in _Connections.Connections)
            {
                
                conn.Open();
                await conn.RefreshAsync();
                var level1Menu = new ToolStripMenuItem()
                {
                    Name = conn.Name,
                    Text = conn.DisplayName,
                    Tag = conn,
                    Image = imageList1.Images["azureconnection.png"]
                };
                menuConnect.DropDownItems.Add(level1Menu);
                foreach(var cont in conn.Containers)
                {
                    var contMenu= new ToolStripMenuItem($"{cont.Name}{(cont.Readonly?" (RO)":"")}",imageList1.Images["azureblob.png"])
                    {
                        Tag = cont
                    };
                    contMenu.Click += ContMenu_Click;
                    contMenu.DropDownItemClicked += ContMenu_DropDownItemClicked;

                    level1Menu.DropDownItems.Add(contMenu);
                }

            }

        }

        private async void ContMenu_Click(object sender, EventArgs e)
        {
            
            var item = sender as ToolStripMenuItem;
            if (item.Tag is IStorageContainer)
            {
                var container = item.Tag as IStorageContainer;
                OpenContainer(container);

            }
            
        }
        public async Task OpenContainer(IStorageContainer container)
        {
            try
            {
                StorageForm storageForm = await StorageForm.Create(container, this);

                openedWindows.RefreshList();
                _ContainerScreens.Add(storageForm.Id, storageForm);
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message, "Open Container error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ContMenu_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
           
        }

        private async Task StorageWatcher_EditedFileChange(EditedItem item)
        {
            if (File.GetLastWriteTime(item.TempFile) > item.LastModificationDate)
            {
                if (MessageBox.Show($"File {item.RemoteFile} changed, do you want to upload it?", "File changed", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    try
                    {
                        await item.Container.UploadAsync(item.TempFile, item.RemoteFile, item.RemotePath, item.Uncompressed);
                        item.LastModificationDate = File.GetLastWriteTime(item.TempFile);
                        // Refresh container
                        try
                        {
                            if (item.SourceForm is StorageForm )
                            {
                                StorageForm form = (item.SourceForm as StorageForm);
                                if (form.CurrentFolder== item.RemotePath)
                                    form.Invoke(form.ExecuteRefreshContainer);
                            }
                        }
                        catch { }
                    }
                    catch (Exception err)
                    {
                        MessageBox.Show(err.Message, "File upload error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }


                }
            }
        }

        private async void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem.Tag == null) return;
            string menu = e.ClickedItem.Tag.ToString();
            if(menu=="databases")
            {
                string connectionString = Environment.GetEnvironmentVariable("STORAGEEXPLORER_DATABASE");
                if (string.IsNullOrEmpty(connectionString))
                {
                    MessageBox.Show("Set STORAGEEXPLORER_DATABASE to the connection string of an Azure SQL database first.", "Databases", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var dbForm = new DatabaseForm();
                dbForm.MdiParent = this;
                await dbForm.Open(connectionString);
                dbForm.Show();
            }
            else if (menu=="options")
            {
                var optionForm = new OptionForm();
                optionForm.ShowDialog();
            }
            
        }
       
      

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await RefreshConnections();

            _ConnectionForm = new ConnectionForm(_Connections);
            _ConnectionForm.MdiParent = this;
            _ConnectionForm.Dock = DockStyle.Left;
            _ConnectionForm.OpenContainer += _ConnectionForm_OpenContainer;
            _ConnectionForm.Show();
            openedWindows.RefreshList();
        }

        private void _ConnectionForm_OpenContainer(IStorageContainer container)
        {
            OpenContainer(container);
        }

        private bool isWindowOpened()
        {
            foreach(var w in this.MdiChildren)
            {
                if (w is StorageForm || w is OptionForm)
                    return true;
            }
            return false;
        }

        private void CloseAll(bool connectionForm=true)
        {
            foreach (var w in this.MdiChildren)
            {
                if (!connectionForm && !(w is ConnectionForm))
                    w.Close();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (isWindowOpened() && MessageBox.Show("Do you want to close all opened windows?", "Close Storage Explorer", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.No)
            {
                e.Cancel = true;
                return;
            }
            try
            {
                StorageWatcher.CleanTemp();
                // Close all child screens
                CloseAll();

                e.Cancel = false;
            }
            catch { }
        }

        public void OnCloseStorage(StorageForm form)
        {
            if (_ContainerScreens.ContainsKey(form.Key))
            {
                _ContainerScreens[form.Key].Dispose();
                _ContainerScreens.Remove(form.Key);
            }


            openedWindows.RefreshList();
        }
    }
}
