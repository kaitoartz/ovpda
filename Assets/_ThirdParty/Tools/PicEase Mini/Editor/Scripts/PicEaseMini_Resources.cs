#if UNITY_EDITOR
using System;
using UnityEngine;

namespace Verpha.PicEaseMini
{
    internal static class PicEaseMini_Resources
    {
        private static class ResourceNames
        {
            #region Fonts
            internal const string FontBold = "PicEase Mini Font Bold";
            internal const string FontRegular = "PicEase Mini Font Regular";
            #endregion

            #region Icons
            internal const string IconResetDark = "PicEase Mini Icon Reset Dark";
            internal const string IconTooltipDark = "PicEase Mini Icon Tooltip Dark";
            internal const string IconAspectRatioDark = "PicEase Mini Icon Aspect Ratio Dark";
            internal const string IconResolutionRatioDark = "PicEase Mini Icon Resolution Ratio Dark";
            internal const string IconResetLight = "PicEase Mini Icon Reset Light";
            internal const string IconTooltipLight = "PicEase Mini Icon Tooltip Light";
            internal const string IconAspectRatioLight = "PicEase Mini Icon Aspect Ratio Light";
            internal const string IconResolutionRatioLight = "PicEase Mini Icon Resolution Ratio Light";
            #endregion

            #region Graphics
            internal const string GraphicsTitleDark = "PicEase Mini Graphics Title Dark";
            internal const string GraphicsTitleLight = "PicEase Mini Graphics Title Light";
            #endregion
        }

        #region Classes
        internal static class Fonts
        {
            private static readonly Lazy<Font> _fontBold = new(() => PicEaseMini_Texture.LoadFont(ResourceNames.FontBold));
            public static Font FontBold => _fontBold.Value;

            private static readonly Lazy<Font> _fontRegular = new(() => PicEaseMini_Texture.LoadFont(ResourceNames.FontRegular));
            public static Font FontRegular => _fontRegular.Value;
        }

        internal static class Icons
        {
            private static readonly Lazy<Texture2D> _reset = new(() => PicEaseMini_Texture.LoadTexture(PicEaseMini_Session.IsProSkin ? ResourceNames.IconResetDark : ResourceNames.IconResetLight));
            public static Texture2D Reset => _reset.Value;

            private static readonly Lazy<Texture2D> _tooltip = new(() => PicEaseMini_Texture.LoadTexture(PicEaseMini_Session.IsProSkin ? ResourceNames.IconTooltipDark : ResourceNames.IconTooltipLight));
            public static Texture2D Tooltip => _tooltip.Value;

            private static readonly Lazy<Texture2D> _aspectRatio = new(() => PicEaseMini_Texture.LoadTexture(PicEaseMini_Session.IsProSkin ? ResourceNames.IconAspectRatioDark : ResourceNames.IconAspectRatioLight));
            public static Texture2D AspectRatio => _aspectRatio.Value;

            private static readonly Lazy<Texture2D> _resolutionRatio = new(() => PicEaseMini_Texture.LoadTexture(PicEaseMini_Session.IsProSkin ? ResourceNames.IconResolutionRatioDark : ResourceNames.IconResolutionRatioLight));
            public static Texture2D ResolutionRatio => _resolutionRatio.Value;
        }

        internal static class Graphics
        {
            private static readonly Lazy<Texture2D> _title = new(() => PicEaseMini_Texture.LoadTexture(PicEaseMini_Session.IsProSkin ? ResourceNames.GraphicsTitleDark : ResourceNames.GraphicsTitleLight));
            public static Texture2D Title => _title.Value;
        }
        #endregion
    }
}
#endif