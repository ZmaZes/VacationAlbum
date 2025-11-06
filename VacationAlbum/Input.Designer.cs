namespace VacationAlbum
{
    partial class Input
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Input));
            this.InputTextBox = new System.Windows.Forms.TextBox();
            this.InputDone = new System.Windows.Forms.Button();
            this.InputCancel = new System.Windows.Forms.Button();
            this.InputGroup = new System.Windows.Forms.GroupBox();
            this.InputReset = new System.Windows.Forms.Button();
            this.InputGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // InputTextBox
            // 
            this.InputTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.InputTextBox.Location = new System.Drawing.Point(3, 24);
            this.InputTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.InputTextBox.Multiline = true;
            this.InputTextBox.Name = "InputTextBox";
            this.InputTextBox.Size = new System.Drawing.Size(400, 138);
            this.InputTextBox.TabIndex = 0;
            // 
            // InputDone
            // 
            this.InputDone.Location = new System.Drawing.Point(314, 184);
            this.InputDone.Margin = new System.Windows.Forms.Padding(4);
            this.InputDone.Name = "InputDone";
            this.InputDone.Size = new System.Drawing.Size(103, 29);
            this.InputDone.TabIndex = 2;
            this.InputDone.Text = "Done";
            this.InputDone.UseVisualStyleBackColor = true;
            this.InputDone.Click += new System.EventHandler(this.InputDone_Click);
            // 
            // InputCancel
            // 
            this.InputCancel.Location = new System.Drawing.Point(203, 184);
            this.InputCancel.Margin = new System.Windows.Forms.Padding(4);
            this.InputCancel.Name = "InputCancel";
            this.InputCancel.Size = new System.Drawing.Size(103, 29);
            this.InputCancel.TabIndex = 3;
            this.InputCancel.Text = "Cancel";
            this.InputCancel.UseVisualStyleBackColor = true;
            this.InputCancel.Click += new System.EventHandler(this.InputCancel_Click);
            // 
            // InputGroup
            // 
            this.InputGroup.BackColor = System.Drawing.Color.Transparent;
            this.InputGroup.Controls.Add(this.InputTextBox);
            this.InputGroup.Location = new System.Drawing.Point(12, 12);
            this.InputGroup.Name = "InputGroup";
            this.InputGroup.Size = new System.Drawing.Size(406, 165);
            this.InputGroup.TabIndex = 4;
            this.InputGroup.TabStop = false;
            this.InputGroup.Text = "Enter New Text";
            // 
            // InputReset
            // 
            this.InputReset.Location = new System.Drawing.Point(12, 184);
            this.InputReset.Margin = new System.Windows.Forms.Padding(4);
            this.InputReset.Name = "InputReset";
            this.InputReset.Size = new System.Drawing.Size(103, 29);
            this.InputReset.TabIndex = 5;
            this.InputReset.Text = "Reset";
            this.InputReset.UseVisualStyleBackColor = true;
            this.InputReset.Click += new System.EventHandler(this.InputReset_Click);
            // 
            // Input
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(217)))), ((int)(((byte)(158)))));
            this.ClientSize = new System.Drawing.Size(430, 226);
            this.Controls.Add(this.InputReset);
            this.Controls.Add(this.InputGroup);
            this.Controls.Add(this.InputCancel);
            this.Controls.Add(this.InputDone);
            this.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Input";
            this.ShowInTaskbar = false;
            this.Text = "Input";
            this.InputGroup.ResumeLayout(false);
            this.InputGroup.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox InputTextBox;
        private System.Windows.Forms.Button InputDone;
        private System.Windows.Forms.Button InputCancel;
        private System.Windows.Forms.GroupBox InputGroup;
        private System.Windows.Forms.Button InputReset;
    }
}