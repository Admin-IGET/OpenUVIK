using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenUVIK;

namespace Desktop
{
    class Desktop : FlowLayoutPanel, IUvikPlugin
    {
        public string PlugName
        {
            get { return "Desktop"; }
        }
        public static bool DontStartAutomatically = false;
        public static bool IsOpenableProgram = false;
        public string DesktopBackgroud = AppDomain.CurrentDomain.BaseDirectory + @"Images\DesktopBackground.png";
        public Desktop()
        {
            LoadTheBkacgond();
            FlowDirection = FlowDirection.TopDown;
            Dock = DockStyle.Fill;
            ContextMenuStrip cms = new ContextMenuStrip();
            cms.Renderer = new ToolStripSystemRenderer();
            cms.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("ContextMenuBackgroundColor", "#C0C7C8"));
            cms.ForeColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("ContextMenuForegroundColor", "#000000"));
            cms.Closed += (s, e) => Program.UvikPanel.bg.SendToBack();
            cms.Items.Add("Change desktop background", null, (s, e) => { 
                using (OpenFileDialog fd = new OpenFileDialog())
                {
                    fd.Filter = "Image files|*.png;*.jpg;*.jpeg";
                    fd.FileName = "";
                    fd.Title = "Change the desktop background";
                    fd.Multiselect = false;
                    Program.UvikPanel.bg.TopMost = true;
                    if (fd.ShowDialog() == DialogResult.OK)
                    {
                        Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory + @"Images");
                        File.Copy(fd.FileName, DesktopBackgroud, true);
                        LoadTheBkacgond();
                    }
                    Program.UvikPanel.bg.TopMost = false;
                }
            });              
            cms.Items.Add("Remove desktop background", null, (s, e) => { 

                File.Delete(DesktopBackgroud);
                BackgroundImage = null;

            });            
            cms.Items.Add("Change desktop background layout", null, (s, e) => {
                ChangeTheBackgroundLayout ctbl = new ChangeTheBackgroundLayout();
                ctbl.ShowDialog();
                LoadTheBkacgond();
            });
            MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    cms.Show(Cursor.Position);
                }
            };
            foreach (string file in Directory.EnumerateFiles(Environment.GetFolderPath(Environment.SpecialFolder.Desktop)))
            {
                DeksIcon icn = new DeksIcon();
                icn.name.Text = Path.GetFileNameWithoutExtension(file);
                icn.picture.Image = System.Drawing.Icon.ExtractAssociatedIcon(file).ToBitmap();
                Action clck = new Action(() => {
                    System.Diagnostics.Process.Start(file);
                });
                icn.DoubleClick += (s, e) =>
                {
                    clck();
                };               
                icn.name.DoubleClick += (s, e) =>
                {
                    clck();
                };                
                icn.picture.DoubleClick += (s, e) =>
                {
                    clck();
                };
                this.Controls.Add(icn);
            }
            

        }            
        public void LoadTheBkacgond()
        {
            if (File.Exists(DesktopBackgroud))
            {
                Image img;
                using (var bmpTemp = new Bitmap(DesktopBackgroud))
                {
                    img = new Bitmap(bmpTemp);
                }
                BackgroundImage = img;
            }

            if (SettingMan.LoadStrSetting("DesktopBackgroundImageLayout", "Tile") == "Tile")
            {
                BackgroundImageLayout = ImageLayout.Tile;
            }
            else if (SettingMan.LoadStrSetting("DesktopBackgroundImageLayout", "Center") == "Center")
            {
                BackgroundImageLayout = ImageLayout.Center;
            }
            else if (SettingMan.LoadStrSetting("DesktopBackgroundImageLayout", "Zoom") == "Zoom")
            {
                BackgroundImageLayout = ImageLayout.Zoom;
            }
            else if (SettingMan.LoadStrSetting("DesktopBackgroundImageLayout", "Stretch") == "Stretch")
            {
                BackgroundImageLayout = ImageLayout.Stretch;
            }
        }
    }
}
