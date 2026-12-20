using System.Collections.Generic;
using System.Linq;

namespace Xiomi403.FolderSetup
{
    /// <summary>
    /// 初期設定で作成するフォルダ一覧（作成先ルートからの相対パス）。
    /// Default folders, relative to the destination root.
    /// </summary>
    internal static class DefaultFolders
    {
        public static readonly IReadOnlyList<string> Paths = new[]
        {
            "Animations",
            "Audio",
            "Audio/BGM",
            "Audio/SE",
            "Audio/Voice",
            "Data",
            "Fonts",
            "Input",
            "Materials",
            "Models",
            "Prefabs",
            "Scenes",
            "Scenes/PersonalScene",
            "Scripts",
            "Scripts/Audio",
            "Scripts/Camera",
            "Scripts/Core",
            "Scripts/Debug",
            "Scripts/Editor",
            "Scripts/Enum",
            "Scripts/Input",
            "Scripts/SaveLoad",
            "Scripts/Scene",
            "Scripts/State",
            "Scripts/UI",
            "Scripts/Utility",
            "Shaders",
            "Textures",
            "UI",
        };

        static IReadOnlyList<string> topLevel;

        /// <summary>一覧の最上位フォルダ名（重複なし）。 Distinct top-level folder names.</summary>
        public static IReadOnlyList<string> TopLevel =>
            topLevel ??= Paths.Select(p => p.Split('/')[0]).Distinct().ToArray();
    }
}
