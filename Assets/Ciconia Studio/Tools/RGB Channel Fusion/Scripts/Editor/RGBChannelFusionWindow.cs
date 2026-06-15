using UnityEditor;
using UnityEngine;


namespace RGBChannelFusionLib
{
    public static class RGBChannelFusionWindow
    {
        private static readonly Vector2 MinSize = new Vector2(600, 800);
        private static readonly Vector2 MaxSize = new Vector2(800, float.MaxValue);


        [MenuItem("Window/Ciconia Studio/RGB ChannelFusion")]
        public static void OpenWindow()
        {
            RGBChannelFusion window = EditorWindow.GetWindow<RGBChannelFusion>();
            window.minSize = MinSize;
            //window.maxSize = MaxSize;
        }
    }

}
