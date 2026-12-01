// REFERENCE STUBS — NOT PHOTON CODE.
// Names only the parts of Photon PUN 2 (PhotonUnityNetworking.dll) that the mod uses, so it can be
// compiled without the game's DLLs. Never shipped: at runtime the mod binds to the game's real copy.

using Photon.Realtime;
using UnityEngine;

namespace Photon.Pun
{
    public static class PhotonNetwork
    {
        public static bool OfflineMode => throw null;
        public static bool InRoom => throw null;
        public static bool IsMasterClient => throw null;
        public static Room CurrentRoom => throw null;
        public static Player MasterClient => throw null;
        public static Player[] PlayerListOthers => throw null;
    }

    public class PhotonView : MonoBehaviour
    {
        public bool IsMine => throw null;
        public int OwnerActorNr => throw null;
        public int ViewID => throw null;
    }

    public enum RpcTarget
    {
        All = 0,
        Others = 1,
        MasterClient = 2,
        AllBuffered = 3,
        OthersBuffered = 4,
        AllViaServer = 5,
        AllBufferedViaServer = 6,
    }
}
