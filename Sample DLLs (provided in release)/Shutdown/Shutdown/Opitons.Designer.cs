
namespace Shutdown
{
    partial class Opitons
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
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.restartck = new System.Windows.Forms.RadioButton();
            this.shutdn = new System.Windows.Forms.RadioButton();
            this.winreturn = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Location = new System.Drawing.Point(96, 95);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 11;
            this.button2.Text = "Cancel";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button1.Location = new System.Drawing.Point(177, 95);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "OK";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // restartck
            // 
            this.restartck.AutoSize = true;
            this.restartck.Location = new System.Drawing.Point(12, 72);
            this.restartck.Name = "restartck";
            this.restartck.Size = new System.Drawing.Size(124, 17);
            this.restartck.TabIndex = 9;
            this.restartck.Text = "Restart the computer";
            this.restartck.UseVisualStyleBackColor = true;
            // 
            // shutdn
            // 
            this.shutdn.AutoSize = true;
            this.shutdn.Location = new System.Drawing.Point(12, 49);
            this.shutdn.Name = "shutdn";
            this.shutdn.Size = new System.Drawing.Size(127, 17);
            this.shutdn.TabIndex = 8;
            this.shutdn.Text = "Turn off the computer";
            this.shutdn.UseVisualStyleBackColor = true;
            // 
            // winreturn
            // 
            this.winreturn.AutoSize = true;
            this.winreturn.Checked = true;
            this.winreturn.Location = new System.Drawing.Point(12, 26);
            this.winreturn.Name = "winreturn";
            this.winreturn.Size = new System.Drawing.Size(116, 17);
            this.winreturn.TabIndex = 7;
            this.winreturn.TabStop = true;
            this.winreturn.Text = "Return to Windows";
            this.winreturn.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(255, 23);
            this.label1.TabIndex = 6;
            this.label1.Text = "Select what you want to do, then click OK:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Opitons
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(255, 121);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.restartck);
            this.Controls.Add(this.shutdn);
            this.Controls.Add(this.winreturn);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Opitons";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Shut Down";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Opitons_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton restartck;
        private System.Windows.Forms.RadioButton shutdn;
        private System.Windows.Forms.RadioButton winreturn;
        private System.Windows.Forms.Label label1;
    }
}