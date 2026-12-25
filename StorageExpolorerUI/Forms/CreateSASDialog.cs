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

namespace StorageExplorer.Forms
{
    public partial class CreateSASDialog : Form
    {
        private class SASPermissionItem
        {
            public SASPermissionItem(SASContainerPolicy.SASPermissions permission, string displayName)
            {
                Permission = permission;
                DisplayName = displayName;
            }
            public SASContainerPolicy.SASPermissions Permission { get; set; }
            public string DisplayName { get; set; }
            public override string ToString()
            {
                return DisplayName;
            }
        }
        private bool changeTab = false;
        private List<SASPermissionItem> _SASPermissionItems = new List<SASPermissionItem>();
        private IStorageContainer _Container = null;
        private string _BlobName = null;
        public CreateSASDialog(IStorageContainer storageContainer, string name=null)
        {
            InitializeComponent();
            _Container = storageContainer;
            _BlobName = name;

            if (_BlobName!=null)
            {
                filenameLabel.Text = _BlobName;
            }
            else
            {
                filenameLabel.Text = _Container.DisplayName==null?_Container.Name:_Container.DisplayName;
            }

            
            foreach (var a in Enum.GetNames(typeof(SASContainerPolicy.SASPermissions)))
            {
                SASContainerPolicy.SASPermissions p = (SASContainerPolicy.SASPermissions)Enum.Parse(typeof(SASContainerPolicy.SASPermissions), a, true);
                _SASPermissionItems.Add(new SASPermissionItem(p, a));
            }

            Authorizations.Items.Clear();
            Authorizations.Items.Add(_SASPermissionItems.FirstOrDefault(x => x.Permission == SASContainerPolicy.SASPermissions.All));
            foreach(var i in _SASPermissionItems.Where(x=>x.Permission!= SASContainerPolicy.SASPermissions.None && x.Permission != SASContainerPolicy.SASPermissions.All).OrderBy(x=>x.DisplayName))
            {
                var index = Authorizations.Items.Add(i);
                if (i.Permission == SASContainerPolicy.SASPermissions.Read || i.Permission == SASContainerPolicy.SASPermissions.List)
                    Authorizations.SetItemChecked(index, true);
            }
            ExpiresOn.Value = DateTime.Now.AddDays(1);
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private async void CreateSASDialog_Load(object sender, EventArgs e)
        {
            Strategy.Items.Clear();
            try
            {
                foreach (var id in await _Container.GetSASContainerPoliciesAsync())
                {
                    Strategy.Items.Add(id);
                }
            }
            catch
            { }
        }

        public static void ShowDialog(IStorageContainer storageContainer, string name = null)
        {
            var dlg = new CreateSASDialog(storageContainer, name);
            dlg.ShowDialog();
        }

        private async void createButton_Click(object sender, EventArgs e)
        {


            try
            {

                SASContainerPolicy policy = new SASContainerPolicy();
                policy.Name = Strategy.Text.Length > 0 ? Strategy.Text : null;
                policy.Permissions = SASContainerPolicy.SASPermissions.None;
                foreach (var i in Authorizations.CheckedItems)
                {

                    policy.Permissions |= (i as SASPermissionItem).Permission;
                }
                policy.ExpiresOn = ExpiresOn.Value;
                Uri uri;
                if (_BlobName == null)
                {
                    uri = _Container.GetServiceSasUriForContainer(policy);
                    objectLabel.Text = _Container.ToString();
                    urlLabel.Text = uri.ToString();
                    queryLabel.Text = uri.Query;
                }
                else
                {
                    uri = _Container.GetServiceSasUriForBlob(_BlobName, policy);
                    objectLabel.Text = await _Container.GetItemObjectNameAsync(_BlobName);
                    urlLabel.Text = uri.ToString();
                    queryLabel.Text = uri.Query;
                }


                
                changeTab = true;
                tabControl1.SelectedIndex = 1;
                changeTab = false;
                
            }
            catch(Exception err)
            {
                MessageBox.Show($"Can't create SAS URI {err.Message}", "Create SAS URI", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void previousButton_Click(object sender, EventArgs e)
        {
            
            tabControl1.SelectedIndex = 0;
            
        }

        private void copyUrlButton_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(urlLabel.Text);
        }

        private void copyQueryButton_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(queryLabel.Text);
        }

        private void Authorizations_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Authorizations_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.Index==0)  // All Selected
            {
                for (int i = 1; i < Authorizations.Items.Count; i++)
                   Authorizations.SetItemChecked(i, e.NewValue == CheckState.Checked);

            }
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            e.Cancel = e.TabPageIndex == 1 && !changeTab;
        }
    }
}
