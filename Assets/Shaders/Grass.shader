Shader "Ruanye/Grass"
{
    Properties
    {
        _Color ("Color", Color) = (0.45, 0.7, 0.28, 1)
        _WindAmp ("Wind Amp", Range(0, 0.5)) = 0.12
        _WindTime ("Wind Time", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="False" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            fixed4 _Color;
            float _WindAmp;
            float _WindTime;

            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct v2f {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
                float3 worldNormal : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                float h = v.vertex.y;
                float t = _WindTime;
                float wave = sin(world.x * 0.85 + t * 1.7) * 0.55 + sin(world.z * 0.62 + t * 1.25 + 1.7) * 0.45;
                world.xz += float2(wave, wave * 0.7) * _WindAmp * h * h * 8.0;
                o.pos = UnityWorldToClipPos(world);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.color = v.color * _Color;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.worldNormal);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float ndl = saturate(dot(n, l) * 0.5 + 0.5);
                fixed3 lit = i.color.rgb * (0.45 + 0.55 * ndl) * (_LightColor0.rgb * 0.7 + 0.3);
                fixed4 col = fixed4(lit, 1);
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
