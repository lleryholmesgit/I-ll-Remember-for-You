import {T,V,group,mesh,box,cylinder,ring,ball,wire,rod,face,bake,halo,oval,texture,plane,sign,random,TAU,cream,gold,amber,white,cyan,red,ruby,navy,ink,blue,sea,metal,slate,copper,steel,both,s,c,sat,ease,part,cap,hardhat,wheel,star,boot,glove,fabric,button,coil,wrench,scarf,clothArm,pinstripe} from './parts.mjs'

const scarlet='#db4248',burgundy='#721935',velvet='#932141',celadon='#1a575e'
const ticket=(p,x,y,z,a=0)=>{
 const g=group(p,x,y,z);g.rotation.z=a
 box(g,0,0,0,.261,.133,.012,'#ffd79a')
 for(let i of both)box(g,.098*i,0,.007,.009,.109,.012,ruby)
 star(g,0,0,.009,.048,ruby,5)
 return g
}
export function gloves(root){
 const pair=both.map(i=>part(root,.56*i,.91,0,g=>{
   glove(g,0,0,0,1.8,i,'#fff2d9',.94)
   cylinder(g,0,.59,0,.382,.218,celadon,13,.338)
   cylinder(g,0,.705,0,.359,.07,gold,13)
   cylinder(g,0,.726,0,.302,.04,ink,13)
   star(g,0,.59,.371,.118,amber)
 }))
 const bulb=part(root,0,.58,.18,g=>{
   cylinder(g,0,.182,0,.12,.18,slate)
   for(let i=0;i<4;i++)ring(g,0,.132+i*.039,0,.12,.012,gold,11,true)
   ball(g,0,-.07,0,.224,.254,.224,amber,2)
   ball(g,-.089,-.03,.197,.056,.083,.027,white)
 })
 const light=halo(bulb,0,-.1,0,1.68,1.68,'#ff9b32',.68)
 return (t,o)=>{
   const pinch=o.act||o.work?.77:.18*(1+c(2.8*t))
   for(const [k,a] of pair.entries()){
     const i=k*2-1
     a.position.x=i*(.66-.225*pinch);a.position.y=.89+s(t*3+k)*.085+o.pose*.14
     a.rotation.z=i*(-.39-.18*pinch);a.rotation.y=-i*(.38+.24*pinch)
     a.rotation.x=.12+.12*c(t*2.8)
   }
   bulb.position.y=.45+.34*pinch;bulb.rotation.z=.19*s(t*3)
   light.material.opacity=.52+.25*pinch
 }
}
export function punch(root){
 const coat=part(root,0,.55,0,g=>{
   fabric(g,[[0,.45,.327],[.058,.45,.32],[.22,.383,.275],[.78,.43,.31],[.92,.28,.25]],[gold,scarlet,red,ruby],.01)
   for(let side of both){
     box(g,.089*side,.494,.305,.032,.68,.027,gold,.045,0,-side*.096)
     for(let j=0;j<4;j++)button(g,.165*side,.27+j*.144,.295,.031)
     ball(g,.41*side,.8,0,.234,.099,.293,gold)
   }
   cylinder(g,0,.92,0,.29,.109,celadon);cylinder(g,0,.984,0,.232,.038,ink)
   box(g,0,.218,0,.839,.117,.61,navy);box(g,0,.218,.316,.227,.116,.043,gold)
   ticket(g,-.314,.354,.258,.23)
 })
 const hat=part(root,0,1.736,0,g=>{cap(g,0,0,0,.398,.32,scarlet);star(g,0,.155,.433,.077,white)})
 const legs=both.map(i=>part(root,.201*i,.663,0,g=>{
   cylinder(g,0,-.183,0,.108,.377,navy)
   box(g,.11*i,-.173,0,.018,.36,.032,gold)
   boot(g,0,-.665,0,.78,navy)
 }))
 const hand=clothArm(coat,-1,.458,.75,.52,.145,red,gold,cream)
 const tool=group(coat,.52,.628,.11)
 part(tool,0,0,0,g=>{
   cylinder(g,0,-.09,0,.144,.42,scarlet);glove(g,0,-.26,.092,.88,1)
   wheel(g,.09,-.24,.243,.114,.113,copper)
 })
 const jaws=both.map(i=>part(tool,.083,-.24,.319,g=>{
   box(g,.16,0,0,.69,.063,.07,'#9dbdc3')
   ring(g,-.209,0,0,.095,.032,gold,11)
   box(g,.512,.042*i,0,.168,.195,.157,metal)
   cylinder(g,.5,.152*i,0,.059,.091,gold,8)
   wheel(g,0,0,.05,.063,.056,white)
 }))
 return (t,o)=>{
   coat.position.y=.54+.031*c(o.stride*2);hat.position.y=1.76+.061*s(t*3)
   hat.rotation.z=-.149+.062*s(t*3);hand.rotation.x=-.5+.58*s(o.stride)
   tool.rotation.z=.31+.71*o.pose;tool.rotation.x=-.18-.62*o.wind
   legs.forEach((a,i)=>a.rotation.x=both[i]*s(o.stride)*.56)
   jaws.forEach((a,j)=>a.rotation.z=-both[j]*(.26+.099*s(t*6)-.24*o.rush))
 }
}
export function roller(root){
 const cab=part(root,0,0,0,g=>{
   box(g,0,.69,-.28,1.48,.48,1.12,celadon)
   box(g,0,.97,-.26,1.33,.162,1.05,gold)
   box(g,0,1.28,-.26,1.1,.53,.92,red)
   box(g,0,1.39,.225,.79,.242,.04,navy)
   for(let i of both){
     box(g,i*.216,1.399,.253,.116,.089,.022,white)
     wheel(g,0,.95,.254,.104,.088,gold)
     rod(g,[i*.772,.9,-.21],[i*.941,.531,.503],.115,scarlet)
     cylinder(g,i*.781,.87,-.575,.059,1.06,navy)
     cylinder(g,i*.781,1.402,-.575,.084,.071,gold)
     cylinder(g,i*.741,.37,-.53,.38,.31,slate,12).rotation.z=1.571
     cylinder(g,i*.9,.37,-.53,.191,.061,amber).rotation.z=1.571
   }
   box(g,0,1.59,-.26,1.34,.106,1.067,celadon)
   cylinder(g,0,1.716,-.26,.13,.189,amber)
   for(let i=-3;i<=3;i++)box(g,i*.162,1.115,.207,.072,.167,.033,navy,0,0,-.256)
 })
 const drum=part(root,0,.538,.523,g=>{
   cylinder(g,0,0,0,.51,1.796,metal,24).rotation.z=1.571
   for(let i=-5;i<=5;i++)cylinder(g,i*.155,0,0,.53,.067,i%2?'#eead49':slate,24).rotation.z=1.571
   for(let i of both){
     cylinder(g,i*.916,0,0,.56,.096,scarlet,24).rotation.z=1.571
     cylinder(g,i*.978,0,0,.26,.136,gold,14).rotation.z=1.571
   }
 })
 return (t,o)=>{drum.rotation.x=t*2+o.stride*1.5;cab.rotation.x=.064*c(t*7)+.156*o.wind}
}
export function drape(root){
 const top=part(root,0,2.04,0,g=>{
   rod(g,[-1.09,0,0],[1.09,0,0],.058,gold,10)
   for(let i of both)ball(g,i*1.12,0,0,.108,.114,.108,gold)
   star(g,0,.045,.181,.213,amber)
   wire(g,[[-1,.04,0],[-.68,.18,0],[0,.24,0],[.68,.18,0],[1,.04,0]],.031,gold)
 })
 const curtains=both.map(i=>part(root,i*.31,2.02,0,g=>{
   const rows=[[0,.493],[-.48,.512],[-.93,.27],[-1,.284],[-1.45,.426],[-1.89,.554],[-1.97,.552]]
   function pt(x,[y,w]){return [x*w+i*.22*s(-y*1.5),y+.032*c(x*13),s(x*14)*.106+.062*c(y*3)]}
   for(let j=0;j<rows.length-1;j++)for(let n=0;n<24;n++){
     let a=n/12-1,b=a+1/12
     face(g,[pt(a,rows[j]),pt(b,rows[j]),pt(b,rows[j+1]),pt(a,rows[j+1])],j===2||j===5?gold:n%5<2?velvet:scarlet)
   }
   for(let n of [-1,1])wire(g,rows.map(r=>pt(n,r)),.018,gold)
   wire(g,[[0,-.86,.12],[.22*i,-1,.18],[.44*i,-.91,.13]],.038,gold)
   ball(g,.22*i,-.996,.15,.079,.079,.079,amber)
   cylinder(g,.22*i,-1.17,.15,.095,.261,gold,9,.012)
   for(let k=0;k<3;k++)star(g,(k-1)*.19,-1.69,.149,.06,cream)
 }))
 return (t,o)=>{
   const a=.49+.116*s(t*2.4)-.33*o.pose
   top.position.y=2.14+.036*s(t*3)
   for(const [k,p] of curtains.entries()){
     p.position.y=top.position.y;p.position.x=both[k]*a
     p.rotation.z=both[k]*(.081*s(t*3.2)+.09*o.wind)
   }
 }
}


