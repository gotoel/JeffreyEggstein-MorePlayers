// REFERENCE STUBS — NOT PHOTON CODE.
// Names only the parts of Photon Realtime (PhotonRealtime.dll) that the mod uses, so it can be
// compiled without the game's DLLs. Never shipped: at runtime the mod binds to the game's real copy.

namespace Photon.Realtime
{
    public class Player
    {
        public int ActorNumber => throw null;
        public string NickName => throw null;
    }

    public class Room
    {
        public int PlayerCount => throw null;
        public int MaxPlayers { get => throw null; set => throw null; }
    }
}
