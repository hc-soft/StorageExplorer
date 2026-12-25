
namespace StorageExplorer.Forms
{
    partial class ConnectionEditForm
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
            this.layoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameTextbox = new System.Windows.Forms.TextBox();
            this.connectionTypeLabel = new System.Windows.Forms.Label();
            this.typeCombobox = new System.Windows.Forms.ComboBox();
            this.sharedKeysLabel = new System.Windows.Forms.Label();
            this.sharedKeyPanel = new System.Windows.Forms.Panel();
            this.sasUriList = new System.Windows.Forms.ListView();
            this.columnKey = new System.Windows.Forms.ColumnHeader();
            this.columnReadonly = new System.Windows.Forms.ColumnHeader();
            this.sharedKeyTopPanel = new System.Windows.Forms.Panel();
            this.removeUriButton = new System.Windows.Forms.Button();
            this.addUriButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.readonlyCheckBox = new System.Windows.Forms.CheckBox();
            this.displayNameTextbox = new System.Windows.Forms.TextBox();
            this.displayNameLabel = new System.Windows.Forms.Label();
            this.connectionStringLabel = new System.Windows.Forms.Label();
            this.connectionStringtextbox = new System.Windows.Forms.TextBox();
            this.methodGroupbox = new System.Windows.Forms.GroupBox();
            this.methodSasRadioButton = new System.Windows.Forms.RadioButton();
            this.methodAccountRadioButton = new System.Windows.Forms.RadioButton();
            this.connectionMethodLabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.cancelButton = new System.Windows.Forms.Button();
            this.validButton = new System.Windows.Forms.Button();
            this.layoutPanel.SuspendLayout();
            this.sharedKeyPanel.SuspendLayout();
            this.sharedKeyTopPanel.SuspendLayout();
            this.methodGroupbox.SuspendLayout();
            this.panel1.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // layoutPanel
            // 
            this.layoutPanel.ColumnCount = 2;
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.75227F));
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 79.24773F));
            this.layoutPanel.Controls.Add(this.nameLabel, 0, 1);
            this.layoutPanel.Controls.Add(this.nameTextbox, 1, 1);
            this.layoutPanel.Controls.Add(this.connectionTypeLabel, 0, 7);
            this.layoutPanel.Controls.Add(this.typeCombobox, 1, 7);
            this.layoutPanel.Controls.Add(this.sharedKeysLabel, 0, 14);
            this.layoutPanel.Controls.Add(this.sharedKeyPanel, 1, 14);
            this.layoutPanel.Controls.Add(this.label1, 0, 5);
            this.layoutPanel.Controls.Add(this.readonlyCheckBox, 1, 5);
            this.layoutPanel.Controls.Add(this.displayNameTextbox, 1, 3);
            this.layoutPanel.Controls.Add(this.displayNameLabel, 0, 3);
            this.layoutPanel.Controls.Add(this.connectionStringLabel, 0, 11);
            this.layoutPanel.Controls.Add(this.connectionStringtextbox, 1, 11);
            this.layoutPanel.Controls.Add(this.methodGroupbox, 1, 9);
            this.layoutPanel.Controls.Add(this.connectionMethodLabel, 0, 9);
            this.layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPanel.Location = new System.Drawing.Point(0, 0);
            this.layoutPanel.Name = "layoutPanel";
            this.layoutPanel.RowCount = 15;
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 9F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 9F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 273F));
            this.layoutPanel.Size = new System.Drawing.Size(1019, 577);
            this.layoutPanel.TabIndex = 0;
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nameLabel.Location = new System.Drawing.Point(3, 15);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(205, 35);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Connection Name";
            // 
            // nameTextbox
            // 
            this.nameTextbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nameTextbox.Location = new System.Drawing.Point(214, 18);
            this.nameTextbox.Name = "nameTextbox";
            this.nameTextbox.Size = new System.Drawing.Size(802, 23);
            this.nameTextbox.TabIndex = 1;
            // 
            // connectionTypeLabel
            // 
            this.connectionTypeLabel.AutoSize = true;
            this.connectionTypeLabel.Location = new System.Drawing.Point(3, 140);
            this.connectionTypeLabel.Name = "connectionTypeLabel";
            this.connectionTypeLabel.Size = new System.Drawing.Size(96, 15);
            this.connectionTypeLabel.TabIndex = 6;
            this.connectionTypeLabel.Text = "Connection Type";
            this.connectionTypeLabel.Click += new System.EventHandler(this.label2_Click);
            // 
            // typeCombobox
            // 
            this.typeCombobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.typeCombobox.FormattingEnabled = true;
            this.typeCombobox.Items.AddRange(new object[] {
            "Azure Storage"});
            this.typeCombobox.Location = new System.Drawing.Point(214, 143);
            this.typeCombobox.Name = "typeCombobox";
            this.typeCombobox.Size = new System.Drawing.Size(291, 23);
            this.typeCombobox.TabIndex = 7;
            this.typeCombobox.SelectedIndexChanged += new System.EventHandler(this.typeCombobox_SelectedIndexChanged);
            // 
            // sharedKeysLabel
            // 
            this.sharedKeysLabel.AutoSize = true;
            this.sharedKeysLabel.Location = new System.Drawing.Point(3, 287);
            this.sharedKeysLabel.Name = "sharedKeysLabel";
            this.sharedKeysLabel.Size = new System.Drawing.Size(70, 15);
            this.sharedKeysLabel.TabIndex = 10;
            this.sharedKeysLabel.Tag = "azureconnection.sasuri";
            this.sharedKeysLabel.Text = "Shared Keys";
            // 
            // sharedKeyPanel
            // 
            this.sharedKeyPanel.Controls.Add(this.sasUriList);
            this.sharedKeyPanel.Controls.Add(this.sharedKeyTopPanel);
            this.sharedKeyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sharedKeyPanel.Location = new System.Drawing.Point(214, 290);
            this.sharedKeyPanel.Name = "sharedKeyPanel";
            this.sharedKeyPanel.Size = new System.Drawing.Size(802, 284);
            this.sharedKeyPanel.TabIndex = 12;
            this.sharedKeyPanel.Tag = "azureconnection.sasuri";
            // 
            // sasUriList
            // 
            this.sasUriList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnKey,
            this.columnReadonly});
            this.sasUriList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sasUriList.GridLines = true;
            this.sasUriList.HideSelection = false;
            this.sasUriList.LabelEdit = true;
            this.sasUriList.Location = new System.Drawing.Point(0, 40);
            this.sasUriList.MultiSelect = false;
            this.sasUriList.Name = "sasUriList";
            this.sasUriList.Size = new System.Drawing.Size(802, 244);
            this.sasUriList.TabIndex = 11;
            this.sasUriList.UseCompatibleStateImageBehavior = false;
            this.sasUriList.View = System.Windows.Forms.View.Details;
            // 
            // columnKey
            // 
            this.columnKey.Text = "Shared Key";
            this.columnKey.Width = 400;
            // 
            // columnReadonly
            // 
            this.columnReadonly.Text = "Readonly";
            this.columnReadonly.Width = 100;
            // 
            // sharedKeyTopPanel
            // 
            this.sharedKeyTopPanel.Controls.Add(this.removeUriButton);
            this.sharedKeyTopPanel.Controls.Add(this.addUriButton);
            this.sharedKeyTopPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.sharedKeyTopPanel.Location = new System.Drawing.Point(0, 0);
            this.sharedKeyTopPanel.Name = "sharedKeyTopPanel";
            this.sharedKeyTopPanel.Size = new System.Drawing.Size(802, 40);
            this.sharedKeyTopPanel.TabIndex = 0;
            // 
            // removeUriButton
            // 
            this.removeUriButton.Image = global::StorageExplorer.Properties.Resources.minus16;
            this.removeUriButton.Location = new System.Drawing.Point(48, 6);
            this.removeUriButton.Name = "removeUriButton";
            this.removeUriButton.Size = new System.Drawing.Size(39, 28);
            this.removeUriButton.TabIndex = 1;
            this.removeUriButton.UseVisualStyleBackColor = true;
            this.removeUriButton.Click += new System.EventHandler(this.removeUriButton_Click);
            // 
            // addUriButton
            // 
            this.addUriButton.Image = global::StorageExplorer.Properties.Resources.plus16;
            this.addUriButton.Location = new System.Drawing.Point(3, 6);
            this.addUriButton.Name = "addUriButton";
            this.addUriButton.Size = new System.Drawing.Size(39, 28);
            this.addUriButton.TabIndex = 0;
            this.addUriButton.UseVisualStyleBackColor = true;
            this.addUriButton.Click += new System.EventHandler(this.addUriButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 15);
            this.label1.TabIndex = 13;
            this.label1.Text = "Readonly";
            // 
            // readonlyCheckBox
            // 
            this.readonlyCheckBox.AutoSize = true;
            this.readonlyCheckBox.Location = new System.Drawing.Point(214, 104);
            this.readonlyCheckBox.Name = "readonlyCheckBox";
            this.readonlyCheckBox.Size = new System.Drawing.Size(198, 19);
            this.readonlyCheckBox.TabIndex = 14;
            this.readonlyCheckBox.Text = " (Is this connection is Readonly?)";
            this.readonlyCheckBox.UseVisualStyleBackColor = true;
            // 
            // displayNameTextbox
            // 
            this.displayNameTextbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.displayNameTextbox.Location = new System.Drawing.Point(214, 63);
            this.displayNameTextbox.Name = "displayNameTextbox";
            this.displayNameTextbox.Size = new System.Drawing.Size(802, 23);
            this.displayNameTextbox.TabIndex = 3;
            // 
            // displayNameLabel
            // 
            this.displayNameLabel.AutoSize = true;
            this.displayNameLabel.Location = new System.Drawing.Point(3, 60);
            this.displayNameLabel.Name = "displayNameLabel";
            this.displayNameLabel.Size = new System.Drawing.Size(80, 15);
            this.displayNameLabel.TabIndex = 2;
            this.displayNameLabel.Text = "Display Name";
            // 
            // connectionStringLabel
            // 
            this.connectionStringLabel.AutoSize = true;
            this.connectionStringLabel.Location = new System.Drawing.Point(3, 244);
            this.connectionStringLabel.Name = "connectionStringLabel";
            this.connectionStringLabel.Size = new System.Drawing.Size(103, 15);
            this.connectionStringLabel.TabIndex = 8;
            this.connectionStringLabel.Tag = "azureconnection.account";
            this.connectionStringLabel.Text = "Connection String";
            // 
            // connectionStringtextbox
            // 
            this.connectionStringtextbox.Location = new System.Drawing.Point(214, 247);
            this.connectionStringtextbox.Name = "connectionStringtextbox";
            this.connectionStringtextbox.Size = new System.Drawing.Size(773, 23);
            this.connectionStringtextbox.TabIndex = 9;
            this.connectionStringtextbox.Tag = "azureconnection.account";
            // 
            // methodGroupbox
            // 
            this.methodGroupbox.Controls.Add(this.methodSasRadioButton);
            this.methodGroupbox.Controls.Add(this.methodAccountRadioButton);
            this.methodGroupbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.methodGroupbox.Location = new System.Drawing.Point(214, 183);
            this.methodGroupbox.Name = "methodGroupbox";
            this.methodGroupbox.Size = new System.Drawing.Size(802, 50);
            this.methodGroupbox.TabIndex = 16;
            this.methodGroupbox.TabStop = false;
            this.methodGroupbox.Tag = "azureconnection";
            this.methodGroupbox.Text = "Connection Method";
            // 
            // methodSasRadioButton
            // 
            this.methodSasRadioButton.AutoSize = true;
            this.methodSasRadioButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.methodSasRadioButton.Location = new System.Drawing.Point(73, 19);
            this.methodSasRadioButton.Name = "methodSasRadioButton";
            this.methodSasRadioButton.Size = new System.Drawing.Size(63, 28);
            this.methodSasRadioButton.TabIndex = 1;
            this.methodSasRadioButton.Text = "SAS Uri";
            this.methodSasRadioButton.UseVisualStyleBackColor = true;
            this.methodSasRadioButton.CheckedChanged += new System.EventHandler(this.methodAccountRadioButton_CheckedChanged);
            // 
            // methodAccountRadioButton
            // 
            this.methodAccountRadioButton.AutoSize = true;
            this.methodAccountRadioButton.Checked = true;
            this.methodAccountRadioButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.methodAccountRadioButton.Location = new System.Drawing.Point(3, 19);
            this.methodAccountRadioButton.Name = "methodAccountRadioButton";
            this.methodAccountRadioButton.Size = new System.Drawing.Size(70, 28);
            this.methodAccountRadioButton.TabIndex = 0;
            this.methodAccountRadioButton.TabStop = true;
            this.methodAccountRadioButton.Text = "Account";
            this.methodAccountRadioButton.UseVisualStyleBackColor = true;
            this.methodAccountRadioButton.CheckedChanged += new System.EventHandler(this.methodAccountRadioButton_CheckedChanged);
            // 
            // connectionMethodLabel
            // 
            this.connectionMethodLabel.AutoSize = true;
            this.connectionMethodLabel.Location = new System.Drawing.Point(3, 180);
            this.connectionMethodLabel.Name = "connectionMethodLabel";
            this.connectionMethodLabel.Size = new System.Drawing.Size(114, 15);
            this.connectionMethodLabel.TabIndex = 17;
            this.connectionMethodLabel.Tag = "azureconnection";
            this.connectionMethodLabel.Text = "Connection Method";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button2);
            this.panel1.Location = new System.Drawing.Point(8, 8);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(487, 36);
            this.panel1.TabIndex = 10;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(30, 0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(105, 36);
            this.button2.TabIndex = 8;
            this.button2.Text = "OK";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // buttonPanel
            // 
            this.buttonPanel.Controls.Add(this.cancelButton);
            this.buttonPanel.Controls.Add(this.validButton);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonPanel.Location = new System.Drawing.Point(0, 577);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(1019, 44);
            this.buttonPanel.TabIndex = 10;
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cancelButton.Image = global::StorageExplorer.Properties.Resources.cancel16;
            this.cancelButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cancelButton.Location = new System.Drawing.Point(550, 4);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(105, 36);
            this.cancelButton.TabIndex = 9;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // validButton
            // 
            this.validButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.validButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.validButton.Image = global::StorageExplorer.Properties.Resources.ok16;
            this.validButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.validButton.Location = new System.Drawing.Point(282, 4);
            this.validButton.Margin = new System.Windows.Forms.Padding(10, 3, 3, 3);
            this.validButton.Name = "validButton";
            this.validButton.Size = new System.Drawing.Size(105, 36);
            this.validButton.TabIndex = 8;
            this.validButton.Text = "OK";
            this.validButton.UseVisualStyleBackColor = true;
            // 
            // ConnectionEditForm
            // 
            this.AcceptButton = this.validButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(1019, 621);
            this.Controls.Add(this.layoutPanel);
            this.Controls.Add(this.buttonPanel);
            this.Name = "ConnectionEditForm";
            this.Text = "Create/Edit Connection";
            this.layoutPanel.ResumeLayout(false);
            this.layoutPanel.PerformLayout();
            this.sharedKeyPanel.ResumeLayout(false);
            this.sharedKeyTopPanel.ResumeLayout(false);
            this.methodGroupbox.ResumeLayout(false);
            this.methodGroupbox.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutPanel;
        private System.Windows.Forms.TextBox displayNameTextbox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameTextbox;
        private System.Windows.Forms.Label displayNameLabel;
        private System.Windows.Forms.Label connectionTypeLabel;
        private System.Windows.Forms.ComboBox typeCombobox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button validButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox readonlyCheckBox;
        private System.Windows.Forms.GroupBox methodGroupbox;
        private System.Windows.Forms.RadioButton methodSasRadioButton;
        private System.Windows.Forms.RadioButton methodAccountRadioButton;
        private System.Windows.Forms.Label connectionMethodLabel;
        private System.Windows.Forms.Label sharedKeysLabel;
        private System.Windows.Forms.Panel sharedKeyPanel;
        private System.Windows.Forms.ListView sasUriList;
        private System.Windows.Forms.ColumnHeader columnKey;
        private System.Windows.Forms.ColumnHeader columnReadonly;
        private System.Windows.Forms.Panel sharedKeyTopPanel;
        private System.Windows.Forms.Label connectionStringLabel;
        private System.Windows.Forms.TextBox connectionStringtextbox;
        private System.Windows.Forms.Button removeUriButton;
        private System.Windows.Forms.Button addUriButton;
    }
}