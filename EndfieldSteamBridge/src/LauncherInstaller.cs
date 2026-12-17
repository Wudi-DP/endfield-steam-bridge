using System;
using System.IO;

namespace EndfieldSteamBridge
{
    // The Steam library entry needs a stable, recognisable launcher in the place
    // users already look for it. The manager plants that small shell on every
    // start, so reinstalling or upgrading this tool never leaves the shortcut
    // pointing at a stale or missing file.
    internal static class LauncherInstaller
    {
        internal const string ResourceName = "EndfieldSteamBridge.SteamLauncher";
        internal const string FileName = "Launcher.exe";
        internal const string FolderName = "Steam";

        internal static string Root
        {
            get
            {
                try
                {
                    if (File.Exists(App.ConfigPath))
                    {
                        var config = App.Load<RuntimeConfig>(App.ConfigPath);
                        if (!String.IsNullOrEmpty(config.Launcher))
                        {
                            string folder = Path.GetDirectoryName(config.Launcher);
                            if (!String.IsNullOrEmpty(folder)) return folder;
                        }
                    }
                }
                catch (Exception) { }
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Hypergryph Launcher");
            }
        }
        internal static string Target { get { return Path.Combine(Root, FolderName, FileName); } }

        // Idempotent: matches by size, then replaces atomically. A running shell
        // cannot be replaced, so a busy file is retried on the next start.
        internal static void Ensure()
        {
            try
            {
                using (var resource = typeof(App).Assembly.GetManifestResourceStream(ResourceName))
                {
                    if (resource == null) return;
                    string target = Target;
                    var current = new FileInfo(target);
                    if (current.Exists && current.Length == resource.Length) return;
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    string temp = target + ".tmp";
                    using (var output = File.Create(temp)) resource.CopyTo(output);
                    if (File.Exists(target)) File.Replace(temp, target, null);
                    else File.Move(temp, target);
                }
            }
            catch (Exception) { }
        }
    }
}
