using System;
using System.Collections.Generic;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

namespace EggsteinMorePlayers.Patches
{
    // Scenes where everyone looks around a room together by moving their mouse to the screen edge.

    /// <summary>The camera is moving if anyone is steering it.</summary>
    [HarmonyPatch(typeof(Player_LookToMousePoint), "IsMovingCamera")]
    static class AnyoneCanSteer
    {
        static bool Prefix(ref bool __result)
        {
            if (PhotonNetwork.OfflineMode) return true;
            var my = Photon_MultiplayerCursor.myMPCursor;
            var list = Cursors.Others;
            if (my == null || list.Count == 0) { __result = false; return false; }

            bool moving = my.movingLookToMousePointCamera;
            for (int i = 0; !moving && i < list.Count; i++)
                if (list[i] != null && list[i].movingLookToMousePointCamera) moving = true;
            __result = moving;
            return false;
        }
    }

    /// <summary>Same as the game's camera movement, but adds up everyone's input instead of just two players'.</summary>
    [HarmonyPatch(typeof(Player_LookToMousePoint), "MoveCamera")]
    static class SumEveryonesInput
    {
        static bool Prefix(Player_LookToMousePoint __instance, Vector2 __0)
        {
            var s = __instance;
            float x = Mathf.Clamp(__0.x / Screen.width, -0.5f, 0.5f);
            float y = Mathf.Clamp(__0.y / Screen.height, -0.5f, 0.5f);
            s.lookDir = new Vector2(x, y);

            var my = Photon_MultiplayerCursor.myMPCursor;
            if (my != null) my.lookToMousePointMagnitude = new Vector2(x, y);

            var list = Cursors.Others;
            if (!PhotonNetwork.OfflineMode && my != null && list.Count > 0)
            {
                Vector2 sum = my.lookToMousePointMagnitude;
                for (int i = 0; i < list.Count; i++)
                    if (list[i] != null) sum += list[i].lookToMousePointMagnitude;
                x = Mathf.Clamp(sum.x, -0.5f, 0.5f);
                y = Mathf.Clamp(sum.y, -0.5f, 0.5f);
            }

            float dt = s.useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            if (x > s.minMagToMove || x < -s.minMagToMove)
            {
                s.yaw += x * s.sensitivity * dt;
                s.yaw = Mathf.Clamp(s.yaw, -s.maxYaw, s.maxYaw);
            }
            if (y > s.minMagToMove || y < -s.minMagToMove)
            {
                s.pitch += y * s.sensitivity * dt;
                s.pitch = Mathf.Clamp(s.pitch, -s.maxPitch, s.maxPitch);
            }
            if (PhotonNetwork.IsMasterClient)
            {
                s.camTransform.localRotation = Quaternion.Euler(-s.pitch, s.yaw, 0f);
                if (s.playerOrientation != null)
                    s.playerOrientation.localRotation = Quaternion.Euler(0f, s.yaw, 0f);
            }
            return false;
        }
    }

    /// <summary>Extra flashlights we've added, one per player beyond the first "other player".</summary>
    internal sealed class ExtraLookLights : MonoBehaviour
    {
        internal readonly List<GameObject> lights = new List<GameObject>(8);
        internal readonly List<int> tintedActor = new List<int>(8);
        internal bool lightsOff;
    }

    /// <summary>The game makes one flashlight for "the" other player. Add one for each extra player.</summary>
    [HarmonyPatch(typeof(Player_LookToMousePoint), "Update")]
    static class FlashlightPerPlayer
    {
        static Player_LookToMousePoint s_last;
        static ExtraLookLights s_lastExtra;

        static void Postfix(Player_LookToMousePoint __instance)
        {
            var s = __instance;
            var primary = s.otherPlayer_lookLight;
            if (primary == null) return;
            var list = Cursors.Others;

            ExtraLookLights extra;
            if (ReferenceEquals(s, s_last) && s_lastExtra != null) extra = s_lastExtra;
            else { extra = s.GetComponent<ExtraLookLights>(); s_last = s; s_lastExtra = extra; }
            if (extra == null)
            {
                extra = s.gameObject.AddComponent<ExtraLookLights>();
                s_lastExtra = extra;
                if (Plugin.ColourCursors.Value && list.Count > 0 && s.otherPlayer_cursorMesh != null)
                    Cursors.Tint(s.otherPlayer_cursorMesh, Cursors.ColourFor(Cursors.Actor(list[0])));
            }

            int needed = Math.Max(0, list.Count - 1);
            while (extra.lights.Count < needed)
            {
                var clone = UnityEngine.Object.Instantiate(primary, primary.transform.parent, false);
                clone.transform.localPosition = primary.transform.localPosition;
                extra.lights.Add(clone);
                extra.tintedActor.Add(-1);
            }
            while (extra.lights.Count > needed)
            {
                int last = extra.lights.Count - 1;
                if (extra.lights[last] != null) UnityEngine.Object.Destroy(extra.lights[last]);
                extra.lights.RemoveAt(last);
                extra.tintedActor.RemoveAt(last);
            }

            for (int i = 0; i < extra.lights.Count; i++)
            {
                var go = extra.lights[i];
                var c = list[i + 1];
                if (go == null || c == null) continue;
                if (go.activeSelf == extra.lightsOff) go.SetActive(!extra.lightsOff);
                go.transform.localRotation = c.synced_lightRot;

                int actor = Cursors.Actor(c);
                if (Plugin.ColourCursors.Value && extra.tintedActor[i] != actor)   // only when it changes
                {
                    extra.tintedActor[i] = actor;
                    var mr = go.GetComponentInChildren<MeshRenderer>();
                    if (mr != null) Cursors.Tint(mr, Cursors.ColourFor(actor));
                }
            }
        }
    }

    /// <summary>When a scare scene turns the lights off, turn our extra flashlights off too.</summary>
    [HarmonyPatch(typeof(Cutaway_GeneralMethods), "TurnOffLights")]
    static class ExtraLightsOff
    {
        static void Postfix(Cutaway_GeneralMethods __instance) => Set(__instance, true);

        internal static void Set(Cutaway_GeneralMethods m, bool off)
        {
            var look = m.lookingScript;
            if (look == null) return;
            var extra = look.GetComponent<ExtraLookLights>();
            if (extra == null) return;
            extra.lightsOff = off;
            for (int i = 0; i < extra.lights.Count; i++)
                if (extra.lights[i] != null) extra.lights[i].SetActive(!off);
        }
    }

    [HarmonyPatch(typeof(Cutaway_GeneralMethods), "TurnOnLights")]
    static class ExtraLightsOn
    {
        static void Postfix(Cutaway_GeneralMethods __instance) => ExtraLightsOff.Set(__instance, false);
    }
}
