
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
using System.Reflection;
using System.IO;

namespace OpenUVIK
{
    public partial class UvikPanel : Form
    {
        public Background bg;

        public int currentPanelHeight = 28;

        public const int SW_HIDE = 0;
        public const int SW_SHOWNOACTIVATE = 4;
        Control MiddleBtn;
        public const int WM_APP = 0x8000;
        public const int ABN_POSCHANGED = 1;
        public const int APPBAR_CALLBACK = WM_APP + 1;

        public const uint ABM_NEW = 0x00000000;
        public const uint ABM_REMOVE = 0x00000001;
        public const uint ABM_QUERYPOS = 0x00000002;
        public const uint ABM_SETPOS = 0x00000003;
        public const uint ABM_GETSTATE = 0x00000004;
        public const uint ABM_SETSTATE = 0x0000000A;

        public const int ABS_AUTOHIDE = 0x01;
        public const int ABS_ALWAYSONTOP = 0x02;

        public const int ABE_BOTTOM = 3;

        public IntPtr WindowsTaskbar = IntPtr.Zero;

        public bool TaskbarReplaced = false;
        public bool AppBarRegistered = false;
        public bool OriginalTaskbarStateSaved = false;
        public bool AllowClose = false;

        public int OriginalTaskbarState;

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct APPBARDATA
        {
            public int cbSize;
            public IntPtr hWnd;
            public int uCallbackMessage;
            public int uEdge;
            public RECT rc;
            public IntPtr lParam;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindow(string className, string windowName);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int command);
        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("shell32.dll")]
        public static extern UIntPtr SHAppBarMessage(uint message, ref APPBARDATA data);

        public UvikPanel()
        {
            InitializeComponent();

            bg = new Background();
            bg.Show();
            this.SizeChanged += (s, e) =>
            {
                LayoutPluginButtons();
            };
            Application.ApplicationExit += RestoreWindowsTaskbar;
            AppDomain.CurrentDomain.ProcessExit += RestoreWindowsTaskbar;
        }
        List<Control> LeftBtns = new List<Control>(); //HOWEVER TO MKAE HTINS DRAAGGABLE WE MUST COMPLICATE
        List<Control> RightBtns = new List<Control>();

        HashSet<Control> DragableBtns = new HashSet<Control>();
        public void PositonButon(Control button, string position)
        {
            if (position == "Left")
            {
                if (!LeftBtns.Contains(button))
                {
                    LeftBtns.Add(button);
                    MakeButtonDragable(button, LeftBtns, false);
                }

                AplyFromSEtting(LeftBtns, "LeftPluginButtonOrder");
                LayoutPluginButtons();
            }
            else if (position == "Right")
            {
                if (!RightBtns.Contains(button))
                {
                    RightBtns.Add(button);
                    MakeButtonDragable(button, RightBtns, true);
                }

                AplyFromSEtting(RightBtns, "RightPluginButtonOrder");
                LayoutPluginButtons();
            }
            else if (position == "Middle")
            {
                MiddleBtn = button;
                LayoutPluginButtons();
            }
        }
        void PositonButonHelper(Control button, string position)
        {
            button.Height = currentPanelHeight -
                            button.Margin.Top -
                            button.Margin.Bottom;

            if (position == "Left")
            {
                button.Left = PluginLeftPosition + button.Margin.Left;
                button.Top = button.Margin.Top;

                PluginLeftPosition += button.Width +
                                      button.Margin.Left +
                                      button.Margin.Right;

                button.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            }
            else if (position == "Right")
            {
                button.Left = this.ClientSize.Width -
                              PluginRightPosition -
                              button.Width -
                              button.Margin.Right;

                button.Top = button.Margin.Top;

                PluginRightPosition += button.Width +
                                       button.Margin.Left +
                                       button.Margin.Right;

                button.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            }
            else if (position == "Middle")
            {
                button.Left = PluginLeftPosition + button.Margin.Left;
                button.Top = button.Margin.Top;

                button.Width = Math.Max(
                    0,
                    this.ClientSize.Width -
                    PluginLeftPosition -
                    PluginRightPosition -
                    button.Margin.Left -
                    button.Margin.Right
                );

                button.Anchor = AnchorStyles.Left |
                                AnchorStyles.Right |
                                AnchorStyles.Top;
            }
        }
        void LayoutPluginButtons()
        {
            PluginLeftPosition = 0;
            PluginRightPosition = 0;

            foreach (Control button in LeftBtns)
                PositonButonHelper(button, "Left");

            foreach (Control button in RightBtns)
                PositonButonHelper(button, "Right");

            if (MiddleBtn != null)
                PositonButonHelper(MiddleBtn, "Middle");
        }
        void MakeButtonDragable(Control button, List<Control> group, bool right)
        {
            if (DragableBtns.Contains(button))
                return;

            DragableBtns.Add(button);

            Point start = Point.Empty;
            bool dragging = false;

            button.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;

                start = e.Location;
                dragging = false;
                button.Capture = true;
            };

