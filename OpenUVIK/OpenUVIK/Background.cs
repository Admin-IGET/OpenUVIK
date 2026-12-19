
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace OpenUVIK
{
    public partial class Background : Form
    {
        public bool AllowClose = false;
        public void Background_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = !AllowClose;
        }

        private void Background_Load(object sender, EventArgs e)
        {
            SettingMan.NoTaskBarAltTab(this);
            this.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("DesktopBackgroundColor", "#57A8A8"));
        }


        public const int HWND_BOTTOM = 1;

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(
            IntPtr hWnd,
            IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy,
            uint uFlags
        );

        public Background()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = false;
            this.StartPosition = FormStartPosition.Manual;
        }

        public void UpdateDesktop()
        {
            Rectangle bounds = SystemInformation.VirtualScreen;

            this.Bounds = bounds;

            SetWindowPos(
                this.Handle,
                new IntPtr(HWND_BOTTOM),
                0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE
            );
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            UpdateDesktop();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            UpdateDesktop();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            if (this.IsHandleCreated)
                UpdateDesktop();
        }
    }
}
