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
    public partial class AddFolderForm : Form
    {
        public AddFolderForm()
        {
            InitializeComponent();
        }

        public static string ShowFolderDialog(string folder="")
        {
            var form = new AddFolderForm();
            form.folderTextBox.Text = folder;
            if (form.ShowDialog()== DialogResult.OK)
            {
                return form.folderTextBox.Text;
            }
            else
            {
                return null;
            }
        }
    }
}
