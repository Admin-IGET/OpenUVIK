
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Layout;
using OpenUVIK;

namespace Tray
{
    public class Tray : WhyIsItSoHardToCenterThings, IUvikPlugin
    {
        public string PositionMeAt = "none";
        public static bool DontStartAutomatically = false;
        public static bool IsOpenableProgram = false;

        public string PlugName
        {
            get { return "TrayThing"; }
        }

        private Timer clockTimer;
        private Control draggedItem;

        public Tray()
        {
            PositionMeAt = "Right";
            Margin = new Padding(2, 4, 2, 2);
            Padding = new Padding(1, 1, 1, 1);

            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            MinimumSize = new Size(
                4,
                Program.UvikPanel.currentPanelHeight - 6
            );

            FlowDirection = FlowDirection.LeftToRight;
            WrapContents = false;

            Paint += Tray_Paint;
            Layout += (s, e) =>
            {
                Invalidate(); //confusign
            };
            savedOrder = SettingMan.LoadStrSetting(
                "TrayItemOrder",
                ""
            );
            Label clock = new Label();
            clock.Name = "Clock";
            clock.TextAlign = ContentAlignment.MiddleCenter;
            clock.Text = DateTime.Now.ToString("HH:mm");
            clock.AutoSize = true;
            clock.Margin = new Padding(0);
            clock.Padding = new Padding(1);

            AddTrayItem(clock);

            clockTimer = new Timer();
            clockTimer.Interval = 500;
            clockTimer.Tick += (s, e) =>
            {
                clock.Text = DateTime.Now.ToString("HH:mm");
            };
            clockTimer.Start();
            this.HandleCreated += (s, e) =>
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    PerformLayout();
                });
            };
        }

        public void AddTrayItem(Control item)
        {
            Controls.Add(item);

            item.MouseDown += Item_MouseDown;
            item.MouseMove += Item_MouseMove;
            item.MouseUp += Item_MouseUp;

            ApplyItemOrder();
        }
        private void ApplyItemOrder()
        {
            string[] names = savedOrder.Split(',');

            int index = 0;

            foreach (string name in names)
            {
                foreach (Control control in Controls)
                {
                    if (control.Name == name)
                    {
                        Controls.SetChildIndex(control, index);
                        index++;
                        break;
                    }
                }
            }

            foreach (Control control in Controls)
            {
                if (Controls.GetChildIndex(control) < index)
                    continue;

                Controls.SetChildIndex(control, index);
                index++;
            }
        }
        private void Item_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                draggedItem = sender as Control;
        }

        private void Item_MouseMove(object sender, MouseEventArgs e)
        {
            if (draggedItem == null ||
                Control.MouseButtons != MouseButtons.Left)
                return;

            Point mouse = PointToClient(Cursor.Position);

            int draggedIndex = Controls.GetChildIndex(draggedItem);

            int draggedWidth = draggedItem.Width
                + draggedItem.Margin.Left
                + draggedItem.Margin.Right;

            int insertIndex = 0;

            for (int i = 0; i < Controls.Count; i++)
            {
                Control item = Controls[i];

                if (item == draggedItem || !item.Visible)
                    continue;

                int itemLeft = item.Left;


                int itemIndex = Controls.GetChildIndex(item);

                if (draggedIndex < itemIndex)
                    itemLeft -= draggedWidth;

                int midpoint = itemLeft + item.Width / 2;

                if (mouse.X > midpoint)
                    insertIndex++;
            }

            if (insertIndex != draggedIndex)
            {
                Controls.SetChildIndex(draggedItem, insertIndex);
            }
        }
        private void Item_MouseUp(object sender, MouseEventArgs e)
        {
            if (draggedItem == null)
                return;

            draggedItem = null;

            SaveItemOrder();
        }

        private void SaveItemOrder()
        {
            string order = "";

            for (int i = 0; i < Controls.Count; i++)
            {
                if (order != "")
                    order += ",";

                order += Controls[i].Name;
            }

            savedOrder = order;

            SettingMan.SaveStrSetting("TrayItemOrder", order);
        }
        private string savedOrder = "";
        public void LoadItemOrder()
        {
            string savedOrder = SettingMan.LoadStrSetting(
                "TrayItemOrder",
                ""
            );

            string[] names = savedOrder.Split(',');

            int index = 0;

            foreach (string name in names)
            {
                foreach (Control control in Controls)
                {
                    if (control.Name == name &&
                        Controls.GetChildIndex(control) >= index)
                    {
                        Controls.SetChildIndex(control, index);
                        index++;
                        break;
                    }
                }
            }

            SaveItemOrder();
        }
        private void Tray_Paint(object sender, PaintEventArgs e)
        {
            using (Brush leftTop = new SolidBrush(
                Color.FromArgb(255, 135, 136, 143)))
            {
                using (Pen drawWithMe = new Pen(leftTop))
                {
                    e.Graphics.DrawLine(
                        drawWithMe,
                        new Point(0, 0),
                        new Point(Width, 0)
                    );

                    e.Graphics.DrawLine(
                        drawWithMe,
                        new Point(0, 0),
                        new Point(0, Height)
                    );
                }
            }

            using (Pen drawWithMe = new Pen(Brushes.White))
            {
                e.Graphics.DrawLine(
                    drawWithMe,
                    new Point(0, Height - 1),
                    new Point(Width, Height - 1)
                );

                e.Graphics.DrawLine(
                    drawWithMe,
                    new Point(Width - 1, 0),
                    new Point(Width - 1, Height)
                );
            }
        }
    }
    public class WhyIsItSoHardToCenterThings : FlowLayoutPanel
    {
        private bool adjustingMargins = false;
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            PerformLayout();
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            PerformLayout();
        }
        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);

            if (adjustingMargins)
                return;

            adjustingMargins = true;

            try
            {
                int availableHeight = ClientSize.Height
                    - Padding.Top
                    - Padding.Bottom;

                bool changed = false;

                foreach (Control item in Controls)
                {
                    if (!item.Visible)
                        continue;

                    int freeSpace = Math.Max(
                        0,
                        availableHeight - item.Height
                    );

                    int top = freeSpace / 2;
                    int bottom = freeSpace - top;

                    Padding old = item.Margin;

                    if (old.Top != top || old.Bottom != bottom)
                    {
                        item.Margin = new Padding(
                            old.Left,
                            top,
                            old.Right,
                            bottom
                        );

                        changed = true;
                    }
                }

                if (changed)
                    PerformLayout();
            }
            finally
            {
                adjustingMargins = false;
            }
        }
    }
}
