using System;
using System.Collections.Generic;
using UnityEngine;

namespace EggsteinMorePlayers
{
    /// <summary>
    /// Every other player's cursor. The game only remembers one ("otherPlayersMPCursor"),
    /// which is why players 3+ break things. Kept sorted by Photon actor number so every
    /// client agrees on the order and the colours.
    /// </summary>
    internal static class Cursors
    {
        internal static readonly List<Photon_MultiplayerCursor> Others = new List<Photon_MultiplayerCursor>(16);

        static readonly MaterialPropertyBlock s_mpb = new MaterialPropertyBlock();
        static readonly int s_BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int s_Color = Shader.PropertyToID("_Color");

        // Easy to tell apart on a dark table. Index = (actor number - 1) % length, so the host is always yellow.
        static readonly Color[] Palette =
        {
            new Color(1.00f, 0.85f, 0.25f), // yellow (host)
            new Color(0.30f, 0.75f, 1.00f), // blue
            new Color(1.00f, 0.40f, 0.40f), // red
            new Color(0.45f, 1.00f, 0.45f), // green
            new Color(0.85f, 0.50f, 1.00f), // purple
            new Color(1.00f, 0.60f, 0.20f), // orange
            new Color(0.40f, 1.00f, 0.90f), // teal
            new Color(1.00f, 0.55f, 0.85f), // pink
        };

        internal static Color ColourFor(int actor) => Palette[(Math.Max(actor, 1) - 1) % Palette.Length];

        internal static int Actor(Photon_MultiplayerCursor c) =>
            (c != null && c.view != null) ? c.view.OwnerActorNr : 0;

        internal static void Register(Photon_MultiplayerCursor c)
        {
            Prune();
            if (!Others.Contains(c)) Others.Add(c);
            Others.Sort((a, b) => Actor(a).CompareTo(Actor(b)));
            RefreshPrimary();
            if (Plugin.ColourCursors.Value) Tint(c.mpMeshVisuals, ColourFor(Actor(c)));
        }

        internal static void Unregister(Photon_MultiplayerCursor c)
        {
            Others.Remove(c);
            Prune();
            RefreshPrimary();
        }

        static void Prune()
        {
            for (int i = Others.Count - 1; i >= 0; i--)
                if (Others[i] == null) Others.RemoveAt(i);
        }

        /// <summary>
        /// Keep the game's single "other player" slot pointing at a live cursor, so the code that
        /// only reads its timing (oxygen mask, contract drawing) and its null checks keep working.
        /// </summary>
        internal static void RefreshPrimary()
        {
            if (Others.Count > 0) Photon_MultiplayerCursor.otherPlayersMPCursor = Others[0];
        }

        internal static Photon_MultiplayerCursor ByActor(int actor)
        {
            for (int i = 0; i < Others.Count; i++)
            {
                var c = Others[i];
                if (c != null && Actor(c) == actor) return c;
            }
            return null;
        }

        internal static void Tint(Renderer[] rs, Color col)
        {
            if (rs == null) return;
            for (int i = 0; i < rs.Length; i++) Tint(rs[i], col);
        }

        internal static void Tint(Renderer r, Color col)
        {
            if (r == null) return;
            r.GetPropertyBlock(s_mpb);
            s_mpb.SetColor(s_BaseColor, col);
            s_mpb.SetColor(s_Color, col);
            r.SetPropertyBlock(s_mpb);
        }
    }

    /// <summary>Removes a cursor from the list when Photon destroys it (player left, scene changed).</summary>
    internal sealed class CursorTracker : MonoBehaviour
    {
        internal Photon_MultiplayerCursor cursor;
        void OnDestroy() => Cursors.Unregister(cursor);
    }
}
