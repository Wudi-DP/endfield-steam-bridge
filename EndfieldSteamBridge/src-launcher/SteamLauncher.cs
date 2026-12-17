using System;
using System.Diagnostics;

namespace EndfieldSteamBridge
{
    // The Steam library entry is owned by Endfield Steam Bridge, so the app must be
    // started through Steam for its playtime and overlay to attach to the Chinese
    // client. This tiny shell lives in the Hypergryph launcher directory and does
    // exactly one thing: hand the app URI to Steam and exit immediately.
    //
    // It deliberately keeps no process alive and renames nothing: the bridge front
    // end owns that lifecycle, and a second long-lived helper here would be mistaken
    // for the Hypergryph launcher itself.
    internal static class SteamLauncher
    {
        private const string GameUri = "steam://rungameid/4732690";

        [STAThread]
        private static void Main()
        {
            try
            {
                using (Process.Start(new ProcessStartInfo { FileName = GameUri, UseShellExecute = true })) { }
            }
            catch (Exception) { }
        }
    }
}
