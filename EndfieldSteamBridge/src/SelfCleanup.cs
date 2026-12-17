using System;
using System.Diagnostics;
using System.IO;

namespace EndfieldSteamBridge
{
    // 撤回载入国服 doubles as a full uninstall: the data folder, including the
    // app\ copy of this executable the scheduled helper runs from, should not
    // survive it. Windows refuses to delete a running image, so the folder is
    // armed here and removed by a detached command after this process is gone.
    // The manager the user double-clicked (on the desktop, for instance) is
    // outside that folder and is never touched.
    internal static class SelfCleanup
    {
        internal const string MarkerName = "pending-remove";

        private static string MarkerPath { get { return Path.Combine(App.Home, MarkerName); } }

        internal static void Arm()
        {
            try { Directory.CreateDirectory(App.Home); File.WriteAllText(MarkerPath, "1"); }
            catch (Exception) { }
        }

        internal static void Disarm()
        {
            try { if (File.Exists(MarkerPath)) File.Delete(MarkerPath); }
            catch (Exception) { }
        }

        internal static bool Armed()
        {
            try { return File.Exists(MarkerPath); }
            catch (Exception) { return false; }
        }

        // Called once the window has closed and right before this process exits.
        // ping is used instead of timeout: timeout needs a console and fails in a
        // window-less child process. rmdir clears the children first, but the root
        // folder itself can still be held for a moment by Explorer or a scanner, so
        // the whole removal is retried a few times instead of leaving an empty shell.
        internal static void Run()
        {
            if (!Armed()) return;
            try
            {
                string cmd = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "cmd.exe");
                var sb = new System.Text.StringBuilder("/c ");
                for (int attempt = 0; attempt < 4; attempt++)
                {
                    if (attempt > 0) sb.Append("ping -n 3 127.0.0.1 >nul & ");
                    sb.Append("rmdir /s /q \"").Append(App.Home).Append("\" & ");
                }
                sb.Append("exit");
                var info = new ProcessStartInfo(cmd, sb.ToString())
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    WorkingDirectory = Path.GetTempPath()
                };
                Process.Start(info);
            }
            catch (Exception) { }
        }
    }
}
