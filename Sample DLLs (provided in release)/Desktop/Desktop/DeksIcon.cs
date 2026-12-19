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
    public partial class DeksIcon : UserControl
    {
        public DeksIcon()
        {
            InitializeComponent();

        }

        private void Icon_Load(object sender, EventArgs e)
        {
            name.ForeColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("DesktopTextColor", "#000000"));
        }
    }
}
