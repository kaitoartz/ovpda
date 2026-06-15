#if UNITY_EDITOR
namespace Verpha.PicEaseMini
{
    internal static class PicEaseMini_Constants
    {
        #region Properties
        #region Asset
        public const string AssetName = "PicEase Mini";
        public const string CurrentVersion = "1.5.0";
        #endregion

        #region Menu
        public const string MenuLocation = "Tools/" + AssetName;
        public const int MenuPriority = 0;
        #endregion

        #region Folders
        public const string EditorFolderName = "Editor";
        public const string DocumentationFolderName = "Documentation";
        public const string SavedDataFolderName = "Saved Data";
        public const string ShaderFolderName = "Shaders";
        #endregion

        #region Files
        public const string ImageComputeShader = "PicEaseMini_Image.compute";
        public const string PatchNotesTextFileName = "PicEase Mini Patch Notes.txt";
        public const string SettingsTextFileName = "PicEaseMini_SavedData_Settings.json";
        public const string CustomFilterTextFileName = "PicEase_SavedData_CustomFilters.json";
        #endregion

        #region Format
        public const string DateFormat = "yyyy-MM-dd_hh-mm_tt";
        #endregion
        #endregion
    }
}
#endif