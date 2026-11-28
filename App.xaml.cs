using System;
using System.IO;
using System.Windows;

namespace SAM
{
    /// <summary>
    /// Interaktionslogik für "App.xaml"
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // info.dat and SAMSettings.ini are opened by relative path, so launching from a
            // shortcut or startup entry with a different working directory made SAM look for
            // (or create) them somewhere else.
            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);

            base.OnStartup(e);
        }
    }
}
