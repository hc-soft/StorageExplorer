
namespace StorageExplorer.Forms
{
    partial class AddFolderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddFolderForm));
            this.InputPanel = new System.Windows.Forms.Panel();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.cancelButton = new System.Windows.Forms.Button();
            this.validButton = new System.Windows.Forms.Button();
            this.InputLabel = new System.Windows.Forms.Label();
            this.iconPictureBox = new System.Windows.Forms.PictureBox();
            this.folderTextBox = new System.Windows.Forms.TextBox();
            this.InputPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // InputPanel
            // 
            this.InputPanel.Controls.Add(this.folderTextBox);
            this.InputPanel.Controls.Add(this.InputLabel);
            this.InputPanel.Controls.Add(this.iconPictureBox);
            this.InputPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.InputPanel.Location = new System.Drawing.Point(0, 0);
            this.InputPanel.Name = "InputPanel";
            this.InputPanel.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.InputPanel.Size = new System.Drawing.Size(498, 68);
            this.InputPanel.TabIndex = 0;
            // 
            // buttonPanel
            // 
            this.buttonPanel.Controls.Add(this.cancelButton);
            this.buttonPanel.Controls.Add(this.validButton);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonPanel.Location = new System.Drawing.Point(0, 68);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(498, 40);
            this.buttonPanel.TabIndex = 1;
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cancelButton.Image = global::StorageExplorer.Properties.Resources.cancel16;
            this.cancelButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cancelButton.Location = new System.Drawing.Point(331, 0);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(105, 36);
            this.cancelButton.TabIndex = 13;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // validButton
            // 
            this.validButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.validButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.validButton.Image = global::StorageExplorer.Properties.Resources.ok16;
            this.validButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.validButton.Location = new System.Drawing.Point(63, 0);
            this.validButton.Margin = new System.Windows.Forms.Padding(10, 3, 3, 3);
            this.validButton.Name = "validButton";
            this.validButton.Size = new System.Drawing.Size(105, 36);
            this.validButton.TabIndex = 12;
            this.validButton.Text = "OK";
            this.validButton.UseVisualStyleBackColor = true;
            // 
            // InputLabel
            // 
            this.InputLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.InputLabel.Location = new System.Drawing.Point(110, 0);
            this.InputLabel.Name = "InputLabel";
            this.InputLabel.Size = new System.Drawing.Size(91, 68);
            this.InputLabel.TabIndex = 0;
            this.InputLabel.Text = "Folder name :";
            this.InputLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // iconPictureBox
            // 
            this.iconPictureBox.Dock = System.Windows.Forms.DockStyle.Left;
            this.iconPictureBox.Image = global::StorageExplorer.Properties.Resources.newfolder64;
            this.iconPictureBox.Location = new System.Drawing.Point(10, 0);
            this.iconPictureBox.Margin = new System.Windows.Forms.Padding(10, 3, 3, 3);
            this.iconPictureBox.Name = "iconPictureBox";
            this.iconPictureBox.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.iconPictureBox.Size = new System.Drawing.Size(100, 68);
            this.iconPictureBox.TabIndex = 1;
            this.iconPictureBox.TabStop = false;
            // 
            // folderTextBox
            // 
            this.folderTextBox.AcceptsReturn = true;
            this.folderTextBox.HideSelection = false;
            this.folderTextBox.Location = new System.Drawing.Point(198, 24);
            this.folderTextBox.Name = "folderTextBox";
            this.folderTextBox.Size = new System.Drawing.Size(288, 23);
            this.folderTextBox.TabIndex = 2;
            // 
            // AddFolderForm
            // 
            this.AcceptButton = this.validButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(498, 113);
            this.Controls.Add(this.buttonPanel);
            this.Controls.Add(this.InputPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AddFolderForm";
            this.Text = "Create a Folder";
            this.InputPanel.ResumeLayout(false);
            this.InputPanel.PerformLayout();
            this.buttonPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel InputPanel;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.TextBox folderTextBox;
        private System.Windows.Forms.Label InputLabel;
        private System.Windows.Forms.PictureBox iconPictureBox;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button validButton;
    }
}