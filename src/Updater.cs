using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine.Networking;

namespace QuestShade
{
    // CameraLite's own updates. It looks once when the game starts (CheckLiteUpdates = false: never by itself) and only says that there is
    // something new. Nothing is downloaded until somebody presses Update, and going back to an older version is always possible.
    internal static class Updater
    {
        private const string Repo = "d3adlight/QuestShade-CameraLite", Asset = "QuestShade.dll", AsmName = "QuestShade";
        private const string Api = "https://api.github.com/repos/" + Repo + "/releases/latest", Files = "https://github.com/" + Repo + "/releases/download/";
        private enum At { Idle, Asking, Found, Getting, Saving, Done }

        public static string Notice;
        public static Action<string> Row;   // the text of the row in the menu
        public static Func<bool> Busy;      // recording or live: saving 22 MB would make the picture hang
        public static string Target;        // the DLL that is running now

        private static At _at; private static UnityWebRequest _req; private static Task _save;
        private static float _startAt = -1f; private static bool _pressed;
        private static string _tag, _url, _sum;

        public static string RowText => _at switch
        {
            At.Asking => "Looking for updates...",
            At.Found => "Update to " + _tag,
            At.Getting => "Downloading " + _tag + "...",
            At.Saving => "Installing " + _tag + "...",
            At.Done => "Updated: restart BONELAB",
            _ => "Check for updates (" + BuildInfo.Full + ")"
        };

        public static void Begin() => _startAt = UnityEngine.Time.realtimeSinceStartup + 15f;

        // The row in the menu: looks first, a second press gets it.
        public static void Press()
        {
            _startAt = -1f;
            if (_at == At.Done) { Notice = "The update is in. Restart BONELAB to use it"; return; }
            if (_at == At.Idle) { _pressed = true; Ask(); return; }
            if (_at != At.Found) return;
            if (Busy != null && Busy()) { Notice = "Stop recording first, then update"; return; }
            _pressed = true; Go(At.Getting); Send(_url, 300);
        }

        public static void Tick()
        {
            if (_startAt > 0f && UnityEngine.Time.realtimeSinceStartup > _startAt) { _startAt = -1f; if (_at == At.Idle) Ask(); }
            try
            {
                if (_at == At.Saving)
                {
                    if (_save == null || !_save.IsCompleted) return;
                    var s = _save; _save = null;
                    if (s.IsFaulted) throw s.Exception.GetBaseException();
                    Go(At.Done);
                    Mod.Log.Msg($"Updates: {_tag} installed, it loads next time you start the game. The version before it is in UserData/QuestShade/Backup");
                    Notice = $"CameraLite {_tag} is in. Restart BONELAB to use it";
                    return;
                }
                if (_req == null || !_req.isDone) return;
                if (_req.result != UnityWebRequest.Result.Success) throw new Exception(_req.responseCode == 0 ? "no internet" : "GitHub answered " + _req.responseCode);
                if (_at == At.Asking)
                {
                    string json = _req.downloadHandler.text; Drop();
                    bool newer = Read(json, BuildInfo.Full, out _tag, out _url, out _sum);
                    Go(newer ? At.Found : At.Idle);
                    Mod.Log.Msg(newer ? $"Updates: {_tag} is out (you have {BuildInfo.Full})" : $"Updates: up to date ({BuildInfo.Full})");
                    if (newer) Notice = $"CameraLite {_tag} is out. To get it: BoneMenu > QuestShade-CameraLite > Update";
                    else if (_pressed) Notice = "You have the newest CameraLite";
                    return;
                }
                byte[] bytes = _req.downloadHandler.data; Drop();
                string to = Target, sum = _sum, backup = Path.Combine(Config.Root, "Backup");
                Go(At.Saving);
                _save = Task.Run(() => Install(bytes, sum, to, backup));
            }
            catch (Exception e)
            {
                Drop(); _save = null;
                bool asking = _at == At.Asking;
                Go(asking ? At.Idle : At.Found);
                Mod.Log.Warning((asking ? "Updates: couldn't look: " : "Updates: not installed, nothing was changed: ") + e.Message);
                if (_pressed) Notice = (asking ? "Couldn't look for updates: " : "Update failed: ") + e.Message;
            }
        }

        private static void Ask() { Go(At.Asking); Send(Api, 30); }
        private static void Go(At at) { _at = at; try { Row?.Invoke(RowText); } catch { } }
        private static void Send(string url, int seconds)
        {
            _req = UnityWebRequest.Get(url); _req.timeout = seconds;
            _req.SetRequestHeader("User-Agent", "QuestShade-CameraLite");
            _req.SendWebRequest();
        }
        private static void Drop() { try { _req?.Dispose(); } catch { } _req = null; }

        // ---------- no Unity from here on ----------
        // 2.2.2-lite.2: first QuestShade's version it is made from, then the CameraLite release.
        internal static bool TryVersion(string s, out Version v)
        {
            v = null;
            var m = Regex.Match((s ?? "").Trim(), @"^v?(\d{1,6})\.(\d{1,6})\.(\d{1,6})-lite\.(\d{1,6})$", RegexOptions.IgnoreCase);
            if (!m.Success) return false;
            v = new Version(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value), int.Parse(m.Groups[4].Value));
            return true;
        }

        internal static bool Read(string json, string have, out string tag, out string url, out string sum)
        {
            url = sum = null;
            using var doc = JsonDocument.Parse(json);
            tag = doc.RootElement.GetProperty("tag_name").GetString() ?? "";
            if (!TryVersion(tag, out var latest) || !TryVersion(have, out var mine)) throw new Exception($"can't compare '{tag}' with {have}");
            if (latest <= mine) return false;
            foreach (var a in doc.RootElement.GetProperty("assets").EnumerateArray())
            {
                if (a.GetProperty("name").GetString() != Asset) continue;
                url = a.GetProperty("browser_download_url").GetString();
                sum = a.TryGetProperty("digest", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString() : null;
            }
            if (url == null || !url.StartsWith(Files, StringComparison.OrdinalIgnoreCase)) throw new Exception(tag + " has no " + Asset + " to download");
            if (sum == null || !sum.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)) throw new Exception(tag + " has no checksum");
            return true;
        }

        // Checks everything before the running version is touched, and keeps that one in the backup folder.
        internal static void Install(byte[] bytes, string sum, string target, string backup)
        {
            if (string.IsNullOrEmpty(target) || !File.Exists(target)) throw new Exception("can't find CameraLite in the Mods folder");
            if (bytes == null || bytes.Length < 64 * 1024) throw new Exception("download too small");
            if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(sum.Substring(7), StringComparison.OrdinalIgnoreCase)) throw new Exception("the download doesn't match GitHub's checksum");
            string tmp = target + ".download", old = target + ".old";
            try
            {
                File.WriteAllBytes(tmp, bytes);
                if (AssemblyName.GetAssemblyName(tmp).Name != AsmName) throw new Exception("the download isn't QuestShade");
                Directory.CreateDirectory(backup);
                File.Copy(target, Path.Combine(backup, "QuestShade-previous.dll"), true);
                try { File.Move(tmp, target, true); }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
                {
                    TryDelete(old);
                    File.Move(target, old);
                    try { File.Move(tmp, target); } catch { File.Move(old, target); throw; }
                    TryDelete(old);
                }
            }
            catch { TryDelete(tmp); throw; }
        }

        private static void TryDelete(string f) { try { if (File.Exists(f)) File.Delete(f); } catch { } }
    }
}