            button.MouseMove += (s, e) =>
            {
                if (!button.Capture) return;

                if (Math.Abs(e.X - start.X) > SystemInformation.DragSize.Width / 2 ||
                    Math.Abs(e.Y - start.Y) > SystemInformation.DragSize.Height / 2)
                {
                    dragging = true;
                };
            };

            button.MouseUp += (s, e) =>
            {
                button.Capture = false;

                if (!dragging) return;

                int mouseX = this.PointToClient(Cursor.Position).X;
                int newIndex = group.Count;

                for (int i = 0; i < group.Count; i++)
                {
                    Control other = group[i];

                    if (other == button) continue;

                    int center = other.Left + other.Width / 2;

                    if ((!right && mouseX < center) ||
                        (right && mouseX > center))
                    {
                        newIndex = i;
                        break;
                    }
                }

                group.Remove(button);

                if (newIndex > group.Count)
                    newIndex = group.Count;

                group.Insert(newIndex, button);

                LayoutPluginButtons();

                SettingMan.SaveStrSetting(
                    right ? "RightPluginButtonOrder" : "LeftPluginButtonOrder",
                    string.Join("|", group.Select(b => b.Name))
                );

                dragging = false;
            };
        }
        void AplyFromSEtting(List<Control> buttons, string setting)
        {
            string saved = SettingMan.LoadStrSetting(setting, "");

            if (saved == "") return;

            List<string> order = saved.Split('|').ToList();

            List<Control> sorted = buttons
                .OrderBy(b =>
                {
                    int index = order.IndexOf(b.Name);
                    return index == -1 ? int.MaxValue : index;
                })
                .ToList();

            buttons.Clear();
            buttons.AddRange(sorted);
        }
        public int PluginLeftPosition = 0;
        public int PluginRightPosition = 0;
        public void UvikPanel_Load(object sender, EventArgs e)
        {
            this.TopMost = true;

            SettingMan.NoTaskBarAltTab(this);

            ReplaceWindowsTaskbar();

            this.ActiveControl = secret;

            this.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("TaskbarBackgroundColor", "#C0C7C8"));
        }

        public void ReplaceWindowsTaskbar()
        {
            if (TaskbarReplaced)
                return;

            WindowsTaskbar = FindWindow("Shell_TrayWnd", null);

            if (WindowsTaskbar == IntPtr.Zero)
                return;

            APPBARDATA data = new APPBARDATA();
            data.cbSize = Marshal.SizeOf(typeof(APPBARDATA));
            data.hWnd = WindowsTaskbar;

            OriginalTaskbarState =
                (int)SHAppBarMessage(ABM_GETSTATE, ref data).ToUInt32();

            OriginalTaskbarStateSaved = true;

            data.lParam = new IntPtr(
                OriginalTaskbarState | ABS_AUTOHIDE
            );

            SHAppBarMessage(ABM_SETSTATE, ref data);

            ShowWindow(WindowsTaskbar, SW_HIDE);
            TaskbarHideTimer = new System.Windows.Forms.Timer();
            TaskbarHideTimer.Interval = 100;
            TaskbarHideTimer.Tick += KeepWindowsTaskbarHidden;
            TaskbarHideTimer.Start();
            data = new APPBARDATA();
            data.cbSize = Marshal.SizeOf(typeof(APPBARDATA));
            data.hWnd = this.Handle;
            data.uCallbackMessage = APPBAR_CALLBACK;
            data.uEdge = ABE_BOTTOM;

            if (SHAppBarMessage(ABM_NEW, ref data).ToUInt32() == 0)
            {
                RestoreWindowsTaskbar();
                return;
            }

            AppBarRegistered = true;
            TaskbarReplaced = true;

            PositionPanel();
        }

        public void PositionPanel()
        {
            Rectangle bounds = Screen.PrimaryScreen.Bounds;

            if (!AppBarRegistered)
            {
                this.Left = bounds.Left;
                this.Top = bounds.Bottom - currentPanelHeight;
                this.Width = bounds.Width;
                this.Height = currentPanelHeight;
                return;
            }

            APPBARDATA data = new APPBARDATA();

            data.cbSize = Marshal.SizeOf(typeof(APPBARDATA));
            data.hWnd = this.Handle;
            data.uEdge = ABE_BOTTOM;

            data.rc.Left = bounds.Left;
            data.rc.Top = bounds.Bottom - currentPanelHeight;
            data.rc.Right = bounds.Right;
            data.rc.Bottom = bounds.Bottom;

            SHAppBarMessage(ABM_QUERYPOS, ref data);

            data.rc.Left = bounds.Left;
            data.rc.Right = bounds.Right;
            data.rc.Bottom = bounds.Bottom;
            data.rc.Top = bounds.Bottom - currentPanelHeight;

            SHAppBarMessage(ABM_SETPOS, ref data);

            this.Bounds = new Rectangle(
                data.rc.Left,
                data.rc.Top,
                data.rc.Right - data.rc.Left,
                data.rc.Bottom - data.rc.Top
            );
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == APPBAR_CALLBACK &&
                m.WParam.ToInt32() == ABN_POSCHANGED)
            {
                PositionPanel();
            }

            base.WndProc(ref m);
        }

        public void RestoreWindowsTaskbar(object sender, EventArgs e)
        {

            RestoreWindowsTaskbar();
        }
        public System.Windows.Forms.Timer TaskbarHideTimer;
        public void KeepWindowsTaskbarHidden(object sender, EventArgs e)
        {
            IntPtr taskbar = FindWindow("Shell_TrayWnd", null);

            if (taskbar != IntPtr.Zero)
            {
                WindowsTaskbar = taskbar;

                if (IsWindowVisible(taskbar))
                    ShowWindow(taskbar, SW_HIDE);
            }
        }
        public void RestoreWindowsTaskbar()
        {
            if (TaskbarHideTimer != null)
            {
                TaskbarHideTimer.Stop();
                TaskbarHideTimer.Dispose();
                TaskbarHideTimer = null;
            }
            if (AppBarRegistered)
            {
                APPBARDATA data = new APPBARDATA();
                data.cbSize = Marshal.SizeOf(typeof(APPBARDATA));
                data.hWnd = this.Handle;

                SHAppBarMessage(ABM_REMOVE, ref data);

                AppBarRegistered = false;
            }

            if (OriginalTaskbarStateSaved)
            {
                APPBARDATA data = new APPBARDATA();
                data.cbSize = Marshal.SizeOf(typeof(APPBARDATA));
                data.hWnd = WindowsTaskbar;
                data.lParam = new IntPtr(OriginalTaskbarState);

                SHAppBarMessage(ABM_SETSTATE, ref data);

                OriginalTaskbarStateSaved = false;
            }

            if (WindowsTaskbar != IntPtr.Zero)
            {
                ShowWindow(WindowsTaskbar, SW_SHOWNOACTIVATE);
                WindowsTaskbar = IntPtr.Zero;
            }

            TaskbarReplaced = false;
        }

        public void ExitOpenUVIK()
        {
            AllowClose = true;

            RestoreWindowsTaskbar();

            if (bg != null)
            {
                bg.AllowClose = true;
                bg.Close();
            }

            this.Close();
        }
        
        public void UvikPanel_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!AllowClose)
            {
                e.Cancel = true;
                return;
            }

            RestoreWindowsTaskbar();
        }
    }
}
