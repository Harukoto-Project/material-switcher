using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Harukoto.MaterialPreviewer
{
    internal sealed class MaterialPreviewerWindow : EditorWindow
    {
        private const string MenuPath = "Harukoto Project/Material Switcher";

        [SerializeField] private GameObject target;
        [SerializeField] private DefaultAsset folder;

        private Renderer[] renderers = Array.Empty<Renderer>();
        private (Renderer Renderer, MaterialAssignments.Usage[] Materials)[] groups =
            Array.Empty<(Renderer, MaterialAssignments.Usage[])>();
        private Renderer[] scopeRenderers = Array.Empty<Renderer>();
        private readonly HashSet<Renderer> checkedRenderers = new HashSet<Renderer>();
        private bool showRendererScope;
        private Replacement picker;
        private Replacement previousReplacement;
        private Material[] candidates = Array.Empty<Material>();
        private GUIContent[] candidateLabels = Array.Empty<GUIContent>();
        private bool refreshRenderers = true;
        private bool refreshCandidates = true;
        private Vector2 scrollPosition;
        private int language;

        [MenuItem(MenuPath)]
        private static void Open()
        {
            var window = GetWindow<MaterialPreviewerWindow>("Material Switcher");
            window.minSize = new Vector2(315, 230);
            if (!window.target)
                window.SetTarget(Selection.activeGameObject);
        }

        private void OnEnable()
        {
            language = MaterialSwitcherText.Language;
            Undo.undoRedoPerformed += OnUndoRedo;
        }
        private void OnDisable() => Undo.undoRedoPerformed -= OnUndoRedo;

        private void OnUndoRedo()
        {
            previousReplacement = null;
            Repaint();
        }

        private void OnHierarchyChange()
        {
            refreshRenderers = true;
            Repaint();
        }

        private void OnProjectChange()
        {
            refreshCandidates = true;
            Repaint();
        }

        private void OnSelectionChange() => Repaint();
        private void OnFocus() => Repaint();

        private void OnGUI()
        {
            if (HandleMaterialPicker())
                return;
            using var scroll = new EditorGUILayout.ScrollViewScope(scrollPosition);
            scrollPosition = scroll.scrollPosition;

            int nextLanguage = EditorGUILayout.Popup("Language", language, MaterialSwitcherText.Languages);
            if (nextLanguage != language)
            {
                language = nextLanguage;
                MaterialSwitcherText.Language = language;
            }

            DrawInputs();
            if (refreshRenderers)
                LoadRenderers();
            if (refreshCandidates)
                LoadCandidates();

            if (!target)
            {
                EditorGUILayout.HelpBox(T(Message.SelectTarget), MessageType.Info);
                return;
            }

            if (renderers.Length == 0)
            {
                EditorGUILayout.HelpBox(T(Message.NoRenderers), MessageType.Info);
                return;
            }

            if (Event.current.type == EventType.Layout)
            {
                groups = MaterialAssignments.CollectRows(renderers);
                var available = groups.SelectMany(group => group.Materials)
                    .SelectMany(usage => usage.Slots)
                    .Select(slot => slot.Renderer)
                    .ToHashSet();
                scopeRenderers = renderers.Where(available.Contains).ToArray();
                if (checkedRenderers.RemoveWhere(renderer => !available.Contains(renderer)) > 0)
                    previousReplacement = null;
            }
            if (groups.Length == 0)
            {
                EditorGUILayout.HelpBox(T(Message.NoSlots), MessageType.Info);
                return;
            }

            DrawGroups();
        }

        private void DrawInputs()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                var nextTarget = (GameObject)EditorGUILayout.ObjectField(T(Message.Target), target, typeof(GameObject), true);
                if (nextTarget != target && (!nextTarget || IsSceneObject(nextTarget)))
                    SetTarget(nextTarget);

                var selection = Selection.activeGameObject;
                using (new EditorGUI.DisabledScope(!IsSceneObject(selection) || selection == target))
                {
                    if (GUILayout.Button(T(Message.UseSelection), GUILayout.ExpandWidth(false)))
                        SetTarget(selection);
                }
            }

            var nextFolder = (DefaultAsset)EditorGUILayout.ObjectField(T(Message.Folder), folder, typeof(DefaultAsset), false);
            if (nextFolder != folder && (!nextFolder || AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(nextFolder))))
            {
                folder = nextFolder;
                refreshCandidates = true;
            }
            EditorGUILayout.Space();
        }

        private void SetTarget(GameObject value)
        {
            target = IsSceneObject(value) ? value : null;
            checkedRenderers.Clear();
            picker = null;
            previousReplacement = null;
            refreshRenderers = true;
        }

        private static bool IsSceneObject(GameObject value) => value && !EditorUtility.IsPersistent(value);

        private void LoadRenderers()
        {
            refreshRenderers = false;
            renderers = target
                ? target.GetComponentsInChildren<Renderer>(true)
                    .Where(item => item is MeshRenderer || item is SkinnedMeshRenderer)
                    .ToArray()
                : Array.Empty<Renderer>();
        }

        private void LoadCandidates()
        {
            refreshCandidates = false;
            candidates = Array.Empty<Material>();
            candidateLabels = Array.Empty<GUIContent>();

            string folderPath = AssetDatabase.GetAssetPath(folder);
            if (!AssetDatabase.IsValidFolder(folderPath))
                return;

            string[] paths = AssetDatabase.FindAssets("t:Material", new[] { folderPath })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => string.Equals(Path.GetExtension(path), ".mat", StringComparison.OrdinalIgnoreCase))
                .OrderBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase)
                .ThenBy(path => path, StringComparer.Ordinal)
                .ToArray();

            candidates = paths.Select(AssetDatabase.LoadAssetAtPath<Material>).Where(material => material).ToArray();
            candidateLabels = candidates.Select(material =>
            {
                string path = AssetDatabase.GetAssetPath(material);
                string relativePath = path.Substring(folderPath.Length + 1);
                return new GUIContent(relativePath.Substring(0, relativePath.Length - ".mat".Length).Replace("/", " › "), path);
            }).ToArray();
        }

        private void DrawGroups()
        {
            bool hasCandidates = candidates.Length > 0;
            if (!hasCandidates)
                EditorGUILayout.HelpBox(T(folder ? Message.EmptyFolder : Message.ChooseFolder), MessageType.Info);

            DrawGroupToolbar();
            float availableWidth = Mathf.Max(128, position.width - 56);
            float minimumWidth = hasCandidates ? 170 : 128;
            int columns = Mathf.Max(1, Mathf.FloorToInt((availableWidth + 4) / (minimumWidth + 4)));
            float cellWidth = Mathf.Min(210, (availableWidth - 4 * (columns - 1)) / columns);
            foreach (var group in groups)
            {
                using var row = new EditorGUILayout.HorizontalScope(EditorStyles.helpBox);
                Renderer renderer = group.Renderer;
                Rect checkbox = GUILayoutUtility.GetRect(16, EditorGUIUtility.singleLineHeight, GUILayout.Width(16));
                SetRendererChecked(renderer, EditorGUI.Toggle(checkbox, checkedRenderers.Contains(renderer)));
                if (Event.current.type == EventType.Repaint)
                    GUI.Label(checkbox, new GUIContent(string.Empty, RendererPath(renderer)), GUIStyle.none);

                using var cells = new EditorGUILayout.VerticalScope();
                using var disabled = new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode);
                for (int start = 0; start < group.Materials.Length; start += columns)
                {
                    using var line = new EditorGUILayout.HorizontalScope();
                    int end = Mathf.Min(start + columns, group.Materials.Length);
                    for (int index = start; index < end; index++)
                    {
                        Rect cell = GUILayoutUtility.GetRect(cellWidth, EditorGUIUtility.singleLineHeight, GUILayout.Width(cellWidth));
                        MaterialAssignments.Usage usage = group.Materials[index];
                        using var outOfScope = new EditorGUI.DisabledScope(checkedRenderers.Count > 0 &&
                            !usage.Slots.Any(slot => checkedRenderers.Contains(slot.Renderer)));
                        if (usage.Slots.Length > 1)
                        {
                            cell.width -= 27;
                            GUI.Label(new Rect(cell.xMax + 2, cell.y, 25, cell.height), $"×{usage.Slots.Length}", EditorStyles.miniLabel);
                        }
                        if (hasCandidates)
                            cell = DrawSwitcher(cell, usage);
                        DrawReplacement(cell, usage);
                    }
                    GUILayout.FlexibleSpace();
                }
            }
        }

        private void DrawGroupToolbar()
        {
            string scopeLabel = T(Message.RendererScope);
            if (checkedRenderers.Count > 0)
                scopeLabel += $" ({checkedRenderers.Count} / {scopeRenderers.Length})";
            bool nextScope = EditorGUILayout.Foldout(showRendererScope, scopeLabel, true);
            if (nextScope != showRendererScope)
            {
                showRendererScope = nextScope;
                GUIUtility.ExitGUI();
            }
            if (showRendererScope)
            {
                foreach (Renderer renderer in scopeRenderers)
                    SetRendererChecked(renderer, EditorGUILayout.ToggleLeft(RendererPath(renderer), checkedRenderers.Contains(renderer)));
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(checkedRenderers.Count == scopeRenderers.Length))
                {
                    if (GUILayout.Button(T(Message.SelectAll), EditorStyles.miniButtonLeft))
                    {
                        checkedRenderers.UnionWith(scopeRenderers);
                        previousReplacement = null;
                    }
                }
                if (GUILayout.Button(T(Message.InvertSelection), EditorStyles.miniButtonMid))
                {
                    checkedRenderers.SymmetricExceptWith(scopeRenderers);
                    previousReplacement = null;
                }
                if (GUILayout.Button(T(Message.Refresh), EditorStyles.miniButtonRight))
                {
                    refreshRenderers = true;
                    refreshCandidates = true;
                    previousReplacement = null;
                    Repaint();
                }
            }
            EditorGUILayout.LabelField(T(Message.Slots), EditorStyles.boldLabel);
        }

        private string RendererPath(Renderer renderer)
        {
            string path = AnimationUtility.CalculateTransformPath(renderer.transform, target.transform);
            return path.Length > 0 ? path : target.name;
        }

        private void SetRendererChecked(Renderer renderer, bool isChecked)
        {
            bool changed = isChecked ? checkedRenderers.Add(renderer) : checkedRenderers.Remove(renderer);
            if (changed)
                previousReplacement = null;
        }

        private void DrawReplacement(Rect field, MaterialAssignments.Usage usage)
        {
            var origin = usage.Slots[0];
            Material original = usage.Material;
            string controlName = $"MaterialReplacement-{origin.Renderer.GetInstanceID()}-{origin.Index}";
            Event evt = Event.current;
            bool clicked = evt.type == EventType.MouseDown && evt.button == 0 && field.Contains(evt.mousePosition);
            bool activated = evt.type == EventType.KeyDown && GUI.GetNameOfFocusedControl() == controlName &&
                (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter || evt.keyCode == KeyCode.Space);
            bool openPicker = GUI.enabled && (clicked || activated);
            if (openPicker)
                evt.Use();

            // Use the Inspector's object field appearance and drag-and-drop handling.
            GUI.SetNextControlName(controlName);
            var replacement = (Material)EditorGUI.ObjectField(field, original, typeof(Material), false);
            if (openPicker)
            {
                GUI.FocusControl(controlName);
                picker = GetReplacement(usage);
                EditorGUIUtility.ShowObjectPicker<Material>(original, false, string.Empty, GetInstanceID());
            }
            else if (GUI.enabled && replacement != original)
            {
                ApplyMaterial(GetReplacement(usage), replacement);
            }
        }

        private Rect DrawSwitcher(Rect cell, MaterialAssignments.Usage usage)
        {
            const float buttonWidth = 17;
            cell.width -= 3 * buttonWidth + 2;
            var button = new Rect(cell.xMax + 2, cell.y, buttonWidth, cell.height);
            int currentIndex = Array.IndexOf(candidates, usage.Material);
            if (GUI.Button(button, new GUIContent("←", T(Message.Previous)), EditorStyles.miniButtonLeft))
                ApplyMaterial(GetReplacement(usage, cycling: true),
                    candidates[currentIndex <= 0 ? candidates.Length - 1 : currentIndex - 1], cycling: true);

            button.x += buttonWidth;
            if (GUI.Button(button, new GUIContent("→", T(Message.Next)), EditorStyles.miniButtonMid))
                ApplyMaterial(GetReplacement(usage, cycling: true), candidates[(currentIndex + 1) % candidates.Length], cycling: true);

            button.x += buttonWidth;
            if (GUI.Button(button, new GUIContent("▾", T(Message.ChooseMaterial)), EditorStyles.miniButtonRight))
                ShowCandidates(button, GetReplacement(usage), currentIndex);
            return cell;
        }

        private void ShowCandidates(Rect button, Replacement edit, int currentIndex)
        {
            var menu = new GenericMenu();
            GameObject currentTarget = target;
            for (int index = 0; index < candidates.Length; index++)
            {
                Material candidate = candidates[index];
                menu.AddItem(candidateLabels[index], currentIndex == index, () =>
                {
                    if (target == currentTarget && !EditorApplication.isPlayingOrWillChangePlaymode)
                        ApplyMaterial(edit, candidate);
                });
            }
            menu.DropDown(button);
        }

        private bool HandleMaterialPicker()
        {
            Event evt = Event.current;
            if (picker == null || evt.type != EventType.ExecuteCommand ||
                (evt.commandName != "ObjectSelectorClosed" && evt.commandName != "ObjectSelectorCanceled") ||
                EditorGUIUtility.GetObjectPickerControlID() != GetInstanceID())
                return false;

            Replacement edit = picker;
            picker = null;
            if (evt.commandName == "ObjectSelectorClosed" && !EditorApplication.isPlayingOrWillChangePlaymode)
                ApplyMaterial(edit, EditorGUIUtility.GetObjectPickerObject() as Material);
            evt.Use();
            return true;
        }

        private Replacement GetReplacement(MaterialAssignments.Usage usage, bool cycling = false)
        {
            if (cycling && previousReplacement != null && previousReplacement.Original == usage.Material &&
                usage.Slots.Contains(previousReplacement.Slots[0]))
                return previousReplacement;

            var slots = checkedRenderers.Count == 0
                ? usage.Slots
                : usage.Slots.Where(slot => checkedRenderers.Contains(slot.Renderer)).ToArray();
            return new Replacement(usage.Material, slots);
        }

        private void ApplyMaterial(Replacement edit, Material material, bool cycling = false)
        {
            var changed = MaterialAssignments.Replace(edit.Slots, edit.Original, material);
            if (changed.Length == 0)
                return;

            // Repeated cycling from the same field should keep the original set of slots.
            previousReplacement = cycling ? new Replacement(material, changed) : null;
            Repaint();
        }

        private string T(Message message) => MaterialSwitcherText.Get(language, message);

        private sealed class Replacement
        {
            internal readonly Material Original;
            internal readonly (Renderer Renderer, int Index)[] Slots;

            internal Replacement(Material original, (Renderer Renderer, int Index)[] slots)
            {
                Original = original;
                Slots = slots;
            }
        }
    }
}
