
namespace StorageExplorer.Forms
{
    partial class VersionForm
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
            this.versionsListView = new System.Windows.Forms.ListView();
            this.dateColumn = new System.Windows.Forms.ColumnHeader();
            this.lengthColumn = new System.Windows.Forms.ColumnHeader();
            this.versionIdColumn = new System.Windows.Forms.ColumnHeader();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cancelButton = new System.Windows.Forms.Button();
            this.restoreButton = new System.Windows.Forms.Button();
            this.filenameLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // versionsListView
            // 
            this.versionsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.dateColumn,
            this.lengthColumn,
            this.versionIdColumn});
            this.versionsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.versionsListView.Location = new System.Drawing.Point(0, 32);
            this.versionsListView.Name = "versionsListView";
            this.versionsListView.Size = new System.Drawing.Size(460, 490);
            this.versionsListView.TabIndex = 0;
            this.versionsListView.UseCompatibleStateImageBehavior = false;
            this.versionsListView.View = System.Windows.Forms.View.Details;
            this.versionsListView.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.versionsListView_ItemSelectionChanged);
            // 
            // dateColumn
            // 
            this.dateColumn.Text = "Date";
            this.dateColumn.Width = 150;
            // 
            // lengthColumn
            // 
            this.lengthColumn.Text = "Size";
            this.lengthColumn.Width = 100;
            // 
            // versionIdColumn
            // 
            this.versionIdColumn.Text = "Id";
            this.versionIdColumn.Width = 180;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cancelButton);
            this.panel1.Controls.Add(this.restoreButton);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 522);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(460, 37);
            this.panel1.TabIndex = 1;
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.cancelButton.Image = global::StorageExplorer.Properties.Resources.cancel16;
            this.cancelButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cancelButton.Location = new System.Drawing.Point(367, 0);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Padding = new System.Windows.Forms.Padding(10, 0, 5, 0);
            this.cancelButton.Size = new System.Drawing.Size(93, 37);
            this.cancelButton.TabIndex = 1;
            this.cancelButton.Text = "Close";
            this.cancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // restoreButton
            // 
            this.restoreButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.restoreButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.restoreButton.Enabled = false;
            this.restoreButton.Image = global::StorageExplorer.Properties.Resources.save16;
            this.restoreButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.restoreButton.Location = new System.Drawing.Point(0, 0);
            this.restoreButton.Name = "restoreButton";
            this.restoreButton.Padding = new System.Windows.Forms.Padding(10, 0, 5, 0);
            this.restoreButton.Size = new System.Drawing.Size(93, 37);
            this.restoreButton.TabIndex = 0;
            this.restoreButton.Text = "Restore";
            this.restoreButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.restoreButton.UseVisualStyleBackColor = true;
            // 
            // filenameLabel
            // 
            this.filenameLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filenameLabel.Location = new System.Drawing.Point(0, 0);
            this.filenameLabel.Name = "filenameLabel";
            this.filenameLabel.Size = new System.Drawing.Size(460, 32);
            this.filenameLabel.TabIndex = 2;
            // 
            // VersionForm
            // 
            this.AcceptButton = this.restoreButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(460, 559);
            this.Controls.Add(this.versionsListView);
            this.Controls.Add(this.filenameLabel);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "VersionForm";
            this.Text = "Versions";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView versionsListView;
        private System.Windows.Forms.ColumnHeader dateColumn;
        private System.Windows.Forms.ColumnHeader lengthColumn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button restoreButton;
        private System.Windows.Forms.ColumnHeader versionIdColumn;
        private System.Windows.Forms.Label filenameLabel;
    }
}