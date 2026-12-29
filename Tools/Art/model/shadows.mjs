import {group as G,box as B,cylinder as C,ring as O,ball as S,wire as W,rod as R,both,T,TAU,face,wheel,star} from './parts.mjs'
const teal='#315569',brass='#be7140',glow='!#ffc157',indigo='#2c2447',dark='#151630',red='#a9414c',wood='#853941',cream='#eed4a7'
function moth(g){
 const joints={}
 S(g,0,.02,.05,.49,1.17,.385,dark,2)
 for(let i=0;i<6;i++)S(g,0,.38-i*.253,.054,.463-i*.039,.191,.415-i*.038,i%2?teal:indigo)
 S(g,0,.65,.081,.59,.614,.521,teal,2)
 for(let k of both){
  const wing=G(g,k*.21,.15,-.08);joints[k===1?'R':'L']=wing
  for(const row of [0,1]){
   let points=row===0?[[.104,.117],[.574,1.061],[1.75,1.824],[2.552,1.949],[2.192,.83],[1.436,-.12],[.6,-.49]]:[[.222,-.123],[1.656,.101],[2.047,-.694],[1.823,-1.392],[1.161,-1.068],[.649,-1.56],[.219,-.732]]
   let center=row===0?[1.28,.54]:[1.03,-.59]
   for(let i=0;i<7;i++){
    const a=points[i],b=points[(i+1)%7]
    face(wing,[[k*center[0],center[1],.138],[k*a[0],a[1],0],[k*b[0],b[1],0]],i%2?indigo:'#48305c')
    R(wing,[k*a[0],a[1],.03],[k*b[0],b[1],.03],.024,row===0?brass:teal,5)
    R(wing,[k*center[0],center[1],.142],[k*a[0],a[1],.03],.013,teal,5)
   }
   O(wing,k*center[0],center[1],.15,row?.238:.456,.04,brass)
   S(wing,k*center[0],center[1],.163,row?.18:.27,row?.18:.33,.051,dark,1)
   S(wing,k*center[0],center[1],.226,row?.057:.09,row?.093:.164,.023,glow)
  }
  S(g,k*.263,.734,.534,.14,.221,.104,glow)
  W(g,[[k*.15,.937,.17],[k*.31,1.41,.16],[k*.787,1.623,.29],[k*.954,1.592,.326]],.03,brass)
  S(g,k*.967,1.596,.326,.067,.067,.067,glow)
 }
 return joints
}
function projection(g){
 C(g,0,1.154,0,1.139,2.242,indigo,12,.539)
 for(let j=0;j<8;j++)C(g,0,.19+j*.197,0,1.135-j*.047,.072,j%2?teal:dark,12)
 B(g,0,2.48,0,1.859,1.291,1.103,teal)
 wheel(g,0,2.412,.673,.427,.385,brass)
 wheel(g,0,2.412,.925,.315,.187,glow)
 for(const s of both){
  wheel(g,s*.729,3.491,0,.676,.296,brass)
  for(let j=0;j<6;j++)wheel(g,s*.729+Math.sin(j*TAU/6)*.415,3.491+Math.cos(j*TAU/6)*.415,.188,.146,.04,dark)
  wheel(g,s*.729,3.491,.189,.119,.065,glow)
  W(g,[[s*.518,1.994,0],[s*1.56,2.23,-.05],[s*1.713,1.41,.452],[s*1.271,.71,.827]],.138,indigo)
  S(g,s*1.271,.71,.827,.267,.303,.316,cream)
 }
}
function hush(g){
 for(let i=0;i<15;i++){
  const a=i*TAU/15,c=Math.cos(a),s=Math.sin(a)
  S(g,s*.872,1.437+.39*Math.sin(7*i),c*.663,.357,1.661,.34,i%2?dark:indigo,1).rotation.z=s*.33
 }
 S(g,0,3.056,0,1.254,1.454,1.008,dark,2)
 S(g,0,3.049,.537,.988,1.119,.692,'#0a1021',2)
 O(g,0,3.345,.113,1.661,.041,brass,48)
 for(const s of both){
  S(g,s*.269,3.017,1.191,.057,.158,.048,'!#afeafd')
  W(g,[[s*.652,2.64,.072],[s*1.354,2.12,.158],[s*2.084,2.826,.497],[s*2.732,3.613,.744]],.157,indigo)
  for(let j=0;j<5;j++)S(g,s*(2.32+.117*j),3.66+.072*j,.682-.03*j,.064,.337,.085,dark)
 }
}
function phone(g){
 B(g,0,.625,0,.17,1.25,.16,teal)
 B(g,0,1.154,0,1.235,.164,.813,brass)
 B(g,0,1.337,0,.976,.265,.685,red,.218)
 O(g,0,1.486,.15,.187,.039,cream,16,true)
 W(g,[[-.464,1.645,-.14],[-.25,1.784,-.13],[.25,1.784,-.13],[.464,1.645,-.14]],.121,red)
 for(let s of both)C(g,s*.414,1.607,-.14,.187,.153,wood,12,.156)
}
function bulb(g){
 C(g,0,.096,0,.27,.194,teal,10,.201);C(g,0,.289,0,.12,.37,brass)
 S(g,0,.642,0,.293,.371,.281,glow,2)
}
function pillar(g){
 C(g,0,2.46,0,.163,4.923,wood,9,.124)
 B(g,0,4.475,0,2.912,.199,.218,brass)
 for(let s of both){
  R(g,[0,3.61,0],[s*.896,4.39,0],.057,teal)
  C(g,s*1.293,4.669,0,.081,.521,teal)
  for(let n=0;n<3;n++)C(g,s*1.293,4.662+n*.125,0,.143,.044,cream)
 }
 R(g,[0,3.477,0],[-1.02,3.891,0],.064,teal)
 C(g,-1.024,3.739,0,.331,.231,teal,10,.118);S(g,-1.021,3.592,0,.152,.132,.152,glow)
}
function book(g){
 for(const s of both){
  B(g,.334*s,.083,0,.683,.112,.959,wood,0,0,s*.153)
  B(g,.334*s,.164,0,.641,.101,.894,cream,0,0,s*.153)
  for(let i=0;i<5;i++)B(g,.334*s,.218,-.287+i*.123,.416,.007,.015,teal,0,0,s*.153)
 }
}
function beech(g){
 C(g,0,.76,0,.187,1.52,wood,7,.134)
 for(let i=0;i<4;i++)C(g,0,1.75+i*.997,0,1.618-.244*i,2.522,i%2?'#1b4352':'#1e5c63',8,.029)
}
export const shadows={Moth:moth,Projector:projection,Hush:hush,Phone:phone,Bulb:bulb,Pole:pillar,Book:book,Fir:beech}
