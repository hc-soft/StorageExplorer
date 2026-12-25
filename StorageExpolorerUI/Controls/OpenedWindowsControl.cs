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
    public partial class OpenedWindowsControl : UserControl
    {
        public class FormItem
        {
            public Form Form { get; set; }
            public CheckBox Button { get; set; }
        }

        private Dictionary<string, FormItem> _Items = new Dictionary<string, FormItem>();

        public delegate void CloseFormdelegate(Form form);
        public event CloseFormdelegate CloseForm;
        private CheckBox _Selected = null;
        public OpenedWindowsControl()
        {
            InitializeComponent();
        }

        public void RefreshList()
        {
            ConnectionForm cnxForm = null;
            _Items.Clear();
            this.contentPanel.Controls.Clear();
            CheckBox button;
            if (this.ParentForm.IsMdiContainer)
            {
                int index = 0;
                foreach(var form in this.ParentForm.MdiChildren.Reverse().Where(x=>x is ChildForm).Select(x=>x as ChildForm))
                {

                    if (form is ConnectionForm)
                    {
                        cnxForm = form as ConnectionForm;
                        continue;
                    }
                    var count=_Items.Values.Where(x=>string.Compare(x.Form.Text, form.Text,true)==0).Count();
                    form.Index = count;
                    button = new CheckBox();
                    button.Name = $"formButton{index}";
                    button.Text = form.Title; // form.Text;
                    button.Appearance = Appearance.Button;
                    button.AutoSize = true;
                    button.Click += Button_Click;
                    button.MouseDown += Button_MouseDown;
                    button.Tag = form;
                    button.Dock = DockStyle.Left;
                    button.ContextMenuStrip = contextMenuStrip1;
                    index++;
                    this.contentPanel.Controls.Add(button);
                    _Items.Add(form.Id, new FormItem() { Form = form, Button = button });
                }
            }
            if (cnxForm != null)
            {
                // Add Connections
                var conn = new Button();
                conn.Name = $"formButtonConnection";
                conn.Image = imageList1.Images[0];
                conn.AutoSize = true;
                conn.Click += Button_Click;
                conn.Tag = cnxForm;
                conn.Dock = DockStyle.Left;

                this.contentPanel.Controls.Add(conn);
                _Items.Add("", new FormItem() { Form = cnxForm, Button = null });
            }
        }

        private void Button_MouseDown(object sender, MouseEventArgs e)
        {
            _Selected = sender as CheckBox;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Form form;
            if (this.ParentForm.IsMdiContainer)
            {
                if (sender is Button)
                {
                    form = (sender as Button).Tag as ChildForm;
                }
                else
                {
                    form = (sender as CheckBox).Tag as ChildForm;
                }
                if (form != null)
                    FocusForm (form);

            }
        }

        private void OpenedWindowsControl_Load(object sender, EventArgs e)
        {
            RefreshList();
        }

        public void FocusForm(Form form)
        {
            
            foreach(var i in _Items)
            {
                if (i.Value.Button !=null)
                    i.Value.Button.Checked = i.Key == form.Text;
            }
            form.Focus();
        }

        private void contextMenuStrip1_Click(object sender, EventArgs e)
        {
            var screen = (_Selected as CheckBox).Tag as Form;
            if (screen != null)
                if (CloseForm != null) CloseForm(screen);
        }
    }
}
