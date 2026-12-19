using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenUVIK;

namespace Loading
{
    public partial class LOADING : Form, IUvikPlugin
    {
        public string PlugName
        {
            get { return "LOADING"; }
        }

        public static bool DontStartAutomatically = true;
        public static bool IsOpenableProgram = false;
        public LOADING()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void LOADING_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Program.UvikPanel.AllowClose) return;
            e.Cancel = true;
        }
    }
}