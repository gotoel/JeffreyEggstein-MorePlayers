using System;
using System.IO;
using System.Text;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EggsteinMorePlayers
{
    /// <summary>
    /// A hidden object that lives for the whole session: the invite hotkey, coroutines for the patches,
    /// and the optional hitch log. Does one key check per frame and nothing else unless HitchLog is on.
    /// </summary>
    internal sealed class Runner : MonoBehaviour
    {
        internal static Runner Instance;

        // OpenSteamInviteSelection is private in the game, so bind it once.
        static readonly Action<Photon_NetworkMaster> s_openInvite =
            AccessTools.MethodDelegate<Action<Photon_NetworkMaster>>(
                AccessTools.Method(typeof(Photon_NetworkMaster), "OpenSteamInviteSelection"));

        void Awake() => Instance = this;

        void Start()
        {
            if (Plugin.HitchLog.Value) StartHitchLog();
        }

        void Update()
        {
            if (Plugin.HitchLog.Value) TrackHitches();
            if (Input.GetKeyDown(Plugin.InviteKey.Value)) OpenInvite();
        }

        static void OpenInvite()
        {
            if (PhotonNetwork.OfflineMode || !PhotonNetwork.InRoom || !PhotonNetwork.IsMasterClient) return;
            var room = PhotonNetwork.CurrentRoom;
            if (room == null || room.PlayerCount >= room.MaxPlayers) return;
            var nm = Photon_NetworkMaster.instance;
            if (nm == null) return;
            try
            {
                s_openInvite(nm);
                // That method also shows the "waiting for player" prompt. Hide it if people are already here.
                if (room.PlayerCount > 1 && nm.waitingOnPlayerPrompt != null) nm.waitingOnPlayerPrompt.SetActive(false);
            }
            catch (Exception e) { Plugin.Log.LogWarning("Couldn't open the Steam invite window: " + e.Message); }
        }

        // ---- Optional hitch log (Performance.HitchLog) ----------------------------------------------

        int _lastGc0, _lastGc1;
        float _nextFlush;
        readonly StringBuilder _hitches = new StringBuilder(4096);
        string _hitchPath;

        void StartHitchLog()
        {
            _lastGc0 = GC.CollectionCount(0);
            _lastGc1 = GC.CollectionCount(1);
            _hitchPath = Path.Combine(BepInEx.Paths.BepInExRootPath, "MorePlayers-hitches.log");
            File.WriteAllText(_hitchPath, "time      frame_ms  gc0 gc1  players host  scene\n");
        }

        void TrackHitches()
        {
            int g0 = GC.CollectionCount(0), g1 = GC.CollectionCount(1);
            float ms = Time.unscaledDeltaTime * 1000f;
            if (ms > 50f && Time.frameCount > 120)
            {
                var room = PhotonNetwork.CurrentRoom;
                _hitches.Append(DateTime.Now.ToString("HH:mm:ss")).Append("  ")
                    .Append(ms.ToString("0").PadLeft(6)).Append("    ")
                    .Append(g0 - _lastGc0).Append("   ").Append(g1 - _lastGc1).Append("    ")
                    .Append(room != null ? room.PlayerCount : 1).Append("      ")
                    .Append(PhotonNetwork.IsMasterClient ? "y" : "n").Append("     ")
                    .Append(SceneManager.GetActiveScene().name).Append('\n');
            }
            _lastGc0 = g0;
            _lastGc1 = g1;

            // Write in batches so the logger itself can't cause stutter.
            if (_hitches.Length > 0 && Time.unscaledTime > _nextFlush)
            {
                _nextFlush = Time.unscaledTime + 10f;
                FlushHitches();
            }
        }

        void FlushHitches()
        {
            try { File.AppendAllText(_hitchPath, _hitches.ToString()); } catch { }
            _hitches.Length = 0;
        }

        void OnApplicationQuit()
        {
            if (Plugin.HitchLog.Value && _hitches.Length > 0) FlushHitches();
        }
    }
}
