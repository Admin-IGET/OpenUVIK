using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Reflection;
using System.Linq;

namespace OpenUVIK
{
    public interface IUvikPlugin
    {
        string PlugName { get; }
    }

    public class PluginRegistry : DynamicObject // i wanted to have a nice clean codebase but NO!
    {
        private Dictionary<string, Type> plugins =
            new Dictionary<string, Type>(
                StringComparer.OrdinalIgnoreCase
            );
        private Dictionary<string, object> instances =
            new Dictionary<string, object>(
                StringComparer.OrdinalIgnoreCase
            );
        public void Register(string name, Type plugin)
        {
            plugins[name] = plugin;
        }

        public object CreatePlugin(string name)
        {
            Type plugin;

            if (!plugins.TryGetValue(name, out plugin))
                return null;

            object existing; //a tak štěkám jako hrom ať je bugů milión

            if (instances.TryGetValue(name, out existing))
                return existing;

            FieldInfo setting = plugin.GetField("DontStartAutomatically");

            if (setting != null && setting.FieldType == typeof(bool))
            {
                if ((bool)setting.GetValue(null))
                    return null;
            }       

            object instance = Activator.CreateInstance(plugin);

            instances[name] = instance;

            return instance;
        }
        public void InitializePlugins()
        {
            foreach (string name in plugins.Keys.ToArray())
            {
                CreatePlugin(name);
            }
        }
        public Form OpenForm(string name)
        {
            Type plugin;

            if (!plugins.TryGetValue(name, out plugin))
                return null;
            if (!typeof(Form).IsAssignableFrom(plugin))
    return null;

            object existing;

            if (instances.TryGetValue(name, out existing))
            {
                Form existingForm = existing as Form;

                if (existingForm != null && !existingForm.IsDisposed)
                    return existingForm;
            }

            Form instance = (Form)Activator.CreateInstance(plugin);
            instances[name] = instance;

            return instance;
        }

        public List<string> GetOpenablePrograms()
        {
            List<string> result = new List<string>();

            foreach (KeyValuePair<string, Type> item in plugins)
            {
                FieldInfo field = item.Value.GetField("IsOpenableProgram"); // if true any other dll can acces it using List<string> programs = Program.Plugins.GetOpenablePrograms();

                if (field == null || field.FieldType != typeof(bool))
                    continue;

                if ((bool)field.GetValue(null))
                    result.Add(item.Key);
            }

            return result;
        }

        public override bool TryGetMember(
            GetMemberBinder binder,
            out object result)
        {
            Type plugin;

            if (!plugins.TryGetValue(binder.Name, out plugin))
            {
                result = null;
                return false;
            }

            if (typeof(Form).IsAssignableFrom(plugin))
                result = OpenForm(binder.Name);
            else
                result = CreatePlugin(binder.Name);

            return result != null;
        }
    }
}
