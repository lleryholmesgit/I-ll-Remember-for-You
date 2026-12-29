Shader "Porch/Rain"
{
    SubShader{
        Tags{"Queue"="Geometry-4"}
        Pass{
            Cull Off
            CGPROGRAM
            #include "UnityCG.cginc"
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            float4 _Air,_Road,_LampA,_LampB,_LampC,_HumLight,_GirlLight;
            float _Exposure,_Mist,_Walkway,_Deck,_Set,_PorchTime;
            struct io {float4 pos:SV_POSITION;float3 world:TEXCOORD0;};
            io vert(float4 v:POSITION){
                io o;o.pos=UnityObjectToClipPos(v);o.world=mul(unity_ObjectToWorld,v).xyz;return o;
            }
            float noise(float2 x){
                float3 p=frac(float3(x.xyx)*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);
            }
            float roadMark(float d,float w){return 1-smoothstep(w,w+.016,abs(d));}
            float glow(float2 p,float4 b){
                float2 d=p-b.xz;
                float2 r=d-float2(0,-.7);
                return b.w*(.096/(1+.66*dot(d,d)) + .151/(1+6*r.x*r.x+.875*r.y*r.y));
            }
            half4 frag(io i):SV_Target{
                float2 p=i.world.xz;
                float2 z=p*float2(.72,1.38);
                z.x+=.5*step(.5,frac(z.y*.5));
                float2 brick=abs(frac(z)-.5);
                float mortar=max(brick.x,brick.y);
                half n=noise(floor(z));
                half grit=noise(floor(p*84));
                float rings=length(p*float2(.89,1.055));
                half3 c=_Road.rgb*(.89+.21*n+.19*grit-.24*smoothstep(.469,.5,mortar));
                float2 b=abs(p);
                if(_Walkway>.5){
                    c=lerp(c,c*.47+float3(.01,.058,.034),smoothstep(5.91,6.13,b.x));
                    c+=roadMark(b.x-5.83,.049)*float3(.217,.163,.078);
                    c+=roadMark(b.x-6.063,.025)*float3(.12,.12,.114);
                    c+=roadMark(b.x-.093,.027)*float3(.094,.069,.022);
                }else if(_Deck>.5){
                    float2 d=b-float2(7.3,4.042);
                    float edge=length(max(d,0))+min(max(d.x,d.y),0)-1.13;
                    float gc=saturate(1-smoothstep(.02,.84,edge));
                    c*=.62+.38*gc;
                    half3 accent=half3(.61,.396,.208);
                    c+=accent*(.72*roadMark(edge,.036)+.26*roadMark(edge+.21,.019));
                    c+=accent*(roadMark(rings-2.12,.018)*.17+roadMark(rings-2.26,.015)*.136+roadMark(rings-4.41,.022)*.19);
                    if(_Set==2)c+=accent*.08*max(0,1-rings*.136)*step(0,sin(atan2(p.x,p.y)*12));
                }
                float2 puddle=p+float2(grit*.082+.043*sin(p.y*54),.12*noise(floor(p*float2(5,49))));
                float light=glow(puddle,_LampA)+glow(puddle,_LampB)+glow(puddle,_LampC)+glow(puddle,_GirlLight)+glow(puddle,_HumLight);
                c+=half3(1,.52,.147)*light*(.6+.67*grit);
                c+=half3(.14,.224,.28)*saturate((p.y+2)*.137)*(.23+.21*grit);
                float fog=smoothstep(_Mist+2,_Mist+34,distance(_WorldSpaceCameraPos,i.world));
                return half4(lerp(c,_Air.rgb,fog)*_Exposure,1);
            }
            ENDCG
        }
    }
}
