import {T,group as G,box as B,cylinder as C,ring as O,ball as S,rod as R,wire as W,face,random,TAU as pi2,both as sides,star,wrench} from './parts.mjs'
const coal='#142036',night='#20344a',tree='#195058',teal='#31716d',paint='#72a79a',cream='#ffe3b2',oak='#844436',walnut='#562e32',brass='#c47a3c',rust='#b6433a',gold='#faba56'
const moon='!#ffeaaa',amber='!#ffb147',ice='!#a2f5f6',neon='!#ff5b67'
const cos=Math.cos,sin=Math.sin
function window(g,x,y,z,k=1,glow=amber){
 const a=G(g,x,y,z);a.scale.setScalar(k)
 B(a,0,0,0,1.1,1.65,.14,coal)
 B(a,0,0,.08,.9,1.43,.062,glow)
 for(let side of sides)B(a,side*.54,0,.09,.101,1.65,.14,cream)
 B(a,0,-.784,.09,1.23,.142,.26,paint)
 B(a,0,0,.14,.059,1.44,.051,walnut)
 B(a,0,.199,.14,.91,.077,.05,walnut)
}
function home(p,x,z,k=1,wall=teal,trim=cream,lit=true){
 const a=G(p,x,0,z);a.scale.setScalar(k)
 B(a,0,2.79,-2.4,7.95,5.58,4.8,wall)
 for(let j=1;j<23;j++)B(a,0,j*.24,0,7.96,.034,.046,'#34505a')
 face(a,[[-4,5.5,.035],[4,5.5,.035],[0,8.05,.035]],wall)
 for(const s of sides){
  B(a,s*2.11,6.79,-2.19,5.18,.34,6.07,coal,0,0,-s*.551)
  B(a,s*2.11,6.79,.91,5.18,.21,.16,trim,0,0,-s*.551)
  B(a,s*3.866,2.79,.06,.198,5.62,.184,trim)
  window(a,s*2.51,1.871,.05,1,lit?amber:night)
  window(a,s*2.032,4.57,.05,.86,s<0?night:lit?moon:night)
  for(const d of [2.96,1.51]){
   B(a,d*s,1.644,1.885,.17,2.947,.17,cream)
   B(a,d*s,.643,1.885,.29,.817,.29,oak)
   R(a,[d*s,2.525,1.885],[d*s+.45,3.11,1.885],.055,trim)
  }
  B(a,s*2.25,1.267,1.883,1.47,.12,.154,cream)
  for(let j=0;j<5;j++)B(a,s*(1.68+j*.293),.808,1.883,.08,.91,.08,trim)
 }
 B(a,-2.34,6.93,-3.21,.813,2.12,.86,oak)
 B(a,-2.34,8.01,-3.21,.95,.22,1.01,walnut)
 B(a,0,3.245,1.084,6.93,.244,2.52,oak,.22)
 B(a,0,3.027,2.301,6.97,.163,.151,cream)
 B(a,0,.23,1,6.9,.47,2.34,oak)
 for(let i=0;i<3;i++)B(a,0,.07*(i+1),2.74-.238*i,2.86,.14*(i+1),.4,brass)
 B(a,0,1.61,.148,1.7,2.42,.12,cream)
 B(a,0,1.61,.226,1.478,2.403,.079,rust)
 S(a,.489,1.492,.31,.081,.081,.085,gold)
 for(let j=0;j<3;j++)B(a,(j-1)*.394,2.198,.279,.315,.48,.031,lit?moon:night)
 B(a,1.14,2.24,.161,.378,.574,.306,coal)
 B(a,1.14,2.238,.316,.261,.394,.115,lit?moon:night)
 C(a,1.14,2.6,.258,.29,.206,brass,6,.091)
 O(a,0,6.431,.12,.401,.077,trim,20)
 C(a,0,6.431,.11,.371,.064,lit?amber:coal,20).rotation.x=1.571
 return a
}
function pole(g,x,z,h,d=0){
 const p=G(g,x,0,z);p.rotation.z=d
 C(p,0,h*.5,0,.134,h,oak,9,.102)
 for(const s of sides){
  C(p,0,h-.9+s*.47,0,.155,.102,brass)
  B(p,s*.503,h-.466,0,1.016,.158,.159,brass)
  R(p,[0,h-1.18,0],[s*.751,h-.407,0],.049,walnut)
  C(p,s*.83,h-.19,0,.041,.44,night)
  for(let j=0;j<3;j++)C(p,s*.83,h-.134+j*.1,0,.123,.06,paint,8,.079)
 }
 R(p,[0,h-1.65,0],[-.74,h-1.531,.264],.053,coal)
 C(p,-.756,h-1.602,.292,.25,.18,teal,8,.071)
 S(p,-.756,h-1.692,.292,.142,.125,.142,amber)
}
function grove(g,seed,autumn=false){
 const r=random(seed)
 for(let n=-9;n<10;n++)S(g,n*4,.1,-32+r()*7,6,2+r()*5,4,'#18243e',1)
 for(let j=0;j<113;j++){
  const k=r()*.93+.52,x=(r()-.5)*63,z=-19-r()*10
  const a=G(g,x,0,z);a.scale.setScalar(k)
  C(a,0,1,0,.147,2,walnut,6)
  for(let i=0;i<3;i++)C(a,0,1.81+1.23*i,0,1.59-i*.245,2.89,autumn?['#713035','#954031','#c66337'][i]:['#16293e','#15394a','#174855'][i],7,.02)
 }
}
function fence(g,x,z,len,dir=0){
 const p=G(g,x,0,z);p.rotation.y=dir
 for(let i=0;i<=len;i++){
  const a=G(p,i*.389,0,0)
  B(a,0,.505,0,.296,1.019,.117,paint)
  C(a,0,1.118,0,.18,.205,cream,4,.026).rotation.y=.78
 }
 for(const y of [.33,.8])B(p,len*.194,y,-.078,len*.39,.09,.126,cream)
}
function porch(g){
 grove(g,210)
 home(g,-.15,-9.822,1.035,'#38707b')
 for(const s of sides){
  home(g,s*11,-14,.87,s===1?oak:'#3e6777',paint).rotation.y=-s*.37
  fence(g,s<0?-9.4:2.13,-6.92,18)
  fence(g,s*9.86,-6.61,34,-Math.PI/2)
  pole(g,s*8.723,-5.94,6.44)
  for(let i=0;i<11;i++){
   const z=-5+i
   S(g,s*(10.7+.42*cos(i*18)),.38,z,1,.588+.22*cos(i*7),.791,i%2?tree:teal,1)
  }
 }
 for(let j=0;j<3;j++)W(g,[[-9.26+j*.51,6.6,-5.96],[.02,5.25+j*.21,-6.517],[8.24+j*.51,6.6,-5.933]],.021,coal,22)
 const box=G(g,2.63,0,-6.29)
 B(box,0,.612,0,.148,1.22,.14,walnut);B(box,0,1.286,0,.546,.414,.757,rust)
 C(box,0,1.485,0,.271,.75,rust,10).rotation.x=1.57;B(box,.286,1.555,0,.079,.513,.066,gold)
 B(box,.286,1.78,.062,.079,.156,.24,cream)
}
function car(g,x,z,hue,rot=0){
 const p=G(g,x,0,z);p.rotation.y=rot
 B(p,0,.616,0,2.25,.68,4.49,hue)
 B(p,0,.884,-.257,2.14,.292,3.839,hue)
 B(p,0,1.233,-.409,1.891,.674,2.195,night)
 B(p,0,1.241,.728,1.873,.71,.087,'#41677a',-.439)
 B(p,0,1.632,-.419,1.913,.146,2.191,cream)
 for(let s of sides){
  B(p,s*.92,1.246,.747,.09,.743,.133,cream,-.439)
  B(p,s*.955,1.265,-.171,.078,.63,.117,cream)
  B(p,s*1.126,.76,0,.067,.102,4.41,cream)
  for(let u of sides){
   C(p,s*1.085,.402,u*1.39,.437,.24,coal,16).rotation.z=1.571
   C(p,s*1.212,.402,u*1.39,.295,.042,cream,16).rotation.z=1.571
   C(p,s*1.245,.402,u*1.39,.199,.043,paint,16).rotation.z=1.571
  }
  C(p,s*.824,.764,2.28,.209,.146,moon,14).rotation.x=1.571
 }
 B(p,0,.394,2.311,2.331,.18,.178,paint)
 for(let j=0;j<7;j++)B(p,.134*(j-3),.716,2.269,.061,.364,.085,cream)
}
function drive(g){
 grove(g,1237)
 B(g,0,5.174,-12.51,15.413,7.36,.356,walnut)
 B(g,0,5.174,-12.31,14.92,6.948,.12,'#5989aa')
 B(g,0,5.174,-12.235,14.272,6.201,.064,'!#6c98b1')
 // Silhouettes on the projection screen: cottonwoods, the moon and two children.
 S(g,-3.74,6.15,-12.156,1.432,1.432,.032,moon,2)
 for(let i=-6;i<=6;i++){
   const y=2.2+Math.abs(cos(i))*.722
   S(g,i,y,-12.121,1.046,.774,.05,'#243e55',1)
 }
 for(const s of sides){
  for(let j=0;j<23;j++)S(g,s*(j-11)*.65,5.17+3.52*s,-12.203,.071,.071,.061,amber,0)
  B(g,s*5.92,1.16,-12.52,.313,2.32,.467,coal)
  for(let i=0;i<4;i++)car(g,10.92*s,-7+i*4.776,[rust,teal,brass,paint][i],-s*.419)
  car(g,s*5.85,-9.637,s>0?paint:'#9c4557',-.327*s)
 }
}
function meadow(g){
 grove(g,311)
 home(g,-5.2,-12.21,.825,'#833b39',cream,false)
 const w=G(g,5.74,5.523,-10.81)
 for(const s of sides){
  R(g,[5.74,5.64,-10.87],[5.74+s*1.46,0,-10.87],.096,oak)
  for(let j=0;j<4;j++)R(g,[5.74+s*(1.41-j*.318),j*1.23,-10.914],[5.74-s*(1.11-j*.318),j*1.23+1.21,-10.914],.025,brass)
  fence(g,s<0?-9.42:2.4,-7.83,18,s*.043)
 }
 for(let j=0;j<12;j++){
  const a=G(w);a.rotation.z=j*pi2/12
  R(a,[0,0,0],[0,2.29,0],.024,cream)
  B(a,0,1.813,0,.412,1.08,.052,j%2?paint:cream,0,.357)
 }
 O(w,0,0,.01,2.321,.058,brass,32);S(w,0,0,.025,.35,.35,.18,rust)
 const r=random(54)
 for(const s of sides)for(let j=0;j<125;j++){
  const x=s*(9.65+r()*6),z=-11+r()*21,k=.422+r()
  R(g,[x,0,z],[x-.368,k,z],.027,oak,4)
  S(g,x-.36,k,z,.067,.29,.067,j%2?gold:brass,0).rotation.z=.23
 }
 return {wheel:w}
}
function chair(g,x,z,a=0){
 const p=G(g,x,0,z);p.rotation.y=a
 B(p,0,.716,0,1.022,.175,.911,oak)
 B(p,0,.798,0,.937,.082,.831,rust)
 for(const s of sides){
  for(let u of sides)B(p,s*.392,u<0?.891:.327,u*.344,.097,u<0?1.78:.67,.091,walnut)
  B(p,s*.125,1.294,-.344,.084,.981,.09,brass)
 }
 B(p,0,1.764,-.361,1.072,.208,.177,oak)
}
function dinner(g){
 B(g,0,3.426,-10.474,26.4,7.256,.377,'#6d3934')
 for(let j=-19;j<20;j++)B(g,j*.653,3.571,-10.261,.143,7.018,.05,'#884338')
 for(let i of [-1,1]){
  for(let j=0;j<3;j++)window(g,i*(3.77+j*2.056),3.733,-10.23,1.37,j===0?night:amber)
  B(g,i*10.49,2.712,.197,.173,5.851,21.044,'#58323a')
  for(let j=0;j<30;j++)B(g,i*10.32,2.71,-10.117+j*.68,.084,5.699,.127,oak)
 }
 B(g,0,1.335,-9.92,4.438,2.673,1.463,walnut)
 B(g,0,2.658,-9.933,5.014,.326,1.79,oak)
 B(g,0,1,-9.146,2.671,1.92,.14,coal)
 for(let j=0;j<8;j++)C(g,(j-3.5)*.253,.449,-9.05,.237,1+.471*cos(7*j),j%2?amber:gold,6,.024)
 O(g,0,4.143,-10.05,1.042,.267,tree,25)
 for(let i=0;i<11;i++)S(g,sin(i*.571)*1.036,4.143+cos(i*.571)*1.036,-9.826,.116,.128,.131,i%2?rust:gold)
 B(g,0,1.202,-7.538,14.34,.218,1.751,oak)
 B(g,0,1.314,-7.538,14.441,.041,.554,rust)
 for(const s of sides){
  B(g,s*6.622,.585,-7.38,.211,1.227,.201,walnut)
  for(let i=0;i<4;i++){
   const x=s*(1.072+1.721*i)
   chair(g,x,-8.61)
   C(g,x,1.349,-7.233,.477,.059,cream,18);C(g,x,1.4,-7.233,.285,.074,gold,12)
   C(g,x+.61,1.536,-7.799,.062,.39,cream)
   S(g,x+.61,1.793,-7.8,.079,.15,.075,moon)
  }
 }
}
function miles(g){
 grove(g,531)
 for(const s of sides){
  for(let i=0;i<6;i++){
   let z=11-i*5.2,x=s*9.62
   pole(g,x,z,5.214)
   W(g,[[x,5.27,z],[x-.041,4.749,z-2.45],[x,5.267,z-5.2]],.032,night)
   fence(g,x,z,12,1.571)
  }
  car(g,s*8.1,-10.1,teal,s*.15)
  for(let i=0;i<9;i++)B(g,7.64*s,.019,-6.165+i*1.473,.146,.024,.976,'#da8652')
 }
 B(g,0,4.037,-10.869,9.038,1.62,.288,teal)
 for(const s of sides){
  B(g,4.068*s,2.093,-10.944,.154,4.136,.192,paint)
  B(g,0,4.025+s*.69,-10.71,8.73,.076,.097,cream)
 }
}
function ward(g){
 B(g,0,3.145,-9.925,28,6.438,.438,'#52717b')
 B(g,0,1.1,-9.62,28,2.177,.19,'#294d5a')
 B(g,0,2.218,-9.43,28,.151,.341,paint)
 for(let j=-2;j<=2;j++){
  const x=4.51*j
  B(g,x,2.037,-9.382,2.384,4.11,.302,paint)
  B(g,x,1.959,-9.193,2.112,3.922,.104,j===0?'#aa7953':walnut)
  window(g,x,2.82,-9.112,.767,j===0?moon:'#294359')
  S(g,x+.878,1.475,-9,.098,.104,.087,gold)
  B(g,x,4.417,-9.119,1.883,.365,.19,j===0?moon:teal)
  B(g,x+1.614,2.435,-9.531,.474,.781,.186,cream)
  B(g,x+1.614,2.488,-9.42,.321,.097,.123,teal)
 }
 for(const s of sides){
  B(g,s*10.89,2.776,-.168,.32,5.442,19.767,paint)
  for(let j=0;j<5;j++){
   const a=G(g,s*10.619,0,-6.64+3.141*j);a.rotation.y=-s*1.571
   window(a,0,2.891,0,1.375,j%2===0?night:amber)
  }
  chair(g,s*8,-7.177,-s*.35)
  C(g,s*6.6,.451,-7.54,.317,.825,cream,9,.494)
  for(let i=0;i<6;i++)S(g,s*6.6+.161*cos(i),1.27,-7.54+.148*sin(i),.166,.701,.188,teal,1).rotation.z=sin(i)*.842
 }
}
function hospital(g){
 B(g,0,3.581,-4.292,17,7.246,.37,'#324f62')
 for(let j=-2;j<=2;j++)window(g,-2.611+j*1.35,3.379,-4.021,1.388,'#163150')
 for(let i of [-1,1]){
  for(let j=0;j<7;j++)C(g,-2.56+i*(3.512+.149*j),3.276,-3.75,.164,6.515,j%2?teal:'#2a585e')
 }
 for(let i=0;i<2;i++){
  B(g,2.413+i*1.43,3.722,-3.96,1.117,1.317,.133,brass)
  B(g,2.413+i*1.43,3.722,-3.84,.945,1.161,.13,cream)
  S(g,2.413+i*1.43,3.819,-3.744,.295,.376,.046,i?teal:rust)
 }
 B(g,.35,.584,.55,3.953,.727,1.951,teal)
 B(g,.35,.951,.55,3.921,.341,2.001,cream)
 B(g,2.35,1.041,.55,.226,1.837,2.164,walnut)
 S(g,1.812,1.235,.55,.55,.341,.965,cream,2)
 B(g,2.884,.746,1.99,1.151,1.462,1.132,oak)
 B(g,2.884,1.464,1.99,1.22,.072,1.16,brass)
 C(g,2.82,1.542,1.94,.299,.112,walnut)
 C(g,2.82,1.891,1.94,.064,.676,brass)
 C(g,2.82,2.377,1.94,.512,.643,'#ee9854',12,.315)
 S(g,2.82,2.112,1.94,.16,.185,.167,moon)
 // Walter in profile, with the same copper spectacles on the nightstand.
 const a=G(g,1.48,1.612,.556);a.rotation.z=-.683
 S(a,0,0,0,.401,.494,.396,'#db9167',2)
 S(a,.123,.174,-.044,.36,.387,.41,'#e6d8bf',2)
 S(a,-.375,-.018,.069,.092,.097,.092,'#d18756',1)
 S(a,-.29,.052,.235,.066,.025,.044,coal)
 S(a,.046,-.053,.343,.087,.126,.082,'#c97751')
 S(g,.832,1.382,.55,.702,.398,.58,'#7aa9b1',2)
 S(g,-.207,1.304,.566,1.682,.428,.885,'#3c8290',2)
 for(let j=0;j<4;j++)B(g,-.526-j*.28,1.534,.55,.037,.023,1.531,paint)
 const arm=G(g,1.202,1.541,1.054)
 R(arm,[0,0,0],[-.536,-.1,.234],.13,paint)
 R(arm,[-.536,-.1,.234],[-1.056,-.056,.194],.1,'#d18a62')
 S(arm,-1.077,-.056,.194,.181,.106,.119,'#de976b')
 const adult=G(g,-1.456,0,1.967);adult.rotation.y=2.02
 chair(adult,0,0)
 C(adult,0,1.339,0,.413,.984,'#d47e32',12,.315)
 S(adult,0,1.937,0,.298,.32,.297,'#efac79',2)
 S(adult,0,2.051,-.122,.341,.352,.331,walnut,2)
 S(adult,0,2.226,-.369,.223,.187,.203,walnut)
 R(adult,[-.313,1.672,.076],[-.38,1.249,.454],.097,'#d47e32')
 B(adult,0,1.135,.505,.547,.103,.542,cream,-.252)
 return {arm}
}
export const town={CarRed:p=>{car(p,0,0,'#b94b40')},CarTeal:p=>{car(p,0,0,'#397c89')},Picket:p=>{fence(p,0,0,6)},Porch:porch,DriveIn:drive,Wind:meadow,Table:dinner,Miles:miles,Ward:ward,Bed:hospital,Chair:p=>{chair(p,0,0)}}
