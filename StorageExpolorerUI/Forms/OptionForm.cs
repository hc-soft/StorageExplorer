using StorageExplorer.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StorageExplorer.Forms
{
    public partial class OptionForm : Form
    {
        public OptionForm()
        {
            InitializeComponent();
        }

        private void importButton_Click(object sender, EventArgs e)
        {
            openFileDialog1.DefaultExt = ".json";
            openFileDialog1.Filter = "JSON Files (.json)|*.json|All Files (*.*)|*.*";
            if (openFileDialog1.ShowDialog()== DialogResult.OK  )
            {
                ConnectionSettings.Import(openFileDialog1.FileName);
                MessageBox.Show("File imported successfully");
            }

        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Be careful, connection strings will be written in plain text, do you want to continue?", "Export Connections", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
            {
                saveFileDialog1.DefaultExt = ".json";
                saveFileDialog1.Filter = "JSON Files (.json)|*.json|All Files (*.*)|*.*";
                saveFileDialog1.Title = "Export list of connections";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    ConnectionSettings.Export(saveFileDialog1.FileName);
                    MessageBox.Show("File exported successfully");
                }
            }
        }
    }
}
