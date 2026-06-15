#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Verpha.PicEaseMini
{
    internal class PicEaseMini_GUI
    {
        #region Properties
        #region Labels
        private static readonly Lazy<GUIStyle> _titleHeaderLabel = new(() => new()
        {
            font = PicEaseMini_Resources.Fonts.FontRegular,
            fontSize = 22,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = false,
            richText = true,
            contentOffset = new(0f, 10f),
            normal = { textColor = PicEaseMini_Color.GetNormalFontColor() }
        });
        public static GUIStyle TitleHeaderLabel => _titleHeaderLabel.Value;

        private static readonly Lazy<GUIStyle> _versionLabelStyle = new(() => new()
        {
            font = PicEaseMini_Resources.Fonts.FontRegular,
            fontSize = 11,
            fontStyle = FontStyle.Normal,
            alignment = TextAnchor.MiddleRight,
            contentOffset = new(4f, 13f),
            normal = { textColor = PicEaseMini_Color.GetNormalFontColorFaded() }
        });
        public static GUIStyle VersionLabel => _versionLabelStyle.Value;

        private static readonly Lazy<GUIStyle> _imageEditorDragAndDropLabelStyle = new(() => new()
        {
            font = PicEaseMini_Resources.Fonts.FontBold,
            fontSize = 15,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = false,
            normal = { textColor = PicEaseMini_Color.GetNormalFontColor() }
        });
        public static GUIStyle ImageEditorDragAndDropLabelStyle => _imageEditorDragAndDropLabelStyle.Value;

        private static readonly Lazy<GUIStyle> _boldLabel = new(() => new()
        {
            font = PicEaseMini_Resources.Fonts.FontBold,
            fontSize = 14,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = false,
            normal = { textColor = PicEaseMini_Color.GetNormalFontColor() }
        });
        public static GUIStyle BoldLabel => _boldLabel.Value;

        private static readonly Lazy<GUIStyle> _boldCenter = new(() => new()
        {
            font = PicEaseMini_Resources.Fonts.FontRegular,
            fontSize = 15,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = false,
            normal = { textColor = PicEaseMini_Color.GetNormalFontColor() }
        });
        public static GUIStyle BoldCenter => _boldCenter.Value;

        private static readonly Lazy<GUIStyle> _miniBoldLabel = new(() => new()
        {
            font = PicEaseMini_Resources.Fonts.FontBold,
            fontSize = 14,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = false,
            normal = { textColor = PicEaseMini_Color.GetNormalFontColorFaded() }
        });
        public static GUIStyle MiniBoldLabel => _miniBoldLabel.Value;

        private static readonly Lazy<GUIStyle> _previewLabelStyleLabelStyle = new(() => new()
        {
            font = PicEaseMini_Resources.Fonts.FontRegular,
            fontSize = 16,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = false,
            normal = { textColor = PicEaseMini_Color.GetNormalFontColor() }
        });
        public static GUIStyle PreviewLabelStyle => _previewLabelStyleLabelStyle.Value;

        private static readonly Lazy<GUIStyle> _layoutLabel = new(() => new()
        {
            font = PicEaseMini_Resources.Fonts.FontBold,
            fontSize = 13,
            wordWrap = false,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = PicEaseMini_Color.GetNormalFontColor() }
        });
        public static GUIStyle LayoutLabel => _layoutLabel.Value;

        private static readonly Lazy<GUIStyle> _layoutTwoLabel = new(() => new()
        {
            font = PicEaseMini_Resources.Fonts.FontBold,
            fontSize = 14,
            wordWrap = false,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = PicEaseMini_Color.GetNormalFontColorFaded() }
        });
        public static GUIStyle LayoutTwoLabel => _layoutTwoLabel.Value;

        private static readonly Lazy<GUIStyle> _linkStyle = new(() => new(EditorStyles.label)
        {
            font = PicEaseMini_Resources.Fonts.FontBold,
            contentOffset = new(0f, 7f),
            normal = { textColor = PicEaseMini_Color.GetNormalFontColor() },
        });
        public static GUIStyle LinkLabelStyle => _linkStyle.Value;
        #endregion

        #region Panels
        private static readonly Lazy<GUIStyle> _windowBackgroundPanel = new(() => new()
        {
            stretchWidth = true,
            stretchHeight = true,
            normal = { background = PicEaseMini_Texture.CreateRadialGradientTexture(1024, 1024, new Color[] { PicEaseMini_Color.GetWindowBackgroundPanelColorInner(), PicEaseMini_Color.GetWindowBackgroundPanelColorOuter() }) }
        });
        public static GUIStyle WindowBackgroundPanel => _windowBackgroundPanel.Value;

        private static readonly Lazy<GUIStyle> _homePanelStyle = new(() => new()
        {
            padding = new(20, 20, 20, 20),
        });
        public static GUIStyle HomePanelStyle => _homePanelStyle.Value;

        private static readonly Lazy<GUIStyle> _settingsPanelStyle = new(() => new()
        {
            padding = new(40, 40, 10, 10),
        });
        public static GUIStyle SettingsPanelStyle => _settingsPanelStyle.Value;

        private static readonly Lazy<GUIStyle> _primaryPanel = new(() => new(GUI.skin.box)
        {
            stretchWidth = true,
            stretchHeight = true,
            padding = new(10, 10, 10, 10),
            margin = new(0, 0, 0, 0),
            normal = { background = PicEaseMini_Texture.CreateGradientTexture(512, 512, new Color[] { PicEaseMini_Color.GetPrimaryPanelColorBottom(), PicEaseMini_Color.GetPrimaryPanelColorTop() }) }
        });
        public static GUIStyle PrimaryPanel => _primaryPanel.Value;

        private static readonly Lazy<GUIStyle> _secondaryPanel = new(() => new(GUI.skin.box)
        {
            padding = new(10, 10, 10, 10),
            margin = new(10, 10, 10, 10),
            normal = { background = PicEaseMini_Texture.CreateTexture(2, 2, PicEaseMini_Color.GetPrimaryPanelColorTop())}
        });
        public static GUIStyle SecondaryPanel => _secondaryPanel.Value;

        private static readonly Lazy<GUIStyle> _tertiaryPanel = new(() => new(GUI.skin.box)
        {
            padding = new(10, 10, 10, 10),
            margin = new(10, 10, 10, 10),
            normal = { background = PicEaseMini_Texture.CreateTexture(2, 2, PicEaseMini_Color.GetPrimaryPanelColorBottom()) }
        });
        public static GUIStyle TertiaryPanel => _tertiaryPanel.Value;

        private static readonly Lazy<GUIStyle> _imageEditorDragAndDropPanelStyle = new(() => new(GUI.skin.box)
        {
            padding = new(10, 10, 10, 10),
            normal = { background = PicEaseMini_Texture.CreateGradientTexture(512, 512, new Color[] { PicEaseMini_Color.GetPrimaryPanelColorBottom(), PicEaseMini_Color.GetPrimaryPanelColorTop() }) }
        });
        public static GUIStyle ImageEditorDragAndDropPanelStyle => _imageEditorDragAndDropPanelStyle.Value;

        private static readonly Lazy<GUIStyle> _imageEditorLeftPanelStyle = new(() => new(GUI.skin.box)
        {
            fixedWidth = 300,
            stretchHeight = true,
            padding = new(10, 10, 10, 10),
            margin = new(10, 10, 10, 10),
            normal = { background = PicEaseMini_Texture.CreateTexture(2, 2, PicEaseMini_Color.GetPrimaryPanelColorTop()) }
        });
        public static GUIStyle ImageEditorLeftPanelStyle => _imageEditorLeftPanelStyle.Value;

        private static readonly Lazy<GUIStyle> _imageEditorRightPanelStyle = new(() => new(GUI.skin.box)
        {
            padding = new(10, 10, 10, 12),
            margin = new(10, 10, 10, 10),
            stretchWidth = true,
            stretchHeight = true,
            normal = { background = PicEaseMini_Texture.CreateTexture(2, 2, PicEaseMini_Color.GetPrimaryPanelColorTop()) }
        });
        public static GUIStyle ImageEditorRightPanelStyle => _imageEditorRightPanelStyle.Value;
        #endregion

        #region Buttons
        private static readonly Lazy<GUIStyle> _homeButton = new(() => new(GUI.skin.button)
        {
            font = PicEaseMini_Resources.Fonts.FontRegular,
            fontSize = 15,
            alignment = TextAnchor.MiddleCenter,
            richText = true,
            wordWrap = false,
            normal = new()
            {
                textColor = PicEaseMini_Color.GetNormalFontColor(),
                background = PicEaseMini_Texture.ClearTexture
            },
            hover = new()
            {
                textColor = PicEaseMini_Color.GetHoverFontColor(),
                background = PicEaseMini_Texture.ClearTexture
            },
            active = new()
            {
                textColor = PicEaseMini_Color.GetActiveFontColor(),
                background = PicEaseMini_Texture.ClearTexture
            }
        });
        public static GUIStyle HomeButton => _homeButton.Value;

        private static readonly Lazy<GUIStyle> _patchNotesButton = new(() => new(GUI.skin.button)
        {
            font = PicEaseMini_Resources.Fonts.FontBold,
            fontSize = 11,
            alignment = TextAnchor.MiddleLeft,
            richText = true,
            wordWrap = false,
            contentOffset = new(-9f, 10f),
            normal = new()
            {
                textColor = PicEaseMini_Color.GetNormalFontColor(),
                background = PicEaseMini_Texture.ClearTexture
            },
            hover = new()
            {
                textColor = PicEaseMini_Color.GetHoverFontColor(),
                background = PicEaseMini_Texture.ClearTexture
            },
            active = new()
            {
                textColor = PicEaseMini_Color.GetActiveFontColor(),
                background = PicEaseMini_Texture.ClearTexture
            }
        });
        public static GUIStyle PatchNotesButton => _patchNotesButton.Value;

        private static readonly Lazy<GUIStyle> _resetButtonStyle = new(() => new(GUI.skin.button)
        {
            fixedHeight = 24,
            fixedWidth = 24,
            overflow = new(11, 11, 10, 10),
            margin = new(0, 0, -2, 2),
            normal = { background = PicEaseMini_Resources.Icons.Reset }
        });
        public static GUIStyle ResetButtonStyle => _resetButtonStyle.Value;

        private static readonly Lazy<GUIStyle> _tooltipButtonStyle = new(() => new(GUI.skin.button)
        {
            fixedHeight = 25,
            fixedWidth = 16,
            overflow = new(11, 9, 4, 4),
            margin = new(0, 0, -2, 0),
            normal = { background = PicEaseMini_Resources.Icons.Tooltip }
        });
        public static GUIStyle TooltipButtonStyle => _tooltipButtonStyle.Value;

        private static readonly Lazy<GUIStyle> _aspectRatioButtonStyle = new(() => new(GUI.skin.button)
        {
            fixedHeight = 32,
            fixedWidth = 32,
            overflow = new(6, 6, 5, 5),
            margin = new(0, 0, 0, 0),
            normal = { background = PicEaseMini_Resources.Icons.AspectRatio }
        });
        public static GUIStyle AspectRatioButtonStyle => _aspectRatioButtonStyle.Value;

        private static readonly Lazy<GUIStyle> _resolutionRatioButtonStyle = new(() => new(GUI.skin.button)
        {
            fixedHeight = 28,
            fixedWidth = 28,
            overflow = new(10, 10, 9, 9),
            normal = { background = PicEaseMini_Resources.Icons.ResolutionRatio }
        });
        public static GUIStyle ResolutionRatioButtonStyle => _resolutionRatioButtonStyle.Value;
        #endregion

        #region Modifiables
        private static Lazy<GUIStyle> _imageEditorinfoLabelStyle = new(() => CreateImageEditorInfoLabelStyle());
        public static GUIStyle ImageEditorInfoLabelStyle => _imageEditorinfoLabelStyle.Value;
        #endregion
        #endregion

        #region Classes
        private sealed class TooltipPopup : PopupWindowContent
        {
            #region Properties
            private readonly string tooltipText;
            private static readonly GUIStyle style;
            private static readonly Texture2D backgroundTexture;
            private const float maxWidth = 220f;
            private const int fontSize = 13;
            #endregion

            #region Constructor
            static TooltipPopup()
            {
                backgroundTexture = PicEaseMini_Texture.CreateTexture(2, 2, PicEaseMini_Color.GetPrimaryPanelColorBottom());
                style = new(EditorStyles.helpBox)
                {
                    font = PicEaseMini_Resources.Fonts.FontRegular,
                    fontSize = fontSize,
                    alignment = TextAnchor.MiddleLeft,
                    wordWrap = true,
                    padding = new(2, 2, 2, 3),
                    normal =
                    {
                        textColor = PicEaseMini_Color.GetNormalFontColor(),
                        background = backgroundTexture
                    }
                };
            }
            #endregion

            #region Accessor
            public TooltipPopup(string text)
            {
                tooltipText = text;
            }
            #endregion

            #region Override Methods
            public override void OnGUI(Rect rect)
            {
                GUILayout.Label(tooltipText, style);
            }

            public override Vector2 GetWindowSize()
            {
                GUIContent content = new(tooltipText);
                float height = style.CalcHeight(content, maxWidth);
                return new(maxWidth, height);
            }
            #endregion
        }

        private sealed class AspectRatioPopup : PopupWindowContent
        {
            #region Properties
            private static readonly GUIStyle style;
            private static readonly Texture2D backgroundTexture;
            private const float buttonHeight = 25f;
            private const float maxWidth = 120f;
            private static readonly string[] aspectRatios = { "860 x 680", "900 x 700", "1030 x 900", "1200 x 900", "1500 x 900", "1900 x 1000" };
            private static readonly Vector2[] dimensions = { new(860, 680), new(900, 700), new(1030, 900), new(1200, 900), new(1500, 900), new(1900, 1000) };
            private readonly Action<Vector2> onAspectRatioSelected;
            #endregion

            #region Constructor
            static AspectRatioPopup()
            {
                backgroundTexture = PicEaseMini_Texture.CreateTexture(2, 2, PicEaseMini_Color.GetWindowBackgroundPanelColorInner());
                style = new(EditorStyles.helpBox)
                {
                    font = PicEaseMini_Resources.Fonts.FontRegular,
                    fontSize = 12,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true,
                    padding = new(2, 2, 2, 2),
                    normal =
                    {
                        textColor = PicEaseMini_Color.GetNormalFontColor(),
                        background = backgroundTexture
                    }
                };
            }

            public AspectRatioPopup(Action<Vector2> onAspectRatioSelected)
            {
                this.onAspectRatioSelected = onAspectRatioSelected;
            }
            #endregion

            #region Override Methods
            public override void OnGUI(Rect rect)
            {
                for (int i = 0; i < aspectRatios.Length; i++)
                {
                    if (GUILayout.Button(aspectRatios[i], style, GUILayout.Height(buttonHeight)))
                    {
                        onAspectRatioSelected(dimensions[i]);
                        editorWindow.Close();
                    }
                }
            }

            public override Vector2 GetWindowSize()
            {
                float popupHeight = (aspectRatios.Length * buttonHeight) + 15;
                return new(maxWidth, popupHeight);
            }
            #endregion
        }

        private sealed class ResolutionPopup : PopupWindowContent
        {
            #region Properties
            private static readonly GUIStyle style;
            private static readonly Texture2D backgroundTexture;
            private const float buttonHeight = 25f;
            private const float maxWidth = 200f;
            private static readonly string[] resolutionLabels =
            {
            "1K (HD) - 1280 x 720",
            "1K (Full HD) - 1920 x 1080",
            "2K (DCI) - 2048 x 1080",
            "2K (QHD) - 2560 x 1440",
            "4K (UHD) - 3840 x 2160",
            "4K (DCI) - 4096 x 2160",
            "5K - 5120 x 2880",
            "6K - 6144 x 3160",
            "6K - 6144 x 3456",
            "8K (UHD) - 7680 x 4320",
            "8K (DCI) - 8192 x 4320",
            "10K - 10240 x 4320",
            "12K - 12288 x 6480",
            "16K - 16360 x 8640"
            };
            private static readonly Vector2[] resolutionDimensions =
            {
            new(1280, 720),
            new(1920, 1080),
            new(2048, 1080),
            new(2560, 1440),
            new(3840, 2160),
            new(4096, 2160),
            new(5120, 2880),
            new(6144, 3160),
            new(6144, 3456),
            new(7680, 4320),
            new(8192, 4320),
            new(10240, 4320),
            new(12288, 6480),
            new(16360, 8640)
            };
            private readonly Action<Vector2> onResolutionSelected;
            #endregion

            #region Constructor
            static ResolutionPopup()
            {
                backgroundTexture = PicEaseMini_Texture.CreateTexture(2, 2, PicEaseMini_Color.GetWindowBackgroundPanelColorInner());
                style = new GUIStyle(EditorStyles.helpBox)
                {
                    font = PicEaseMini_Resources.Fonts.FontRegular,
                    fontSize = 12,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true,
                    padding = new RectOffset(2, 2, 2, 2),
                    normal =
                    {
                        textColor = PicEaseMini_Color.GetNormalFontColor(),
                        background = backgroundTexture
                    }
                };
            }

            public ResolutionPopup(Action<Vector2> onResolutionSelected)
            {
                this.onResolutionSelected = onResolutionSelected;
            }
            #endregion

            #region Override Methods
            public override void OnGUI(Rect rect)
            {
                for (int i = 0; i < resolutionLabels.Length; i++)
                {
                    if (GUILayout.Button(resolutionLabels[i], style, GUILayout.Height(buttonHeight)))
                    {
                        onResolutionSelected(resolutionDimensions[i]);
                        editorWindow.Close();
                    }
                }
            }

            public override Vector2 GetWindowSize()
            {
                float popupHeight = (resolutionLabels.Length * buttonHeight) + 30;
                return new Vector2(maxWidth, popupHeight);
            }
            #endregion
        }

        private sealed class PatchNotesPopup : PopupWindowContent
        {
            private Vector2 scrollPosition;
            private static readonly Texture2D backgroundTexture;
            private readonly string patchNotes;
            private static readonly GUIStyle notesStyle;

            static PatchNotesPopup()
            {
                backgroundTexture = PicEaseMini_Texture.CreateTexture(2, 2, PicEaseMini_Color.GetPrimaryPanelColorBottom());
                notesStyle = new GUIStyle(EditorStyles.wordWrappedLabel)
                {
                    font = PicEaseMini_Resources.Fonts.FontRegular,
                    fontSize = 12,
                    richText = true,
                    padding = new(5, 5, 5, 5),
                    normal = { textColor = PicEaseMini_Color.GetNormalFontColor(), background = backgroundTexture },
                };
            }

            public PatchNotesPopup(string patchNotes)
            {
                this.patchNotes = patchNotes;
            }

            public override void OnGUI(Rect rect)
            {
                GUI.DrawTexture(rect, backgroundTexture, ScaleMode.StretchToFill);
                scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                GUILayout.Label(patchNotes, notesStyle);
                EditorGUILayout.EndScrollView();
            }

            public override Vector2 GetWindowSize()
            {
                return new Vector2(300f, 150f);
            }
        }
        #endregion

        #region Methods
        public static void DrawLabel(string text, GUIStyle style, int letterSpacing = 1)
        {
            string spacedText = AddLetterSpacing(text, letterSpacing);
            GUILayout.Label(spacedText, style);
        }

        public static void DrawLine(float lineWidthPercent = 1f, float thickness = 2f, float padding = 6f, float verticalOffset = 0f, bool fromLeft = true, bool fullLine = true)
        {
            Rect rect = GUILayoutUtility.GetLastRect();
            float lineY = rect.yMax - 1f + verticalOffset;

            float availableWidth = rect.width - 2 * padding;
            float lineWidth = fullLine ? availableWidth : availableWidth * lineWidthPercent;

            Vector2 start, end;
            if (fromLeft)
            {
                start = new(rect.x + padding, lineY);
                end = new(start.x + lineWidth, lineY);
            }
            else
            {
                end = new(rect.xMax - padding, lineY);
                start = new(end.x - lineWidth, lineY);
            }

            Handles.BeginGUI();
            Handles.color = PicEaseMini_Color.GetNormalFontColorFaded();
            Handles.DrawAAPolyLine(thickness, new Vector3(start.x, start.y), new Vector3(end.x, end.y));
            Handles.EndGUI();
        }

        public static float DrawFloatSlider(string label, float value, float leftValue, float rightValue, float defaultValue)
        {
            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(label, LayoutLabel, GUILayout.ExpandWidth(true));

            EditorGUILayout.BeginHorizontal();
            float newValue = EditorGUILayout.Slider(value, leftValue, rightValue);
            GUILayout.Space(3);
            if (GUILayout.Button(string.Empty, ResetButtonStyle))
            {
                newValue = defaultValue;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
            return newValue;
        }

        public static bool DrawToggle(string label, float labelWidth, bool value, bool defaultValue, bool showTooltip = false, string tooltipText = "")
        {
            EditorGUILayout.BeginHorizontal();

            if (showTooltip)
            {
                DrawTooltipPopup(tooltipText);
            }

            EditorGUILayout.LabelField(label, LayoutLabel, GUILayout.Width(labelWidth));
            bool newValue = EditorGUILayout.Toggle(value, GUILayout.ExpandWidth(true));

            GUILayout.Space(3);
            if (GUILayout.Button(string.Empty, ResetButtonStyle))
            {
                newValue = defaultValue;
            }

            EditorGUILayout.EndHorizontal();
            return newValue;
        }

        public static int DrawIntSlider(string label, float labelWidth, int value, int leftValue, int rightValue, int defaultValue, bool showTooltip = false, string tooltipText = "")
        {
            EditorGUILayout.BeginHorizontal();

            if (showTooltip)
            {
                DrawTooltipPopup(tooltipText);
            }

            EditorGUILayout.LabelField(label, LayoutLabel, GUILayout.Width(labelWidth));
            int newValue = EditorGUILayout.IntSlider(value, leftValue, rightValue, GUILayout.ExpandWidth(true));

            GUILayout.Space(3);
            if (GUILayout.Button(string.Empty, ResetButtonStyle))
            {
                newValue = defaultValue;
            }

            EditorGUILayout.EndHorizontal();
            return newValue;
        }

        public static Color DrawColorField(string label, float labelWidth, Color value, Color defaultValue, bool showTooltip = false, string tooltipText = "")
        {
            EditorGUILayout.BeginHorizontal();

            if (showTooltip)
            {
                DrawTooltipPopup(tooltipText);
            }

            EditorGUILayout.LabelField(label, LayoutLabel, GUILayout.Width(labelWidth));
            Color newColor = EditorGUILayout.ColorField(value, GUILayout.ExpandWidth(true));

            GUILayout.Space(3);
            if (GUILayout.Button(string.Empty, ResetButtonStyle))
            {
                newColor = defaultValue;
            }

            EditorGUILayout.EndHorizontal();
            return newColor;
        }

        public static string DrawStringField(string label, float labelWidth, string value, string defaultValue, bool showTooltip = false, string tooltipText = "")
        {
            EditorGUILayout.BeginHorizontal();

            if (showTooltip)
            {
                DrawTooltipPopup(tooltipText);
            }

            EditorGUILayout.LabelField(label, LayoutLabel, GUILayout.Width(labelWidth));

            EditorGUILayout.BeginHorizontal();
            string newValue = EditorGUILayout.TextField(value);
            GUILayout.Space(3);
            if (GUILayout.Button(string.Empty, ResetButtonStyle))
            {
                newValue = defaultValue;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
            return newValue;
        }

        public static int DrawPopup(string label, float labelWidth, int selectedIndex, string[] options, int defaultValue)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(label, LayoutLabel, GUILayout.Width(labelWidth));

            int newIndex = EditorGUILayout.Popup(selectedIndex, options, GUILayout.ExpandWidth(true));
            GUILayout.Space(3);
            if (GUILayout.Button(string.Empty, ResetButtonStyle))
            {
                newIndex = defaultValue;
            }

            EditorGUILayout.EndHorizontal();
            return newIndex;
        }

        public static int DrawIntField(string label, float labelWidth, int value, int defaultValue, bool showTooltip = false, string tooltipText = "")
        {
            EditorGUILayout.BeginHorizontal();

            if (showTooltip)
            {
                DrawTooltipPopup(tooltipText);
            }

            EditorGUILayout.LabelField(label, LayoutLabel, GUILayout.Width(labelWidth));

            EditorGUILayout.BeginHorizontal();
            int newValue = EditorGUILayout.IntField(value);
            GUILayout.Space(3);
            if (GUILayout.Button(string.Empty, ResetButtonStyle))
            {
                newValue = defaultValue;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
            return newValue;
        }

        public static T DrawEnumPopup<T>(string label, float labelWidth, T selectedEnum, T defaultEnum, bool showTooltip = false, string tooltipText = "") where T : Enum
        {
            EditorGUILayout.BeginHorizontal();

            if (showTooltip)
            {
                DrawTooltipPopup(tooltipText);
            }

            EditorGUILayout.LabelField(label, LayoutLabel, GUILayout.Width(labelWidth));
            T newEnum = (T)EditorGUILayout.EnumPopup(selectedEnum, GUILayout.ExpandWidth(true));

            GUILayout.Space(3);
            if (GUILayout.Button(string.Empty, ResetButtonStyle))
            {
                newEnum = defaultEnum;
            }

            EditorGUILayout.EndHorizontal();
            return newEnum;
        }

        public static void DrawAspectRatioButton(Action<Vector2> onAspectRatioSelected)
        {
            DrawAspectRatioPopup(onAspectRatioSelected);
        }

        public static void DrawResolutionButton(Action<Vector2> onResolutionSelected)
        {
            DrawResolutionPopup(onResolutionSelected);
        }
        #endregion

        #region Operations
        public static void DrawTooltipPopup(string tooltipText)
        {
            Rect buttonRect = GUILayoutUtility.GetRect(TooltipButtonStyle.fixedWidth, TooltipButtonStyle.fixedHeight, TooltipButtonStyle, GUILayout.ExpandWidth(false));
            buttonRect.x -= 2;
            buttonRect.y -= 1;

            if (GUI.Button(buttonRect, GUIContent.none, TooltipButtonStyle))
            {
                Rect popupRect = new(buttonRect.x, buttonRect.y + buttonRect.height + 4, 0, 0);
                PopupWindow.Show(popupRect, new TooltipPopup(tooltipText));
            }
            GUILayout.Space(2);
        }

        private static void DrawAspectRatioPopup(Action<Vector2> onAspectRatioSelected)
        {
            Rect buttonRect = GUILayoutUtility.GetRect(AspectRatioButtonStyle.fixedWidth, AspectRatioButtonStyle.fixedHeight, AspectRatioButtonStyle, GUILayout.ExpandWidth(false));
            buttonRect.x -= 5;
            buttonRect.y -= 4;

            if (GUI.Button(buttonRect, GUIContent.none, AspectRatioButtonStyle))
            {
                Rect popupRect = new(buttonRect.x, buttonRect.y + buttonRect.height + 4, 0, 0);
                PopupWindow.Show(popupRect, new AspectRatioPopup(onAspectRatioSelected));
            }
            GUILayout.Space(2);
        }

        private static void DrawResolutionPopup(Action<Vector2> onResolutionSelected)
        {
            Rect buttonRect = GUILayoutUtility.GetRect(ResolutionRatioButtonStyle.fixedWidth, ResolutionRatioButtonStyle.fixedHeight, ResolutionRatioButtonStyle, GUILayout.ExpandWidth(false));
            buttonRect.x -= 30;
            buttonRect.y -= 6;

            if (GUI.Button(buttonRect, GUIContent.none, ResolutionRatioButtonStyle))
            {
                Rect popupRect = new(buttonRect.x, buttonRect.y + buttonRect.height + 4, 0, 0);
                PopupWindow.Show(popupRect, new ResolutionPopup(onResolutionSelected));
            }
            GUILayout.Space(2);
        }

        public static void DrawPatchNotesButton(string patchNotes)
        {
            Rect buttonRect = GUILayoutUtility.GetRect(new("patch notes"), PatchNotesButton, GUILayout.Width(70));

            if (GUI.Button(buttonRect, "patch notes", PatchNotesButton))
            {
                Rect popupRect = new(buttonRect.x + 24, buttonRect.y + buttonRect.height + 8, 0, 0);
                PopupWindow.Show(popupRect, new PatchNotesPopup(patchNotes));
            }
        }
        #endregion

        #region Helpers
        private static string AddLetterSpacing(string input, int spacing)
        {
            string spaceStr = new(' ', spacing);
            string[] lines = input.Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                System.Text.StringBuilder result = new();
                bool insideTag = false;
                char previousChar = '\0';

                foreach (char c in lines[i])
                {
                    if (c == '<') insideTag = true;
                    if (previousChar != '\0') result.Append(previousChar);

                    if (!insideTag && previousChar != '\0' && previousChar != '>' && previousChar != ' ')
                    {
                        result.Append(spaceStr);
                    }

                    if (c == '>') insideTag = false;
                    previousChar = c;
                }

                if (previousChar != '\0') result.Append(previousChar);

                lines[i] = result.ToString();
            }

            return string.Join("\n", lines);
        }
        #endregion

        #region Modifiables
        private static GUIStyle CreateImageEditorInfoLabelStyle()
        {
            return new()
            {
                font = PicEaseMini_Resources.Fonts.FontRegular,
                fontSize = PicEaseMini_Settings.ImageEditorInfoLabelFontSize,
                fixedHeight = PicEaseMini_Window.ImageInfoLabelHeight,
                fontStyle = FontStyle.Normal,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = PicEaseMini_Settings.ImageEditorInfoLabelFontColor }
            };
        }

        public static void RefreshImageEditorInfoLabelStyle()
        {
            _imageEditorinfoLabelStyle = new(() => CreateImageEditorInfoLabelStyle());
        }
        #endregion
    }
}
#endif