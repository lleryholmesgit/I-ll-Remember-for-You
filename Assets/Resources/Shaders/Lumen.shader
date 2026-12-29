Shader "Porch/Lumen"
{
    Properties { [Enum(UnityEngine.Rendering.BlendMode)]_Dst ("Destination", Float) = 10 }
    SubShader{
        Tags{"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"}
        Pass {
            ZWrite Off Cull Off Blend SrcAlpha [_Dst]
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct app{float4 pos:POSITION;half4 col:COLOR;};
            struct io{float4 pos:SV_POSITION;half4 col:COLOR;};
            io vert(app v){ io o;o.pos=UnityObjectToClipPos(v.pos);o.col=v.col;return o; }
            half4 frag(io i):SV_Target{return i.col;}
            ENDCG
        }
    }
}
