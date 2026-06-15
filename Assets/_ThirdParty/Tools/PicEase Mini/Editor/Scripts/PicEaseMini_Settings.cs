#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Verpha.PicEaseMini
{
    internal static class PicEaseMini_Settings
    {
        #region Properties
        [System.Serializable]
        private class Settings
        {
            public FilterMode imageEditorDefaultTextureFilterMode = FilterMode.Bilinear;
            public int imageEditorDefaultTextureAnisoLevel = 1;
            public PicEaseMini_Converter.ExportImageFormat imageEditorExportImageFormat = PicEaseMini_Converter.ExportImageFormat.OriginalImage;
            public PicEaseMini_Converter.ImageFormat imageEditorDefaultExportImageFormat = PicEaseMini_Converter.ImageFormat.PNG;
            public bool imageEditorSameExportPath = true;
            public string imageEditorDefaultExportDirectory = "";
            public PicEaseMini_Enums.BehaviourMode imageEditorBehaviourMode = PicEaseMini_Enums.BehaviourMode.Unsynced;
            public PicEaseMini_Enums.ThreadGroupSize imageEditorThreadGroupSize = PicEaseMini_Enums.ThreadGroupSize.SixteenBySixteen;
            public PicEaseMini_Enums.PrecisionMode imageEditorPrecisionMode = PicEaseMini_Enums.PrecisionMode.Full;
            public bool imageEditorEnableImageInfoDisplay = true;
            public int imageEditorInfoLabelFontSize = 12;
            public Color imageEditorInfoLabelFontColor = Color.white;
            public Color imageEditorInfoBackgroundColor = new(0f, 0f, 0f, 0.5f);
            public bool imageEditorEnableDebugLogForExportedFiles = true;
            public int sceneScreenshotDefaultImageWidth = 1920;
            public int sceneScreenshotDefaultImageHeight = 1080;
            public PicEaseMini_Converter.ImageFormat sceneScreenshotDefaultExportImageFormat = PicEaseMini_Converter.ImageFormat.PNG;
            public string sceneScreenshotDefaultExportDirectory = "";
        }
        private static Settings settings = new();
        #endregion

        #region Initialization
        public static void Initialize()
        {
            LoadSettings();
            PicEaseMini_Operations.EnsureComputeShaderProperties(PicEaseMini_Constants.ImageComputeShader, ImageEditorPrecisionMode, ImageEditorThreadGroupSize);
        }
        #endregion

        #region Accessors
        #region Image Editor
        public static FilterMode ImageEditorDefaultImportTextureFilterMode
        {
            get => settings.imageEditorDefaultTextureFilterMode;
            set
            {
                if (settings.imageEditorDefaultTextureFilterMode != value)
                {
                    settings.imageEditorDefaultTextureFilterMode = value;
                }
            }
        }

        public static int ImageEditorDefaultImportTextureAnisoLevel
        {
            get => settings.imageEditorDefaultTextureAnisoLevel;
            set
            {
                int clampedValue = Mathf.Clamp(value, 0, 16);
                if (settings.imageEditorDefaultTextureAnisoLevel != clampedValue)
                {
                    settings.imageEditorDefaultTextureAnisoLevel = clampedValue;
                }
            }
        }

        public static PicEaseMini_Converter.ExportImageFormat ImageEditorExportImageFormat
        {
            get => settings.imageEditorExportImageFormat;
            set
            {
                if (settings.imageEditorExportImageFormat != value)
                {
                    settings.imageEditorExportImageFormat = value;
                }
            }
        }

        public static PicEaseMini_Converter.ImageFormat ImageEditorDefaultExportImageFormat
        {
            get => settings.imageEditorDefaultExportImageFormat;
            set
            {
                if (settings.imageEditorDefaultExportImageFormat != value)
                {
                    settings.imageEditorDefaultExportImageFormat = value;
                }
            }
        }

        public static bool ImageEditorSameExportPath
        {
            get => settings.imageEditorSameExportPath;
            set
            {
                if (settings.imageEditorSameExportPath != value)
                {
                    settings.imageEditorSameExportPath = value;
                }
            }
        }

        public static string ImageEditorDefaultExportDirectory
        {
            get => settings.imageEditorDefaultExportDirectory;
            set
            {
                if (settings.imageEditorDefaultExportDirectory != value)
                {
                    settings.imageEditorDefaultExportDirectory = value;
                }
            }
        }

        public static PicEaseMini_Enums.BehaviourMode ImageEditorBehaviourMode
        {
            get => settings.imageEditorBehaviourMode;
            set
            {
                if (settings.imageEditorBehaviourMode != value)
                {
                    settings.imageEditorBehaviourMode = value;
                }
            }
        }

        public static PicEaseMini_Enums.ThreadGroupSize ImageEditorThreadGroupSize
        {
            get => settings.imageEditorThreadGroupSize;
            set
            {
                if (settings.imageEditorThreadGroupSize != value)
                {
                    settings.imageEditorThreadGroupSize = value;
                }
            }
        }

        public static PicEaseMini_Enums.PrecisionMode ImageEditorPrecisionMode
        {
            get => settings.imageEditorPrecisionMode;
            set
            {
                if (settings.imageEditorPrecisionMode != value)
                {
                    settings.imageEditorPrecisionMode = value;
                }
            }
        }

        public static bool ImageEditorEnableImageInfoDisplay
        {
            get => settings.imageEditorEnableImageInfoDisplay;
            set
            {
                if (settings.imageEditorEnableImageInfoDisplay != value)
                {
                    settings.imageEditorEnableImageInfoDisplay = value;
                }
            }
        }

        public static int ImageEditorInfoLabelFontSize
        {
            get => settings.imageEditorInfoLabelFontSize;
            set
            {
                int clampedValue = Mathf.Clamp(value, 7, 21);
                if (settings.imageEditorInfoLabelFontSize != clampedValue)
                {
                    settings.imageEditorInfoLabelFontSize = clampedValue;
                    PicEaseMini_GUI.RefreshImageEditorInfoLabelStyle();
                }
            }
        }

        public static Color ImageEditorInfoLabelFontColor
        {
            get => settings.imageEditorInfoLabelFontColor;
            set
            {
                if (settings.imageEditorInfoLabelFontColor != value)
                {
                    settings.imageEditorInfoLabelFontColor = value;
                    PicEaseMini_GUI.RefreshImageEditorInfoLabelStyle();
                }
            }
        }

        public static Color ImageEditorInfoBackgroundColor
        {
            get => settings.imageEditorInfoBackgroundColor;
            set
            {
                if (settings.imageEditorInfoBackgroundColor != value)
                {
                    settings.imageEditorInfoBackgroundColor = value;
                    PicEaseMini_GUI.RefreshImageEditorInfoLabelStyle();
                }
            }
        }

        public static bool ImageEditorEnableDebugLogForExportedFiles
        {
            get => settings.imageEditorEnableDebugLogForExportedFiles;
            set
            {
                if (settings.imageEditorEnableDebugLogForExportedFiles != value)
                {
                    settings.imageEditorEnableDebugLogForExportedFiles = value;
                }
            }
        }
        #endregion

        #region Scene Screenshot
        public static int SceneScreenshotDefaultImageWidth
        {
            get => settings.sceneScreenshotDefaultImageWidth;
            set
            {
                if (settings.sceneScreenshotDefaultImageWidth != value)
                {
                    settings.sceneScreenshotDefaultImageWidth = value;
                }
            }
        }

        public static int SceneScreenshotDefaultImageHeight
        {
            get => settings.sceneScreenshotDefaultImageHeight;
            set
            {
                if (settings.sceneScreenshotDefaultImageHeight != value)
                {
                    settings.sceneScreenshotDefaultImageHeight = value;
                }
            }
        }

        public static PicEaseMini_Converter.ImageFormat SceneScreenshotDefaultExportImageFormat
        {
            get => settings.sceneScreenshotDefaultExportImageFormat;
            set
            {
                if (settings.sceneScreenshotDefaultExportImageFormat != value)
                {
                    settings.sceneScreenshotDefaultExportImageFormat = value;
                }
            }
        }

        public static string SceneScreenshotDefaultExportDirectory
        {
            get => settings.sceneScreenshotDefaultExportDirectory;
            set
            {
                if (settings.sceneScreenshotDefaultExportDirectory != value)
                {
                    settings.sceneScreenshotDefaultExportDirectory = value;
                }
            }
        }
        #endregion
        #endregion

        #region Save and Load
        public static void SaveSettings()
        {
            string dataFilePath = PicEaseMini_File.GetSavedDataFilePath(PicEaseMini_Constants.SettingsTextFileName);
            string json = JsonUtility.ToJson(settings, true);
            File.WriteAllText(dataFilePath, json);
            AssetDatabase.Refresh();
        }

        public static void LoadSettings()
        {
            string dataFilePath = PicEaseMini_File.GetSavedDataFilePath(PicEaseMini_Constants.SettingsTextFileName);
            if (File.Exists(dataFilePath))
            {
                string json = File.ReadAllText(dataFilePath);
                Settings loadedSettings = JsonUtility.FromJson<Settings>(json);
                settings = loadedSettings;
            }
            else
            {
                SetDefaultSettings();
            }
        }

        private static void SetDefaultSettings()
        {
            settings = new()
            {
                imageEditorDefaultTextureFilterMode = FilterMode.Bilinear,
                imageEditorDefaultTextureAnisoLevel = 1,
                imageEditorExportImageFormat = PicEaseMini_Converter.ExportImageFormat.OriginalImage,
                imageEditorDefaultExportImageFormat = PicEaseMini_Converter.ImageFormat.PNG,
                imageEditorSameExportPath = true,
                imageEditorDefaultExportDirectory = "",
                imageEditorBehaviourMode = PicEaseMini_Enums.BehaviourMode.Unsynced,
                imageEditorThreadGroupSize = PicEaseMini_Enums.ThreadGroupSize.SixteenBySixteen,
                imageEditorPrecisionMode = PicEaseMini_Enums.PrecisionMode.Full,
                imageEditorEnableImageInfoDisplay = true,
                imageEditorInfoLabelFontSize = 12,
                imageEditorInfoLabelFontColor = Color.white,
                imageEditorInfoBackgroundColor = new(0f, 0f, 0f, 0.5f),
                imageEditorEnableDebugLogForExportedFiles = true,
                sceneScreenshotDefaultImageWidth = 1920,
                sceneScreenshotDefaultImageHeight = 1080,
                sceneScreenshotDefaultExportImageFormat = PicEaseMini_Converter.ImageFormat.PNG,
                sceneScreenshotDefaultExportDirectory = ""
            };
        }
        #endregion
    }
}
#endif