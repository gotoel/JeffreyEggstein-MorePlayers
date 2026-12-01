using HarmonyLib;

namespace EggsteinMorePlayers.Patches
{
    /// <summary>Track every other player's cursor, not just the most recent one.</summary>
    [HarmonyPatch(typeof(Photon_MultiplayerCursor), "Awake")]
    static class TrackEveryCursor
    {
        static void Postfix(Photon_MultiplayerCursor __instance)
        {
            if (__instance.view == null || __instance.view.IsMine) return;
            __instance.gameObject.AddComponent<CursorTracker>().cursor = __instance;
            Cursors.Register(__instance);
        }
    }

    /// <summary>Note who grabbed or dropped an item (the game passes their actor number).</summary>
    [HarmonyPatch(typeof(TableProp_Grabbable), "SetGrabbedValue")]
    static class NoteWhoGrabbed
    {
        static void Prefix(TableProp_Grabbable __instance, bool __0, int __1)
        {
            Session.PendingGrabActor = __1;
            if (__0) Session.HeldBy[__instance] = __1;
            else Session.HeldBy.Remove(__instance);
        }
    }

    /// <summary>
    /// A held item follows the cursor of the player who grabbed it. The game attaches it to
    /// "the" other player's cursor, which with 3+ players is often the wrong one: items then float
    /// in mid-air or follow someone else.
    /// </summary>
    [HarmonyPatch(typeof(TableProp_Grabbable), "CheckForMultiplayerSetValues")]
    static class HeldItemsFollowTheRightCursor
    {
        static bool Prefix(TableProp_Grabbable __instance, bool __0)
        {
            bool grabbed = __0;
            int actor = Session.PendingGrabActor;
            var list = Cursors.Others;

            if (grabbed)
            {
                // Someone took it: no other cursor may keep dragging this item.
                for (int i = 0; i < list.Count; i++)
                    if (list[i] != null && list[i].grabbedProp == __instance) list[i].grabbedProp = null;
                var target = Cursors.ByActor(actor);
                if (target != null) target.grabbedProp = __instance;
                else Plugin.Log.LogWarning($"No cursor found for player {actor} grabbing {__instance.name}");
            }
            else
            {
                // Only the player who let go loses it. A late "let go" from the previous holder
                // must not clear the cursor of whoever grabbed it next.
                var c = Cursors.ByActor(actor);
                if (c != null && c.grabbedProp == __instance) c.grabbedProp = null;
            }

            // Same as the game: if someone else grabbed what I'm holding, drop it.
            var me = PlayerInput_Grabbing.instance;
            if (grabbed && me != null && me.grabbedProp == __instance) me.ForceDrop();
            return false;
        }
    }
}
