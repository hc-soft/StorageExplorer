using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StorageExplorer.Controls
{
    public partial class ContainerSearchControl : UserControl
    {

        public ContainerSearchControl()
        {
            InitializeComponent();
            this.Visible = false;
        }

        public StorageContainerOptions Options { get; set; }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            Options.DirectoryPosition = dirTop.Checked ? StorageContainerOptions.DirectoryPositions.top : StorageContainerOptions.DirectoryPositions.bottom;
            Options.SearchFileOnly = fileSearchCheckbox.Checked;
            this.Hide();
        }
    }
}
