using System;
using System.IO;

namespace EndfieldSteamBridge
{
    // The Steam library entry points at <selected launcher folder>\Steam\Launcher.exe.
    // The folder is always derived from the launcher the user picked in the manager
    // ("一键载入国服"), never from a hardcoded Program Files path, so the shell lands
    // beside the client the user actually installed and stays valid on other drives.
    internal static class LauncherInstaller
    {
        internal const string ResourceName = "EndfieldSteamBridge.SteamLauncher";
        internal const string FileName = "Launcher.exe";
        internal const string FolderName = "Steam";

        // Launcher directory saved by the last successful 载入国服. Null when this
        // account has not been through an installation yet; nothing is planted then.
        internal static string Root
        {
            get
            {
                try
                {
                    if (!File.Exists(App.ConfigPath)) return null;
                    var config = App.Load<RuntimeConfig>(App.ConfigPath);
                    return FolderOf(config == null ? null : config.Launcher);
                }
                catch (Exception) { return null; }
            }
        }

        internal static string FolderOf(string launcherExe)
        {
            if (String.IsNullOrEmpty(launcherExe)) return null;
            try
            {
                string full = Path.GetFullPath(launcherExe);
                return Path.GetDirectoryName(full);
            }
            catch (Exception) { return null; }
        }

        internal static string TargetFor(string root)
        {
            return String.IsNullOrEmpty(root) ? null : Path.Combine(root, FolderName, FileName);
        }

        internal static string Target { get { return TargetFor(Root); } }

        // Called right after 载入国服 succeeds, with the launcher selected in that
        // step, so the Steam folder appears beside it without an absolute path.
        internal static void Ensure(string launcherExe)
        {
            Plant(TargetFor(FolderOf(launcherExe)) ?? Target);
        }

        // Idempotent repair on every start: keeps the shell current after an upgrade
        // and recreates it if the folder was deleted. Does nothing before 载入国服.
        internal static void Ensure() { Plant(Target); }

        // 撤回载入国服: take the shell back out, including the Steam folder it created.
        // The folder is removed only when it is left empty, so a Steam folder that
        // already held other files before 载入国服 survives untouched.
        internal static void Remove()
        {
            string target = Target;
            if (String.IsNullOrEmpty(target)) return;
            try
            {
                if (File.Exists(target)) File.Delete(target);
                if (File.Exists(target + ".tmp")) File.Delete(target + ".tmp");
                string folder = Path.GetDirectoryName(target);
                if (!String.IsNullOrEmpty(folder) && Directory.Exists(folder)
                    && Directory.GetFileSystemEntries(folder).Length == 0)
                    Directory.Delete(folder);
            }
            catch (Exception) { }
        }

        private static void Plant(string target)
        {
            if (String.IsNullOrEmpty(target)) return;
            try
            {
                using (var resource = typeof(App).Assembly.GetManifestResourceStream(ResourceName))
                {
                    if (resource == null) return;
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
