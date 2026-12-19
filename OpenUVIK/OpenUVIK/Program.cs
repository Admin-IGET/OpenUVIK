
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace OpenUVIK
{
    public static class Program
    {
        public static UvikPanel UvikPanel;

        public static string ExePath =
            AppDomain.CurrentDomain.BaseDirectory;

        public static string TaskbarPath =
            Path.Combine(ExePath, "Taskbar");

        public static string BackgroundPath =
            Path.Combine(ExePath, "Background");

        public static string ProgramsPath =
            Path.Combine(ExePath, "Programs");

        public static string OthersPath =
            Path.Combine(ExePath, "Others");

        public static List<Assembly> TaskbarDLLs =
            new List<Assembly>();

        public static List<Assembly> BackgroundDLLs =
            new List<Assembly>();

        public static List<Assembly> ProgramsDLLs =
            new List<Assembly>();

        public static List<Assembly> OthersDLLs =
            new List<Assembly>();
        public static dynamic Plugins = new PluginRegistry(); //sorry i couldnt find a better way dlls are very confusing
        public static void RegisterPlugins(List<Assembly> assemblies)
        {
            foreach (Assembly dll in assemblies)
            {
                foreach (Type type in dll.GetTypes())
                {
                    if (type.IsAbstract || type.IsInterface)
                        continue;

                    if (!typeof(IUvikPlugin).IsAssignableFrom(type))
                        continue;

                    try
                    {
                        string name = type.Name;

                        PropertyInfo property = type.GetProperty("PlugName");

                        if (property != null && property.PropertyType == typeof(string))
                        {
                        }

                        Plugins.Register(name, type);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), "DLL error");
                    }
                }
            }
        }
        [STAThread]
        static void Main()
        {

            Directory.CreateDirectory(TaskbarPath);
            Directory.CreateDirectory(BackgroundPath);
            Directory.CreateDirectory(ProgramsPath);
            Directory.CreateDirectory(OthersPath);

            UvikPanel = new UvikPanel();

            LoadDLLs(TaskbarPath, TaskbarDLLs);
            LoadDLLs(BackgroundPath, BackgroundDLLs);
            LoadDLLs(ProgramsPath, ProgramsDLLs);
            LoadDLLs(OthersPath, OthersDLLs);
            RegisterPlugins(TaskbarDLLs);
            RegisterPlugins(BackgroundDLLs);
            RegisterPlugins(ProgramsDLLs);
            RegisterPlugins(OthersDLLs);
            LoadTaskbarPlugins();
            LoadDesktopPlugins();
            Plugins.InitializePlugins();
            Application.Run(UvikPanel);

            
        }
        public static void LoadTaskbarPlugins()
        {
            foreach (Assembly dll in TaskbarDLLs)
            {
                foreach (Type type in dll.GetTypes())
                {
                    if (!type.IsSubclassOf(typeof(Control)))
                        continue;

                    if (type.IsAbstract)
                        continue;

                    try
                    {
                        Control control = (Control)Plugins.CreatePlugin(type.Name);

                        string position = "none";

                        FieldInfo field = type.GetField("PositionMeAt");

                        if (field != null && field.FieldType == typeof(string))
                            position = (string)field.GetValue(control);

                        UvikPanel.PositonButon(control, position);

                        UvikPanel.Controls.Add(control);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Plugin error");
                    }
                }
            }
        }       
        
        public static void LoadDesktopPlugins()
        {
            foreach (Assembly dll in BackgroundDLLs)
            {
                foreach (Type type in dll.GetTypes())
                {
                    if (!type.IsSubclassOf(typeof(Control)))
                        continue;

                    if (type.IsAbstract)
                        continue;

                    try
                    {
                        Control control = (Control)Plugins.CreatePlugin(type.Name);

                        UvikPanel.bg.Controls.Add(control);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "bgPlugin error");
                    }
                }
            }
        }

        public static void LoadDLLs(string folder, List<Assembly> destination)
        {
            string[] files = Directory.GetFiles(folder, "*.dll");

            foreach (string file in files)
            {
                try
                {
                    Assembly dll = Assembly.LoadFrom(file);
                    destination.Add(dll);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error happened:\n" + file +
                        "\n\n" + ex.Message,
                        "Oh no",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }
    }
}
