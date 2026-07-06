Shader "Custom/CartoonShader"
{
    Properties
    {
        _MainColor ("Main Color", Color) = (1,1,0,1)
        _LightColor ("Light Color", Color) = (1,1,1,1)
        _DarkColor ("Dark Color", Color) = (0,0,0,1)
        _Threshold ("Threshold", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 normalDir : TEXCOORD0;
            };

            fixed4 _MainColor;
            fixed4 _LightColor;
            fixed4 _DarkColor;
            float _Threshold;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normalDir = normalize(mul(v.normal, (float3x3)unity_WorldToObject));
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 计算法线和光源方向的点积
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float diff = max(0, dot(i.normalDir, lightDir));

                // 使用Threshold来决定颜色
                fixed4 color = (diff > _Threshold) ? _LightColor : _DarkColor;
                return color * _MainColor;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}