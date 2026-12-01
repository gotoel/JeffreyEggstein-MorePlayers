using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

namespace EggsteinMorePlayers.Patches
{
    // Level 3 (the concession carts).
    //
    // In the game, only an egg's owner reports it ENTERING a cart basket, but ANY player can report it
    // LEAVING. Players without the mod see some eggs in the wrong place, so they report false "it left"
    // messages. Those eggs drop off the order list, then fall through the cart when the order is
    // submitted, and the order counts as wrong.

    /// <summary>Our own game: only the egg's owner may report it leaving (same rule as entering).</summary>
    [HarmonyPatch(typeof(Game_Level3_BasketCollection), "OnTriggerExit")]
    static class OnlyOwnerReportsEggLeaving
    {
        static bool Prefix(Collider __0)
        {
            if (!Plugin.FixCartBaskets.Value || PhotonNetwork.OfflineMode || __0 == null) return true;
            var egg = __0.GetComponent<TableProp_Egg>();
            if (egg == null || egg.photonView == null) return true;
            return egg.photonView.IsMine;
        }
    }

    /// <summary>
    /// Host as referee: when an egg is removed from a basket's list but is still sitting in the
    /// basket, tell everyone to add it back. Uses the game's own message, so it works even when
    /// the other players don't have the mod.
    /// </summary>
    [HarmonyPatch(typeof(Game_Level3_BasketCollection), "Sync_RemoveFromBasket")]
    static class HostPutsFalselyRemovedEggsBack
    {
        static readonly WaitForSeconds s_wait = new WaitForSeconds(0.15f);
        static readonly List<Collider> s_cols = new List<Collider>(4);

        static void Postfix(Game_Level3_BasketCollection __instance, TableProp_Egg __0)
        {
            if (!Plugin.FixCartBaskets.Value) return;
            if (PhotonNetwork.OfflineMode || !PhotonNetwork.IsMasterClient || __0 == null) return;
            if (__instance.concessionCart != null && __instance.concessionCart.makingDelivery) return;
            Runner.Instance?.StartCoroutine(Recheck(__instance, __0));
        }

        static IEnumerator Recheck(Game_Level3_BasketCollection basket, TableProp_Egg egg)
        {
            yield return s_wait;
            if (basket == null || egg == null || egg.photonView == null) yield break;
            if (basket.concessionCart != null && basket.concessionCart.makingDelivery) yield break;
            if (basket.collectedEggs.Contains(egg)) yield break;            // its owner already re-added it
            var grab = egg.GetComponent<TableProp_Grabbable>();
            if (grab != null && grab.isBeingHeld) yield break;               // someone is lifting it out
            if (!InsideBasket(basket, egg.transform.position)) yield break;  // it really did leave

            Plugin.Log.LogInfo($"Basket: re-adding {egg.name} (wrongly removed by a player without the mod)");
            basket.generalRPC.CallForRPC(new object[] { 0, egg.photonView.ViewID }, RpcTarget.AllViaServer);
        }

        static bool InsideBasket(Game_Level3_BasketCollection basket, Vector3 pos)
        {
            basket.GetComponents(s_cols);
            bool anyTrigger = false;
            for (int i = 0; i < s_cols.Count; i++)
                if (s_cols[i] != null && s_cols[i].isTrigger)
                {
                    anyTrigger = true;
                    if (s_cols[i].bounds.Contains(pos)) return true;
                }
            if (!anyTrigger)
                for (int i = 0; i < s_cols.Count; i++)
                    if (s_cols[i] != null && s_cols[i].bounds.Contains(pos)) return true;
            return false;
        }
    }

    /// <summary>Never list the same egg twice (the referee and the egg's owner can both re-add it).</summary>
    [HarmonyPatch(typeof(Game_Level3_BasketCollection), "Sync_AddToBasket")]
    static class NoDuplicateEggs
    {
        static bool Prefix(Game_Level3_BasketCollection __instance, TableProp_Egg __0)
            => __0 == null || !__instance.collectedEggs.Contains(__0);
    }
}
