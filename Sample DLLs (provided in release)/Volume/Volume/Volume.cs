using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenUVIK;

namespace Volume
{
    public class Volume : Panel, IUvikPlugin
    {
        public static bool DontStartAutomatically = false;
        public static bool IsOpenableProgram = false;

        public string PlugName
        {
            get { return "Volume"; }
        }
        CHANGEVOLUM cv = new CHANGEVOLUM();
        private Point mouseDownPosition;
        private bool wasDragged = false;
        public Volume()
        {
            Name = "Volume";

            BackgroundImage = Image.FromFile(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images\\volume.png"
            ));

            BackgroundImageLayout = ImageLayout.None;
            Margin = new Padding(2, 1, 2, 1);
            AutoSize = false;
            Size = BackgroundImage.Size;
            MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    mouseDownPosition = Cursor.Position;
                    wasDragged = false;
                }
            };

            MouseMove += (s, e) =>
            {
                if (Control.MouseButtons == MouseButtons.Left &&
                    (Math.Abs(Cursor.Position.X - mouseDownPosition.X) > 3 ||
                     Math.Abs(Cursor.Position.Y - mouseDownPosition.Y) > 3))
                {
                    wasDragged = true;
                }
            };
            Click += (s, e) =>
            {
                if (wasDragged)
                {
                    wasDragged = false;
                    return;
                }

                cv.Location = new Point(
                    Cursor.Position.X - cv.ActualWidth,
                    Cursor.Position.Y - cv.Height
                );

                cv.Show();
            };
            dynamic tray = Program.Plugins.Tray;
            tray.AddTrayItem(this);
        }
    }
}