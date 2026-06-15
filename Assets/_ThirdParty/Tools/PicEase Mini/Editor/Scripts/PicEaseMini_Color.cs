#if UNITY_EDITOR
using System;
using System.Globalization;
using UnityEngine;

namespace Verpha.PicEaseMini
{
    internal static class PicEaseMini_Color
    {
        #region Properties
        #region Dark Theme
        public static readonly Color NormalFontColorDark = HexToColor("#F5F5F5");
        public static readonly Color HoverFontColorDark = HexToColor("#F5F5F5AA");
        public static readonly Color ActiveFontColorDark = HexToColor("#F5F5F555");
        public static readonly Color NormalFontColorFadedDark = HexToColor("#F5F5F580");
        public static readonly Color PrimaryPanelColorTopDark = HexToColor("#050505");
        public static readonly Color PrimaryPanelColorBottomDark = HexToColor("#0A0A0A");
        public static readonly Color WindowBackgroundPanelColorInnerDark = HexToColor("#000000");
        public static readonly Color WindowBackgroundPanelColorOuterDark = HexToColor("#030303");
        #endregion

        #region Light Theme
        public static readonly Color NormalFontColorLight = HexToColor("#282828");
        public static readonly Color HoverFontColorLight = HexToColor("#282828AA");
        public static readonly Color ActiveFontColorLight = HexToColor("#28282855");
        public static readonly Color NormalFontColorFadedLight = HexToColor("#28282880");
        public static readonly Color PrimaryPanelColorTopLight = HexToColor("#FAFAFA");
        public static readonly Color PrimaryPanelColorBottomLight = HexToColor("#F5F5F5");
        public static readonly Color WindowBackgroundPanelColorInnerLight = HexToColor("#FFFFFF");
        public static readonly Color WindowBackgroundPanelColorOuterLight = HexToColor("#FCFCFC");
        #endregion
        #endregion

        #region Getters
        public static Color GetNormalFontColor()
        {
            return PicEaseMini_Session.IsProSkin ? NormalFontColorDark : NormalFontColorLight;
        }

        public static Color GetHoverFontColor()
        {
            return PicEaseMini_Session.IsProSkin ? HoverFontColorDark : HoverFontColorLight;
        }

        public static Color GetActiveFontColor()
        {
            return PicEaseMini_Session.IsProSkin ? ActiveFontColorDark : ActiveFontColorLight;
        }

        public static Color GetNormalFontColorFaded()
        {
            return PicEaseMini_Session.IsProSkin ? NormalFontColorFadedDark : NormalFontColorFadedLight;
        }

        public static Color GetPrimaryPanelColorTop()
        {
            return PicEaseMini_Session.IsProSkin ? PrimaryPanelColorTopDark : PrimaryPanelColorTopLight;
        }

        public static Color GetPrimaryPanelColorBottom()
        {
            return PicEaseMini_Session.IsProSkin ? PrimaryPanelColorBottomDark : PrimaryPanelColorBottomLight;
        }

        public static Color GetWindowBackgroundPanelColorInner()
        {
            return PicEaseMini_Session.IsProSkin ? WindowBackgroundPanelColorInnerDark : WindowBackgroundPanelColorInnerLight;
        }

        public static Color GetWindowBackgroundPanelColorOuter()
        {
            return PicEaseMini_Session.IsProSkin ? WindowBackgroundPanelColorOuterDark : WindowBackgroundPanelColorOuterLight;
        }
        #endregion

        #region Methods
        public static Color HexToColor(string hex)
        {
            try
            {
                hex = hex.Replace("0x", "").Replace("#", "");
                byte a = 255;
                byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
                byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
                byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
                if (hex.Length == 8)
                {
                    a = byte.Parse(hex.Substring(6, 2), NumberStyles.HexNumber);
                }
                return new Color32(r, g, b, a);
            }
            catch (Exception ex)
            {
                Debug.LogError("Color parsing failed: " + ex.Message);
                return Color.white;
            }
        }
        #endregion
    }
}
#endif