
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace OpenUVIK
{
    public class SettingMan
    {
        public static string SettingsFile = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "settings.txt"
        );

        private static Dictionary<string, string> Settings =
            new Dictionary<string, string>();

        private static List<string> SettingsLines =
            new List<string>();

        private static bool SettingsLoaded = false;

        private static void EnsureLoaded()
        {
            if (SettingsLoaded)
                return;

            Settings.Clear();
            SettingsLines.Clear();

            if (File.Exists(SettingsFile))
                SettingsLines.AddRange(File.ReadAllLines(SettingsFile));

            foreach (string line in SettingsLines)
            {
                int equals = line.IndexOf('=');

                if (equals < 0)
                    continue;

                string name = line.Substring(0, equals);
                string value = line.Substring(equals + 1);

                if (!Settings.ContainsKey(name))
                    Settings.Add(name, value);
            }

            SettingsLoaded = true;
        }

        public static void ReloadSettings()
        {
            SettingsLoaded = false;
            EnsureLoaded();
        }

        public static void SaveBoolSetting(string name, bool yesorno)
        {
            SaveStrSetting(name, yesorno.ToString());
        }

        public static void SaveStrSetting(string name, string content)
        {
            EnsureLoaded();

            Settings[name] = content;

            bool found = false;

            for (int i = 0; i < SettingsLines.Count; i++)
            {
                if (SettingsLines[i].StartsWith(name + "="))
                {
                    if (!found)
                    {
                        SettingsLines[i] = name + "=" + content;
                        found = true;
                    }
                    else
                    {
                        SettingsLines.RemoveAt(i);
                        i--;
                    }
                }
            }

            if (!found)
                SettingsLines.Add(name + "=" + content);

            File.WriteAllLines(SettingsFile, SettingsLines);
        }

        public static string LoadStrSetting(string name, string defaultValue)
        {
            EnsureLoaded();

            string value;

            if (Settings.TryGetValue(name, out value))
                return value;

            SaveStrSetting(name, defaultValue);
            return defaultValue;
        }

        public static bool LoadBoolSetting(string name, bool defaultValue)
        {
            string value = LoadStrSetting(name, defaultValue.ToString());

            bool result;

            if (bool.TryParse(value, out result))
                return result;

            SaveBoolSetting(name, defaultValue);
            return defaultValue;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_APPWINDOW = 0x00040000;

        public static void NoTaskBarAltTab(Form thingtoremove)
        {
            int style = GetWindowLong(thingtoremove.Handle, GWL_EXSTYLE);

            style |= WS_EX_TOOLWINDOW;
            style &= ~WS_EX_APPWINDOW;

            SetWindowLong(thingtoremove.Handle, GWL_EXSTYLE, style);
        }

        public static string MakeIntoHumanRadable(string original)
        {
            string humanized = "";
            bool onlyOneCapital = false;
            foreach (char c in original)
            {
                if (Char.IsUpper(c))
                {
                    if (onlyOneCapital)
                    {
                        humanized = humanized + " " + Char.ToLower(c);
                    } else
                    {
                        onlyOneCapital = true;
                        humanized += c;
                    } 
                } else
                {
                    humanized += c;
                }

            }
            return humanized;
        }
    }
}
