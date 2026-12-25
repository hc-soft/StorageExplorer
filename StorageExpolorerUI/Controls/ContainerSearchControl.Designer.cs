
namespace StorageExplorer.Controls
{
    partial class ContainerSearchControl
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.fileSearchCheckbox = new System.Windows.Forms.CheckBox();
            this.DirectoryPositionGroupBox = new System.Windows.Forms.GroupBox();
            this.dirTop = new System.Windows.Forms.RadioButton();
            this.dirBottom = new System.Windows.Forms.RadioButton();
            this.buttonOk = new System.Windows.Forms.Button();
            this.DirectoryPositionGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // fileSearchCheckbox
            // 
            this.fileSearchCheckbox.AutoSize = true;
            this.fileSearchCheckbox.Location = new System.Drawing.Point(13, 13);
            this.fileSearchCheckbox.Name = "fileSearchCheckbox";
            this.fileSearchCheckbox.Size = new System.Drawing.Size(203, 19);
            this.fileSearchCheckbox.TabIndex = 0;
            this.fileSearchCheckbox.Text = "File only (or prefix search by file: )";
            this.fileSearchCheckbox.UseVisualStyleBackColor = true;
            // 
            // DirectoryPositionGroupBox
            // 
            this.DirectoryPositionGroupBox.Controls.Add(this.dirBottom);
            this.DirectoryPositionGroupBox.Controls.Add(this.dirTop);
            this.DirectoryPositionGroupBox.Location = new System.Drawing.Point(16, 38);
            this.DirectoryPositionGroupBox.Name = "DirectoryPositionGroupBox";
            this.DirectoryPositionGroupBox.Size = new System.Drawing.Size(200, 70);
            this.DirectoryPositionGroupBox.TabIndex = 2;
            this.DirectoryPositionGroupBox.TabStop = false;
            this.DirectoryPositionGroupBox.Text = "Directory ";
            // 
            // dirTop
            // 
            this.dirTop.AutoSize = true;
            this.dirTop.Location = new System.Drawing.Point(7, 23);
            this.dirTop.Name = "dirTop";
            this.dirTop.Size = new System.Drawing.Size(44, 19);
            this.dirTop.TabIndex = 0;
            this.dirTop.TabStop = true;
            this.dirTop.Text = "Top";
            this.dirTop.UseVisualStyleBackColor = true;
            // 
            // dirBottom
            // 
            this.dirBottom.AutoSize = true;
            this.dirBottom.Location = new System.Drawing.Point(78, 26);
            this.dirBottom.Name = "dirBottom";
            this.dirBottom.Size = new System.Drawing.Size(65, 19);
            this.dirBottom.TabIndex = 1;
            this.dirBottom.TabStop = true;
            this.dirBottom.Text = "Bottom";
            this.dirBottom.UseVisualStyleBackColor = true;
            // 
            // buttonOk
            // 
            this.buttonOk.Location = new System.Drawing.Point(126, 114);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(75, 23);
            this.buttonOk.TabIndex = 3;
            this.buttonOk.Text = "Ok";
            this.buttonOk.UseVisualStyleBackColor = true;
            this.buttonOk.Click += new System.EventHandler(this.buttonOk_Click);
            // 
            // ContainerSearchControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.DirectoryPositionGroupBox);
            this.Controls.Add(this.fileSearchCheckbox);
            this.Name = "ContainerSearchControl";
            this.Size = new System.Drawing.Size(231, 150);
            this.DirectoryPositionGroupBox.ResumeLayout(false);
            this.DirectoryPositionGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox fileSearchCheckbox;
        private System.Windows.Forms.GroupBox DirectoryPositionGroupBox;
        private System.Windows.Forms.RadioButton dirBottom;
        private System.Windows.Forms.RadioButton dirTop;
        private System.Windows.Forms.Button buttonOk;
    }
}
