Shader "Projector/ReplaceColor"
{
	Properties
	{
		_Color ("Main Color", Color) = (1,1,1,1)
		_ShadowTex ("Cookie", 2D) = "gray" {}
	}

	Subshader
	{
		Tags { "RenderType" = "Transparent" "Queue" = "Transparent-1" }
		Pass
		{
			ZWrite Off
			ColorMask RGB
			Blend SrcAlpha OneMinusSrcAlpha
			Offset -1, -1

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#include "UnityCG.cginc"

			struct v2f
			{
				float4 pos : SV_POSITION;
				float4 uvShadow : TEXCOORD0;
				UNITY_FOG_COORDS(1)
			};

			// Set by the Projector component. Replaces the fixed-function
			// "TexGen ObjectLinear" + "Matrix [_Projector]" setup, which no longer does anything.
			float4x4 unity_Projector;
			sampler2D _ShadowTex;
			fixed4 _Color;

			v2f vert (float4 vertex : POSITION)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(vertex);
				o.uvShadow = mul(unity_Projector, vertex);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag (v2f i) : SV_Target
			{
				fixed4 res = tex2Dproj(_ShadowTex, UNITY_PROJ_COORD(i.uvShadow)) * _Color;
				// Same as the old "Fog { Color (0, 0, 0, 0) }": fade the color to black in fog.
				UNITY_APPLY_FOG_COLOR(i.fogCoord, res, fixed4(0, 0, 0, 0));
				return res;
			}
			ENDCG
		}
	}
}
