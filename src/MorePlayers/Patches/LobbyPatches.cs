using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;

namespace EggsteinMorePlayers.Patches
{
    /// <summary>Host only: raise the lobby size right after our room is created.</summary>
    [HarmonyPatch(typeof(Photon_NetworkMaster), "OnCreatedRoom")]
    static class RaiseLobbySize
    {
        static void Postfix()
        {
            if (PhotonNetwork.OfflineMode) return;
            var room = PhotonNetwork.CurrentRoom;
            if (room == null || room.MaxPlayers == Plugin.MaxPlayers.Value) return;
            room.MaxPlayers = Plugin.MaxPlayers.Value;
            Plugin.Log.LogInfo($"Lobby now allows {room.MaxPlayers} players");
        }
    }

    /// <summary>Remember who the host is when joining a lobby.</summary>
    [HarmonyPatch(typeof(Photon_NetworkMaster), "OnJoinedRoom")]
    static class RememberHost
    {
        static void Postfix()
        {
            Session.HeldBy.Clear();
            var host = PhotonNetwork.MasterClient;
            Session.HostActor = host != null ? host.ActorNumber : 1;
        }
    }

    /// <summary>Host lobby screen: show every joined player's name, not just one.</summary>
    [HarmonyPatch(typeof(Photon_NetworkMaster), "SetPlayerJoinedUI")]
    static class ListAllPlayerNames
    {
        static void Postfix() => Session.RefreshLobbyNames();
    }

    /// <summary>
    /// The game sends everyone back to the menu when anyone leaves. Now that only happens when the
    /// host leaves (or nobody is left); a guest leaving just drops what they were holding.
    /// </summary>
    [HarmonyPatch(typeof(Photon_GameMaster), "OnPlayerLeftRoom")]
    static class GuestLeavingDoesNotEndGame
    {
        static bool Prefix(Player __0)
        {
            var left = __0;
            if (PhotonNetwork.OfflineMode || !Plugin.KeepPlayingWhenGuestLeaves.Value) return true;
            if (left == null || left.ActorNumber == Session.HostActor) return true;
            var room = PhotonNetwork.CurrentRoom;
            if (room == null || room.PlayerCount <= 1) return true;

            Plugin.Log.LogInfo($"{left.NickName} left; continuing with {room.PlayerCount} players");
            Session.ReleasePropsHeldBy(left.ActorNumber);
            var c = Cursors.ByActor(left.ActorNumber);
            if (c != null) { c.grabbedProp = null; Cursors.Unregister(c); }
            Session.RefreshLobbyNames();
            return false;
        }
    }
}
