Shader "Porch/Night"
{
    SubShader {
        Tags{"Queue"="Background" "RenderType"="Background"}
        Pass {
            Cull Off ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Air,_Moonlight;
            half _Exposure;
            struct io {float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
            io vert(float4 v:POSITION){
                io o;o.pos=UnityObjectToClipPos(v);
                o.dir=mul(unity_ObjectToWorld,v).xyz-_WorldSpaceCameraPos.xyz;return o;
            }
            float hash(float2 x){float3 p=frac(float3(x.xyx)*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
            half4 frag(io i):SV_Target{
                float3 r=normalize(i.dir);
                float2 sky=r.xy/max(.35,r.z);
                half3 c=lerp(_Air.rgb*1.23,float3(.063,.107,.217),smoothstep(-.035,.23,r.y));
                c=lerp(c,float3(.015,.029,.099),smoothstep(.19,.61,r.y));
                float2 t=sky*108;
                float2 starid=floor(t);
                float s=hash(starid);
                float d=length(frac(t)-.5+.6*float2(hash(starid.yx)-.5,hash(starid+1.)-.5));
                c+=max(0,.16-d)*step(.918,s)*4.8*(.68+.32*sin(s*852+_Time.y*1.22));
                float moon=length(sky-float2(.241,.219));
                c+=float3(.94,.7,.38)*(.129/(1+moon*moon*154)+.196/(1+moon*moon*570));
                c=lerp(c,half3(1,.923,.737),1-smoothstep(.033,.0338,moon));
                return half4(c*_Exposure,1);
            }
            ENDCG
        }
    }
}
