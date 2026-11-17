// The Hollow Manor - Comfort Vignette shader
// Draws a soft dark ring around the edge of the player's view.
// Works in URP and Built-in, and supports Quest single-pass / multiview stereo.
Shader "HollowManor/ComfortVignette"
{
    Properties
    {
        _Color   ("Color", Color) = (0, 0, 0, 1)
        _Radius  ("Radius", Float) = 1.6
        _Feather ("Feather", Float) = 0.2
    }

    SubShader
    {
        Tags { "Queue" = "Overlay+100" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            fixed4 _Color;
            float _Radius;
            float _Feather;

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv * 2.0 - 1.0;   // -1..1, centre of view = 0
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float d = length(i.uv);
                float a = smoothstep(_Radius - _Feather, _Radius, d);
                return fixed4(_Color.rgb, a * _Color.a);
            }
            ENDCG
        }
    }
}
