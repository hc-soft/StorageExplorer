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
    public partial class VersionForm : Form
    {
        public VersionForm(string name,List<StorageItem> versions)
        {
            InitializeComponent();

            foreach(var item in versions.OrderBy(x=>x.ModificationDate).Reverse())
            {
                var lvItem = versionsListView.Items.Add(item.ModificationDate.Value.ToLocalTime().ToString());
                lvItem.SubItems.Add(item.Length.FormatFileLength());
                lvItem.SubItems.Add(item.VersionId);
                lvItem.Tag = item;

            }
            filenameLabel.Text = name;
        }
        public StorageItem SelectedItem
        {
            get
            {
                if (versionsListView.SelectedItems.Count == 1)
                {
                    return versionsListView.SelectedItems[0].Tag as StorageItem;
                }
                else
                    return null;
            }
        }
        private void versionsListView_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            restoreButton.Enabled = versionsListView.SelectedItems.Count == 1;
        }

        public static StorageItem ShowDialog(string name,List<StorageItem> versions)
        {
            var form = new VersionForm(name,versions);
            if (form.ShowDialog() == DialogResult.OK)
                return form.SelectedItem;
            else
                return null;
        }

    }
}
