Shader "Ruanye/Toon"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
        _ShadowColor ("Shadow Color", Color) = (0.55, 0.58, 0.7, 1)
        _ShadowThreshold ("Shadow Threshold", Range(0,1)) = 0.38
        _ShadowSmooth ("Shadow Smooth", Range(0,0.5)) = 0.08
        _Specular ("Specular", Range(0,1)) = 0.12
        _RimColor ("Rim Color", Color) = (1,1,1,1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3.2
        _RimStrength ("Rim Strength", Range(0,1)) = 0.22
        _OutlineColor ("Outline Color", Color) = (0.16, 0.14, 0.18, 1)
        _OutlineWidth ("Outline Width", Range(0, 0.05)) = 0.007
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }

        Pass
        {
            Name "OUTLINE"
            Tags { "LightMode"="Always" }
            Cull Front
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            float _OutlineWidth;
            fixed4 _OutlineColor;
            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct v2f {
                float4 pos : SV_POSITION;
            };
            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float3 norm = normalize(v.normal);
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                float dist = distance(_WorldSpaceCameraPos, world);
                float width = _OutlineWidth * (0.6 + dist * 0.015);
                float4 pos = v.vertex;
                pos.xyz += norm * width;
                o.pos = UnityObjectToClipPos(pos);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target { return _OutlineColor; }
            ENDCG
        }

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode"="ForwardBase" }
            Cull Back
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            fixed4 _ShadowColor;
            float _ShadowThreshold;
            float _ShadowSmooth;
            float _Specular;
            fixed4 _RimColor;
            float _RimPower;
            float _RimStrength;

            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                UNITY_FOG_COORDS(3)
                SHADOW_COORDS(4)
            };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                UNITY_TRANSFER_FOG(o, o.pos);
                TRANSFER_SHADOW(o);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.worldNormal);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 h = normalize(l + v);
                float ndl = dot(n, l);
                float wrap = ndl * 0.5 + 0.5;
                float shadowAtten = SHADOW_ATTENUATION(i);
                float shade = smoothstep(_ShadowThreshold - _ShadowSmooth, _ShadowThreshold + _ShadowSmooth, wrap * shadowAtten);
                fixed4 albedo = tex2D(_MainTex, i.uv) * _Color;
                fixed3 lit = lerp(albedo.rgb * _ShadowColor.rgb, albedo.rgb, shade);
                lit *= _LightColor0.rgb * 0.85 + 0.15;
                float spec = pow(saturate(dot(n, h)), 36.0) * _Specular * shade;
                lit += spec * _LightColor0.rgb;
                float rim = pow(1.0 - saturate(dot(n, v)), _RimPower) * _RimStrength;
                lit += rim * _RimColor.rgb;
                lit += ShadeSH9(float4(n, 1)) * albedo.rgb * 0.25;
                fixed4 col = fixed4(lit, albedo.a);
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
