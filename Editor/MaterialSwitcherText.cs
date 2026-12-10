using UnityEditor;

namespace Harukoto.MaterialPreviewer
{
    internal enum Message
    {
        Target, UseSelection, Folder, SelectTarget, NoRenderers, NoSlots, Slots,
        EmptySlot, ChooseFolder, EmptyFolder, SwitchGroup, CandidateCount, Previous, Next, ChooseMaterial, Replacement
    }

    internal static class MaterialSwitcherText
    {
        private const string Preference = "com.harukoto.material-switcher.language";

        internal static readonly string[] Languages = { "日本語", "English", "한국어", "简体中文", "繁體中文（台灣）" };

        // Each row follows Message order. Language names stay in their own language in the menu.
        private static readonly string[,] Text =
        {
            {
                "対象", "選択中を使用", "マテリアルフォルダ",
                "Hierarchyからアバターや髪のオブジェクトを指定してください。PrefabはPrefab Modeでも編集できます。",
                "対象にMesh RendererまたはSkinned Mesh Rendererがありません。", "このRendererにマテリアルスロットがありません。",
                "マテリアル", "未設定", "矢印で切り替えるには、Project内のマテリアルフォルダを指定してください。",
                "フォルダに .mat ファイルがありません。", "切り替え", "{0} 件の候補",
                "前のマテリアル", "次のマテリアル", "マテリアルを選択", "置き換え"
            },
            {
                "Target", "Use Selection", "Material Folder",
                "Choose an avatar or hair object from the Hierarchy. You can also edit a prefab in Prefab Mode.",
                "The target has no Mesh Renderer or Skinned Mesh Renderer.", "This Renderer has no material slots.",
                "Materials", "None", "Choose a material folder from the Project window to use the arrows.",
                "This folder has no .mat files.", "Switch Material", "{0} available",
                "Previous material", "Next material", "Choose Material", "Replacement"
            },
            {
                "대상", "선택 항목 사용", "머티리얼 폴더",
                "Hierarchy에서 아바타나 헤어 오브젝트를 지정하세요. 프리팹은 Prefab Mode에서도 편집할 수 있습니다.",
                "대상에 Mesh Renderer 또는 Skinned Mesh Renderer가 없습니다.", "이 Renderer에 머티리얼 슬롯이 없습니다.",
                "머티리얼", "없음", "화살표로 전환하려면 Project 창에서 머티리얼 폴더를 지정하세요.",
                "폴더에 .mat 파일이 없습니다.", "머티리얼 전환", "후보 {0}개",
                "이전 머티리얼", "다음 머티리얼", "머티리얼 선택", "교체"
            },
            {
                "目标", "使用所选对象", "材质文件夹",
                "请从 Hierarchy 中指定虚拟形象或头发对象。也可在 Prefab Mode 中编辑预制件。",
                "目标没有 Mesh Renderer 或 Skinned Mesh Renderer。", "此渲染器没有材质槽位。",
                "材质", "未设置", "要使用箭头切换，请在 Project 窗口中指定材质文件夹。",
                "文件夹中没有 .mat 文件。", "切换材质", "{0} 个候选材质",
                "上一个材质", "下一个材质", "选择材质", "替换"
            },
            {
                "目標", "使用所選物件", "材質資料夾",
                "請從 Hierarchy 指定虛擬角色或頭髮物件。你也可以在 Prefab Mode 編輯預製物件。",
                "目標沒有 Mesh Renderer 或 Skinned Mesh Renderer。", "這個算繪器沒有材質插槽。",
                "材質", "未設定", "若要使用箭頭切換，請在 Project 視窗指定材質資料夾。",
                "資料夾內沒有 .mat 檔案。", "切換材質", "{0} 個可選材質",
                "上一個材質", "下一個材質", "選擇材質", "替換"
            }
        };

        internal static int Language
        {
            get => UnityEngine.Mathf.Clamp(EditorPrefs.GetInt(Preference, 0), 0, Languages.Length - 1);
            set => EditorPrefs.SetInt(Preference, value);
        }

        internal static string Get(int language, Message message) => Text[language, (int)message];
    }
}
