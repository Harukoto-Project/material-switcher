using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Harukoto.MaterialPreviewer
{
    internal static class MaterialAssignments
    {
        internal static (Renderer Renderer, int Index)[] FindSlots(IEnumerable<Renderer> renderers, Material material)
        {
            return renderers.Where(renderer => renderer)
                .SelectMany(renderer => renderer.sharedMaterials.Select((current, index) => (current, index))
                    .Where(entry => entry.current == material)
                    .Select(entry => (Renderer: renderer, Index: entry.index)))
                .ToArray();
        }

        internal static (Renderer Renderer, int Index)[] Replace(
            IEnumerable<(Renderer Renderer, int Index)> slots, Material original, Material replacement)
        {
            if (original == replacement)
                return Array.Empty<(Renderer, int)>();

            var changes = new List<(Renderer Renderer, Material[] Materials)>();
            var updatedSlots = new List<(Renderer, int)>();
            foreach (var group in slots.Where(slot => slot.Renderer).GroupBy(slot => slot.Renderer))
            {
                Material[] materials = group.Key.sharedMaterials;
                var matchingSlots = group.Where(slot => slot.Index >= 0 && slot.Index < materials.Length && materials[slot.Index] == original)
                    .Select(slot => slot.Index).ToArray();
                if (matchingSlots.Length == 0)
                    continue;

                foreach (int index in matchingSlots)
                {
                    materials[index] = replacement;
                    updatedSlots.Add((group.Key, index));
                }
                changes.Add((group.Key, materials));
            }

            if (changes.Count == 0)
                return Array.Empty<(Renderer, int)>();

            Undo.RecordObjects(changes.Select(change => change.Renderer).ToArray(), "Switch Material");
            foreach (var change in changes)
            {
                change.Renderer.sharedMaterials = change.Materials;
                PrefabUtility.RecordPrefabInstancePropertyModifications(change.Renderer);
            }
            SceneView.RepaintAll();
            return updatedSlots.ToArray();
        }
    }
}
