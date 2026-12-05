Shader "Unlit/FillShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Pixels("Pixels in a quad", Float) = 128
        _StartPoint("Fill start point", Vector) = (0,0,0,0)
    }
    SubShader
    {
        ZTest Always Cull Off ZWrite Off
		Fog{ Mode off }

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct vertInput
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct vertOutput
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            uniform float _Pixels;
            uniform half2 _StartPoint;

            vertOutput vert (vertInput v)
            {
                vertOutput o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (vertOutput i) : COLOR
            {
                fixed2 uv = round(i.uv * _Pixels)/_Pixels;

                half s = 1 / _Pixels;

                float cl = tex2D(_MainTex, uv + fixed2(-s, 0)).r;	// Centre Left
				float tc = tex2D(_MainTex, uv + fixed2(-0, -s)).r;	// Top Centre
				float cc = tex2D(_MainTex, uv + fixed2(0, 0)).r;	// Centre Centre
				float bc = tex2D(_MainTex, uv + fixed2(0, +s)).r;	// Bottom Centre
				float cr = tex2D(_MainTex, uv + fixed2(+s, 0)).r;	// Centre Right

                if (cl + tc + bc + cr < 4)
                    cc = 0;

                if (uv.r + uv.g == 0)
                    cc = 0;

                return float4(cc,cc,cc,1);
            }
            ENDCG
        }
    }
}
