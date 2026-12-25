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
    public partial class SasUriEditForm : Form
    {
        public SasUriEditForm()
        {
            InitializeComponent();
        }

        public string SasUri {  get { return sasUriTextBox.Text; } set { sasUriTextBox.Text = value; } }

        public bool Readonly {  get { return readonlyCheckbox.Checked; }set { readonlyCheckbox.Checked = value; } }

        

        public static SasUriItem Show(string sasUri="", bool readOnly=false)
        {
            SasUriEditForm dlg =new SasUriEditForm();
            dlg.SasUri = sasUri;
            dlg.Readonly = readOnly;
            if (dlg.ShowDialog() == DialogResult.OK)
                return new SasUriItem() { SasUri = dlg.SasUri, Readonly = dlg.Readonly };
            else
                return null;
        }
    }
}