export function warden(root){
 const torso=part(root,0,1.07,0,g=>{
   fabric(g,[[.02,1.05,.59],[.11,1.055,.61],[.44,.93,.569],[.65,.75,.483],[1.48,1.013,.599],[1.81,1.161,.618],[1.96,.64,.451]],[gold,burgundy,scarlet,red,scarlet,burgundy])
   pinstripe(g,.16,.56,1.03,.8,.61,.51,cream,14)
   for(let i of both){
     face(g,[[.17*i,.75,.54],[.97*i,1.803,.471],[.49*i,2.02,.468],[0,1.5,.637]],celadon)
     rod(g,[0,.81,.61],[i*.944,1.853,.492],.034,gold)
     for(let j=0;j<3;j++)button(g,i*.223,.803+j*.208,.57+j*.019,.057)
     ball(g,i*1.096,1.674,.005,.502,.177,.57,gold)
     for(let v=0;v<6;v++){
       let a=v*.47
       rod(g,[i*(1.123+.43*c(a)),1.652,.49*s(a)],[i*(1.157+.46*c(a)),1.39-.1*s(a),.518*s(a)],.048,cream)
     }
     box(g,i*.21,1.663,.648,.408,.227,.149,'#791732',0,0,-i*.25)
     rod(g,[i*.633,.84,.447],[i*.869,.852,.41],.052,gold)
     ticket(g,i*.78,.98,.438,-i*.15)
   }
   wheel(g,0,1.644,.772,.137,.127,gold)
   cylinder(g,0,.64,0,.887,.227,navy,16).scale.z=.737
   box(g,0,.636,.628,.523,.272,.102,gold)
   box(g,0,.636,.705,.39,.188,.029,burgundy)
   star(g,0,.631,.733,.099,white)
   cylinder(g,0,2.011,0,.41,.39,navy)
 })
 const frame=group(torso,0,2.486,0)
 part(frame,0,0,0,g=>{
   box(g,0,0,0,2.73,1.035,.539,celadon)
   box(g,0,0,0,2.605,.94,.615,gold)
   box(g,0,0,0,2.566,.881,.649,navy)
   for(let i of both){
     for(let j=-5;j<=5;j++)ball(g,j*.238,.441*i,.362,.036,.037,.037,amber,0)
     box(g,i*1.335,0,0,.121,.576,.686,copper)
     wheel(g,1.34*i,0,.349,.091,.069,cream)
     rod(g,[1.29*i,.25,0],[1.046*i,.68,0],.055,gold)
     ball(g,i*1.298,.48,0,.085,.085,.085,amber)
   }
 })
 const flip=group(frame)
 sign(flip,0,0,.352,2.44,.717,'CLOSED','#ffe9b6','#8d2632')
 const open=sign(flip,0,0,-.352,2.44,.717,'O P E N','#f8ffc2','#116758');open.rotation.x=Math.PI
 const brim=part(frame,0,.465,-.018,g=>{
   cap(g,0,0,0,.693,.486,celadon);star(g,0,.253,.741,.127,amber)
 })
 brim.rotation.z=-.097
 const fists=both.map(i=>part(torso,i*1.203,1.542,0,g=>{
   cylinder(g,0,-.342,0,.287,.747,red,13,.312);ball(g,0,-.758,0,.29,.272,.292,ruby)
   for(let j=0;j<3;j++)cylinder(g,0,-.644-j*.104,0,.316,.056,j===1?celadon:gold,13)
   glove(g,0,-1.258,.045,1.65,i,'#ffefd6',.8)
 }))
 const legs=both.map(i=>part(root,.48*i,1.35,0,g=>{
   cylinder(g,0,-.426,0,.27,.86,celadon,12,.32)
   box(g,i*.264,-.522,0,.06,.62,.095,gold)
   boot(g,0,-1.337,0,1.484,slate,ink,cream)
 }))
 const keys=part(torso,.925,.812,.38,g=>{
   ring(g,0,-.29,0,.236,.036,gold)
   for(let i of [-1,0,1]){
     const k=group(g,i*.127,-.488,.065);k.rotation.z=i*.27
     ring(k,0,0,0,.079,.025,amber,12)
     box(k,0,-.197,0,.059,.312,.053,gold)
     box(k,.051,-.327,0,.152,.083,.082,cream)
   }
 })
 const glow=halo(frame,0,0,.565,3.9,1.85,'#ff752c',.16)
 return (t,o)=>{
   const wave=o.showcase?.5-.5*c(t*1.54):o.finish
   const turn=o.showcase?ease((wave-.55)*3.4):ease((o.time-.41)/.78)*(o.resolved?1:0)
   torso.position.y=1.061+.061*c(t*2.67)-o.weak*.75+Math.abs(s(o.stride))*.091
   torso.rotation.x=o.wind*.123+o.rush*.289+o.weak*.27
   frame.rotation.z=.047*s(t*1.7)-.156*o.weak+.137*o.pose
   frame.rotation.x=-.115-.18*o.overhead+.087*s(t*.78)
   flip.rotation.x=turn*Math.PI
   glow.material.color.set(turn>.58?'#67fdb3':'#ff642a')
   keys.rotation.z=s(t*2.6)*.29+o.rush*.41
   fists.forEach((a,k)=>{
     let i=both[k]
     a.rotation.z=i*(.29+.076*s(t*2.5)+.52*o.wind+wave*.58+.19*o.pose)
     a.rotation.x=-.24+.42*s(o.stride)*i-o.rush*1.16-(k===0?o.pose*.82:wave*.74)
     legs[k].rotation.x=-.53*s(o.stride)*i
   })
 }
}
