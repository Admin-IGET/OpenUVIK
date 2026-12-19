using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenUVIK;
namespace Shutdown
{
    public partial class Opitons : Form
    {
        public Opitons()
        {
            InitializeComponent();
        }

        private void Opitons_Load(object sender, EventArgs e)
        {
            SettingMan.NoTaskBarAltTab(this);
            
            foreach (Control c in this.Controls)
            {
                c.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("ButtonColor", "#F0F0F0"));
                if (c is Button)
                {
                    c.MouseEnter += (s, ea) =>
                    {
                        c.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("ButtonColorWhenPointedAt", "#8080FF"));
                    };

                    c.MouseLeave += (s, ea) =>
                    {
                        c.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("ButtonColor", "#F0F0F0"));
                    };
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            button1.Hide();
            button2.Hide();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Hide();
            button2.Hide();
            Cursor.Hide();
            if (winreturn.Checked)
            {
                Program.UvikPanel.AllowClose = true;
                Program.UvikPanel.Close();
                return;
            }
            else if (shutdn.Checked)
            {
                Process.Start("shutdown.exe", "-s -t 0");
            }
            else if (restartck.Checked)
            {
                Process.Start("shutdown.exe", "/r /t 0");
            }
            Program.UvikPanel.AllowClose = true;
            Program.UvikPanel.Close();
        }
    }
}
