using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenUVIK;

namespace StartButton
{
    public class StartButton : CheckBox, IUvikPlugin
    {
        public string PlugName
        {
            get { return "StartButton"; }
        }
        public string PositionMeAt = "none";
        public static bool DontStartAutomatically = false;
        private Point mouseDownPosition;
        private bool wasDragged = false;
        public StartButton()
        {
            Appearance = Appearance.Button;
            Text = "Start";
            PositionMeAt = "Left";
            Margin = new Padding(2,4,2,2);
            Font = new Font("MS Sans Serif", 8, FontStyle.Bold);
            ImageAlign = ContentAlignment.MiddleCenter;
            TextAlign = ContentAlignment.MiddleRight;
            TextImageRelation = TextImageRelation.Overlay;
            Image = Image.FromFile(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images\\start.png"
            ));
            Width = 54;
            Height = 22;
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

                if (Checked) {
                    startMenu.Open(this);
                }

                Program.UvikPanel.ActiveControl = Program.UvikPanel.secret;   
            };
            //MouseLeave += (s, e) => Checked = false;
        }
        dynamic startMenu = Program.Plugins.StartMenu;
    }
}
