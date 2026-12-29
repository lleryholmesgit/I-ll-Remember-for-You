import {T,V,group,mesh,box,cylinder,ring,ball,wire,rod,face,bake,halo,oval,texture,plane,sign,random,TAU,cream,gold,amber,white,cyan,red,ruby,navy,ink,blue,sea,metal,slate,copper,steel,both,s,c,sat,ease,part,cap,hardhat,wheel,star,boot,glove,fabric,button,coil,wrench,scarf,clothArm,pinstripe} from './parts.mjs'

const mustard='#ffb12e',snow='#dfeced',denim='#325877',faded='#517f91',teal='#175669',berry='#ad3644'
export function wellies(root){
 const boots=both.map(i=>part(root,.37*i,0,0,g=>{
   const b=boot(g,0,.05,-.12,1.68,mustard,navy,cream)
   cylinder(g,0,.948,-.15,.382,.536,mustard,17,.374)
   for(let j=0;j<2;j++)cylinder(g,0,.824+j*.113,-.15,.387,.062,j?cream:berry,17)
   ring(g,0,1.243,-.15,.365,.059,navy,16,true)
   cylinder(g,0,1.202,-.15,.35,.02,ink)
   box(g,0,1.223,-.53,.15,.282,.059,berry)
   box(g,0,.67,.223,.239,.129,.028,'#fff3c6')
   star(g,0,.67,.245,.051,ruby)
   for(let j=0;j<5;j++)box(g,0,.081,-.34+.205*j,.486,.083,.093,navy)
 }))
 return (t,o)=>boots.forEach((a,k)=>{
   const i=both[k],ph=t*(o.rush?13:5.36)+k*2.95
   a.position.y=Math.max(0,s(ph))**2*(o.rush?.56:.238)+o.pose*.16
   a.position.z=i*.116*c(ph*.84)+.081*s(ph)
   a.rotation.x=.123*s(ph)*(.8+o.rush);a.rotation.y=.27*i
   a.rotation.z=i*.053*c(ph)
 })
}
function collar(g,r,col){
 const p=group(g)
 for(const i of both){
   face(p,[[0,-r*.49,r*.792],[i*.492*r,-r*.857,r*.824],[i*r,-r*.104,r*.354],[i*r,.166,-r*.156],[i*.52*r,-.039,r*.61]],col)
   rod(p,[0,-r*.496,r*.795],[i*.49*r,-r*.859,r*.824],.026,cream)
 }
 const q=ring(p,0,.022,0,r*.815,.052,col,20,true)
 q.scale.y*=.735
 const inside=cylinder(p,0,-.042,0,.733*r,.035,ink,20);inside.scale.z=.757
}
function fasten(g,ct,y,z,dy,k=1){
 for(let i=0;i<ct;i++)button(g,0,y+dy*i,z+.023*c(i*1.15),.037*k,cream)
}
export function sleeve(root){
 const body=part(root,0,.51,0,g=>{
   const a=[]
   for(let i=0;i<=15;i++)a.push([i*.088,.515-.079*s(i*.245)+i*.001,.356+.042*c(i*.4)])
   const colors=[berry,red,burgundy,navy,burgundy,red,berry,'#f9bd91',berry,red,burgundy,navy,burgundy,red,berry]
   fabric(g,a,colors,.012,5,18)
   for(let j=-3;j<=3;j++){
     const angle=j*.388
     wire(g,a.map(([y,w,d])=>[s(angle)*(w+.008),y,c(angle)*(d+.017)]),j%2?.021:.013,j%2?navy:cream,16)
   }
   for(let i of both)box(g,i*.256,.851,.339,.24,.243,.055,burgundy,0,i*.42)
   fasten(g,5,.19,.412,.217)
   collar(group(g,0,1.36,0),.482,cream)
 })
 const arms=both.map(i=>part(body,.484*i,1.211,0,g=>{
   for(let j=0;j<9;j++)cylinder(g,0,-.109*j,.031*s(j),.16+.03*c(j*1.4),.123,[berry,red,navy,red,cream,berry,navy,red,berry][j])
   cylinder(g,0,-1,0,.212,.197,cream)
   cylinder(g,0,-1.104,0,.175,.019,ink)
   button(g,0,-1,.215)
 }))
 return (t,o)=>{
   body.position.y=.47+.103*s(t*2.88)
   body.rotation.z=.082*c(t*2.63)
   arms.forEach((a,k)=>{
     a.rotation.z=both[k]*(.488+.211*c(t*3+k)+o.pose*.58)
     a.rotation.x=-.58+.171*c(t*3.65+k)-.78*o.pose
     a.scale.y=1+.19*s(t*4.216+k)+o.pose*.773
   })
 }
}
const burgundy='#64213a'
export function apron(root){
 const vest=part(root,0,.24,0,g=>{
   fabric(g,[[0,.762,.451],[.073,.749,.462],[.117,.746,.462],[.896,.39,.272],[.984,.388,.273],[1.06,.387,.291]],[berry,snow,teal,berry,cream],.042,11,36)
   for(let i=-4;i<=4;i++){
     const a=i*.328
     rod(g,[.773*s(a),.14,.484*c(a)],[.42*s(a),.873,.292*c(a)],.012,'#a4dddd')
   }
   face(g,[[-.387,1.03,.274],[.387,1.03,.274],[.345,1.663,.245],[-.329,1.663,.245]],cream)
   wire(g,[[-.282,1.55,.239],[-.33,1.878,.061],[0,1.912,-.201],[.33,1.878,.061],[.282,1.55,.239]],.061,cream)
   for(let i of both){
     box(g,i*.286,1.342,.281,.061,.554,.064,red)
     ball(g,i*.194,1.009,.349,.219,.116,.076,berry).rotation.z=-i*.314
   }
   box(g,0,.583,.403,.471,.382,.108,'#f3d6a8',-.24)
   box(g,0,.744,.439,.506,.074,.073,berry)
   star(g,0,.581,.478,.097,red)
   for(let j=0;j<5;j++)ball(g,.084*s(j*TAU/5),1.361+.084*c(j*TAU/5),.304,.055,.052,.028,berry)
   ball(g,0,1.361,.333,.056,.055,.031,gold)
 })
 const plates=both.map(i=>part(root,i*.816,1.298,0,g=>{
   wheel(g,0,0,0,.335,.069,cream,22)
   ring(g,0,0,.04,.277,.019,blue)
   ring(g,0,0,.048,.214,.008,blue)
   star(g,0,0,.048,.171,blue,8)
 }))
 return (t,o)=>{
   vest.position.y=.212+.076*s(t*2.62)
   vest.rotation.y=.241*s(t*1.885)
   plates.forEach((a,j)=>{
     a.position.y=1.232+.167*s(t*4+j*2.7)+o.pose*.436
     a.position.x=both[j]*(.864+.179*c(t*3.58)+.19*o.pose)
     a.position.z=.316+.53*o.pose
     a.rotation.z=t*1.573*both[j];a.rotation.x=-.264-.877*o.wind
   })
 }
}
function overcoat(root,big=false){
 const coat=part(root,0,.145,0,g=>{
   fabric(g,[[.016,.756,.451],[.106,.754,.467],[.655,.541,.349],[.884,.507,.344],[1.23,.569,.386],[1.53,.656,.384],[1.657,.372,.292]],big?[teal,faded,denim,denim,denim,teal]:[navy,'#544168','#43345d','#674055','#584569',navy],.025)
   for(let i of both){
     box(g,i*.321,.566,.335,.25,.328,.052,big?denim:slate,-.13,i*.32,0)
     box(g,i*.32,.722,.343,.282,.074,.073,big?mustard:cream,0,i*.32)
     box(g,i*.282,1.232,.358,.271,.239,.061,big?faded:navy,0,i*.228)
     button(g,i*.272,1.287,.403)
     if(big){
       box(g,i*.4,.936,.268,.042,1.33,.052,'#9eb2a9',0,i*.45,-i*.022)
       box(g,i*.619,1.51,.084,.23,.131,.416,mustard,0,0,-i*.216)
     }
   }
   const hem=cylinder(g,0,.81,0,.558,.104,big?mustard:berry,20)
   hem.scale.z=.68
   wire(g,[[0,.026,.499],[0,.732,.384],[0,1.11,.412],[0,1.5,.413]],.029,big?navy:cream)
   fasten(g,5,.247,.444,.236)
   collar(group(g,0,1.595,0),.391,big?'#daa144':cream)
   scarf(g,.333,1.588,big?berry:'#c97043',cream)
   for(let i=-2;i<=2;i++)ball(g,i*.24,1.636,.052,.19,.081,.239,snow)
   if(big)star(g,-.303,1.197,.421,.07,cream)
 })
 const arms=both.map(i=>clothArm(coat,i,.582,1.431,1.142,.199,big?denim:'#564263',big?mustard:cream))
 const hat=part(root,0,2.18,0,g=>{
   if(big)hardhat(g,0,0,0,.516,mustard,true)
   else{
     cylinder(g,0,.114,0,.41,.22,'#8d3040')
     ball(g,0,.192,0,.416,.295,.418,red)
     ball(g,0,.475,0,.111,.116,.113,cream)
     cylinder(g,0,.034,0,.435,.135,cream,18)
   }
 })
 return (t,o)=>{
   const reach=big?(o.open??o.pose):o.rush*.69+o.pose*.21
   const fold=o.finish
   coat.position.y=.154+.052*s(2.124*t)+fold*.052
   coat.rotation.z=.055*s(t*2.3);coat.rotation.x=.049+.081*c(2*t)+o.rush*.367
   hat.position.y=2.147+.061*s(t*2.12)-.097*reach
   hat.rotation.z=.088*c(t*1.79)-.104;hat.rotation.x=-.128+reach*.164
   arms.forEach((a,k)=>{
     a.rotation.z=both[k]*(.379+.12*s(2.98*t+k*2.32)+reach*1.011)
     a.rotation.x=-.21-reach*.29+.21*s(2.114*t+k*2.5)
   })
 }
}
export function passenger(root){const z=group(root);z.scale.setScalar(.931);return overcoat(z,false)}
export function coat(root){const z=group(root);z.scale.setScalar(1.76);return overcoat(z,true)}
