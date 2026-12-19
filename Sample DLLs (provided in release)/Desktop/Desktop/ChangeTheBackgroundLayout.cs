using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenUVIK;
namespace Desktop
{
    public partial class ChangeTheBackgroundLayout : Form
    {
        public ChangeTheBackgroundLayout()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("MenuBackgroundColor", "#C0C7C8"));
        }

        private void ChangeTheBackgroundLayout_Load(object sender, EventArgs e)
        {
            SettingMan.NoTaskBarAltTab(this);
            comboBox1.Items.Add("Tile");
            comboBox1.Items.Add("Center");
            comboBox1.Items.Add("Zoom");
            comboBox1.Items.Add("Stretch");
            if (SettingMan.LoadStrSetting("DesktopBackgroundImageLayout", "Tile") == "Tile")
            {
                comboBox1.SelectedIndex = 0;
            }
            else if (SettingMan.LoadStrSetting("DesktopBackgroundImageLayout", "Center") == "Center")
            {
                comboBox1.SelectedIndex = 1;
            }
            else if (SettingMan.LoadStrSetting("DesktopBackgroundImageLayout", "Zoom") == "Zoom")
            {
                comboBox1.SelectedIndex = 2;
            }
            else if (SettingMan.LoadStrSetting("DesktopBackgroundImageLayout", "Stretch") == "Stretch")
            {
                comboBox1.SelectedIndex = 3;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                SettingMan.SaveStrSetting("DesktopBackgroundImageLayout", "Tile");
            }            
            else if (comboBox1.SelectedIndex == 1)
            {
                SettingMan.SaveStrSetting("DesktopBackgroundImageLayout", "Center");
            }           
            else if (comboBox1.SelectedIndex == 2)
            {
                SettingMan.SaveStrSetting("DesktopBackgroundImageLayout", "Zoom");
            } 
            else if (comboBox1.SelectedIndex == 3)
            {
                SettingMan.SaveStrSetting("DesktopBackgroundImageLayout", "Stretch");
            }
            this.Close();

        }
    }
}
