
namespace OpenUVIK
{
    partial class UvikPanel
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
            this.secret = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // secret
            // 
            this.secret.AutoSize = true;
            this.secret.Location = new System.Drawing.Point(-5, -5);
            this.secret.Name = "secret";
            this.secret.Size = new System.Drawing.Size(0, 13);
            this.secret.TabIndex = 0;
            // 
            // UvikPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(199)))), ((int)(((byte)(200)))));
            this.ClientSize = new System.Drawing.Size(800, 28);
            this.Controls.Add(this.secret);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "UvikPanel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "UvikPanel";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.UvikPanel_FormClosing);
            this.Load += new System.EventHandler(this.UvikPanel_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label secret;
    }
}