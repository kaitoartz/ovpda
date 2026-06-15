#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Verpha.PicEaseMini
{
    internal class PicEaseMini_Session : ScriptableSingleton<PicEaseMini_Session>
    {
        #region Properties
        public bool IsInitialized = false;
        public static bool IsProSkin = false;
        public bool IsPatchNotesLoaded = false;
        public string PatchNotesContent = string.Empty;
        public bool IsComputeShaderImageProcessingLoaded = false;
        public bool IsComputeShaderMapGeneratorLoaded = false;
        public ComputeShader ComputeShaderImage = null;
        public Font FallbackFont = null;
        public Texture2D FallbackTexture2D = null;
        #endregion

        #region Initialization
        public static void Initialize()
        {
            IsProSkin = EditorGUIUtility.isProSkin;
        }
        #endregion
    }
}
#endif