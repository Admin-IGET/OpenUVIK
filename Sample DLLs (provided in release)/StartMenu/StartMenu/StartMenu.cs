using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenUVIK;
namespace StartMenu
{
    public partial class StartMenu : Form, IUvikPlugin
    {
        public string PlugName
        {
            get { return "StartMenu"; }
        }
        Image flder = null;
        public static bool DontStartAutomatically = false;
        public static bool IsOpenableProgram = false;
        public StartMenu()
        {
            InitializeComponent();
            SettingMan.NoTaskBarAltTab(this);
            flder = Image.FromFile(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images\\flder.png"
            ));
            pictureBox1.Image = Image.FromFile(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images\\banner.png"
            ));
            pictureBox2.Image = Image.FromFile(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images\\shutdown.png"
            ));            
            pictureBox3.Image = Image.FromFile(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images\\programs.png"
            ));          
            pictureBox4.Image = Image.FromFile(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images\\documents.png"
            ));           
            pictureBox5.Image = Image.FromFile(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images\\settings.png"
            ));
            this.Deactivate += (s, e) =>
            {
                if (programs.Visible || documents.Visible || settings.Visible) return;
                HideStart();
            };
            RegisterClickAction(panel1, () => {
                Form shutdownForm = Program.Plugins.OpenForm("Shutdown");
                shutdownForm.FormClosed += (s, e) =>
                {
                    shutdownForm.Dispose();
                };
                shutdownForm.Show();
            });
            programs.Renderer = new ToolStripSystemRenderer();
            documents.Renderer = new ToolStripSystemRenderer();
            settings.Renderer = new ToolStripSystemRenderer();
            programs.ShowCheckMargin = false;
            documents.ShowCheckMargin = false;
            settings.ShowCheckMargin = false;
            settings.ShowImageMargin = false;
            programs.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuBackgroundColor", "#C0C7C8"));
            documents.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuBackgroundColor", "#C0C7C8"));
            settings.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuBackgroundColor", "#C0C7C8"));
            this.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuBackgroundColor", "#C0C7C8"));

            programs.Closed += (s, e) =>
            {

                CloseContextMenu();
            };

            documents.Closed += (s, e) =>
            {
                CloseContextMenu();
            };            
            
            settings.Closed += (s, e) =>
            {
                CloseContextMenu();
            };

            loading.label2.Text = "Programs in Start Menu";
            loading.Show();
            AddThingsFrom(@"C:\ProgramData\Microsoft\Windows\Start Menu\Programs", programs.Items);
            AddThingsFrom(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\Microsoft\Windows\Start Menu\Programs\", programs.Items);
            loading.label2.Text = "Absolutely nothing";
            loading.Hide();
            GetRecentDocuments();
            GetSetings();
            RegisterEnterAction(programsPanel, () => {
                programsTimer.Stop();
                programsTimer.Start();
            });               
            RegisterClickAction(programsPanel, () => {
                programsTimer.Stop();
                programsTimer_Tick(null, null);
            });            
            RegisterLeaveAction(programsPanel, () => {
                programsTimer.Stop();
            });
            RegisterEnterAction(documentsPanel, () => {
                documentsTimer.Stop();
                documentsTimer.Start();
            });               
            RegisterClickAction(documentsPanel, () => {
                documentsTimer.Stop();
                documentsTimer_Tick(null, null);
            });            
            RegisterLeaveAction(documentsPanel, () => {
                documentsTimer.Stop();
            });            
            RegisterEnterAction(settingsPanel, () => {
                settingsTimer.Stop();
                settingsTimer.Start();
            });               
            RegisterClickAction(settingsPanel, () => {
                settingsTimer.Stop();
                settingsTimer_Tick(null, null);
            });            
            RegisterLeaveAction(settingsPanel, () => {
                settingsTimer.Stop();
            });
        }
        List<string> runnings = new List<string>();
        void GetSetings()
        {
            loading.label2.Text = "Settings";
            loading.Show();
            List<string> settingslist = Program.Plugins.GetOpenablePrograms();
            
            foreach (string s in settingslist)
            {
                settings.Items.Add(SettingMan.MakeIntoHumanRadable(s), null, (gs, e) =>
                {
                    if (runnings.Contains(s))
                    {
                        MessageBox.Show("This program is already running.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        Form openme = Program.Plugins.OpenForm(s);
                        runnings.Add(s);
                        openme.FormClosed += (ab, cd) =>
                        {
                            runnings.Remove(s);
                        };
                        openme.Show();
                    }
                });
            }
            loading.Hide();
        }
        void CloseContextMenu()
        {
            if (!this.Bounds.Contains(Cursor.Position)) HideStart();
            else
            {
                documentsPanel.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonBackgroundColor", "#C0C7C8"));
                foreach (Control child in documentsPanel.Controls)
                {
                    child.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonBackgroundColor", "#C0C7C8"));
                    child.ForeColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonForegroundColor", "#000000"));
                }                
                settingsPanel.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonBackgroundColor", "#C0C7C8"));
                foreach (Control child in settingsPanel.Controls)
                {
                    child.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonBackgroundColor", "#C0C7C8"));
                    child.ForeColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonForegroundColor", "#000000"));
                }                
                programsPanel.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonBackgroundColor", "#C0C7C8"));
                foreach (Control child in programsPanel.Controls)
                {
                    child.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonBackgroundColor", "#C0C7C8"));
                    child.ForeColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonForegroundColor", "#000000"));
                }
            }
        }
        void GetRecentDocuments()
        {
            loading.label2.Text = "Recent documents";
            loading.Show();
            Application.DoEvents();
            string documentsSTRING = Environment.GetFolderPath(
                Environment.SpecialFolder.MyDocuments
            );

            var files = Directory.GetFiles(documentsSTRING)
                .OrderByDescending(f => File.GetLastWriteTime(f))
                .Take(10);

            foreach (string f in files)
            {
                documents.Items.Add(
                    new ToolStripMenuItem(
                        Path.GetFileName(f),
                        Icon.ExtractAssociatedIcon(f).ToBitmap(),
                        (s, e) =>
                        {
                            System.Diagnostics.Process.Start(f);
                        }
                    )
                );
            }
            loading.label2.Text = "Absolutely nothing";
            loading.Hide();
        }

        dynamic loading = Program.Plugins.LOADING;
        void AddThingsFrom(string folder, ToolStripItemCollection destination)
        {

            Application.DoEvents();
            foreach (string f in Directory.EnumerateFiles(folder))
            {
                if (Path.GetFileName(f).ToLower() == "desktop.ini") continue;
                destination.Add(new ToolStripMenuItem(
                    Path.GetFileNameWithoutExtension(f),
                    Icon.ExtractAssociatedIcon(f).ToBitmap(),
                    (s, e) =>
                    {
                        System.Diagnostics.Process.Start(f);
                    }
                ));
            }

            foreach (string childFolder in Directory.EnumerateDirectories(folder))
            {
                ToolStripMenuItem folderItem =
                    new ToolStripMenuItem(Path.GetFileName(childFolder));
                folderItem.BackColor = ColorTranslator.FromHtml(
                    SettingMan.LoadStrSetting("StartMenuBackgroundColor", "#C0C7C8")
                );

                folderItem.DropDown.BackColor = folderItem.BackColor;
                folderItem.Image = flder;

                destination.Add(folderItem);

                AddThingsFrom(childFolder, folderItem.DropDownItems);
            }

        }
        
        ContextMenuStrip programs = new ContextMenuStrip();
        ContextMenuStrip documents = new ContextMenuStrip();
        ContextMenuStrip settings = new ContextMenuStrip();

        CheckBox _startButton;

        public void Open(CheckBox startButton)
        {
            _startButton = startButton;
            this.Height = flowLayoutPanel1.Height+5;

            pictureBox1.Top = this.ClientSize.Height - pictureBox1.Height;

            foreach (Control panel in flowLayoutPanel1.Controls)
            {
                if (panel is Panel)
                {
                    if (panel.Tag == "seperator") continue;
                    panel.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonBackgroundColor", "#C0C7C8"));
                    foreach (Control child in panel.Controls)
                    {
                        child.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonBackgroundColor", "#C0C7C8"));
                        child.ForeColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("StartMenuButtonForegroundColor", "#000000"));
                    }
                }
            }
            this.Left = startButton.PointToScreen(Point.Empty).X;
            this.Top = startButton.PointToScreen(Point.Empty).Y - Height;
            this.Show();
            this.Activate();

        }
        public void HideStart()
        {
            if (_startButton != null) _startButton.Checked = false;
            this.Hide();
        }

        public void StartMenu_Load(object sender, EventArgs e)
        {

            foreach (Control panel in flowLayoutPanel1.Controls)
            {
                if (panel is Panel)
                {
                    if (panel.Tag == "seperator") continue;
                    RegisterMouseEvents(panel);
                }
            }
        }
        public void RegisterMouseEvents(Control parent) //this is how you overcomplicate things:
        {
            Action updateColor = () =>
            {
                Point mouse = Cursor.Position;
                Rectangle bounds = parent.RectangleToScreen(parent.ClientRectangle);

                bool hovered = bounds.Contains(mouse);

                Color backColor;
                Color foreColor;

                if (hovered)
                {
                    backColor = ColorTranslator.FromHtml(
                        SettingMan.LoadStrSetting("StartMenuButtonHoveredBackgroundColor", "#0000A8"));

                    foreColor = ColorTranslator.FromHtml(
                        SettingMan.LoadStrSetting("StartMenuButtonHoveredForegroundColor", "#FFFFFF"));
                }
                else
                {
                    backColor = ColorTranslator.FromHtml(
                        SettingMan.LoadStrSetting("StartMenuButtonBackgroundColor", "#C0C7C8"));

                    foreColor = ColorTranslator.FromHtml(
                        SettingMan.LoadStrSetting("StartMenuButtonForegroundColor", "#000000"));
                }

                parent.BackColor = backColor;

                foreach (Control child in parent.Controls)
                {
                    child.BackColor = backColor;
                    child.ForeColor = foreColor;
                }
            };

            parent.MouseEnter += (s, e) => updateColor();
            parent.MouseLeave += (s, e) => updateColor();

            foreach (Control child in parent.Controls)
            {
                child.MouseEnter += (s, e) => updateColor();
                child.MouseLeave += (s, e) => updateColor();
            }
        }
        public void RegisterClickAction(Control parent, Action action)
        {

                parent.Click += (sender, e) => action();
                foreach (Control c in parent.Controls)
                {
                    c.Click += (sender, e) => action();
                }
            
        }

        public void RegisterEnterAction(Control parent, Action action)
        {
            parent.MouseEnter += (s, e) => action();

            foreach (Control child in parent.Controls)
            {
                child.MouseEnter += (s, e) =>
                {
                    Point mouse = parent.PointToClient(Cursor.Position);

                    if (parent.ClientRectangle.Contains(mouse))
                        action();
                };
            }
        }

        public void RegisterLeaveAction(Control parent, Action action)
        {
            Action checkLeave = () =>
            {
                Point mouse = parent.PointToClient(Cursor.Position);

                if (!parent.ClientRectangle.Contains(mouse))
                    action();
            };

            parent.MouseLeave += (s, e) => checkLeave();

            foreach (Control child in parent.Controls)
            {
                child.MouseLeave += (s, e) => checkLeave();
            }
        }

        private void programsTimer_Tick(object sender, EventArgs e)
        {
            Point pos = programsPanel.PointToScreen(
                new Point(programsPanel.Width, 0)
            );
            programs.Show(pos);
            programsTimer.Stop();
        }

        private void documentsTimer_Tick(object sender, EventArgs e)
        {
            Point pos = documentsPanel.PointToScreen(
                new Point(documentsPanel.Width, 0)
            );
            documents.Show(pos);
            documentsTimer.Stop();
        }

        private void settingsTimer_Tick(object sender, EventArgs e)
        {
            Point pos = settingsPanel.PointToScreen(
                new Point(settingsPanel.Width, 0)
            );
            settings.Show(pos);
            settingsTimer.Stop();
        }
    }
}
