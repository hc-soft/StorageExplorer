using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StorageExplorer.Forms
{
    public partial class DatabaseForm : ChildForm
    {
        private SqlConnection _Connection = null;
        private string _ConnectionString = "";
        public DatabaseForm()
        {
            InitializeComponent();
        }

        public async Task Open(string connectionString)
        {
            _ConnectionString = connectionString;
            _Connection = new SqlConnection(_ConnectionString);

            var token = await AzureHelper.GetToken();
            _Connection.AccessToken = token;
            _Connection.Open();
        }
    }
}
