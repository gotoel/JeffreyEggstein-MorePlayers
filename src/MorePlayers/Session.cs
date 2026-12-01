using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Photon.Pun;

namespace EggsteinMorePlayers
{
    /// <summary>State for the current lobby / match.</summary>
    internal static class Session
    {
        /// <summary>Actor number of the lobby's host. Photon gives the room creator actor 1.</summary>
        internal static int HostActor = 1;

        /// <summary>Which player is holding which item, so we can drop them if that player disconnects.</summary>
        internal static readonly Dictionary<TableProp_Grabbable, int> HeldBy = new Dictionary<TableProp_Grabbable, int>();

        /// <summary>The player in the grab/drop message currently being handled.</summary>
        internal static int PendingGrabActor;

        // The lobby's "playing with ..." label is a TextMeshPro text. Set it through reflection so this
        // project doesn't need TextMeshPro just for one label.
        static readonly FieldInfo s_nameLabelField = AccessTools.Field(typeof(Photon_NetworkMaster), "playWithOtherPlayerName_host");
        static PropertyInfo s_textProp;

        /// <summary>Host lobby screen: list every joined player instead of just one.</summary>
        internal static void RefreshLobbyNames()
        {
            if (!PhotonNetwork.InRoom || !PhotonNetwork.IsMasterClient) return;
            var nm = Photon_NetworkMaster.instance;
            if (nm == null || s_nameLabelField == null) return;
            var label = s_nameLabelField.GetValue(nm) as UnityEngine.Object;
            if (label == null) return;

            var others = PhotonNetwork.PlayerListOthers;
            if (others == null || others.Length == 0) return;
            var names = new string[others.Length];
            for (int i = 0; i < others.Length; i++) names[i] = others[i].NickName;

            if (s_textProp == null) s_textProp = AccessTools.Property(label.GetType(), "text");
            s_textProp?.SetValue(label, string.Join(", ", names));
        }

        /// <summary>Drop everything a disconnected player was holding, on this client.</summary>
        internal static void ReleasePropsHeldBy(int actor)
        {
            if (HeldBy.Count == 0) return;
            var toRelease = new List<TableProp_Grabbable>();
            foreach (var kv in HeldBy)
                if (kv.Value == actor) toRelease.Add(kv.Key);
            foreach (var p in toRelease)
            {
                HeldBy.Remove(p);
                if (p == null) continue;
                try { p.SetGrabbedValue(false, actor); }
                catch (Exception e) { Plugin.Log.LogWarning("Couldn't drop an item held by a player who left: " + e.Message); }
            }
        }
    }
}
