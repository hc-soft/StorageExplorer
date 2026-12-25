
namespace StorageExplorer.Forms
{
    partial class CreateSASDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateSASDialog));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Strategy = new System.Windows.Forms.ComboBox();
            this.ExpiresOn = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.Authorizations = new System.Windows.Forms.CheckedListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.timezoneUTC = new System.Windows.Forms.RadioButton();
            this.timezoneLocal = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.createButton = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.objectLabel = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.urlLabel = new System.Windows.Forms.Label();
            this.copyUrlButton = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.closeButton = new System.Windows.Forms.Button();
            this.previousButton = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.queryLabel = new System.Windows.Forms.Label();
            this.copyQueryButton = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.filenameLabel = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 216F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.Strategy, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.ExpiresOn, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.Authorizations, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 4);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 67F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(581, 321);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 85);
            this.label4.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "Timezone";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 48);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Expires";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 10);
            this.label1.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Strategy";
            // 
            // Strategy
            // 
            this.Strategy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Strategy.FormattingEnabled = true;
            this.Strategy.Location = new System.Drawing.Point(219, 10);
            this.Strategy.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.Strategy.Name = "Strategy";
            this.Strategy.Size = new System.Drawing.Size(359, 23);
            this.Strategy.TabIndex = 1;
            // 
            // ExpiresOn
            // 
            this.ExpiresOn.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.ExpiresOn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ExpiresOn.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.ExpiresOn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ExpiresOn.Location = new System.Drawing.Point(219, 41);
            this.ExpiresOn.Name = "ExpiresOn";
            this.ExpiresOn.Size = new System.Drawing.Size(359, 23);
            this.ExpiresOn.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 175);
            this.label3.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Authorizations";
            // 
            // Authorizations
            // 
            this.Authorizations.CheckOnClick = true;
            this.Authorizations.FormattingEnabled = true;
            this.Authorizations.Items.AddRange(new object[] {
            "Read",
            "Add",
            "Create",
            "Write",
            "Delete"});
            this.Authorizations.Location = new System.Drawing.Point(219, 168);
            this.Authorizations.Name = "Authorizations";
            this.Authorizations.Size = new System.Drawing.Size(120, 94);
            this.Authorizations.TabIndex = 5;
            this.Authorizations.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.Authorizations_ItemCheck);
            this.Authorizations.SelectedIndexChanged += new System.EventHandler(this.Authorizations_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.timezoneUTC);
            this.groupBox1.Controls.Add(this.timezoneLocal);
            this.groupBox1.Location = new System.Drawing.Point(219, 78);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 74);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Timezone";
            // 
            // timezoneUTC
            // 
            this.timezoneUTC.AutoSize = true;
            this.timezoneUTC.Checked = true;
            this.timezoneUTC.Dock = System.Windows.Forms.DockStyle.Top;
            this.timezoneUTC.Location = new System.Drawing.Point(3, 38);
            this.timezoneUTC.Name = "timezoneUTC";
            this.timezoneUTC.Size = new System.Drawing.Size(194, 19);
            this.timezoneUTC.TabIndex = 1;
            this.timezoneUTC.TabStop = true;
            this.timezoneUTC.Text = "UTC";
            this.timezoneUTC.UseVisualStyleBackColor = true;
            // 
            // timezoneLocal
            // 
            this.timezoneLocal.AutoSize = true;
            this.timezoneLocal.Dock = System.Windows.Forms.DockStyle.Top;
            this.timezoneLocal.Location = new System.Drawing.Point(3, 19);
            this.timezoneLocal.Name = "timezoneLocal";
            this.timezoneLocal.Size = new System.Drawing.Size(194, 19);
            this.timezoneLocal.TabIndex = 0;
            this.timezoneLocal.Text = "Local";
            this.timezoneLocal.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.panel1, 2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.createButton);
            this.panel1.Location = new System.Drawing.Point(3, 280);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(575, 38);
            this.panel1.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Image = global::StorageExplorer.Properties.Resources.cancel16;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(311, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 34);
            this.button1.TabIndex = 1;
            this.button1.Text = "Cancel";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            // 
            // createButton
            // 
            this.createButton.Image = global::StorageExplorer.Properties.Resources.link16;
            this.createButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.createButton.Location = new System.Drawing.Point(97, 0);
            this.createButton.Name = "createButton";
            this.createButton.Size = new System.Drawing.Size(75, 34);
            this.createButton.TabIndex = 0;
            this.createButton.Text = "Create";
            this.createButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.createButton.UseVisualStyleBackColor = true;
            this.createButton.Click += new System.EventHandler(this.createButton_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.ImageList = this.imageList1;
            this.tabControl1.Location = new System.Drawing.Point(0, 38);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(595, 355);
            this.tabControl1.TabIndex = 1;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            this.tabControl1.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabControl1_Selecting);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tableLayoutPanel1);
            this.tabPage1.ImageKey = "param16.png";
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(587, 327);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Selection";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.tableLayoutPanel2);
            this.tabPage2.ImageKey = "link16.png";
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(587, 327);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Keys";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 53F));
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.objectLabel, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label6, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.urlLabel, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.copyUrlButton, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 0, 6);
            this.tableLayoutPanel2.Controls.Add(this.label7, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.queryLabel, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.copyQueryButton, 1, 5);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 7;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 94F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(581, 321);
            this.tableLayoutPanel2.TabIndex = 1;
            this.tableLayoutPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel2_Paint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 10);
            this.label5.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "Object";
            // 
            // objectLabel
            // 
            this.objectLabel.BackColor = System.Drawing.Color.Gainsboro;
            this.objectLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.objectLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.objectLabel.Location = new System.Drawing.Point(3, 29);
            this.objectLabel.Name = "objectLabel";
            this.objectLabel.Size = new System.Drawing.Size(522, 40);
            this.objectLabel.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 79);
            this.label6.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(28, 15);
            this.label6.TabIndex = 11;
            this.label6.Text = "URL";
            // 
            // urlLabel
            // 
            this.urlLabel.BackColor = System.Drawing.Color.Gainsboro;
            this.urlLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.urlLabel.Location = new System.Drawing.Point(3, 97);
            this.urlLabel.Name = "urlLabel";
            this.urlLabel.Size = new System.Drawing.Size(522, 60);
            this.urlLabel.TabIndex = 12;
            // 
            // copyUrlButton
            // 
            this.copyUrlButton.Location = new System.Drawing.Point(531, 100);
            this.copyUrlButton.Name = "copyUrlButton";
            this.copyUrlButton.Size = new System.Drawing.Size(47, 23);
            this.copyUrlButton.TabIndex = 13;
            this.copyUrlButton.Text = "Copy";
            this.copyUrlButton.UseVisualStyleBackColor = true;
            this.copyUrlButton.Click += new System.EventHandler(this.copyUrlButton_Click);
            // 
            // panel2
            // 
            this.tableLayoutPanel2.SetColumnSpan(this.panel2, 2);
            this.panel2.Controls.Add(this.closeButton);
            this.panel2.Controls.Add(this.previousButton);
            this.panel2.Location = new System.Drawing.Point(3, 283);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(575, 35);
            this.panel2.TabIndex = 8;
            // 
            // closeButton
            // 
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.closeButton.Image = global::StorageExplorer.Properties.Resources.cancel16;
            this.closeButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.closeButton.Location = new System.Drawing.Point(311, 0);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(75, 34);
            this.closeButton.TabIndex = 1;
            this.closeButton.Text = "Close";
            this.closeButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.closeButton.UseVisualStyleBackColor = true;
            // 
            // previousButton
            // 
            this.previousButton.Image = global::StorageExplorer.Properties.Resources.prev16;
            this.previousButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.previousButton.Location = new System.Drawing.Point(97, 0);
            this.previousButton.Name = "previousButton";
            this.previousButton.Size = new System.Drawing.Size(75, 34);
            this.previousButton.TabIndex = 0;
            this.previousButton.Text = "Previous";
            this.previousButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previousButton.UseVisualStyleBackColor = true;
            this.previousButton.Click += new System.EventHandler(this.previousButton_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 167);
            this.label7.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 15);
            this.label7.TabIndex = 14;
            this.label7.Text = "Query";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // queryLabel
            // 
            this.queryLabel.BackColor = System.Drawing.Color.Gainsboro;
            this.queryLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.queryLabel.Location = new System.Drawing.Point(3, 186);
            this.queryLabel.Name = "queryLabel";
            this.queryLabel.Size = new System.Drawing.Size(522, 68);
            this.queryLabel.TabIndex = 15;
            // 
            // copyQueryButton
            // 
            this.copyQueryButton.Location = new System.Drawing.Point(531, 189);
            this.copyQueryButton.Name = "copyQueryButton";
            this.copyQueryButton.Size = new System.Drawing.Size(47, 23);
            this.copyQueryButton.TabIndex = 16;
            this.copyQueryButton.Text = "Copy";
            this.copyQueryButton.UseVisualStyleBackColor = true;
            this.copyQueryButton.Click += new System.EventHandler(this.copyQueryButton_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "param16.png");
            this.imageList1.Images.SetKeyName(1, "link16.png");
            // 
            // filenameLabel
            // 
            this.filenameLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filenameLabel.Location = new System.Drawing.Point(0, 0);
            this.filenameLabel.Name = "filenameLabel";
            this.filenameLabel.Size = new System.Drawing.Size(595, 38);
            this.filenameLabel.TabIndex = 2;
            // 
            // CreateSASDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(595, 393);
            this.ControlBox = false;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.filenameLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "CreateSASDialog";
            this.Text = "Create SAS URI";
            this.Load += new System.EventHandler(this.CreateSASDialog_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox Strategy;
        private System.Windows.Forms.DateTimePicker ExpiresOn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckedListBox Authorizations;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton timezoneUTC;
        private System.Windows.Forms.RadioButton timezoneLocal;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button createButton;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label objectLabel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label urlLabel;
        private System.Windows.Forms.Button copyUrlButton;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button previousButton;
        private System.Windows.Forms.Label queryLabel;
        private System.Windows.Forms.Button copyQueryButton;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label filenameLabel;
    }
}