// ReSharper disable ArrangeTrailingCommaInMultilineLists
namespace Content.Server.Entry
{
    public static class IgnoredComponents
    {
        public static string[] List => new[] {
            "ConstructionGhost",
            "IconSmooth",
            "InteractionOutline",
            "Marker",
            "GuidebookControlsTest",
            "GuideHelp",
            "Clickable",
            "Icon",
            "CableVisualizer",
            "MiningPipeVisualizer", // SS220: client-side slurry window animation.
            "ExamineIndicator", // SS220: local machine connection indicators.
            "SolutionItemStatus",
            "UIFragment",
            "PdaBorderColor",
            "InventorySlots",
            "LightFade",
            "HolidayRsiSwap",
            "OptionsVisualizer",
            "MultipartMachineGhost",
            "CEIconSmooth"
        };
    }
}
