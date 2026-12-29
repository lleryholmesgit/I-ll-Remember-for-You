Shader "Porch/Cedar"
{
    Properties {
        _Tint ("Tint",Color) = (1,1,1,1)
        _Pulse ("Hit flash",Float) = 0
        _Dim ("Unlit glass",Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            struct app {float4 vertex: POSITION; float3 normal:NORMAL; float4 color: COLOR;};
            struct v2f {float4 pos:SV_POSITION; half4 col:COLOR0; float3 world:TEXCOORD0;};
            float4 _HumLight,_GirlLight,_LampA,_LampB,_LampC;
            half4 _Tint,_Air,_Moonlight;
            half _Pulse,_Dim,_Mist,_Exposure;
            float pool(float3 w,float4 light) {
                float3 d=light.xyz-w;return light.w/(1.0+dot(d,d)*1.96);
            }
            v2f vert(app v){
                v2f o;
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.pos=UnityObjectToClipPos(v.vertex);
                float3 N=UnityObjectToWorldNormal(v.normal);
                float3 V=normalize(_WorldSpaceCameraPos-o.world);
                half key=saturate(dot(N,float3(-.33,.701,-.63)));
                half back=saturate(dot(N,float3(.39,.59,.71)));
                half side=pow(1-saturate(abs(dot(N,V))),3.2);
                half3 lambert=half3(.41,.43,.55)+key*half3(.67,.58,.43)+_Moonlight.rgb*(.44*back+.18*side);
                half lit=pool(o.world,_GirlLight)+pool(o.world,_HumLight)+
                    pool(o.world,_LampA)+pool(o.world,_LampB)+pool(o.world,_LampC);
                half3 wood=v.color.rgb*_Tint.rgb*lambert+half3(.97,.57,.175)*min(1.87,lit)*(.127+v.color.rgb*.34)*(.49+key*.74);
                half3 diffuse=wood+back*half3(.069,.088,.145)+side*half3(.022,.033,.064);
                half3 lamp=lerp(v.color.rgb*_Tint.rgb*1.127,half3(.19,.255,.31),_Dim);
                o.col=half4(lerp(lerp(diffuse,lamp,v.color.a),half3(1,.832,.56),_Pulse),v.color.a);
                return o;
            }
            half4 frag(v2f i):SV_Target{
                float d=distance(_WorldSpaceCameraPos.xyz,i.world);
                float fog=saturate(max(0,d-_Mist)*.031);
                fog=fog*(1.49-.53*fog);
                half3 color=lerp(i.col.rgb,_Air.rgb,fog*(.965-.256*i.col.a));
                return half4(color*_Exposure,1);
            }
            ENDCG
        }
    }
}
