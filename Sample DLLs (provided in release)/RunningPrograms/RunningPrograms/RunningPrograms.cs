
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using OpenUVIK;

namespace RunningPrograms
{
    class RunningPrograms : Panel, IUvikPlugin
    {
        public string PlugName
        {
            get { return "RunningPrograms"; }
        }
        public string PositionMeAt = "none";
        public static bool DontStartAutomatically = false;
        public static bool IsOpenableProgram = false;

        private const int GWL_EXSTYLE = -20;

        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_APPWINDOW = 0x00040000;

        private const int GW_OWNER = 4;

        private const int SW_RESTORE = 9;

        private const int DWMWA_CLOAKED = 14;

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(
            EnumWindowsProc callback,
            IntPtr lParam
        );

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hWnd, int command);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int index);

        [DllImport("user32.dll")]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetWindowText(
            IntPtr hWnd,
            StringBuilder text,
            int maxCount
        );

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool PostMessage(
            IntPtr hWnd,
            int Msg,
            IntPtr wParam,
            IntPtr lParam
        );
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int command);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(
            IntPtr hWnd,
            int attribute,
            out int value,
            int size
        );

        private delegate bool EnumWindowsProc(
            IntPtr hWnd,
            IntPtr lParam
        );

        private Timer refreshTimer;

        private Dictionary<IntPtr, CheckBox> windowButtons =
            new Dictionary<IntPtr, CheckBox>();

        private List<IntPtr> windowOrder = new List<IntPtr>();

        private int firstVisibleWindow = 0;

        private const int MAX_TITLE_CHARS = 18;
        private const int MIN_BUTTON_WIDTH = 76;
        private const int ICON_BUTTON_WIDTH = 30;
        private const int SCROLL_BUTTON_WIDTH = 22;

        private Button scrollUp;
        private Button scrollDown;

        private IntPtr focusedWindow = IntPtr.Zero;
        private const int WM_GETICON = 0x7F;
        private const int ICON_SMALL = 0;
        private const int ICON_BIG = 1;
        private Dictionary<IntPtr, string> windowTitles =
            new Dictionary<IntPtr, string>();
        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        public class WinApi
        {
            [DllImport("kernel32.dll", SetLastError = true)]
            public static extern IntPtr OpenProcess(
                uint dwDesiredAccess,
                bool bInheritHandle,
                uint dwProcessId);

            [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
            public static extern bool QueryFullProcessImageName(
                IntPtr hProcess,
                int dwFlags,
                System.Text.StringBuilder lpExeName,
                ref int lpdwSize);

            [DllImport("kernel32.dll", SetLastError = true)]
            public static extern bool CloseHandle(IntPtr hObject);
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int message,
            IntPtr wParam,
            IntPtr lParam
        );
        private Image GetWindowIcon(IntPtr hWnd)
        {
            IntPtr icon = SendMessage(
                hWnd,
                WM_GETICON,
                new IntPtr(ICON_SMALL),
                IntPtr.Zero
            );

            if (icon == IntPtr.Zero)
            {
                icon = SendMessage(
                    hWnd,
                    WM_GETICON,
                    new IntPtr(ICON_BIG),
                    IntPtr.Zero
                );
            }

            Bitmap original = null;

            try
            {
                if (icon != IntPtr.Zero)
                    original = Icon.FromHandle(icon).ToBitmap();
                else
                {
                    IntPtr hProcess = IntPtr.Zero;
                    string exePath = "";

                    try
                    {
                        uint pid;
                        GetWindowThreadProcessId(hWnd, out pid);

                        hProcess = WinApi.OpenProcess(0x1000, false, pid);

                        if (hProcess == IntPtr.Zero)
                            throw new Exception("OpenProcess selhal.");

                        System.Text.StringBuilder sb = new System.Text.StringBuilder(1024);
                        int size = sb.Capacity;

                        if (!WinApi.QueryFullProcessImageName(hProcess, 0, sb, ref size))
                            throw new Win32Exception();

                        exePath = sb.ToString();
                    }
                    catch { }
                    finally
                    {
                        if (hProcess != IntPtr.Zero)
                            WinApi.CloseHandle(hProcess);
                    }

                    if (!string.IsNullOrEmpty(exePath))
                    {
                        Icon extracted = Icon.ExtractAssociatedIcon(exePath);

                        if (extracted != null)
                        {
                            using (extracted)
                            using (Bitmap bitmap = extracted.ToBitmap())
                            {
                                original = new Bitmap(bitmap);
                            }
                        }
                    }
                }
                Bitmap resized = new Bitmap(
                    original,
                    new Size(Program.UvikPanel.currentPanelHeight - 14, Program.UvikPanel.currentPanelHeight - 14)
                );

                original.Dispose();

                return resized;
            }
            catch
            {
                return new Bitmap(SystemIcons.Application.ToBitmap(), new Size(Program.UvikPanel.currentPanelHeight - 14, Program.UvikPanel.currentPanelHeight - 14));
            }
        }
        public RunningPrograms()
        {
            AutoSize = false;
            PositionMeAt = "Middle";

            Margin = new Padding(2, 4, 2, 2);
            scrollUp = new Button();
            scrollDown = new Button();

            scrollUp.FlatStyle = FlatStyle.Standard;
            scrollUp.Margin = new Padding(0);
            scrollUp.Padding = new Padding(0);
            scrollUp.TabStop = false;
            scrollUp.UseVisualStyleBackColor = true;
            scrollUp.Click += (s, e) =>
            {
                if (firstVisibleWindow > 0)
                {
                    firstVisibleWindow--;
                    LayoutWindows();
                }
            };


            scrollDown.FlatStyle = FlatStyle.Standard;
            scrollDown.Margin = new Padding(0);
            scrollDown.Padding = new Padding(0);
            scrollDown.TabStop = false;
            scrollDown.UseVisualStyleBackColor = true;
            scrollDown.Click += (s, e) =>
            {
                if (firstVisibleWindow < windowOrder.Count - 1)
                {
                    firstVisibleWindow++;
                    LayoutWindows();
                }
            };

            Controls.Add(scrollUp);
            Controls.Add(scrollDown);

            refreshTimer = new Timer();
            refreshTimer.Interval = 500;
            refreshTimer.Tick += (s, e) => RefreshWindows();

            SizeChanged += (s, e) => LayoutWindows();

            RefreshWindows();
            refreshTimer.Start();
        }
        private void RefreshWindows()
        {
            if (IsDisposed)
                return;

            List<IntPtr> foundWindows = new List<IntPtr>();

            EnumWindowsProc callback = delegate (IntPtr hWnd, IntPtr lParam)
            {
                if (ShouldShowWindow(hWnd))
                    foundWindows.Add(hWnd);

                return true;
            };

            EnumWindows(callback, IntPtr.Zero);

            List<IntPtr> toRemove = new List<IntPtr>();

            foreach (IntPtr handle in windowButtons.Keys)
            {
                if (!foundWindows.Contains(handle))
                    toRemove.Add(handle);
            }

            foreach (IntPtr handle in toRemove)
            {
                CheckBox button = windowButtons[handle];

                Controls.Remove(button);

                if (button.Image != null)
                {
                    button.Image.Dispose();
                    button.Image = null;
                }

                button.Dispose();

                windowButtons.Remove(handle);
                windowTitles.Remove(handle);
            }

            foreach (IntPtr hWnd in foundWindows)
            {
                string title = GetTitle(hWnd);

                if (title == "")
                    continue;

                CheckBox button;

                if (!windowButtons.TryGetValue(hWnd, out button))
                {
                    button = new CheckBox();

                    button.Appearance = Appearance.Button;
                    button.AutoCheck = false;
                    button.AutoSize = false;
                    button.AutoEllipsis = true;
                    button.FlatStyle = FlatStyle.Standard;
                    button.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("TaskbarButtonBackgroundColor", "#C0C7C8"));
                    button.ForeColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("TaskbarButtonTextColor", "#000000"));
                    button.TextAlign = ContentAlignment.MiddleLeft;
                    button.ImageAlign = ContentAlignment.MiddleLeft;
                    button.TextImageRelation = TextImageRelation.ImageBeforeText;

                    button.Margin = new Padding(0);
                    button.Padding = new Padding(3, 0, 3, 0);

                    button.Tag = hWnd;
                    button.Image = GetWindowIcon(hWnd);

                    button.Click += WindowButton_Click;
                    ContextMenuStrip menu = new ContextMenuStrip();
                    menu.Renderer = new ToolStripSystemRenderer();
                    menu.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("ContextMenuBackgroundColor", "#C0C7C8"));
                    menu.ForeColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("ContextMenuForegroundColor", "#000000"));
                    ToolStripMenuItem closeItem = new ToolStripMenuItem("Close");
                    closeItem.BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("ContextMenuBackgroundColor", "#C0C7C8"));
                    closeItem.ForeColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("ContextMenuForegroundColor", "#000000"));
                    closeItem.Click += (s, e) =>
                    {
                        IntPtr target = (IntPtr)button.Tag;

                        if (IsWindow(target))
                            PostMessage(target, 0x0010, IntPtr.Zero, IntPtr.Zero);
                    };

                    menu.Items.Add(closeItem);
                    button.ContextMenuStrip = menu;

                    windowButtons.Add(hWnd, button);
                    Controls.Add(button);
                }

                windowTitles[hWnd] = title;
            }

            List<IntPtr> newOrder = new List<IntPtr>();

            foreach (IntPtr hWnd in windowOrder)
            {
                if (foundWindows.Contains(hWnd) &&
                    windowButtons.ContainsKey(hWnd))
                {
                    newOrder.Add(hWnd);
                }
            }

            foreach (IntPtr hWnd in foundWindows)
            {
                if (windowButtons.ContainsKey(hWnd) &&
                    !newOrder.Contains(hWnd))
                {
                    newOrder.Add(hWnd);
                }
            }

            windowOrder = newOrder;

            UpdateFocusedWindow();
            LayoutWindows();
        }
        private void LayoutWindows()
        {
            if (IsDisposed)
                return;

            const int GAP = 2;
            const int NAV_BUTTON_WIDTH = 20;
            const int NAV_GAP = 2;

            int availableWidth = ClientSize.Width;
            int availableHeight = ClientSize.Height;

            int count = windowOrder.Count;

            if (count == 0)
            {
                scrollUp.Visible = false;
                scrollDown.Visible = false;
                return;
            }

            // Get the shortened display titles without changing the real titles.
            List<string> displayTitles = new List<string>();

            int totalNormalWidth = 0;

            foreach (IntPtr hWnd in windowOrder)
            {
                string title = windowTitles[hWnd];

                if (title.Length > MAX_TITLE_CHARS)
                {
                    title = title.Substring(0, MAX_TITLE_CHARS - 3) + "...";
                }

                displayTitles.Add(title);

                int textWidth = TextRenderer.MeasureText(
                    title,
                    SystemFonts.DefaultFont
                ).Width;

                int width = Math.Max(
                    MIN_BUTTON_WIDTH,
                    textWidth + 42
                );

                totalNormalWidth += width;
            }

            totalNormalWidth += Math.Max(0, count - 1) * GAP;

            // Hide navigation buttons unless overflow is necessary.
            scrollUp.Visible = false;
            scrollDown.Visible = false;

            // MODE 1: Normal-sized buttons.
            if (totalNormalWidth <= availableWidth)
            {
                firstVisibleWindow = 0;

                int x = 0;

                for (int i = 0; i < count; i++)
                {
                    IntPtr hWnd = windowOrder[i];
                    CheckBox button = windowButtons[hWnd];

                    int textWidth = TextRenderer.MeasureText(
                        displayTitles[i],
                        button.Font
                    ).Width;

                    int width = Math.Max(
                        MIN_BUTTON_WIDTH,
                        textWidth + 42
                    );

                    button.Text = displayTitles[i];
                    button.Visible = true;

                    button.Bounds = new Rectangle(
                        x,
                        0,
                        width,
                        availableHeight
                    );

                    x += width + GAP;
                }

                return;
            }

            // MODE 2: Condensed buttons.
            int condensedWidth = count > 0
                ? (availableWidth - (count - 1) * GAP) / count
                : 0;

            if (condensedWidth >= MIN_BUTTON_WIDTH)
            {
                firstVisibleWindow = 0;

                int x = 0;

                foreach (IntPtr hWnd in windowOrder)
                {
                    CheckBox button = windowButtons[hWnd];

                    button.Text = displayTitles[windowOrder.IndexOf(hWnd)];
                    button.Visible = true;

                    button.Bounds = new Rectangle(
                        x,
                        0,
                        condensedWidth,
                        availableHeight
                    );

                    x += condensedWidth + GAP;
                }

                return;
            }

            // MODE 3: Icon-only buttons.
            int iconTotalWidth =
                count * ICON_BUTTON_WIDTH +
                Math.Max(0, count - 1) * GAP;

            if (iconTotalWidth <= availableWidth)
            {
                firstVisibleWindow = 0;

                int x = 0;

                foreach (IntPtr hWnd in windowOrder)
                {
                    CheckBox button = windowButtons[hWnd];

                    button.Text = "";
                    button.Visible = true;

                    button.Bounds = new Rectangle(
                        x,
                        0,
                        ICON_BUTTON_WIDTH,
                        availableHeight
                    );

                    x += ICON_BUTTON_WIDTH + GAP;
                }

                return;
            }

            // MODE 4: Overflow. Reserve room for two navigation buttons.
            int navigationWidth =
                NAV_BUTTON_WIDTH * 2 + NAV_GAP;

            int buttonArea = Math.Max(
                0,
                availableWidth - navigationWidth - GAP
            );

            int visibleCount =
                (buttonArea + GAP) / (ICON_BUTTON_WIDTH + GAP);

            visibleCount = Math.Min(count, visibleCount);

            int maxFirst = Math.Max(
                0,
                count - visibleCount
            );

            firstVisibleWindow = Math.Max(
                0,
                Math.Min(firstVisibleWindow, maxFirst)
            );

            // Keep the focused window visible.
            int focusedIndex = windowOrder.IndexOf(focusedWindow);

            if (focusedIndex >= 0 && visibleCount > 0)
            {
                if (focusedIndex < firstVisibleWindow)
                    firstVisibleWindow = focusedIndex;

                if (focusedIndex >= firstVisibleWindow + visibleCount)
                    firstVisibleWindow = focusedIndex - visibleCount + 1;
            }

            // Position visible icon buttons.
            for (int i = 0; i < count; i++)
            {
                IntPtr hWnd = windowOrder[i];
                CheckBox button = windowButtons[hWnd];

                button.Text = "";

                bool visible =
                    i >= firstVisibleWindow &&
                    i < firstVisibleWindow + visibleCount;

                button.Visible = visible;

                if (visible)
                {
                    int x = (i - firstVisibleWindow) *
                            (ICON_BUTTON_WIDTH + GAP);

                    button.Bounds = new Rectangle(
                        x,
                        0,
                        ICON_BUTTON_WIDTH,
                        availableHeight
                    );
                }
            }

            // Navigation buttons on the right, side by side.
            int navX = availableWidth - navigationWidth;

            scrollUp.Text = "▲";
            scrollDown.Text = "▼";

            scrollUp.Visible = true;
            scrollDown.Visible = true;

            scrollUp.Enabled = firstVisibleWindow > 0;

            scrollDown.Enabled =
                firstVisibleWindow + visibleCount < count;

            scrollUp.Bounds = new Rectangle(
                navX,
                0,
                NAV_BUTTON_WIDTH,
                availableHeight
            );

            scrollDown.Bounds = new Rectangle(
                navX + NAV_BUTTON_WIDTH + NAV_GAP,
                0,
                NAV_BUTTON_WIDTH,
                availableHeight
            );

            scrollUp.BringToFront();
            scrollDown.BringToFront();
        }
        private bool EnumerateWindow(IntPtr hWnd, IntPtr lParam)
        {
            return true;
        }

        private bool ShouldShowWindow(IntPtr hWnd)
        {
            if (!IsWindow(hWnd))
                return false;

            if (!IsWindowVisible(hWnd))
                return false;

            if (Program.UvikPanel != null &&
                Program.UvikPanel.IsHandleCreated &&
                Program.UvikPanel.Handle == hWnd)
                return false;

            int extendedStyle = GetWindowLong(hWnd, GWL_EXSTYLE);

            bool appWindow =
                (extendedStyle & WS_EX_APPWINDOW) != 0;

            bool toolWindow =
                (extendedStyle & WS_EX_TOOLWINDOW) != 0;

            if (toolWindow && !appWindow)
                return false;

            IntPtr owner = GetWindow(hWnd, GW_OWNER);

            if (owner != IntPtr.Zero && !appWindow)
                return false;

            try
            {
                int cloaked;

                int result = DwmGetWindowAttribute(
                    hWnd,
                    DWMWA_CLOAKED,
                    out cloaked,
                    sizeof(int)
                );

                if (result == 0 && cloaked != 0)
                    return false;
            }
            catch
            {
            }

            if (GetWindowTextLength(hWnd) == 0)
                return false;

            return true;
        }

        private string GetTitle(IntPtr hWnd)
        {
            int length = GetWindowTextLength(hWnd);

            if (length <= 0)
                return "";

            StringBuilder text = new StringBuilder(length + 1);

            GetWindowText(hWnd, text, text.Capacity);

            return text.ToString();
        }

        private void WindowButton_Click(object sender, EventArgs e)
        {
            CheckBox button = sender as CheckBox;

            if (button == null)
                return;

            IntPtr hWnd = (IntPtr)button.Tag;

            if (!IsWindow(hWnd))
                return;

            if (IsIconic(hWnd)) ShowWindow(hWnd, SW_RESTORE);

            SetForegroundWindow(hWnd);

            UpdateFocusedWindow();
        }

        private void UpdateFocusedWindow()
        {
            IntPtr foreground = GetForegroundWindow();
            IntPtr taskbarWindow = foreground;

            while (taskbarWindow != IntPtr.Zero &&
                   !windowButtons.ContainsKey(taskbarWindow))
            {
                taskbarWindow = GetWindow(taskbarWindow, GW_OWNER);
            }

            focusedWindow = taskbarWindow;

            foreach (KeyValuePair<IntPtr, CheckBox> item in windowButtons)
            {
                item.Value.Checked = (item.Key == taskbarWindow);
            }
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (refreshTimer != null)
                {
                    refreshTimer.Stop();
                    refreshTimer.Dispose();
                    refreshTimer = null;
                }
                foreach (CheckBox button in windowButtons.Values)
                {
                    if (button.Image != null)
                    {
                        button.Image.Dispose();
                        button.Image = null;
                    }
                }

                windowButtons.Clear();
                windowTitles.Clear();
            }

            base.Dispose(disposing);
        }
    }
}
