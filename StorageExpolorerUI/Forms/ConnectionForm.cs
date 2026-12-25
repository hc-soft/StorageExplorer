using StorageExplorer.Helper;
using StorageExplorer.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StorageExplorer.Forms
{
    public partial class ConnectionForm : ChildForm
    {
        StorageConnections _Connections = null;
        private bool _RefreshInProgress = false;
        public ConnectionForm(StorageConnections connection)
        {
            InitializeComponent();

            _Connections = connection;
            _Connections.Change += _Connections_Change;

        }

        private void _Connections_Change(bool load)
        {
            RefreshTreeview();
        }

        public delegate void OpenContainerDelegate(IStorageContainer container);
        public event OpenContainerDelegate OpenContainer;
        public async void RefreshTreeview()
        {
            if (_RefreshInProgress) return;
            _RefreshInProgress = true;
            try
            {
                connectionTreeview.Nodes.Clear();
                if (_Connections != null)
                {
                    foreach (var c in _Connections.Connections)
                    {


                        var newCNode = new TreeNode(c.DisplayName, 0, 0);
                        newCNode.Tag = c;
                        var cnode = connectionTreeview.Nodes.Add(newCNode);
                        if (c.Containers == null || c.Containers.Count == 0)
                        {
                            c.Open();
                            await c.RefreshAsync();
                        }
                        foreach (var cont in c.Containers)
                        {
                            var newNode = new TreeNode(cont.Name, 1, 1);
                            newNode.Tag = cont;
                            newCNode.Nodes.Add(newNode);

                        }
                        /*foreach(var queue in c.Queues)
                        {
                            var newNode = new TreeNode(queue.Name, 2, 2);
                            newNode.Tag = queue;
                            newCNode.Nodes.Add(newNode);
                        }*/
                    }
                }
            }catch(Exception err)
            {
                MessageBox.Show(err.Message, "Refreshing Storage List", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _RefreshInProgress = false;
            }
        }

        private void ConnectionForm_Load(object sender, EventArgs e)
        {
            RefreshTreeview();
        }

        private void connectionTreeview_DoubleClick(object sender, EventArgs e)
        {
           
        }

        private void connectionTreeview_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var container = e.Node.Tag as IStorageContainer;
            if (container != null && OpenContainer != null) OpenContainer(container);
        }

        private void ConnectionForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //   this.Hide();
            e.Cancel = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var edit = new ConnectionEditForm();
            
            edit.Open(null);
            if (edit.ShowDialog()== DialogResult.OK)
            {
                var connection = edit.GetConnection();
                _Connections.Add(connection);

            }

        }

        private async void editButton_Click(object sender, EventArgs e)
        {
            if (connectionTreeview.SelectedNode!=null)
            {
                if (connectionTreeview.SelectedNode.Tag is IStorageConnection)
                {
                    var connection = connectionTreeview.SelectedNode.Tag as IStorageConnection;
                    var edit = new ConnectionEditForm();
                    
                    edit.Open(connection);
                    if (edit.ShowDialog() == DialogResult.OK)
                    {
                        _Connections.Update (edit.GetConnection());
                        
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (connectionTreeview.SelectedNode != null)
            {
                if (connectionTreeview.SelectedNode.Tag is IStorageConnection)
                {
                    var connection = connectionTreeview.SelectedNode.Tag as IStorageConnection;
                    if (MessageBox.Show($"Do you want to delete '{connection.DisplayName}'?", "Delete Connection",MessageBoxButtons.YesNo,MessageBoxIcon.Question)== DialogResult.Yes)
                    {
                        _Connections.Remove(connection);
                    }
                }
            }
        }

        private void ConnectionForm_Move(object sender, EventArgs e)
        {
            this.Left = 0;
            this.Top = 0;
        }
    }
}
