# OpenUVIK
An open-source and easily editable desktop environment for Windows.<br>
Documentation may be added here at a later date.<br>
For now, you can simply use this example (compile it for .NET 4.5.2):<br>

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using OpenUVIK;

namespace Example
{
    public partial class Example : Form, IUvikPlugin
    {
        public string PlugName
        {
            get { return "ExampleThing"; } // is the plugin name that then other DLLs can access using Program.Plugins.OpenForm(/*name here*/);
        }

        public static bool DontStartAutomatically = true; // If true will not run the constructor at program startup
        public static bool IsOpenableProgram = false; // If true its name will be added to the list that Program.Plugins.GetOpenablePrograms() returns.

        public Example()
        {
            Text = "HELLO!";
        }
    }
}
```

Don't forget to add a reference to the OpenUVIK executable.

Then put the compiled DLL into one of the folders next to the OpenUVIK executable.<br>
The Programs and Others folders are simply for sorting and there is no functional difference between them, however, DLLs in the Taskbar folder will be added as controls to the taskbar (use the PositionMeAt string for positioning) and DLLs in the Background will be added as controls to the desktop.

# SettingMan:
SettingMan lets you save and load settings into the settings.txt file (by default).<br>
It contains these functions:<br>
SaveBoolSetting("NameOfSetting", true); // saves a boolean setting. If it doesn't exist it will be created. <br>
SaveStrSetting("NameOfSetting", "Value"); // saves a string setting. If it doesn't exist it will be created. <br>
LoadStrSetting("NameOfSetting", "DefaultValue"); // will return the specified string setting. If it doesn't exist it will be created with the default value (second argument).<br>
LoadBoolSetting("NameOfSetting", false); // will return the specified bool setting. If it doesn't exist it will be created with the default value (second argument).<br>
And these misc. functions unrelated to saving/loading settings:<br>
NoTaskBarAltTab((Form)whatToRemove); // will remove the specified form from the taskbar and Alt+Tab menu (and other places too).<br>
MakeIntoHumanRadable("HelloHelloHlllooooooooo!"); // will make a string more human-readable by replacing every capital letter (except the fist one) with a space and then the letter but lowercase. This example would output "Hello hello hlllooooooooo".<br>
<br>
That's it.<br>
Note: RunningPrograms.dll was made with AI because I was too lazy.<br>
