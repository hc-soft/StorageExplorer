using StorageExplorer.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static StorageExplorer.Helper.AzureConnection;

namespace StorageExplorer.Forms
{
    

    public partial class ConnectionEditForm : Form
    {
        public IStorageConnection _Connection;
        public RowStyle[] _OriginalStyles = null;
        private List<StorageConnectionType> _Types = new List<StorageConnectionType>();
        private bool _Loading = false;
        public ConnectionEditForm()
        {
            InitializeComponent();
            _OriginalStyles = new RowStyle[layoutPanel.RowCount];
            for (int i = 0; i< layoutPanel.RowCount;i++)
            {
                _OriginalStyles[i]=new RowStyle(layoutPanel.RowStyles[i].SizeType,layoutPanel.RowStyles[i].Height);
            }
            typeCombobox.Items.Clear();
            var item = new StorageConnectionType(typeof(AzureConnection), "Azure Storage");
            typeCombobox.Items.Add(item);
            _Types.Add(item);
        }

        public IStorageConnection GetConnection()
        {
            Type type = (typeCombobox.SelectedItem as StorageConnectionType).Type;
            if (_Connection==null || _Connection.GetType().Name != type.Name)
            {
                _Connection = Activator.CreateInstance(type) as IStorageConnection;
                
            }

            _Connection.Name = nameTextbox.Text;
            _Connection.DisplayName = displayNameTextbox.Text;
            _Connection.Type = type.Name;
            _Connection.ReadOnly = readonlyCheckBox.Checked;
            _Connection.ConnectionString = connectionStringtextbox.Text;
            switch(type.Name)
            {
                case "AzureConnection":
                    var azConnection = _Connection as AzureConnection;
                    if (methodAccountRadioButton.Checked) azConnection.Method = AzureConnectionType.accountkey;
                    else azConnection.Method = AzureConnectionType.sasuri;
                    if (azConnection.Method == AzureConnectionType.sasuri)
                    {
                        var list = new List<SasUriItem>();
                        foreach (var i in sasUriList.Items) list.Add((i as ListViewItem).Tag as SasUriItem);
                        azConnection.SasUriList = list.ToArray();
                        azConnection.ConnectionString = "";
                    }
                    else
                    {
                        azConnection.SasUriList = null;
                        
                    }
                    break;
            }
            return _Connection;
        }

        private void ShowHideRows(string selected)
        {
            string[] selectedOptions = selected.Split('.');
            foreach(Control control in layoutPanel.Controls)
            {
                bool toShow = true;
                int index = 0;
                if (control.Tag != null && control.Tag.ToString() != "")
                {
                    foreach (var i in control.Tag.ToString().Split('.'))
                    {
                        if (selectedOptions[index] != i)
                        {
                            toShow = false;
                            break;
                        }
                        index++;
                    }

                    control.Visible = toShow;
                    int iRow = layoutPanel.GetRow(control);
                    if (iRow < 0) return;



                    if (toShow)
                    {
                        layoutPanel.RowStyles[iRow].SizeType = _OriginalStyles[iRow].SizeType;
                        layoutPanel.RowStyles[iRow].Height = _OriginalStyles[iRow].Height;

                    }
                    else
                    {
                        layoutPanel.RowStyles[iRow].SizeType = SizeType.Absolute;
                        layoutPanel.RowStyles[iRow].Height = 0;
                    }
                }
            }
            
            
            
        }

        private void ShowHide()
        {
            List<string> tag = new List<string>();
            if (typeCombobox.SelectedItem != null)
            {
                switch ((typeCombobox.SelectedItem as StorageConnectionType).Type.Name)
                {
                    case "AzureConnection":
                        tag.Add("azureconnection");
                        
                        
                        if (methodAccountRadioButton.Checked)
                        {
                            tag.Add("account");
                        }
                        else
                        {
                            tag.Add("sasuri");
                        }
                        break;
                    default:
                        break;
                }
            }
            ShowHideRows(string.Join(".", tag));
        }
        public void Open(IStorageConnection connection)
        {
            try
            {
                _Loading = true;
                _Connection = connection;
                if (_Connection != null)
                {
                    nameTextbox.Text = connection.Name;
                    nameTextbox.Enabled = false;
                    displayNameTextbox.Text = connection.DisplayName;
                    readonlyCheckBox.Checked = connection.ReadOnly;
                    var item = _Types.FirstOrDefault(x => string.Compare(x.Type.Name, connection.GetType().Name, true) == 0);
                    typeCombobox.SelectedIndex = _Types.IndexOf(item);
                    typeCombobox.Enabled = false;   // Can't change type once created
                    if (connection is AzureConnection)
                    {
                        var azConnection = connection as AzureConnection;
                        methodGroupbox.Enabled = false;
                        methodAccountRadioButton.Checked = azConnection.Method == AzureConnection.AzureConnectionType.accountkey;
                        methodSasRadioButton.Checked = azConnection.Method == AzureConnection.AzureConnectionType.sasuri;
                        if (azConnection.Method == AzureConnection.AzureConnectionType.accountkey)
                        {
                            connectionStringtextbox.Text = azConnection.ConnectionString;
                            sasUriList.Items.Clear();
                        }
                        else
                        {
                            connectionStringtextbox.Text = "";
                            foreach (var sas in azConnection.SasUriList)
                            {
                                if (sas != null)
                                {
                                    var newItem = new ListViewItem(sas.SasUri);
                                    newItem.SubItems.Add(sas.Readonly.ToString());
                                    sasUriList.Items.Add(newItem);
                                }
                            }
                        }
                    }
                }
                else
                {

                }
                ShowHide();
            }
            catch(Exception err)
            {
                throw err;

            }
            finally
            {
                _Loading = false;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void typeCombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_Loading)
                ShowHide();
        }

        private void methodAccountRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (!_Loading)
                ShowHide();
        }

        private void addUriButton_Click(object sender, EventArgs e)
        {
            var uri = SasUriEditForm.Show();
            if (uri!=null)
            {
                var item = new ListViewItem(uri.SasUri);
                item.SubItems.Add(uri.Readonly.ToString()) ;
                item.Tag = uri;
                sasUriList.Items.Add(item);
            }
        }

        private void removeUriButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to remove selected Uri?", "Remote Sas Uri", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.Yes)
                foreach (ListViewItem item in sasUriList.SelectedItems)
                {
                    item.Remove();
                }
        }
    }
}
