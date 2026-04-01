Shader "Custom/Blend" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_MainTex ("Main Albedo (RGB)", 2D) = "white" {}
		_SecTex ("Sec Albedo (RGB)", 2D) = "white" {}

		_TimeScale ("Time scale value", float) = 0.8
		_MinStep ("Min Step value", float) = 0.3
		_MaxStep ("Max Step value", float) = 0.7
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200

		CGPROGRAM
		// Physically based Standard lighting model, and enable shadows on all light types
		#pragma surface surf Standard fullforwardshadows

		// Use shader model 3.0 target, to get nicer looking lighting
		#pragma target 3.0

		sampler2D _MainTex;
		sampler2D _SecTex;

		struct Input {
			float2 uv_MainTex;
		};

		half _Glossiness;
		half _Metallic;
		fixed4 _Color;
		float _TimeScale;
		float _MinStep;
		float _MaxStep;
		
		void surf (Input IN, inout SurfaceOutputStandard o) {
			fixed4 t1 = tex2D (_MainTex, IN.uv_MainTex) * _Color;
			fixed4 t2 = tex2D (_SecTex, IN.uv_MainTex) * _Color;

			float time = (sin(_Time.y * _TimeScale) + 1) * 0.5f;
			float blend = smoothstep(_MinStep, _MaxStep, time);

			fixed4 c = lerp (t1, t2, blend);

			o.Albedo = c.rgb;
			o.Alpha = c.a;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
