Shader "UI/ChromaKey"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _KeyColor ("Key Color", Color) = (0,1,0,1)
        _Threshold ("Threshold", Range(0,1)) = 0.25
        _Smoothness ("Smoothness", Range(0,0.5)) = 0.1
        _BgColor ("Background Color", Color) = (0.9,0.9,0.9,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };

            sampler2D _MainTex;
            fixed4 _Color, _KeyColor, _BgColor;
            float _Threshold, _Smoothness;

            float2 CbCr(float3 c)
            {
                return float2(dot(c, float3(-0.169, -0.331, 0.5)),
                              dot(c, float3(0.5, -0.419, -0.081)));
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv);
                float d = distance(CbCr(c.rgb), CbCr(_KeyColor.rgb));
                float a = smoothstep(_Threshold, _Threshold + _Smoothness, d);
                return fixed4(lerp(_BgColor.rgb, c.rgb, a) * i.color.rgb,
              lerp(_BgColor.a, 1, a) * i.color.a);
            }
            ENDCG
        }
    }
}