using System;
using System.Windows.Forms;

namespace PianoHubApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new ChordLibraryForm()); // Run your custom form
        }
    }
}

