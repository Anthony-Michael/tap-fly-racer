Shader "DragFlyRacer/SpeedlinesUnlit"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_Color ("Color", Color) = (1,1,1,0.5)
		_Scroll ("Scroll", Vector) = (0, 0.3, 0, 0)
	}
	SubShader
	{
		Tags { "RenderType"="Transparent" "Queue"="Transparent" }
		Blend SrcAlpha OneMinusSrcAlpha
		ZWrite Off
		Cull Off

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
			float4 _MainTex_ST;
			float4 _Color;
			float4 _Scroll; // xy speed

			struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
			struct Varyings { float4 positionHCS : SV_POSITION; float2 uv : TEXCOORD0; };

			Varyings vert (Attributes v)
			{
				Varyings o; o.positionHCS = TransformObjectToHClip(v.positionOS.xyz); o.uv = TRANSFORM_TEX(v.uv, _MainTex); return o;
			}

			float4 frag (Varyings i) : SV_Target
			{
				float2 uv = i.uv + _Scroll.xy * _Time.y;
				float4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv) * _Color;
				return col;
			}
			ENDHLSL
		}
	}
}
