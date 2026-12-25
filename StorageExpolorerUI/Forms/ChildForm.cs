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
    public partial class ChildForm : Form
    {
        public string Id { get; private set; }

        public int Index { get; set; }
        public ChildForm()
        {
            InitializeComponent();

            Id = Guid.NewGuid().ToString();
            Index = 0;
        }

        public string Title { 
            get
            {
                var postfix = Index > 0 ? $" [{Index}]" : "";
                return $"{Text}{postfix}";
            }
        }
    }
}
