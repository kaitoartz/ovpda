Shader "Custom/VertexColorR"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag            

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = float4(v.color.r, 0, 0, v.color.a);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return float4(i.color.r, 0, 0, i.color.a);
            }
            ENDCG
        }
    }
}
