// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Unlit/NeochromeShader"
{
	Properties {
		MyColor ("My Colour", vector) = (0,1,0,1)
	}

	SubShader {
	
		Pass{
			CGPROGRAM

			#pragma vertex vert 
			#pragma fragment frag 

			struct vertInput {
				float4 pos : POSITION;
				float3 normal : NORMAL;
				float4 uv1 : TEXCOORD1;
				float3 uv2 : TEXCOORD2;
			};

			struct vertOutput {
				float4 pos : SV_POSITION;
				float4 worldpos : TEXCOORD1;
				float3 viewDir : TEXCOORD2;
				float3 normal : NORMAL; 
			};

			half4 MyColor;

			vertOutput vert(vertInput input){
				vertOutput o;
				o.pos = UnityObjectToClipPos(input.pos);
				o.worldpos = mul(unity_ObjectToWorld, input.pos);
				//o.viewDir = normalize(UnityWorldSpaceViewDir(o.worldpos));
				//o.normal = UnityObjectToWorldNormal(input.normal);

				return o; 
			};

			half4 frag(vertOutput output) : COLOR {
				//half cosAng = dot(output.viewDir,output.normal);
				return MyColor;
			}
			ENDCG
		}

	}
}
