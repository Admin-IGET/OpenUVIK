using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio;
using NAudio.CoreAudioApi;
using OpenUVIK;
namespace Volume
{
    public partial class CHANGEVOLUM : Form
    {
        public CHANGEVOLUM()
        {
            InitializeComponent();
            this.Width = ActualWidth;
        }
        public int ActualWidth = 81;
        private void CHANGEVOLUM_Load(object sender, EventArgs e)
        {

        }
        public int Volume()
        {
            try
            {
                var device = new MMDeviceEnumerator()
                    .GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);

                float volume = device.AudioEndpointVolume.MasterVolumeLevelScalar;
                return (int)(volume * 100);
            }
            catch
            {
                return 0;
            }
        }
        public bool IsMuted()
        {
            var device = new MMDeviceEnumerator()
                .GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);

            return device.AudioEndpointVolume.Mute;
        }
        public void setMute(bool mute)
        {
            var device = new MMDeviceEnumerator()
                .GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);

            device.AudioEndpointVolume.Mute = mute;
        }


        public void SetVolume(int volume)
        {
            var device = new MMDeviceEnumerator()
                .GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);

            device.AudioEndpointVolume.MasterVolumeLevelScalar = volume / 100f;
        }
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            SetVolume(trackBar1.Value);
            checkBox1.Checked = false;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            setMute(checkBox1.Checked);
        }

        private void CHANGEVOLUM_Shown(object sender, EventArgs e)
        {
            trackBar1.Value = Volume();
            checkBox1.Checked = IsMuted();
            BackColor = ColorTranslator.FromHtml(SettingMan.LoadStrSetting("VolumeControllerBackgroundColor", "#C0C7C8"));
            trackBar1.BackColor = BackColor;
            this.Deactivate += (s, b) =>
            {
                this.Hide();
            };
        }
    }
}
