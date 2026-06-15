#if UNITY_EDITOR
using UnityEditor;

namespace Verpha.PicEaseMini
{
    [InitializeOnLoad]
    internal static class PicEaseMini_Initializer
    {
        static PicEaseMini_Initializer()
        {
            PicEaseMini_Session.Initialize();
            if (!PicEaseMini_Session.instance.IsInitialized)
            {
                PicEaseMini_Settings.Initialize();
                PicEaseMini_Session.instance.IsInitialized = true;
            }
        }
    }
}
#endif