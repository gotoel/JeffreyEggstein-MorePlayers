// REFERENCE STUBS — NOT GAME CODE.
//
// These empty declarations only name the classes and fields of Jeffrey Eggstein's code that the
// mod touches, so the mod can be compiled without the game's own DLLs (which can't be shared).
// This assembly is never shipped: at runtime the mod binds to the real Assembly-CSharp.dll.
//
// Names and types must match the real game exactly. After a game update, run tools/ApiCheck
// against your game folder to confirm they still do.
//
// Field-only members are fine here because the compiler only records names and types.
#pragma warning disable CS0649 // never assigned
#pragma warning disable CS8618

using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class Photon_MultiplayerCursor : MonoBehaviour
{
    public static Photon_MultiplayerCursor myMPCursor;
    public static Photon_MultiplayerCursor otherPlayersMPCursor;
    public PhotonView view;
    public TableProp_Grabbable grabbedProp;
    public MeshRenderer[] mpMeshVisuals;
    public Quaternion synced_lightRot;
    public bool movingLookToMousePointCamera;
    public Vector2 lookToMousePointMagnitude;
}

public class TableProp_Grabbable : MonoBehaviour
{
    public bool isBeingHeld;
    public void SetGrabbedValue(bool grabbed, int actorNumber) => throw null;
}

public class TableProp_Egg : MonoBehaviour
{
    public PhotonView photonView;
}

public class PlayerInput_Grabbing : MonoBehaviour
{
    public static PlayerInput_Grabbing instance;
    public TableProp_Grabbable grabbedProp;
    public void ForceDrop() => throw null;
}

public class Player_LookToMousePoint : MonoBehaviour
{
    public Transform camTransform;
    public Transform playerOrientation;
    public Vector2 lookDir;
    public float minMagToMove;
    public float sensitivity;
    public float yaw;
    public float pitch;
    public float maxYaw;
    public float maxPitch;
    public bool useUnscaledTime;
    public GameObject otherPlayer_lookLight;
    public MeshRenderer otherPlayer_cursorMesh;
}

public class Cutaway_GeneralMethods : MonoBehaviour
{
    public Player_LookToMousePoint lookingScript;
}

public class Photon_NetworkMaster : MonoBehaviour
{
    public static Photon_NetworkMaster instance;
    public GameObject waitingOnPlayerPrompt;
}

public class Photon_GameMaster : MonoBehaviour { }

public class Photon_GeneralRPC : MonoBehaviour
{
    public void CallForRPC(object[] data, RpcTarget target) => throw null;
}

public class Game_Level3_ConcessionCart : MonoBehaviour
{
    public bool makingDelivery;
}

public class Game_Level3_BasketCollection : MonoBehaviour
{
    public Game_Level3_ConcessionCart concessionCart;
    public Photon_GeneralRPC generalRPC;
    public List<TableProp_Egg> collectedEggs;
}
