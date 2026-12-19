using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenUVIK;
using System.Windows.Forms;
using System.Drawing;

namespace TaskbarEnhancer
{
    class DrawGoodThing : IUvikPlugin
    {
        public static bool DontStartAutomatically = false;
        public static bool IsOpenableProgram = false;   
        public string PlugName
        {
            get { return "TaskbarEnhancer"; }
        }
        public DrawGoodThing()
        {
            Form f = Program.UvikPanel;
            f.Paint += (s, e) =>
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, 192, 199, 200)))
                using (Pen top = new Pen(brush))
                {
                    e.Graphics.DrawLine(top, 0, 0, f.Width, 0);
                }

                using (Pen top = new Pen(Brushes.White))
                {
                    e.Graphics.DrawLine(top, 0, 1, f.Width, 1);
                }
            };
        }
    }
}
