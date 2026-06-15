#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Verpha.PicEaseMini
{
    internal class PicEaseMini_Window : EditorWindow
    {
        #region Properties
        #region Layout
        private enum CurrentTab { Home, Settings, ImageEditor, SceneScreenshot }
        private CurrentTab currentTab = CurrentTab.Home;
        private Vector2 scrollHeader;
        private const float editorWindowMinX = 640;
        private const float editorWindowMinY = 440;
        private const float primaryButtonHeight = 30f;
        private const float secondaryButtonHeight = 25f;

        #if UNITY_6000_0_OR_NEWER
        private const float headerLabelSize = 60f;
        #else
        private const float headerLabelSize = 12f;
        #endif
        #endregion

        #region Home
        private Vector2 scrollHome;
        private const float titleScale = 1.0f;
        private const float titlePercentage = 0.5f;
        private Vector2 scrollHomePatchNotes;
        private const float spacingHomeButtons = 10f;
        private string patchNotes = string.Empty;
        #endregion

        #region Settings
        private Vector2 scrollSettingsImageEditor;
        private Vector2 scrollSettingsSceneScreenshot;
        private const float labelWidthSettings = 190f;
        private FilterMode imageEditorDefaultTextureFilterMode;
        private int imageEditorDefaultTextureAnisoLevel;
        private PicEaseMini_Converter.ExportImageFormat imageEditorExportImageFormat;
        private PicEaseMini_Converter.ImageFormat imageEditorDefaultExportImageFormat;
        private bool imageEditorSameExportPath;
        private string imageEditorDefaultExportDirectory;
        PicEaseMini_Enums.BehaviourMode imageEditorBehaviourMode;
        PicEaseMini_Enums.ThreadGroupSize imageEditorThreadGroupSize;
        PicEaseMini_Enums.PrecisionMode imageEditorPrecisionMode;
        private bool imageEditorEnableImageInfoDisplay;
        private int imageEditorInfoLabelFontSize;
        private Color imageEditorInfoLabelFontColor;
        private Color imageEditorInfoBackgroundColor;
        private bool imageEditorEnableDebugLogForExportedFiles;
        private int sceneScreenshotDefaultImageWidth;
        private int sceneScreenshotDefaultImageHeight;
        private PicEaseMini_Converter.ImageFormat sceneScreenshotDefaultExportImageFormat;
        private string sceneScreenshotDefaultExportDirectory;
        #endregion

        #region Image Editor
        private enum ImageEditorCategory { Adjustments, Colorize, Filters }
        private ImageEditorCategory currentImageEditorCategory = ImageEditorCategory.Adjustments;
        private string cachedCategoryLabel;
        private Texture2D originalImage;
        private TextureImporterSettings originalImageImporterSettings;
        private int originalMaxTextureSize;
        private TextureImporterCompression originalTextureCompression;
        private ComputeShader imageComputeShader;
        private PicEaseMini_Image imageManager;
        private bool isComparing = false;
        private bool isComparingDoOnce = false;
        private string currentLoadedImageName = "Image";
        private string currentImagePath = string.Empty;
        private string currentImageFormat = "Unknown";
        private int currentImageWidth = 0;
        private int currentImageHeight = 0;
        private string currentImageDirectory = string.Empty;
        private PicEaseMini_Converter.ImageFormat imageEditorCurrentExportFormat;
        private const float imageInfoLabelPadding = 2f;
        internal const float ImageInfoLabelHeight = 30f;
        private const float adjustmentSliderDefaultValue = 0f;
        private const float adjustmentSliderMinValue = -100f;
        private const float adjustmentSliderMaxValue = 100f;
        private Vector2 scrollImageEditorAdjustments;
        private Vector2 scrollImageEditorColorize;
        private Vector2 scrollImageEditorFilters;

        #region Colorize
        private int autoDetectCount = 3;
        private Color colorizeSourceColor = Color.white;
        private Color colorizeTargetColor = Color.white;
        #endregion

        #region Filters
        private enum FilterViewState { Main, Group }
        private FilterViewState filterViewState = FilterViewState.Main;
        private string selectedFilterGroup = null;
        private string filterNameInput = "";
        #endregion
        #endregion

        #region Scene Screenshot
        private const float labelWidthSceneScreenshot = 90f;
        private Camera[] availableCameras;
        private string[] cameraNames;
        private int selectedCameraIndex = 0;
        private Texture2D sceneScreenshot;
        private Texture2D exportScreenshot;
        private int sceneScreenshotCurrentImageWidth;
        private int sceneScreenshotCurrentImageHeight;
        private bool hdrExport = false;
        private PicEaseMini_Converter.ImageFormat sceneScreenshotCurrentExportFormat;
        #endregion
        #endregion

        [MenuItem(PicEaseMini_Constants.MenuLocation, false, PicEaseMini_Constants.MenuPriority)]
        private static void OpenWindow()
        {
            PicEaseMini_Window editorWindow = GetWindow<PicEaseMini_Window>(PicEaseMini_Constants.AssetName);
            editorWindow.minSize = new(editorWindowMinX, editorWindowMinY);
        }

        #region Initialization
        private void OnEnable()
        {
            InitializeHome();
            InitializeSettings();
            InitializeImageEditor();
            InitializeSceneScreenshot();
        }

        private void InitializeHome()
        {
            if (!PicEaseMini_Session.instance.IsPatchNotesLoaded)
            {
                patchNotes = PicEaseMini_File.GetPatchNotesData();
                PicEaseMini_Session.instance.PatchNotesContent = patchNotes;
                PicEaseMini_Session.instance.IsPatchNotesLoaded = true;
            }
            else
            {
                patchNotes = PicEaseMini_Session.instance.PatchNotesContent;
            }
        }

        private void InitializeSettings()
        {
            PicEaseMini_Settings.LoadSettings();
            imageEditorDefaultTextureFilterMode = PicEaseMini_Settings.ImageEditorDefaultImportTextureFilterMode;
            imageEditorDefaultTextureAnisoLevel = PicEaseMini_Settings.ImageEditorDefaultImportTextureAnisoLevel;
            imageEditorExportImageFormat = PicEaseMini_Settings.ImageEditorExportImageFormat;
            imageEditorDefaultExportImageFormat = PicEaseMini_Settings.ImageEditorDefaultExportImageFormat;
            imageEditorSameExportPath = PicEaseMini_Settings.ImageEditorSameExportPath;
            imageEditorDefaultExportDirectory = PicEaseMini_Settings.ImageEditorDefaultExportDirectory;
            imageEditorBehaviourMode = PicEaseMini_Settings.ImageEditorBehaviourMode;
            imageEditorThreadGroupSize = PicEaseMini_Settings.ImageEditorThreadGroupSize;
            imageEditorPrecisionMode = PicEaseMini_Settings.ImageEditorPrecisionMode;
            imageEditorEnableImageInfoDisplay = PicEaseMini_Settings.ImageEditorEnableImageInfoDisplay;
            imageEditorInfoLabelFontSize = PicEaseMini_Settings.ImageEditorInfoLabelFontSize;
            imageEditorInfoLabelFontColor = PicEaseMini_Settings.ImageEditorInfoLabelFontColor;
            imageEditorInfoBackgroundColor = PicEaseMini_Settings.ImageEditorInfoBackgroundColor;
            imageEditorEnableDebugLogForExportedFiles = PicEaseMini_Settings.ImageEditorEnableDebugLogForExportedFiles;
            sceneScreenshotDefaultImageWidth = PicEaseMini_Settings.SceneScreenshotDefaultImageWidth;
            sceneScreenshotDefaultImageHeight = PicEaseMini_Settings.SceneScreenshotDefaultImageHeight;
            sceneScreenshotDefaultExportImageFormat = PicEaseMini_Settings.SceneScreenshotDefaultExportImageFormat;
            sceneScreenshotDefaultExportDirectory = PicEaseMini_Settings.SceneScreenshotDefaultExportDirectory;
        }

        private void InitializeImageEditor()
        {
            if (PicEaseMini_Session.instance.ComputeShaderImage == null)
            {
                string shaderPath = PicEaseMini_File.GetShaderFilePath(PicEaseMini_Constants.ImageComputeShader);
                imageComputeShader = AssetDatabase.LoadAssetAtPath<ComputeShader>(shaderPath);
                PicEaseMini_Session.instance.ComputeShaderImage = imageComputeShader;
                PicEaseMini_Session.instance.IsComputeShaderImageProcessingLoaded = true;
            }
            else
            {
                imageComputeShader = PicEaseMini_Session.instance.ComputeShaderImage;
            }

            if (imageManager != null)
            {
                imageManager.ResetImageEffects();
            }

            UpdateImageEditorInitializedFields();
            PicEaseMini_Filters.Initialize();
        }

        private void InitializeSceneScreenshot()
        {
            UpdateSceneScreenshotInitializedFields();
        }
        #endregion

        private void OnGUI()
        {
            EditorGUILayout.BeginVertical(PicEaseMini_GUI.WindowBackgroundPanel);

            #region Header
            if (currentTab != CurrentTab.Home)
            {
                DrawHeader();
            }
            #endregion

            switch (currentTab)
            {
                case CurrentTab.Home:
                    DrawHomeTab();
                    break;
                case CurrentTab.Settings:
                    DrawSettingsTab();
                    break;
                case CurrentTab.ImageEditor:
                    DrawImageEditorTab();
                    break;
                case CurrentTab.SceneScreenshot:
                    DrawSceneScreenshotTab();
                    break;
            }

            EditorGUILayout.EndVertical();
        }

        #region Methods
        #region Home
        private void DrawHomeTab()
        {
            scrollHome = EditorGUILayout.BeginScrollView(scrollHome, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            EditorGUILayout.BeginVertical(PicEaseMini_GUI.HomePanelStyle);

            GUILayout.FlexibleSpace();
            DrawAssetTitle();
            DrawMenuButtons();
            GUILayout.FlexibleSpace();

            EditorGUILayout.BeginHorizontal();
            PicEaseMini_GUI.DrawPatchNotesButton(patchNotes);
            GUILayout.FlexibleSpace();
            EditorGUILayout.BeginVertical();
            GUILayout.Space(5);
            if (GUILayout.Button("Get PicEase Full Edition", PicEaseMini_GUI.LinkLabelStyle))
            {
                Application.OpenURL("https://assetstore.unity.com/packages/tools/utilities/picease-297051");
            }
            EditorGUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.Label(PicEaseMini_Constants.CurrentVersion, PicEaseMini_GUI.VersionLabel);

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndScrollView();
        }

        private void DrawAssetTitle()
        {
            float labelWidth = position.width * titlePercentage;
            float labelHeight = position.height * titlePercentage;

            EditorGUILayout.BeginHorizontal();
            Rect titleRect = GUILayoutUtility.GetRect(labelWidth, labelHeight);

            float scaledWidth = titleRect.width * titleScale;
            float scaledHeight = titleRect.height * titleScale;

            Rect textureRect = new(0f, 0f, scaledWidth, scaledHeight);
            textureRect.center = titleRect.center;

            GUI.DrawTexture(textureRect, PicEaseMini_Resources.Graphics.Title, ScaleMode.ScaleToFit);

            EditorGUILayout.EndHorizontal();
        }

        private void DrawMenuButtons()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();

            if (GUILayout.Button("home", PicEaseMini_GUI.HomeButton, GUILayout.Height(primaryButtonHeight)))
            {
                SelectHomeTab();
            }
            GUILayout.Space(spacingHomeButtons);
            if (GUILayout.Button("settings", PicEaseMini_GUI.HomeButton, GUILayout.Height(primaryButtonHeight)))
            {
                SelecSettingsTab();
            }
            GUILayout.Space(spacingHomeButtons);
            if (GUILayout.Button("image editor", PicEaseMini_GUI.HomeButton, GUILayout.Height(primaryButtonHeight)))
            {
                SelectImageEditorTab();
            }
            GUILayout.Space(spacingHomeButtons);
            if (GUILayout.Button("scene screenshot", PicEaseMini_GUI.HomeButton, GUILayout.Height(primaryButtonHeight)))
            {
                SelectSceneScreenshotTab();
            }

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        private void SelectHomeTab()
        {
            SwitchTab(CurrentTab.Home);
        }

        private void SelecSettingsTab()
        {
            SwitchTab(CurrentTab.Settings);
        }

        private void SelectImageEditorTab()
        {
            SwitchTab(CurrentTab.ImageEditor);
        }

        private void SelectSceneScreenshotTab()
        {
            SwitchTab(CurrentTab.SceneScreenshot, RefreshCameraList);
        }

        private void SwitchTab(CurrentTab newTab, Action extraAction = null)
        {
            if (currentTab == newTab) return;

            extraAction?.Invoke();
            currentTab = newTab;
        }
        #endregion

        #region General
        private void DrawHeader()
        {
            scrollHeader = EditorGUILayout.BeginScrollView(scrollHeader, GUI.skin.horizontalScrollbar, GUIStyle.none, GUILayout.MinHeight(85), GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(false));
            EditorGUILayout.BeginVertical();

            PicEaseMini_GUI.DrawLabel($"picease <size={headerLabelSize}%>mini</size>", PicEaseMini_GUI.TitleHeaderLabel);
            GUILayout.Space(10);
            DrawMenuButtons();
            PicEaseMini_GUI.DrawLine(padding: 40f, verticalOffset: 5f, fullLine: true);

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndScrollView();
        }
        #endregion

        #region Settings
        private void DrawSettingsTab()
        {
            EditorGUILayout.BeginHorizontal(PicEaseMini_GUI.SettingsPanelStyle);
            DrawSettingsImageEditorPanel();
            GUILayout.Space(5);
            DrawSettingsSceneScreenshotPanel();
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Save Settings", GUILayout.Height(primaryButtonHeight)))
            {
                SaveSettings();
            }
        }

        private void DrawSettingsImageEditorPanel()
        {
            scrollSettingsImageEditor = EditorGUILayout.BeginScrollView(scrollSettingsImageEditor, GUILayout.ExpandWidth(false), GUILayout.ExpandHeight(true));
            EditorGUILayout.BeginVertical(PicEaseMini_GUI.PrimaryPanel);

            EditorGUILayout.LabelField("Image Editor", PicEaseMini_GUI.BoldCenter);
            EditorGUILayout.Space(10);

            EditorGUILayout.LabelField("File Settings", PicEaseMini_GUI.MiniBoldLabel);
            EditorGUILayout.Space(5);
            imageEditorDefaultTextureFilterMode = PicEaseMini_GUI.DrawEnumPopup("Default Texture Filter Mode", labelWidthSettings, imageEditorDefaultTextureFilterMode, FilterMode.Bilinear, true, "The texture filter mode value applied to images loaded from outside your Unity Project.");
            imageEditorDefaultTextureAnisoLevel = PicEaseMini_GUI.DrawIntSlider("Default Texture Aniso Level", labelWidthSettings, imageEditorDefaultTextureAnisoLevel, 0, 16, 1, true, "The aniso level value applied to images loaded from outside your Unity Project.");
            imageEditorExportImageFormat = PicEaseMini_GUI.DrawEnumPopup("Export File Format Type", labelWidthSettings, imageEditorExportImageFormat, PicEaseMini_Converter.ExportImageFormat.OriginalImage, true, "Export Values' Image Format Behavior:\n\nOriginal: Initializes the export image format field to match the file format of the original image (e.g., PNG, JPG).\n\nSettings: Initializes the export image format field with the default value specified in the export settings.");
            imageEditorDefaultExportImageFormat = PicEaseMini_GUI.DrawEnumPopup("Default Export File Format", labelWidthSettings, imageEditorDefaultExportImageFormat, PicEaseMini_Converter.ImageFormat.PNG, true, "The default initialized value of the Image Format in the Export Field.");
            imageEditorSameExportPath = PicEaseMini_GUI.DrawToggle("Same Export Path", labelWidthSettings, imageEditorSameExportPath, true, true, "The directory will open in the same path as the input (original) image that was loaded.\n\nNote: This overrides the default export directory.");
            imageEditorDefaultExportDirectory = PicEaseMini_GUI.DrawStringField("Default Export Directory", labelWidthSettings, imageEditorDefaultExportDirectory, "", true, @"The default directory initialized for the exported image. When exporting an image, this directory will be set as the default path if valid (e.g., D:\...\ProjectName\Assets).");

            EditorGUILayout.Space(10);

            EditorGUILayout.LabelField("Performance Settings", PicEaseMini_GUI.MiniBoldLabel);
            EditorGUILayout.Space(5);
            imageEditorBehaviourMode = PicEaseMini_GUI.DrawEnumPopup("Behaviour Mode", labelWidthSettings, imageEditorBehaviourMode, PicEaseMini_Enums.BehaviourMode.Synced, true, "Choose the Behaviour Mode for image processing:\n\n" +
                "• Synced – GPU and CPU are synchronized. Image processing uses AsyncGPUReadbackRequest, which prevents freezes during readback but introduces a slight FPS latency, particularly noticeable on high-resolution images and lower-end devices.\n\n" +
                "• Unsynced – Uses the previous behavior. Image processing may cause occasional minor freezes, with minimal to no FPS latency.\n\n" +
                "*Re-open the PicEase window for this change to take effect.*");
            imageEditorThreadGroupSize = PicEaseMini_GUI.DrawEnumPopup("Thread Group Size", labelWidthSettings, imageEditorThreadGroupSize, PicEaseMini_Enums.ThreadGroupSize.SixteenBySixteen, true, "Adjust the number of threads used for processing (8x8, 16x16, 32x32). More threads can improve performance on powerful hardware, while fewer threads may reduce resource usage.\n\n*Re-open the PicEase window for this change to take effect.*");
            imageEditorPrecisionMode = PicEaseMini_GUI.DrawEnumPopup("Compute Precision Mode", labelWidthSettings, imageEditorPrecisionMode, PicEaseMini_Enums.PrecisionMode.Full, true, "Choose the precision mode for image processing:\n\n" +
                "• Half precision (half) offers faster performance and uses less memory but may result in reduced color accuracy or subtle artifacts in fine adjustments, especially in complex images.\n\n" +
                "• Full precision (float) provides the highest color accuracy and quality, ensuring smoother blending and more precise adjustments, though it may come with a slight performance cost, particularly with large images.\n\n" +
                "*Re-open the PicEase window for this change to take effect.*");

            EditorGUILayout.Space(10);

            EditorGUILayout.LabelField("Miscellaneous Settings", PicEaseMini_GUI.MiniBoldLabel);
            EditorGUILayout.Space(5);
            imageEditorEnableImageInfoDisplay = PicEaseMini_GUI.DrawToggle("Enable Image Info Display", labelWidthSettings, imageEditorEnableImageInfoDisplay, true, true, "Display image info (name, dimensions, format, and source) while in compare mode.");
            imageEditorInfoLabelFontSize = PicEaseMini_GUI.DrawIntSlider("Image Info Label Font Size", labelWidthSettings, imageEditorInfoLabelFontSize, 7, 21, 12, true, "The label font size for the image information displayed in compare mode.");
            imageEditorInfoLabelFontColor = PicEaseMini_GUI.DrawColorField("Image Info Label Font Color", labelWidthSettings, imageEditorInfoLabelFontColor, Color.white, true, "The label font color for the image information displayed in compare mode.");
            imageEditorInfoBackgroundColor = PicEaseMini_GUI.DrawColorField("Image Info Background Color", labelWidthSettings, imageEditorInfoBackgroundColor, new(0f, 0f, 0f, 0.25f), true, "The background color for the image information displayed in compare mode.");
            imageEditorEnableDebugLogForExportedFiles = PicEaseMini_GUI.DrawToggle("Enable Debug.Log for Exports", labelWidthSettings, imageEditorEnableDebugLogForExportedFiles, true, true, "Display a Debug.Log message showing the directory where the edited image was exported.");

            EditorGUILayout.Space(10);

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndScrollView();
        }

        private void DrawSettingsSceneScreenshotPanel()
        {
            scrollSettingsSceneScreenshot = EditorGUILayout.BeginScrollView(scrollSettingsSceneScreenshot, GUILayout.ExpandWidth(false), GUILayout.ExpandHeight(true));
            EditorGUILayout.BeginVertical(PicEaseMini_GUI.PrimaryPanel);

            EditorGUILayout.LabelField("Scene Screenshot", PicEaseMini_GUI.BoldCenter);
            EditorGUILayout.Space(10);

            EditorGUILayout.LabelField("File Settings", PicEaseMini_GUI.MiniBoldLabel);
            EditorGUILayout.Space(5);
            sceneScreenshotDefaultImageWidth = PicEaseMini_GUI.DrawIntField("Default Image Width", labelWidthSettings, sceneScreenshotDefaultImageWidth, 1920, true, "The default initialized value of the Image Width in the Input Field.");
            sceneScreenshotDefaultImageHeight = PicEaseMini_GUI.DrawIntField("Default Image Height", labelWidthSettings, sceneScreenshotDefaultImageHeight, 1080, true, "The default initialized value of the Image Height in the Input Field.");
            sceneScreenshotDefaultExportImageFormat = PicEaseMini_GUI.DrawEnumPopup("Default Export Image Format", labelWidthSettings, sceneScreenshotDefaultExportImageFormat, PicEaseMini_Converter.ImageFormat.PNG, true, "The default initialized value of the Image Format in the Input Field.");
            sceneScreenshotDefaultExportDirectory = PicEaseMini_GUI.DrawStringField("Default Export Directory", labelWidthSettings, sceneScreenshotDefaultExportDirectory, "", true, @"The default directory initialized for the exported screenshot. When exporting a screenshot, this directory will be set as the default path if valid (e.g., C:\Users\...\Desktop).");

            EditorGUILayout.Space(10);

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndScrollView();
        }

        private void SaveSettings()
        {
            PicEaseMini_Settings.ImageEditorDefaultImportTextureFilterMode = imageEditorDefaultTextureFilterMode;
            PicEaseMini_Settings.ImageEditorDefaultImportTextureAnisoLevel = imageEditorDefaultTextureAnisoLevel;
            PicEaseMini_Settings.ImageEditorExportImageFormat = imageEditorExportImageFormat;
            PicEaseMini_Settings.ImageEditorDefaultExportImageFormat = imageEditorDefaultExportImageFormat;
            PicEaseMini_Settings.ImageEditorSameExportPath = imageEditorSameExportPath;
            PicEaseMini_Settings.ImageEditorDefaultExportDirectory = imageEditorDefaultExportDirectory;
            PicEaseMini_Settings.ImageEditorBehaviourMode = imageEditorBehaviourMode;
            PicEaseMini_Settings.ImageEditorThreadGroupSize = imageEditorThreadGroupSize;
            PicEaseMini_Settings.ImageEditorPrecisionMode = imageEditorPrecisionMode;
            PicEaseMini_Settings.ImageEditorEnableImageInfoDisplay = imageEditorEnableImageInfoDisplay;
            PicEaseMini_Settings.ImageEditorInfoLabelFontSize = imageEditorInfoLabelFontSize;
            PicEaseMini_Settings.ImageEditorInfoLabelFontColor = imageEditorInfoLabelFontColor;
            PicEaseMini_Settings.ImageEditorInfoBackgroundColor = imageEditorInfoBackgroundColor;
            PicEaseMini_Settings.ImageEditorEnableDebugLogForExportedFiles = imageEditorEnableDebugLogForExportedFiles;
            PicEaseMini_Settings.SceneScreenshotDefaultImageWidth = sceneScreenshotDefaultImageWidth;
            PicEaseMini_Settings.SceneScreenshotDefaultImageHeight = sceneScreenshotDefaultImageHeight;
            PicEaseMini_Settings.SceneScreenshotDefaultExportImageFormat = sceneScreenshotDefaultExportImageFormat;
            PicEaseMini_Settings.SceneScreenshotDefaultExportDirectory = sceneScreenshotDefaultExportDirectory;
            PicEaseMini_Settings.SaveSettings();

            PicEaseMini_Operations.EnsureComputeShaderProperties(PicEaseMini_Constants.ImageComputeShader, imageEditorPrecisionMode, imageEditorThreadGroupSize);

            UpdateImageEditorInitializedFields();
            UpdateSceneScreenshotInitializedFields();
        }

        private void UpdateImageEditorInitializedFields()
        {
            imageEditorCurrentExportFormat = imageEditorDefaultExportImageFormat;
        }

        private void UpdateSceneScreenshotInitializedFields()
        {
            sceneScreenshotCurrentImageWidth = sceneScreenshotDefaultImageWidth;
            sceneScreenshotCurrentImageHeight = sceneScreenshotDefaultImageHeight;
            sceneScreenshotCurrentExportFormat = sceneScreenshotDefaultExportImageFormat;
        }
        #endregion

        #region Image Editor
        private void DrawImageEditorTab()
        {
            if (originalImage == null)
            {
                InsertImage();
            }
            else
            {
                if (imageManager == null)
                {
                    imageManager = new(originalImage, imageComputeShader, this, originalImageImporterSettings, originalMaxTextureSize, originalTextureCompression);
                }

                EditorGUILayout.BeginHorizontal();

                #region Left Panel
                EditorGUILayout.BeginVertical(PicEaseMini_GUI.ImageEditorLeftPanelStyle);

                #region Header
                using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
                {
                    GUIContent[] labels = new[]
                    {
                        new GUIContent("Adjustments"),
                        new GUIContent("Colorize"),
                        new GUIContent("Filters")
                    };

                    int shownIndex = currentImageEditorCategory switch
                    {
                        ImageEditorCategory.Adjustments => 0,
                        ImageEditorCategory.Colorize => 1,
                        ImageEditorCategory.Filters => 2,
                        _ => 0
                    };
                    int nextShown = GUILayout.Toolbar(shownIndex, labels, EditorStyles.toolbarButton, GUILayout.ExpandWidth(true));

                    ImageEditorCategory[] map = { ImageEditorCategory.Adjustments, ImageEditorCategory.Colorize, ImageEditorCategory.Filters };
                    ImageEditorCategory nextCat = map[nextShown];

                    if (nextCat != currentImageEditorCategory)
                    {
                        currentImageEditorCategory = nextCat;
                        cachedCategoryLabel = currentImageEditorCategory.ToString();
                    }
                }

                EditorGUILayout.Space(4);
                GUILayout.Label(cachedCategoryLabel, PicEaseMini_GUI.LayoutTwoLabel);
                EditorGUILayout.Space(2);
                #endregion

                #region Body
                switch (currentImageEditorCategory)
                {
                    case ImageEditorCategory.Adjustments:
                        DrawImageAdjustValueFields();
                        break;
                    case ImageEditorCategory.Colorize:
                        DrawImageColorizeFields();
                        break;
                    case ImageEditorCategory.Filters:
                        DrawImageFiltersFields();
                        break;
                }
                #endregion

                EditorGUILayout.Space(6);
                GUILayout.FlexibleSpace();

                #region Footer
                DrawImageEditorButtons();
                #endregion

                EditorGUILayout.EndVertical();
                #endregion

                #region Right Panel
                DrawPreviewImage();
                #endregion

                EditorGUILayout.EndHorizontal();
            }
        }

        private void InsertImage()
        {
            GUILayout.BeginVertical(PicEaseMini_GUI.ImageEditorDragAndDropPanelStyle, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            {
                GUILayout.FlexibleSpace();
                GUILayout.BeginHorizontal();
                {
                    GUILayout.FlexibleSpace();
                    GUILayout.BeginVertical();
                    {
                        GUILayout.Label("Drag & Drop Your Image Here", PicEaseMini_GUI.ImageEditorDragAndDropLabelStyle, GUILayout.ExpandWidth(true));
                        GUILayout.Space(5);
                        if (GUILayout.Button("Upload Image From Device", GUILayout.Height(primaryButtonHeight), GUILayout.ExpandWidth(true)))
                        {
                            string path = EditorUtility.OpenFilePanel("PicEase Image Editor - Load Image", "", PicEaseMini_Converter.GetImageFormatString());
                            LoadImageFromPath(path, false);
                        }
                    }
                    GUILayout.Space(5);
                    GUILayout.Space(50);
                    GUILayout.EndVertical();

                    GUILayout.FlexibleSpace();
                }
                GUILayout.EndHorizontal();
                GUILayout.FlexibleSpace();
            }
            GUILayout.EndVertical();

            Rect dropArea = GUILayoutUtility.GetLastRect();
            if (Event.current.type == EventType.DragUpdated || Event.current.type == EventType.DragPerform)
            {
                if (dropArea.Contains(Event.current.mousePosition))
                {
                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                    if (Event.current.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();
                        foreach (object draggedObject in DragAndDrop.objectReferences)
                        {
                            if (draggedObject is Texture2D texture)
                            {
                                string path = AssetDatabase.GetAssetPath(texture);
                                LoadImageFromPath(path, !string.IsNullOrEmpty(path));
                                break;
                            }
                        }
                    }
                    Event.current.Use();
                }
            }
        }

        private void LoadImageFromPath(string path, bool isFromAssetDatabase)
        {
            if (!string.IsNullOrEmpty(path))
            {
                byte[] fileData = File.ReadAllBytes(path);
                string extension = Path.GetExtension(path);

                Texture2D tex;
                bool isTextureLoaded;

                if (extension == ".tga" || extension == ".TGA")
                {
                    tex = PicEaseMini_Converter.LoadImageTGA(fileData);
                    isTextureLoaded = tex != null;
                }
                else if (extension.Equals(".tif", StringComparison.OrdinalIgnoreCase) || extension.Equals(".tiff", StringComparison.OrdinalIgnoreCase))
                {
                    tex = PicEaseMini_Converter.LoadImageTIFF(fileData);
                    isTextureLoaded = tex != null;
                }
                else
                {
                    tex = new(2, 2, TextureFormat.RGBA32, false);
                    isTextureLoaded = tex.LoadImage(fileData, false);
                }

                if (isTextureLoaded)
                {
                    if (isFromAssetDatabase)
                    {
                        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                        if (importer != null)
                        {
                            tex.filterMode = importer.filterMode;
                            tex.anisoLevel = importer.anisoLevel;

                            originalImageImporterSettings = new();
                            importer.ReadTextureSettings(originalImageImporterSettings);
                            originalMaxTextureSize = importer.maxTextureSize;
                            originalTextureCompression = importer.textureCompression;
                        }
                        else
                        {
                            tex.filterMode = PicEaseMini_Settings.ImageEditorDefaultImportTextureFilterMode;
                            tex.anisoLevel = PicEaseMini_Settings.ImageEditorDefaultImportTextureAnisoLevel;

                            originalImageImporterSettings = null;
                            originalMaxTextureSize = 2048;
                            originalTextureCompression = TextureImporterCompression.Compressed;
                        }
                    }
                    else
                    {
                        tex.filterMode = PicEaseMini_Settings.ImageEditorDefaultImportTextureFilterMode;
                        tex.anisoLevel = PicEaseMini_Settings.ImageEditorDefaultImportTextureAnisoLevel;

                        originalImageImporterSettings = null;
                        originalMaxTextureSize = 2048;
                        originalTextureCompression = TextureImporterCompression.Compressed;
                    }
                    tex.Apply();

                    ClearImageEditor();

                    originalImage = tex;

                    imageManager = new(originalImage, imageComputeShader, this, originalImageImporterSettings, originalMaxTextureSize, originalTextureCompression);
                    imageManager.ResetImageEffects();

                    currentLoadedImageName = Path.GetFileNameWithoutExtension(path);
                    currentImagePath = isFromAssetDatabase ? path : Path.GetFullPath(path);
                    currentImageFormat = extension.TrimStart('.').ToUpper();
                    currentImageWidth = tex.width;
                    currentImageHeight = tex.height;
                    currentImageDirectory = Path.GetDirectoryName(currentImagePath);
                    if (imageEditorExportImageFormat == PicEaseMini_Converter.ExportImageFormat.OriginalImage)
                    {
                        imageEditorCurrentExportFormat = PicEaseMini_Converter.GetImageFormatFromExtensionImage(extension);
                    }

                    Repaint();
                }
                else
                {
                    Debug.LogError("Failed to load image. Most likely an unsupported file format.");
                    DestroyImmediate(tex);
                }
            }
        }

        private void DrawImageAdjustValueFields()
        {
            scrollImageEditorAdjustments = EditorGUILayout.BeginScrollView(scrollImageEditorAdjustments, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            #region Color
            GUILayout.Label("Color", PicEaseMini_GUI.LayoutTwoLabel);
            EditorGUILayout.Space(4);

            EditorGUI.BeginChangeCheck();
            imageManager.VibranceMagnitude = PicEaseMini_GUI.DrawFloatSlider("Vibrance", imageManager.VibranceMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.SaturationMagnitude = PicEaseMini_GUI.DrawFloatSlider("Saturation", imageManager.SaturationMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.TemperatureMagnitude = PicEaseMini_GUI.DrawFloatSlider("Temperature", imageManager.TemperatureMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.TintMagnitude = PicEaseMini_GUI.DrawFloatSlider("Tint", imageManager.TintMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.HueMagnitude = PicEaseMini_GUI.DrawFloatSlider("Hue", imageManager.HueMagnitude, -180, 180, adjustmentSliderDefaultValue);
            if (EditorGUI.EndChangeCheck())
            {
                imageManager.ApplyAdjustments();
            }

            EditorGUILayout.Space(6);
            #endregion

            #region Light
            GUILayout.Label("Light", PicEaseMini_GUI.LayoutTwoLabel);
            EditorGUILayout.Space(4);

            EditorGUI.BeginChangeCheck();
            imageManager.GammaMagnitude = PicEaseMini_GUI.DrawFloatSlider("Gamma", imageManager.GammaMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.BrightnessMagnitude = PicEaseMini_GUI.DrawFloatSlider("Brightness", imageManager.BrightnessMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.ExposureMagnitude = PicEaseMini_GUI.DrawFloatSlider("Exposure", imageManager.ExposureMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.ContrastMagnitude = PicEaseMini_GUI.DrawFloatSlider("Contrast", imageManager.ContrastMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.BlackMagnitude = PicEaseMini_GUI.DrawFloatSlider("Black", imageManager.BlackMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.WhiteMagnitude = PicEaseMini_GUI.DrawFloatSlider("White", imageManager.WhiteMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.ShadowMagnitude = PicEaseMini_GUI.DrawFloatSlider("Shadow", imageManager.ShadowMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.HighlightMagnitude = PicEaseMini_GUI.DrawFloatSlider("Highlight", imageManager.HighlightMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.BloomMagnitude = PicEaseMini_GUI.DrawFloatSlider("Bloom", imageManager.BloomMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            if (EditorGUI.EndChangeCheck())
            {
                imageManager.ApplyAdjustments();
            }

            EditorGUILayout.Space(6);
            #endregion

            #region Detail
            GUILayout.Label("Detail", PicEaseMini_GUI.LayoutTwoLabel);
            EditorGUILayout.Space(4);

            EditorGUI.BeginChangeCheck();
            imageManager.SharpenMagnitude = PicEaseMini_GUI.DrawFloatSlider("Sharpen", imageManager.SharpenMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.ClarityMagnitude = PicEaseMini_GUI.DrawFloatSlider("Clarity", imageManager.ClarityMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.SmoothMagnitude = PicEaseMini_GUI.DrawFloatSlider("Smooth", imageManager.SmoothMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.BlurMagnitude = PicEaseMini_GUI.DrawFloatSlider("Blur", imageManager.BlurMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.GlamourMagnitude = PicEaseMini_GUI.DrawFloatSlider("Glamour", imageManager.GlamourMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.DehazeMagnitude = PicEaseMini_GUI.DrawFloatSlider("Dehaze", imageManager.DehazeMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.GrainMagnitude = PicEaseMini_GUI.DrawFloatSlider("Grain", imageManager.GrainMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.VignetteMagnitude = PicEaseMini_GUI.DrawFloatSlider("Vignette", imageManager.VignetteMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.ChromaticAberrationMagnitude = PicEaseMini_GUI.DrawFloatSlider("Chromatic Aberration", imageManager.ChromaticAberrationMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            if (EditorGUI.EndChangeCheck())
            {
                imageManager.ApplyAdjustments();
            }

            EditorGUILayout.Space(6);
            #endregion

            #region Style
            GUILayout.Label("Style", PicEaseMini_GUI.LayoutTwoLabel);
            EditorGUILayout.Space(4);

            EditorGUI.BeginChangeCheck();
            imageManager.PixelateMagnitude = PicEaseMini_GUI.DrawFloatSlider("Pixelate", imageManager.PixelateMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.PosterizeMagnitude = PicEaseMini_GUI.DrawFloatSlider("Posterize", imageManager.PosterizeMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            imageManager.SobelEdgeMagnitude = PicEaseMini_GUI.DrawFloatSlider("Sobel Edge", imageManager.SobelEdgeMagnitude, adjustmentSliderMinValue, adjustmentSliderMaxValue, adjustmentSliderDefaultValue);
            if (EditorGUI.EndChangeCheck())
            {
                imageManager.ApplyAdjustments();
            }

            EditorGUILayout.Space(6);
            #endregion

            EditorGUILayout.EndScrollView();
        }

        private void DrawImageEditorButtons()
        {
            #region Hold To Compare Button
            Rect buttonRect = GUILayoutUtility.GetRect(new("Hold To Compare"), GUI.skin.button, GUILayout.Height(primaryButtonHeight));
            if (Event.current.type == EventType.MouseDown && buttonRect.Contains(Event.current.mousePosition))
            {
                if (!isComparing)
                {
                    isComparing = true;
                    Repaint();
                    isComparingDoOnce = true;
                }
                Event.current.Use();
            }
            if (Event.current.type == EventType.MouseUp && isComparing)
            {
                isComparing = false;
                if (isComparingDoOnce)
                {
                    Repaint();
                    isComparingDoOnce = false;
                }
            }
            GUI.Button(buttonRect, "Hold To Compare");
            #endregion

            if (GUILayout.Button("Reset All Values", GUILayout.Height(primaryButtonHeight)))
            {
                ResetImageEditorEffects();
            }
            if (GUILayout.Button("Clear & Load New Image", GUILayout.Height(primaryButtonHeight)))
            {
                ClearImageEditor();
            }
        }

        private void DrawPreviewImage()
        {
            if (originalImage == null) return;

            EditorGUILayout.BeginVertical(PicEaseMini_GUI.ImageEditorRightPanelStyle);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.Space(5);
            PicEaseMini_GUI.DrawAspectRatioButton(SetAspectRatio);
            GUILayout.FlexibleSpace();
            GUILayout.Label(isComparing ? "Original Image" : "Preview Image", PicEaseMini_GUI.PreviewLabelStyle);
            EditorGUILayout.Space(30);
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2);

            Texture imageToDisplay = isComparing ? originalImage : imageManager.GetResultTexture();
            if (imageToDisplay != null)
            {
                Rect panelRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

                float imageAspect = (float)imageToDisplay.width / imageToDisplay.height;
                float panelAspect = panelRect.width / panelRect.height;
                float displayWidth, displayHeight;

                if (imageAspect > panelAspect)
                {
                    displayWidth = panelRect.width;
                    displayHeight = displayWidth / imageAspect;
                }
                else
                {
                    displayHeight = panelRect.height;
                    displayWidth = displayHeight * imageAspect;
                }

                float offsetX = (panelRect.width - displayWidth) * 0.5f;
                float offsetY = (panelRect.height - displayHeight) * 0.5f;
                Rect imageRect = new(panelRect.x + offsetX, panelRect.y + offsetY, displayWidth, displayHeight);

                GUI.DrawTexture(imageRect, imageToDisplay, ScaleMode.ScaleToFit, true);

                if (imageEditorEnableImageInfoDisplay && isComparing)
                {
                    Rect labelRect = new(imageRect.x + imageInfoLabelPadding, imageRect.y + imageInfoLabelPadding, imageRect.width - 2 * imageInfoLabelPadding, ImageInfoLabelHeight);

                    Color originalColor = GUI.color;
                    GUI.color = imageEditorInfoBackgroundColor;
                    GUI.DrawTexture(labelRect, EditorGUIUtility.whiteTexture);
                    GUI.color = originalColor;

                    string infoText = $"Name: {currentLoadedImageName}  •  " +
                                      $"Dimensions: {currentImageWidth} x {currentImageHeight}  •  " +
                                      $"Format: {currentImageFormat}  •  " +
                                      $"Source: {currentImagePath}";

                    GUI.Label(labelRect, infoText, PicEaseMini_GUI.ImageEditorInfoLabelStyle);
                }

                EditorGUILayout.Space(2);
                DrawImageEditorExportFields();
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawImageColorizeFields()
        {
            if (imageManager == null) return;

            scrollImageEditorColorize = EditorGUILayout.BeginScrollView(scrollImageEditorColorize, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            GUILayout.Label("Input", PicEaseMini_GUI.BoldLabel);
            EditorGUILayout.Space(2);

            colorizeSourceColor = EditorGUILayout.ColorField(new GUIContent("Source Color"), colorizeSourceColor);

            EditorGUI.BeginChangeCheck();
            colorizeTargetColor = EditorGUILayout.ColorField(new GUIContent("Target Color"), colorizeTargetColor);
            if (EditorGUI.EndChangeCheck())
            {
                imageManager.SetTemporaryColorReplacement(colorizeSourceColor, colorizeTargetColor);
                imageManager.ApplyColorize();
            }

            EditorGUILayout.Space(2);
            if (GUILayout.Button("Apply Target Color", GUILayout.Height(secondaryButtonHeight)))
            {
                imageManager.AddColorReplacement(colorizeSourceColor, colorizeTargetColor);
                imageManager.ClearTemporaryColorReplacement();
                imageManager.ApplyColorize();
            }

            EditorGUILayout.Space(10);

            GUILayout.Label("Global Modifiers", PicEaseMini_GUI.BoldLabel);
            EditorGUILayout.Space(2);

            EditorGUI.BeginChangeCheck();
            float th = Mathf.Clamp01(imageManager.ColorizeThreshold);
            float sm = Mathf.Clamp01(imageManager.ColorizeSmoothness);

            th = PicEaseMini_GUI.DrawFloatSlider("Threshold", th, 0f, 1f, 0.1f);
            sm = PicEaseMini_GUI.DrawFloatSlider("Smoothness", sm, 0f, 1f, 0.1f);

            if (EditorGUI.EndChangeCheck())
            {
                imageManager.ColorizeThreshold = th;
                imageManager.ColorizeSmoothness = sm;
                imageManager.ApplyColorize();
            }

            EditorGUILayout.Space(6);

            GUILayout.Label("Color Detection", PicEaseMini_GUI.BoldLabel);
            EditorGUILayout.Space(2);

            autoDetectCount = Mathf.Clamp(EditorGUILayout.IntSlider("Detection Amount", autoDetectCount, 1, 20), 1, 20);
            EditorGUILayout.Space(2);

            using (new EditorGUI.DisabledScope(originalImage == null))
            {
                if (GUILayout.Button("Auto-Detect Colors", GUILayout.Height(secondaryButtonHeight)))
                {
                    if (originalImage != null)
                    {
                        int w = originalImage.width;
                        int h = originalImage.height;
                        for (int i = 0; i < autoDetectCount; i++)
                        {
                            int x = UnityEngine.Random.Range(0, w);
                            int y = UnityEngine.Random.Range(0, h);
                            Color c = originalImage.GetPixel(x, y);
                            imageManager.AddColorReplacement(c, c);
                        }
                        imageManager.ApplyColorize();
                    }
                }
            }

            EditorGUILayout.Space(10);

            int count = imageManager.GetColorReplacementCount();
            if (count > 0)
            {
                GUILayout.Label("Color Replacements List", PicEaseMini_GUI.BoldLabel);
                EditorGUILayout.Space(2);

                for (int i = 0; i < count; i++)
                {
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField($"{i + 1})", GUILayout.Width(18));

                    EditorGUI.BeginChangeCheck();
                    Color newSource = EditorGUILayout.ColorField(imageManager.GetSourceColor(i));
                    GUILayout.Label(" → ", GUILayout.Width(18));
                    Color newTarget = EditorGUILayout.ColorField(imageManager.GetTargetColor(i));
                    if (EditorGUI.EndChangeCheck())
                    {
                        imageManager.UpdateColorReplacementAt(i, newSource, newTarget);
                        imageManager.ApplyColorize();
                    }

                    if (GUILayout.Button("Remove", GUILayout.Width(70)))
                    {
                        imageManager.RemoveColorReplacementAt(i);
                        imageManager.ApplyColorize();
                        EditorGUILayout.EndHorizontal();
                        break;
                    }

                    EditorGUILayout.EndHorizontal();
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawImageFiltersFields()
        {
            scrollImageEditorFilters = EditorGUILayout.BeginScrollView(scrollImageEditorFilters, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            switch (filterViewState)
            {
                case FilterViewState.Main: DrawMainFiltersViewMini(); break;
                case FilterViewState.Group: DrawGroupFiltersViewMini(); break;
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawMainFiltersViewMini()
        {
            GUILayout.Label("Create", PicEaseMini_GUI.BoldLabel);
            EditorGUILayout.Space(2);

            filterNameInput = PicEaseMini_GUI.DrawStringField("Filter Name", 85, filterNameInput, "", true, "The name of the custom filter you want to create. The custom filter will save the current values of each adjustment (i.e., Color, Light, Detail, and Style).\n\nNote: When a custom filter is created, a new .json file named PicEaseMini_SavedData_CustomFilters is generated and stored in the 'Saved Data' folder. All custom filters are saved in this file.");

            if (GUILayout.Button("Create", GUILayout.Height(secondaryButtonHeight)))
            {
                if (!string.IsNullOrEmpty(filterNameInput))
                {
                    string createdName = filterNameInput;
                    bool exists = false;
                    foreach (Filter f in PicEaseMini_Filters.CustomFilters)
                    {
                        if (string.Equals(f.Name, filterNameInput, StringComparison.OrdinalIgnoreCase)) { exists = true; break; }
                    }

                    if (exists)
                    {
                        bool overwrite = EditorUtility.DisplayDialog("Overwrite Filter?", $"A custom filter named '{filterNameInput}' already exists. Overwrite it?", "Yes", "No");
                        if (overwrite)
                        {
                            for (int i = 0; i < PicEaseMini_Filters.CustomFilters.Count; i++)
                            {
                                if (string.Equals(PicEaseMini_Filters.CustomFilters[i].Name, filterNameInput, StringComparison.OrdinalIgnoreCase))
                                {
                                    PicEaseMini_Filters.CustomFilters[i] = CreateNewFilterMini(filterNameInput);
                                    PicEaseMini_Filters.SaveSettings();
                                    filterNameInput = "";
                                    GUIUtility.keyboardControl = 0;
                                    Repaint();
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        PicEaseMini_Filters.CustomFilters.Add(CreateNewFilterMini(filterNameInput));
                        PicEaseMini_Filters.SaveSettings();
                        EditorUtility.DisplayDialog("Custom Filter Created!", $"Filter '{createdName}' was created and added to the Custom group.", "OK");
                        filterNameInput = "";
                        GUIUtility.keyboardControl = 0;
                        Repaint();
                    }
                }
                else
                {
                    EditorUtility.DisplayDialog("Invalid Filter Name!", "Please enter a valid filter name.", "OK");
                }
            }

            EditorGUILayout.Space(6);

            GUILayout.Label("Groups", PicEaseMini_GUI.BoldLabel);
            EditorGUILayout.Space(2);

            foreach (System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.List<string>> kv in PicEaseMini_Filters.FilterGroups)
            {
                string groupName = kv.Key;
                if (GUILayout.Button(groupName, GUILayout.Height(secondaryButtonHeight)))
                {
                    selectedFilterGroup = groupName;
                    filterViewState = FilterViewState.Group;
                }
            }
        }

        private void DrawGroupFiltersViewMini()
        {
            if (string.IsNullOrEmpty(selectedFilterGroup))
            {
                filterViewState = FilterViewState.Main;
                return;
            }

            GUILayout.Label($"Group: {selectedFilterGroup}", PicEaseMini_GUI.BoldLabel);
            EditorGUILayout.Space(2);

            if (GUILayout.Button("← Back", GUILayout.Height(secondaryButtonHeight)))
            {
                filterViewState = FilterViewState.Main;
                return;
            }

            EditorGUILayout.Space(4);

            if (selectedFilterGroup == "Custom")
            {
                if (PicEaseMini_Filters.CustomFilters.Count == 0)
                {
                    EditorGUILayout.LabelField("No custom filters found.");
                    return;
                }

                for (int i = 0; i < PicEaseMini_Filters.CustomFilters.Count; i++)
                {
                    Filter custom = PicEaseMini_Filters.CustomFilters[i];
                    EditorGUILayout.BeginHorizontal();

                    if (GUILayout.Button(custom.Name, GUILayout.Height(secondaryButtonHeight)))
                    {
                        PicEaseMini_Filters.ApplyCustomFilter(imageManager, custom);
                    }

                    if (GUILayout.Button("Delete", GUILayout.Width(60), GUILayout.Height(secondaryButtonHeight)))
                    {
                        bool del = EditorUtility.DisplayDialog("Delete Filter?",
                            $"Delete the custom filter '{custom.Name}'?", "Yes", "No");
                        if (del)
                        {
                            PicEaseMini_Filters.CustomFilters.RemoveAt(i);
                            PicEaseMini_Filters.SaveSettings();
                            Repaint();
                            EditorGUILayout.EndHorizontal();
                            break;
                        }
                    }

                    EditorGUILayout.EndHorizontal();
                }
            }
            else
            {
                if (PicEaseMini_Filters.FilterGroups.TryGetValue(selectedFilterGroup, out List<string> filtersInGroup))
                {
                    foreach (string filterName in filtersInGroup)
                    {
                        if (GUILayout.Button(filterName, GUILayout.Height(secondaryButtonHeight)))
                        {
                            PicEaseMini_Filters.ApplyBuiltInFilter(imageManager, filterName);
                        }
                    }
                }
                else
                {
                    EditorGUILayout.LabelField("No filters found in this group.");
                }
            }
        }

        private Filter CreateNewFilterMini(string name)
        {
            return new Filter(
                name,
                imageManager.VibranceMagnitude,
                imageManager.SaturationMagnitude,
                imageManager.TemperatureMagnitude,
                imageManager.TintMagnitude,
                imageManager.HueMagnitude,
                imageManager.GammaMagnitude,
                imageManager.BrightnessMagnitude,
                imageManager.ExposureMagnitude,
                imageManager.ContrastMagnitude,
                imageManager.BlackMagnitude,
                imageManager.WhiteMagnitude,
                imageManager.ShadowMagnitude,
                imageManager.HighlightMagnitude,
                imageManager.BloomMagnitude,
                imageManager.SharpenMagnitude,
                imageManager.ClarityMagnitude,
                imageManager.BlurMagnitude,
                imageManager.GlamourMagnitude,
                imageManager.SmoothMagnitude,
                imageManager.DehazeMagnitude,
                imageManager.GrainMagnitude,
                imageManager.VignetteMagnitude,
                imageManager.ChromaticAberrationMagnitude,
                imageManager.PixelateMagnitude,
                imageManager.PosterizeMagnitude,
                imageManager.SobelEdgeMagnitude
            );
        }

        private void SelectAdjustmentCategory() => SwitchImageEditorCategory(ImageEditorCategory.Adjustments);
        
        private void SelectFiltersCategory() => SwitchImageEditorCategory(ImageEditorCategory.Filters);

        private void SwitchImageEditorCategory(ImageEditorCategory newCat)
        {
            if (currentImageEditorCategory == newCat) return;
            currentImageEditorCategory = newCat;
            cachedCategoryLabel = currentImageEditorCategory.ToString();
        }

        private void SetAspectRatio(Vector2 dimensions)
        {
            Rect currentPosition = position;
            position = new(currentPosition.x, currentPosition.y, dimensions.x, dimensions.y);
            minSize = dimensions;
            maxSize = dimensions;

            Repaint();

            EditorApplication.delayCall += () =>
            {
                minSize = new(editorWindowMinX, editorWindowMinY);
                maxSize = new(7680, 2160);
            };
        }

        private void ResetImageEditorEffects()
        {
            imageManager.ResetImageEffects();

            colorizeSourceColor = Color.white;
            colorizeTargetColor = Color.white;
            autoDetectCount = 3;
        }

        private void DrawImageEditorExportFields()
        {
            EditorGUILayout.BeginVertical(PicEaseMini_GUI.TertiaryPanel);
            GUILayout.Label("Export Values", PicEaseMini_GUI.BoldLabel);

            imageEditorCurrentExportFormat = PicEaseMini_GUI.DrawEnumPopup("Image Format", 100, imageEditorCurrentExportFormat, imageEditorDefaultExportImageFormat);
            GUILayout.Space(4);
            if (GUILayout.Button("Export Image", GUILayout.Height(primaryButtonHeight)))
            {
                ExportEditedImage();
            }
            EditorGUILayout.EndVertical();
        }

        private void ExportEditedImage()
        {
            string exportDirectory;
            if (PicEaseMini_Settings.ImageEditorSameExportPath)
            {
                exportDirectory = currentImageDirectory;
            }
            else
            {
                exportDirectory = Directory.Exists(PicEaseMini_Settings.ImageEditorDefaultExportDirectory) ? PicEaseMini_Settings.ImageEditorDefaultExportDirectory : "";
            }
            string extension = PicEaseMini_Converter.GetExtension(imageEditorCurrentExportFormat);
            string path = EditorUtility.SaveFilePanel("PicEase Image Editor - Export Edited Image", exportDirectory, $"{currentLoadedImageName} Edited {DateTime.Now.ToString(PicEaseMini_Constants.DateFormat)}.{extension}", extension);

            if (!string.IsNullOrEmpty(path))
            {
                Texture2D exportTexture = imageManager.GetFinalTexture2D();
                byte[] bytes = PicEaseMini_Converter.EncodeImage(exportTexture, imageEditorCurrentExportFormat);
                try
                {
                    File.WriteAllBytes(path, bytes);
                    if (imageEditorEnableDebugLogForExportedFiles)
                    {
                        Debug.Log($"PicEase edited image exported to {path}");
                    }
                    RefreshAssetDatabase(path);

                    if (originalImageImporterSettings != null && path.StartsWith(Application.dataPath))
                    {
                        string relativePath = "Assets" + path[Application.dataPath.Length..];
                        EditorApplication.delayCall += () =>
                        {
                            imageManager.SetTextureImporterSettings(relativePath);
                        };
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to export edited image: {ex.Message}");
                }
            }
        }

        private void ClearImageEditor()
        {
            if (imageManager != null)
            {
                imageManager.Dispose();
                imageManager = null;
            }

            if (originalImage != null)
            {
                DestroyImmediate(originalImage);
                originalImage = null;
            }

            currentImagePath = string.Empty;
            currentImageFormat = "Unknown";
            currentImageWidth = 0;
            currentImageHeight = 0;
            currentImageDirectory = string.Empty;

            Repaint();
        }
        #endregion

        #region Scene Screenshot
        private void DrawSceneScreenshotTab()
        {
            #region Header
            GUILayout.Space(5);
            EditorGUILayout.BeginVertical(PicEaseMini_GUI.SecondaryPanel);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Scene Screenshot", PicEaseMini_GUI.LayoutTwoLabel, GUILayout.Width(150));
            PicEaseMini_GUI.DrawResolutionButton((Vector2 res) => { sceneScreenshotCurrentImageWidth = (int)res.x; sceneScreenshotCurrentImageHeight = (int)res.y; });
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Refresh Cameras List", GUILayout.Height(secondaryButtonHeight), GUILayout.ExpandWidth(false), GUILayout.Width(140)))
            {
                RefreshCameraList();
            }

            EditorGUILayout.EndHorizontal();

            DrawScreenshotFields();

            EditorGUILayout.EndVertical();
            #endregion

            #region Body
            if (sceneScreenshot != null)
            {
                DrawScreenshotPreview();
                DrawScreenshotExportFields();
            }
            else
            {
                GUILayout.FlexibleSpace();
            }
            #endregion
        }

        private void RefreshCameraList()
        {
            int cameraCount = Camera.allCamerasCount;
            availableCameras = new Camera[cameraCount];
            Camera.GetAllCameras(availableCameras);

            cameraNames = new string[cameraCount];
            for (int i = 0; i < cameraCount; i++)
            {
                cameraNames[i] = availableCameras[i].name;
            }

            selectedCameraIndex = 0;
        }

        private void DrawScreenshotFields()
        {
            if (availableCameras.Length > 0)
            {
                selectedCameraIndex = PicEaseMini_GUI.DrawPopup("Camera", labelWidthSceneScreenshot, selectedCameraIndex, cameraNames, 0);
                sceneScreenshotCurrentImageWidth = Mathf.Min(16384, PicEaseMini_GUI.DrawIntField("Image Width", labelWidthSceneScreenshot, sceneScreenshotCurrentImageWidth, sceneScreenshotDefaultImageWidth));
                sceneScreenshotCurrentImageHeight = Mathf.Min(16384, PicEaseMini_GUI.DrawIntField("Image Height", labelWidthSceneScreenshot, sceneScreenshotCurrentImageHeight, sceneScreenshotDefaultImageHeight));

                GUILayout.Space(4);
                if (GUILayout.Button("Take Screenshot", GUILayout.Height(primaryButtonHeight)))
                {
                    CaptureSceneScreenshotForPreview();
                }
            }
            else
            {
                EditorGUILayout.HelpBox("No cameras were found in the scene.", MessageType.Warning);
            }
        }

        private void CaptureSceneScreenshotForPreview()
        {
            if (sceneScreenshotCurrentImageWidth >= 4096 || sceneScreenshotCurrentImageHeight >= 4096)
            {
                bool confirm = EditorUtility.DisplayDialog(
                    "High Resolution Warning!",
                    "A resolution of 4096 or higher may cause freezing and could crash on lower-end devices. Are you sure you want to continue?",
                    "Yes", "No"
                );

                if (!confirm)
                {
                    return;
                }
            }

            if (availableCameras.Length > 0 && selectedCameraIndex < availableCameras.Length)
            {
                Camera cam = availableCameras[selectedCameraIndex];
                if (cam != null)
                {
                    RenderTexture renderTexture = null;
                    try
                    {
                        renderTexture = new(sceneScreenshotCurrentImageWidth, sceneScreenshotCurrentImageHeight, 24, RenderTextureFormat.DefaultHDR);
                        cam.targetTexture = renderTexture;
                        cam.Render();

                        RenderTexture.active = renderTexture;
                        sceneScreenshot = new(renderTexture.width, renderTexture.height, TextureFormat.RGB9e5Float, false);
                        sceneScreenshot.ReadPixels(new(0, 0, renderTexture.width, renderTexture.height), 0, 0);
                        sceneScreenshot.Apply();

                        Repaint();
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"Failed to capture screenshot: {ex.Message}");
                    }
                    finally
                    {
                        if (cam != null)
                        {
                            cam.targetTexture = null;
                        }
                        if (RenderTexture.active == renderTexture)
                        {
                            RenderTexture.active = null;
                        }
                        if (renderTexture != null)
                        {
                            DestroyImmediate(renderTexture);
                        }
                    }
                }
                else
                {
                    EditorUtility.DisplayDialog("PicEase Scene Screenshot", "The selected camera is null.", "OK");
                }
            }
        }

        private void DrawScreenshotPreview()
        {
            EditorGUILayout.BeginVertical(PicEaseMini_GUI.SecondaryPanel);
            GUILayout.Label("Screenshot Preview", PicEaseMini_GUI.LayoutTwoLabel);
            GUILayout.Space(5);
            Rect panelRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            GUI.DrawTexture(panelRect, sceneScreenshot, ScaleMode.ScaleToFit, true);
            EditorGUILayout.EndVertical();
        }

        private void DrawScreenshotExportFields()
        {
            EditorGUILayout.BeginVertical(PicEaseMini_GUI.SecondaryPanel);
            GUILayout.Label("Export Values", PicEaseMini_GUI.LayoutTwoLabel);

            sceneScreenshotCurrentExportFormat = PicEaseMini_GUI.DrawEnumPopup("Image Format", 95, sceneScreenshotCurrentExportFormat, sceneScreenshotDefaultExportImageFormat);
            GUILayout.Space(4);
            hdrExport = PicEaseMini_GUI.DrawToggle("Enhance Image with HDR", 158, hdrExport, false);
            GUILayout.Space(4);

            if (GUILayout.Button("Export Screenshot", GUILayout.Height(primaryButtonHeight)))
            {
                ExportScreenshot();
            }
            EditorGUILayout.EndVertical();
        }

        private void ExportScreenshot()
        {
            string exportDirectory = Directory.Exists(PicEaseMini_Settings.SceneScreenshotDefaultExportDirectory) ? PicEaseMini_Settings.SceneScreenshotDefaultExportDirectory : "";
            string extension = PicEaseMini_Converter.GetExtension(sceneScreenshotCurrentExportFormat);
            string path = EditorUtility.SaveFilePanel("Export Screenshot", exportDirectory, $"PicEase_Screenshot_{DateTime.Now.ToString(PicEaseMini_Constants.DateFormat)}.{extension}", extension);

            if (!string.IsNullOrEmpty(path))
            {
                exportScreenshot = hdrExport ? sceneScreenshot : CaptureSceneScreenshotForExport();
                if (exportScreenshot != null)
                {
                    byte[] bytes = PicEaseMini_Converter.EncodeImage(exportScreenshot, sceneScreenshotCurrentExportFormat);
                    try
                    {
                        File.WriteAllBytes(path, bytes);
                        Debug.Log($"PicEase Screenshot exported to {path}");
                        RefreshAssetDatabase(path);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"Failed to export screenshot: {ex.Message}");
                    }
                }
                else
                {
                    Debug.LogError("Failed to capture screenshot for export.");
                }
            }
        }

        private Texture2D CaptureSceneScreenshotForExport()
        {
            if (availableCameras.Length > 0 && selectedCameraIndex < availableCameras.Length)
            {
                Camera cam = availableCameras[selectedCameraIndex];
                if (cam != null)
                {
                    RenderTexture renderTexture = null;
                    try
                    {
                        RenderTextureFormat format = hdrExport ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.Default;
                        renderTexture = new(sceneScreenshotCurrentImageWidth, sceneScreenshotCurrentImageHeight, 24, format);
                        cam.targetTexture = renderTexture;
                        cam.Render();

                        RenderTexture.active = renderTexture;
                        Texture2D exportScreenshot = new(renderTexture.width, renderTexture.height, TextureFormat.RGB9e5Float, false);
                        exportScreenshot.ReadPixels(new(0, 0, renderTexture.width, renderTexture.height), 0, 0);
                        exportScreenshot.Apply();

                        return exportScreenshot;
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"Failed to capture screenshot for export: {ex.Message}");
                        return null;
                    }
                    finally
                    {
                        if (cam != null)
                        {
                            cam.targetTexture = null;
                        }
                        if (RenderTexture.active == renderTexture)
                        {
                            RenderTexture.active = null;
                        }
                        if (renderTexture != null)
                        {
                            DestroyImmediate(renderTexture);
                        }
                    }
                }
                else
                {
                    EditorUtility.DisplayDialog("PicEase Scene Screenshot", "The selected camera is null.", "OK");
                    return null;
                }
            }
            return null;
        }

        private void ClearSceneScreenshot()
        {
            availableCameras = null;
            cameraNames = null;
            selectedCameraIndex = 0;
            if (sceneScreenshot != null) DestroyImmediate(sceneScreenshot);
            if (exportScreenshot != null) DestroyImmediate(exportScreenshot);
        }
        #endregion

        #region Shared Operations
        private void RefreshAssetDatabase(string path)
        {
            if (path.StartsWith(Application.dataPath))
            {
                AssetDatabase.Refresh();
            }
        }
        #endregion
        #endregion

        private void OnDestroy()
        {
            ClearImageEditor();
            ClearSceneScreenshot();
        }
    }
}
#endif