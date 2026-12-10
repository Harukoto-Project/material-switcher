using UnityEditor;

namespace Harukoto.MaterialPreviewer
{
    internal enum Message
    {
        Target, UseSelection, Folder, SelectTarget, NoRenderers, NoSlots, Slots,
        ChooseFolder, EmptyFolder, Previous, Next, ChooseMaterial, SelectAll, InvertSelection, Refresh, RendererScope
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
                "マテリアル", "矢印で切り替えるには、Project内のマテリアルフォルダを指定してください。",
                "フォルダに .mat ファイルがありません。", "前のマテリアル", "次のマテリアル", "マテリアルを選択",
                "全選択", "反転", "更新", "Rendererを絞り込む"
            },
            {
                "Target", "Use Selection", "Material Folder",
                "Choose an avatar or hair object from the Hierarchy. You can also edit a prefab in Prefab Mode.",
                "The target has no Mesh Renderer or Skinned Mesh Renderer.", "This Renderer has no material slots.",
                "Materials", "Choose a material folder from the Project window to use the arrows.",
                "This folder has no .mat files.", "Previous material", "Next material", "Choose Material",
                "Select All", "Invert", "Refresh", "Filter Renderers"
            },
            {
                "대상", "선택 항목 사용", "머티리얼 폴더",
                "Hierarchy에서 아바타나 헤어 오브젝트를 지정하세요. 프리팹은 Prefab Mode에서도 편집할 수 있습니다.",
                "대상에 Mesh Renderer 또는 Skinned Mesh Renderer가 없습니다.", "이 Renderer에 머티리얼 슬롯이 없습니다.",
                "머티리얼", "화살표로 전환하려면 Project 창에서 머티리얼 폴더를 지정하세요.",
                "폴더에 .mat 파일이 없습니다.", "이전 머티리얼", "다음 머티리얼", "머티리얼 선택",
                "모두 선택", "반전", "새로 고침", "렌더러 필터링"
            },
            {
                "目标", "使用所选对象", "材质文件夹",
                "请从 Hierarchy 中指定虚拟形象或头发对象。也可在 Prefab Mode 中编辑预制件。",
                "目标没有 Mesh Renderer 或 Skinned Mesh Renderer。", "此渲染器没有材质槽位。",
                "材质", "要使用箭头切换，请在 Project 窗口中指定材质文件夹。",
                "文件夹中没有 .mat 文件。", "上一个材质", "下一个材质", "选择材质",
                "全选", "反选", "刷新", "筛选渲染器"
            },
            {
                "目標", "使用所選物件", "材質資料夾",
                "請從 Hierarchy 指定虛擬角色或頭髮物件。你也可以在 Prefab Mode 編輯預製物件。",
                "目標沒有 Mesh Renderer 或 Skinned Mesh Renderer。", "這個算繪器沒有材質插槽。",
                "材質", "若要使用箭頭切換，請在 Project 視窗指定材質資料夾。",
                "資料夾內沒有 .mat 檔案。", "上一個材質", "下一個材質", "選擇材質",
                "全選", "反轉選取", "重新整理", "篩選算繪器"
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
