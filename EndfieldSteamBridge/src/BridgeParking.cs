using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace EndfieldSteamBridge
{
    // MaaEnd's zipline import enumerates every directory that holds an
    // Endfield.exe and gives up with "multiple Endfield.exe directories found"
    // once it sees more than one. Renaming this bridge's own front end to
    // Endfield.bridge.exe while a session is live leaves MaaEnd with only the
    // real client, so the region resolves on its own. Steam tracks launched
    // processes by PID, so the rename never affects playtime accounting.
    //
    // The name must be restored before Steam launches the app again: Steam
    // resolves <library>\steamapps\common\Endfield Steam CN Bridge\Endfield.exe
    // and reports a missing executable while only the parked copy exists.
    internal static class BridgeParking
    {
        internal const string LiveName = "Endfield.exe";
        internal const string ParkedName = "Endfield.bridge.exe";
        private const int Attempts = 20;
        private const int DelayMs = 250;

        // The bridge directory is authoritative: this code also runs inside the
        // elevated helper, whose own executable lives under %LOCALAPPDATA%.
        internal static string Folder
        {
            get
            {
                try
                {
                    if (File.Exists(App.StatePath))
                    {
                        var state = App.Load<Installation>(App.StatePath);
                        if (!String.IsNullOrEmpty(state.BridgeDirectory) && Directory.Exists(state.BridgeDirectory))
                            return state.BridgeDirectory;
                    }
                }
                catch (Exception) { }
                string own = Path.GetDirectoryName(App.RuntimeExe);
                return Directory.Exists(own) ? own : null;
            }
        }
        internal static string LivePath { get { string folder = Folder; return folder == null ? null : Path.Combine(folder, LiveName); } }
        internal static string ParkedPath { get { string folder = Folder; return folder == null ? null : Path.Combine(folder, ParkedName); } }
        internal static bool IsParked()
        {
            string live = LivePath, parked = ParkedPath;
            return live != null && !File.Exists(live) && File.Exists(parked);
        }
        internal static bool IsLive()
        {
            string live = LivePath;
            return live != null && File.Exists(live);
        }
        internal static string CurrentName()
        {
            if (IsLive()) return LiveName;
            if (IsParked()) return ParkedName;
            return null;
        }

        internal static bool Park()
        {
            string live = LivePath, parked = ParkedPath;
            if (live == null) return false;
            if (!File.Exists(live)) return File.Exists(parked);
            if (File.Exists(parked)) Remove(parked);
            for (int i = 0; i < Attempts; i++)
            {
                try { File.Move(live, parked); return true; }
                catch (IOException) { Thread.Sleep(DelayMs); }
                catch (UnauthorizedAccessException) { Thread.Sleep(DelayMs); }
            }
            return false;
        }

        internal static bool Restore()
        {
            string live = LivePath, parked = ParkedPath;
            if (live == null) return false;
            if (File.Exists(live)) return true;
            if (!File.Exists(parked)) return false;
            for (int i = 0; i < Attempts; i++)
            {
                try { File.Move(parked, live); return true; }
                catch (IOException) { Thread.Sleep(DelayMs); }
                catch (UnauthorizedAccessException) { Thread.Sleep(DelayMs); }
            }
            return false;
        }

        // A crash or a Steam "Stop" can leave the parked copy behind while no
        // bridge process survives to restore it. Steam would then fail with a
        // missing executable, so the resident update watcher repairs the name.
        internal static bool Heal()
        {
            if (!IsParked() || MirrorRunning()) return false;
            return Restore();
        }

        private static bool MirrorRunning()
        {
            string folder = Folder;
            if (folder == null) return false;
            foreach (string name in new[] { "Endfield", "Endfield.bridge" })
                foreach (var process in Process.GetProcessesByName(name))
                    using (process)
                    {
                        try
                        {
                            string path = process.MainModule.FileName;
                            if (path != null && String.Equals(Path.GetDirectoryName(path), folder, StringComparison.OrdinalIgnoreCase)) return true;
                        }
                        // Another user's process: the rename retry below decides safely.
                        catch (System.ComponentModel.Win32Exception) { return true; }
                        catch (InvalidOperationException) { }
                    }
            return false;
        }

        private static void Remove(string path)
        {
            try { File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
