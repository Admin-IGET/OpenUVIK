using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenUVIK;
namespace AdvancedSettingsEditor
{
    public partial class AdvancedSettingsEditor : Form, IUvikPlugin
    {
        public string PlugName
        {
            get { return "AdvancedSettingsEditor"; }
        }
        public static bool DontStartAutomatically = true;
        public static bool IsOpenableProgram = true;
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetWindowTheme(this.Handle, " ", " ");
        }

        public AdvancedSettingsEditor()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("AdvancedSettingsEditorBackgroundColor", "#C0C7C8"));
            Icon icon = new Icon(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Icons\\settings.ico"
            ));
            this.Icon = icon;
            flowLayoutPanel1.HorizontalScroll.Visible = false;
            
            foreach (string line in File.ReadAllLines(SettingMan.SettingsFile))
            {
                AddSetingField(line.Split("=".ToCharArray())[0], line.Split("=".ToCharArray())[1]);
            }
        }
        List<TextBox> textboxes = new List<TextBox>();
        void AddSetingField(string settingname, string value)
        {
            Panel p = new Panel();
            p.Width = flowLayoutPanel1.Width-30;
            p.Height = 38;
            p.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Label name = new Label();
            name.Text = SettingMan.MakeIntoHumanRadable(settingname);
            name.AutoSize = false;
            name.Dock = DockStyle.Left;
            name.TextAlign = ContentAlignment.MiddleCenter;
            name.Width = name.PreferredWidth;
            Panel tbholder = new Panel();
            tbholder.Dock = DockStyle.Fill;
            TextBox t = new TextBox();
            t.Text = value;
            t.Tag = settingname;
            t.Width = tbholder.Width - 4;
            t.Top = (tbholder.Height - t.Height) / 2;
            t.Left = 2;
            tbholder.SizeChanged += (s, e) =>
            {
                t.Width = tbholder.Width - 4;
                t.Top = (tbholder.Height - t.Height) / 2;
                t.Left = 2;
            };
            tbholder.Controls.Add(t);
            Panel deleteholder = new Panel();
            deleteholder.Dock = DockStyle.Right;
            deleteholder.Width = 50;
            Button del = new Button();
            del.Text = "Delete";
            del.Width = deleteholder.Width - 2;
            del.Top = (deleteholder.Height - del.Height) / 2;
            del.Left = 2;
            deleteholder.SizeChanged += (s, e) =>
            {
                del.Width = deleteholder.Width - 2;
                del.Top = (deleteholder.Height - del.Height) / 2;
                del.Left = 2;
            };
            del.Click += (s, e) =>
            {
                p.Dispose();
                textboxes.Remove(t);
            };
            textboxes.Add(t);
            deleteholder.Controls.Add(del);
            p.Controls.Add(name);
            p.Controls.Add(tbholder);
            p.Controls.Add(deleteholder);
            tbholder.BringToFront();
            flowLayoutPanel1.Controls.Add(p);
            flowLayoutPanel1.SizeChanged += (s, e) =>
            {
                p.Width = flowLayoutPanel1.Width-28;
            };
        }

        private void AdvancedSettingsEditor_Load(object sender, EventArgs e)
        {

        }
        dynamic loading = Program.Plugins.LOADING;
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Program.UvikPanel.Hide();
            loading.label1.Text = "Saving settings";
            loading.label2.Text = "This may take a while.";
            Application.DoEvents();
            string newSettings = "";
            foreach (TextBox t in textboxes)
            {
                newSettings += t.Tag + "=" + t.Text + "\n";
            }
            File.WriteAllText(SettingMan.SettingsFile, newSettings);
            loading.Hide();
            Program.UvikPanel.RestoreWindowsTaskbar();
            Program.UvikPanel.AllowClose = true;
            Application.DoEvents();
            Application.Restart();
            Environment.Exit(0);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddSetingField(Microsoft.VisualBasic.Interaction.InputBox("Please input the name of the setting you want to create.", "Create", ""), "");
        }
    }
}
