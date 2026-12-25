using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StorageExplorer
{
    public partial class BreadcrumbControl : UserControl
    {
        private string _Path = "";
        private string _Container = "";
        public delegate void ChangePathDelegate(string path);
        public event ChangePathDelegate Change;
        public BreadcrumbControl()
        {
            InitializeComponent();
        }

        public void RefreshPath()
        {
            Label label;
            Label rootLabel;
            PictureBox sep;

            this.Controls.Clear();
            List<Control> controls = new List<Control>();
            string[] pathComponents = new string[] { };
            if (_Path!="") pathComponents= _Path.Split('/');
            List<string> currentPath = new List<string>();
            var root = new PictureBox();

            root.Image = StorageExplorer.Properties.Resources.home;
            root.Name = $"Path_Root";
            root.Click += Root_Click;
            root.Dock = DockStyle.Left;
            root.Width = 20;
            root.Click += Root_Click;
            controls.Add(root);


            rootLabel = new Label();
            rootLabel.Text = _Container;
            rootLabel.Name = $"container";
            rootLabel.AutoSize = true;
            rootLabel.Click += Root_Click;
            rootLabel.Tag = "";
            rootLabel.Dock = DockStyle.Left;
            rootLabel.Font = new Font(rootLabel.Font, FontStyle.Bold);
            controls.Add(rootLabel);

            //sep.Font = new Font(this.Font.FontFamily, this.Font.Size * 1.4);
            controls.Add(root);
            int index = 0;
            if (pathComponents.Length>0)
            {
                rootLabel.Cursor = Cursors.Hand;
                root.Cursor = Cursors.Hand;
                sep = new PictureBox();
                sep.Image = StorageExplorer.Properties.Resources.greater;
                sep.Name = $"Sep_{index}";
                sep.Dock = DockStyle.Left;
                sep.Width = 12;
                controls.Add(sep);
            }
            else
            {
                root.Enabled = false;
            }
            
            foreach(var p in pathComponents)
            {
                if (p != "")
                {
                    currentPath.Add(p);
                    label = new Label();
                    label.Text = p;
                    label.Name = $"Path_{index}";
                    label.AutoSize = true;
                    
                    if (index < pathComponents.Length - 1) label.Click += Label_Click;

                    label.Tag = string.Join("/", currentPath);
                    label.Dock = DockStyle.Left;
                    controls.Add(label);
                    index++;
                    if (index < pathComponents.Length )
                    {
                        label.Cursor = Cursors.Hand;
                        sep = new PictureBox();
                        sep.Image = imageList1.Images[1];
                        sep.Name = $"Sep_{index}";
                        sep.Dock = DockStyle.Left;
                        sep.Width = 12;
                        controls.Add(sep);
                    }
                    
                }
            }
            foreach(Control c in controls.ToArray().Reverse())
            {
                this.Controls.Add(c);
            }
        }

        private void Root_Click(object sender, EventArgs e)
        {
            Path = "";
            if (Change != null) Change(_Path);
        }

        public string Path {  get { return _Path; } 
            set { 
                _Path = value; 
                RefreshPath();  
            } 
        }
        public new string Container
        {
            get { return _Container; }
            set
            {
                _Container = value;
                
                RefreshPath();
            }
        }

        public void InitPath(string container,string path)
        {
            _Container = container;
            _Path = path;
            RefreshPath();
        }
        private void Label_Click(object sender, EventArgs e)
        {
            Path = (sender as Label).Tag.ToString();
            if (Change != null) Change(_Path);

        }
    }
}
