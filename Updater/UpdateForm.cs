using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Updater
{
    public partial class UpdateForm : Form
    {
        private string _Url = "";
        private string _ExePath = "";
        public UpdateForm(string url, string exe)
        {
            InitializeComponent();
            _Url = url;
            _ExePath = exe;
            UpdateLabel.Text = $"Program {Path.GetFileNameWithoutExtension(_ExePath)} is updating...\r\nPlease wait";
        }

        private void UpdateForm_Load(object sender, EventArgs e)
        {
            
        }

        private async Task Check(bool ask = false)
        {
            var updater = new Updater(_Url);
            UpdateLabel.Text = $"Program {Path.GetFileNameWithoutExtension(_ExePath)} is updating...\r\nWaiting program close. Please wait"; ;
            while (Process.GetProcessesByName(Path.GetFileName(_ExePath)).Length > 0)
            {
                Task.Delay(1000); // Is running
            }
            UpdateLabel.Text = $"Program {Path.GetFileNameWithoutExtension(_ExePath)} is updating...\r\nUpload in progress. Please wait";
            try
            {
                await updater.Update(Path.GetDirectoryName(_ExePath));
            }catch(Exception err)
            {
                MessageBox.Show($"Error update program : {err.Message}", "Update program", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Process.Start(_ExePath);
        }

        private async void UpdateForm_Shown(object sender, EventArgs e)
        {
            await Check();
            Close();
        }
    }
}
