Shader "Porch/Behind"
{
    SubShader {
        // A fully visible piece of her coat masks deeper pieces of the same rig.
        Pass {
            Cull Off ZWrite Off ZTest LEqual ColorMask 0
            Stencil { Ref 2 Comp Always Pass Replace ReadMask 2 WriteMask 2 }
            Offset -1,-1
            CGPROGRAM
            #include "UnityCG.cginc"
            #pragma vertex v
            #pragma fragment f
            float4 v(float4 p:POSITION):SV_POSITION{return UnityObjectToClipPos(p);}
            half4 f():SV_Target{return 0;}
            ENDCG
        }
        Pass {
            Cull Off ZWrite Off ZTest Greater Blend SrcAlpha OneMinusSrcAlpha
            Stencil { Ref 2 Comp NotEqual Pass Replace ReadMask 2 WriteMask 2 }
            CGPROGRAM
            #include "UnityCG.cginc"
            #pragma vertex v
            #pragma fragment f
            float4 v(float4 p:POSITION):SV_POSITION{return UnityObjectToClipPos(p);}
            half4 f():SV_Target{return half4(1,.78,.27,.86);}
            ENDCG
        }
    }
}
