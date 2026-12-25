using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StorageExplorer
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool toUpdate = false;
            if (!args.Any(x => string.Compare(x, "nocheckupdate", true) == 0))
            {
                var t = CheckNewVersionAsync();
                t.Wait();
                toUpdate = t.Result;
            }
            if (!toUpdate)
                Application.Run(new MainForm());
            else
                Environment.Exit(0);
        }

        private static async Task<bool> CheckNewVersionAsync()
        {
            var updater = new Updater.Updater("");

            string newVersion = await updater.HasNewVersionAsync();

            if (newVersion!=null)
            {
                if (MessageBox.Show($"A new version {newVersion} is available (Current is {Updater.Updater.CurrentVersion}). Do you want to uptate?", "New version available", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    await updater.UpdateAsync();
                    return true;
                }
            }
            return false;
        }

    }
}
