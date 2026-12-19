using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenUVIK;

namespace Shutdown
{
    public partial class Shutdown : Form, IUvikPlugin
    {
        public string PlugName
        {
            get { return "Shutdown"; }
        }
        public static bool DontStartAutomatically = true;
        public Shutdown()
        {
            Rectangle bounds = Screen.FromControl(this).Bounds;

            DISPOSEME = new Bitmap(bounds.Width, bounds.Height);

            using (Graphics g = Graphics.FromImage(DISPOSEME))
            {
                g.CopyFromScreen(
                    bounds.X,
                    bounds.Y,
                    0, 0,
                    DISPOSEME.Size,
                    CopyPixelOperation.SourceCopy
                );
            }
            Cursor.Hide();
            InitializeComponent();
            opitons.FormClosed += (s, e) => this.Close();
        }

        private void Shutdown_Load(object sender, EventArgs e)
        {

        }
        Bitmap DISPOSEME;
        private bool CheckerboardFinished = false;

        private void Shutdown_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(DISPOSEME, 0, 0);

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if ((x + y) % 2 == 0)
                        e.Graphics.FillRectangle(Brushes.Black, x, y, 1, 1);
                }
            }

            if (!CheckerboardFinished)
            {
                CheckerboardFinished = true;

                BeginInvoke((Action)delegate
                {
                    Cursor.Show();
                    opitons.ShowDialog();
                });
            }
        }
        Opitons opitons = new Opitons();
        private void Shutdown_FormClosing(object sender, FormClosingEventArgs e)
        {
            DISPOSEME.Dispose();
        }

        private void Shutdown_Activated(object sender, EventArgs e)
        {
            opitons.Focus();
            opitons.BringToFront();
        }
    }
}
