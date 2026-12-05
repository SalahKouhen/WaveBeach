Shader "Unlit/WaveEqnShader"
{
    Properties
    {
        _MainTex("Current state texture", 2D) = "white" {}
        _PreviousTex("Previous state texture", 2D) = "white" {}
        _Pixels("Pixels in a quad", Float) = 128
        _MousePos("Mouse Position", Vector) = (0,0,0,0)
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
                float3 wPos : TEXCOORD1;	// World position
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _PreviousTex;

            uniform float _Pixels;
            uniform half2 _MousePos;

            vertOutput vert (vertInput v)
            {
                vertOutput o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.wPos = mul(unity_ObjectToWorld, v.vertex).xyz;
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

                float ccm1 = tex2D(_PreviousTex, uv + fixed2(0, 0)).r;

                //I'm getting the uvs for the previous state wrong

                // dispersion equation
                //cc = 0.25*(cl + tc + bc + cr - 4*cc);

                // heat equation
                //cc = cc + 0.25*(cl + tc + bc + cr - 4*cc);

                // i need second time derivative (so previous state texture) to get wave equation
                cc = 0.999*(2*cc - ccm1 + 0.25*(cl + tc + bc + cr - 4*cc));

                if (_MousePos.x != 0)
				    if (distance(i.wPos, _MousePos) < 0.01)
					    cc = 1;

                return float4(cc,cc,cc,1);
            }
            ENDCG
        }
    }
}