import {T,V,group,mesh,box,cylinder,ring,ball,wire,rod,face,bake,halo,oval,texture,plane,sign,random,TAU,cream,gold,amber,white,cyan,red,ruby,navy,ink,blue,sea,metal,slate,copper,steel,both,s,c,sat,ease,part,cap,hardhat,wheel,star,boot,glove,fabric,button,coil,wrench,scarf,clothArm,pinstripe} from './parts.mjs'

const patina='#247578',hi='#ff9b30',vest='#e16426',dark='#1c3846',warn='!#fddb81',mint='!#93ffdd'
function stripe(g,x,y,z,w,h,col=navy){
 box(g,x,y,z,w,h,.037,hi)
 const n=Math.floor(w/(h*.7))
 for(let i=0;i<n;i++)box(g,x-w*.46+i*(w*.92/n),y,z+.027,h*.387,h*.93,.026,col,0,0,-.39)
}
function insulator(g,x,y,z,k){
 const p=group(g,x,y,z);p.scale.setScalar(k)
 for(let j=0;j<4;j++)cylinder(p,0,j*.09,0,.152,.082,'#a3e3db',10,.099)
 cylinder(p,0,.367,0,.06,.136,copper)
}
function core(g,y,r,accent){
 wheel(g,0,y,r,.483*r,.152*r,navy)
 ring(g,0,y,r*1.113,r*.442,.039,accent,24)
 for(let j=0;j<7;j++)ball(g,s(j*TAU/7)*r*.351,y+c(j*TAU/7)*r*.351,r*1.109,.023,.021,.021,gold,0)
 rod(g,[0,y,r*1.142],[r*.202,y+r*.192,r*1.146],.021,'#ff473e')
 ball(g,0,y,r*1.136,.042,.042,.051,cream)
}
export function steelBoots(root){
 const feet=both.map(i=>part(root,.41*i,0,0,g=>{
   boot(g,0,.049,0,1.731,slate,ink,hi)
   cylinder(g,0,1.128,0,.371,.58,dark,12,.393)
   for(let j=0;j<=3;j++)cylinder(g,0,.897+j*.138,0,.4,.081,j===1?cream:hi,12)
   cylinder(g,0,1.487,0,.427,.126,navy,12)
   cylinder(g,0,1.552,0,.346,.011,ink)
   ball(g,0,.335,.614,.334,.193,.235,metal,1)
   for(let j=-1;j<=1;j++){
     box(g,j*.173,.177,.768,.102,.134,.103,steel,.18)
     box(g,0,.63+j*.113,.34-j*.07,.279,.035,.038,copper,.43)
   }
   box(g,.37*i,.705,0,.104,.96,.114,'#9aaebb')
   wire(g,[[.34*i,.383,.217],[.49*i,.625,.143],[.484*i,1.144,-.056],[.346*i,1.308,-.16]],.042,amber)
 }))
 return (t,o)=>feet.forEach((a,k)=>{
   const phase=t*4.67+k*Math.PI
   a.position.y=Math.max(0,s(phase))**3*(.334+o.pose*.422)
   a.position.z=.24*c(phase);a.rotation.y=both[k]*.136
   a.rotation.x=.136*s(phase)
 })
}
export function breaker(root){
 const g=part(root,0,.419,0,p=>{
   box(p,0,.631,0,1.028,.992,.83,patina)
   box(p,0,.594,.403,.828,.816,.118,navy)
   box(p,0,.508,.479,.438,.452,.041,metal)
   box(p,0,.526,.521,.185,.365,.056,ink)
   stripe(p,0,.894,.517,.71,.143)
   for(let i of both){
     cylinder(p,.317*i,1.132,0,.139,.253,steel)
     ball(p,.286*i,.166,.41,.04,.046,.046,mint)
   }
   box(p,0,1.28,0,.738,.474,.594,navy)
   box(p,0,1.261,.305,.584,.103,.048,cyan)
   hardhat(p,0,1.428,.019,.537,hi)
 })
 const lever=part(g,0,.447,.563,p=>{
   box(p,0,.18,0,.072,.371,.058,steel)
   rod(p,[-.277,.342,0],[.277,.342,0],.076,red)
 })
 const arms=both.map(i=>part(g,i*.563,.997,0,p=>{
   coil(p,[0,0,0],[0,-.509,0],.096,6,.034,copper)
   glove(p,0,-.656,0,.894,i,hi)
 }))
 const legs=both.map(i=>part(root,i*.25,.563,0,p=>boot(p,0,-.559,0,1.101,slate,ink,hi)))
 return (t,o)=>{
   g.rotation.z=.058*c(t*3.27)
   lever.rotation.x=.314+o.pose*2.435
   arms.forEach((a,k)=>{
     a.rotation.x=-.471-.69*o.pose+.306*s(o.stride)*both[k]
     a.rotation.z=both[k]*(.136+.395*o.wind)
     legs[k].rotation.x=.47*s(o.stride)*both[k]
   })
 }
}
export function copperDancer(root){
 const body=part(root,0,1.25,0,g=>{
   for(let k=0;k<3;k++)coil(g,[-.136+k*.136,-.426,0],[-.276+k*.276,.432,0],.148,7,.037,k===1?gold:copper)
   for(let j=0;j<9;j++){
     const r=.29+.331*(1-j/9)**2
     ring(g,0,-.83+j*.081,0,r,.042,j%3===0?amber:copper,20,true)
   }
   ball(g,0,.696,0,.329,.36,.303,navy)
   for(let i=0;i<5;i++)ring(g,0,.777+i*.059,0,.333-.007*i,.04,i===4?gold:copper,16,true)
   ball(g,0,.683,.274,.155,.059,.081,cyan)
   ball(g,0,1.156,0,.187,.184,.196,gold)
   for(let i of both){
     ball(g,i*.235,.739,.144,.064,.181,.107,hi)
     cylinder(g,i*.17,-1.04,0,.056,.424,metal)
     ball(g,i*.17,-1.178,.055,.087,.092,.148,gold)
   }
 })
 const loops=both.map(i=>part(body,.365*i,.304,0,g=>{
   wire(g,[[0,0,0],[i*.442,.144,.23],[.66*i,-.329,.32],[.734*i,-.816,-.018],[i*1.043,-.347,-.098],[i*.665,.454,-.186],[i*.203,.833,-.018]],.051,copper,32)
   wire(g,[[0,0,0],[i*.356,.123,.229],[.682*i,-.223,.336],[.707*i,-.734,.007],[i*.981,-.328,-.03],[i*.599,.427,-.197],[i*.209,.814,-.018]],.02,amber,32)
   ball(g,i*.207,.825,-.018,.083,.086,.091,mint)
 }))
 return (t,o)=>{
   body.rotation.y=.344*c(t*2.674)+o.pose*TAU
   body.position.y=1.28+.062*s(t*3.18)
   loops.forEach((a,k)=>{a.rotation.z=both[k]*.239*s(t*4.12+k);a.rotation.x=.42*s(t*2.11+k)})
 }
}
export function lift(root){
 const trolley=part(root,0,1.971,0,g=>{
   box(g,0,.109,0,1.129,.184,.337,navy)
   rod(g,[-1.33,.268,0],[1.33,.268,0],.042,ink)
   for(let i of both){
     wheel(g,i*.398,.374,0,.219,.171,metal)
     wheel(g,i*.398,.374,.105,.107,.083,amber)
     rod(g,[i*.48,.076,0],[i*.616,-1.475,.099],.052,copper)
     box(g,.46*i,-.65,-.08,.161,.222,.28,slate)
   }
   cylinder(g,0,-1.534,.102,.502,.548,hi,10,.61)
   cylinder(g,0,-1.32,.102,.631,.167,navy,10)
   stripe(g,0,-1.53,.661,.75,.16)
   for(let j=-1;j<=1;j++)ball(g,j*.183,-1.826,.262,.046,.131,.041,mint)
 })
 const man=part(trolley,0,-1,.096,g=>{
   box(g,0,.031,0,.689,.632,.535,patina)
   ball(g,0,.391,0,.298,.262,.289,slate)
   box(g,0,.347,.259,.316,.074,.061,amber)
   hardhat(g,0,.497,.03,.38,hi)
   for(let i of both){
     rod(g,[i*.254,.148,0],[i*.476,.323,.11],.107,red)
     glove(g,.511*i,.337,.121,.629,i,cream)
   }
 })
 return (t,o)=>{
   trolley.rotation.z=.106*s(t*3.83)+o.pose*.237
   man.rotation.x=.247*o.pose;man.rotation.y=.351*s(2.972*t)
 }
}


export function foreman(root){
 const body=part(root,0,1.286,0,g=>{
   box(g,0,1.01,-.52,2.437,2.46,.944,dark)
   box(g,0,1.486,-.564,2.664,.353,1.085,patina)
   box(g,0,.329,-.414,2.31,.213,1.323,gold)
   fabric(g,[[0,1.046,.714],[.185,1.051,.724],[.287,1.088,.761],[1.135,1.234,.72],[1.743,1.291,.786],[1.891,.79,.651]],[slate,hi,dark,patina,slate],.028)
   for(let i of both){
     const x=i*1.31
     cylinder(g,x,1.207,-.518,.336,1.986,metal,12)
     for(let j=0;j<10;j++)cylinder(g,x,.329+j*.192,-.519,.413,.105,j%4===0?gold:patina,12)
     insulator(g,x,2.302,-.509,1.415)
     box(g,.757*i,1.071,.608,.237,1.561,.221,vest,.043,0,-i*.203)
     box(g,.747*i,1.071,.731,.106,1.572,.059,warn,.043,0,-i*.203)
     wire(g,[[x,2.709,-.523],[x*1.13,3.242,-.763],[x*.813,3.368,-.917],[i*.457,2.232,-.976]],.084,copper)
     wire(g,[[i*.456,.541,.43],[i*.815,.85,.75],[i*1.286,1.537,.446],[i*1.466,1.726,-.309]],.049,copper)
     box(g,.721*i,.376,.709,.501,.412,.257,slate)
     button(g,.721*i,.469,.845,.071)
   }
   core(g,1.189,.804,gold)
   box(g,0,.239,.744,1.996,.291,.173,slate)
   stripe(g,0,.264,.849,1.475,.176)
   box(g,0,2.371,0,1.326,.967,1.197,slate)
   box(g,0,2.416,.541,1.171,.527,.291,ink)
   for(let i of both)ball(g,.257*i,2.385,.711,.095,.128,.049,warn,1)
   for(let i=-3;i<=3;i++)rod(g,[i*.124,1.993,.648],[i*.124,2.152,.648],.031,steel)
   hardhat(g,0,2.817,.064,.933,hi)
 })
 const arms=both.map(i=>part(body,i*1.386,1.491,.142,g=>{
   ball(g,0,0,0,.469,.467,.495,patina)
   cylinder(g,0,-.386,0,.365,.775,navy)
   ball(g,0,-.724,0,.347,.325,.365,navy)
 }))
 const elbows=arms.map((a,n)=>part(a,0,-.724,0,g=>{
   cylinder(g,0,-.224,0,.381,.623,vest,10,.414)
   for(let j=0;j<2;j++)cylinder(g,0,-.099-j*.213,0,.455,.119,j?steel:gold)
   glove(g,0,-.844,.028,1.486,both[n],'#614434',.11)
 }))
 const tool=part(arms[1],0,-1.603,.426,g=>wrench(g,0,0,0,1.442))
 // The animation is sampled first, then inverse kinematics takes over during the reach.
 root.userData.grip={body,tool,reach(target,f){
   const upper=arms[0],lower=elbows[0],local=body.worldToLocal(target.clone())
   const v=local.sub(upper.position),d=v.length(),axis=v.clone().normalize()
   const extra=Math.max(1,Math.min(1.17,d/1.566))
   upper.scale.setScalar(extra);v.multiplyScalar(1/extra)
   const a=.724,b=.844,k=Math.max(.139,Math.min(d/extra,1.566))
   const len=(k*k+a*a-b*b)/(2*k),bend=V(-1.19,-.94,.25)
   bend.addScaledVector(axis,-bend.dot(axis)).normalize()
   const hinge=axis.clone().multiplyScalar(len).addScaledVector(bend,Math.sqrt(Math.max(0,a*a-len*len)))
   const up=new T.Quaternion().setFromUnitVectors(V(0,-1,0),hinge.clone().normalize())
   const fore=new T.Quaternion().setFromUnitVectors(V(0,-1,0),v.sub(hinge).normalize())
   upper.quaternion.slerp(up,f)
   lower.quaternion.slerp(up.clone().invert().multiply(fore),f)
 }}
 const legs=both.map(i=>part(root,i*.529,1.414,0,g=>{
   cylinder(g,0,-.372,0,.37,.864,slate)
   boot(g,0,-1.421,.053,1.855,navy,ink,hi)
   stripe(g,0,-.57,.381,.434,.151)
 }))
 return (t,o)=>{
   const done=o.finish,lift=o.pose*(1-done)
   body.position.y=1.324+.043*c(t*2.163)-.31*done
   body.rotation.x=.053+.048*c(t*1.653)+.11*done+.155*o.act
   body.rotation.z=.012*s(t*2.51)-.052*lift
   arms[0].scale.setScalar(1)
   elbows[0].rotation.x=-.137;elbows[0].rotation.y=elbows[0].rotation.z=0;elbows[1].rotation.x=-.17
   arms[0].rotation.z=-.251-.285*lift;arms[0].rotation.x=-.132-.37*lift-done*.48
   arms[1].rotation.z=.35+.367*lift;arms[1].rotation.x=-.399-1.237*lift+.19*done
   tool.rotation.z=-.69+.197*c(t*2)-.91*done;tool.rotation.x=-.267+.39*lift
   tool.position.y=-1.603-.724*done
   tool.visible=!o.resolved||o.time<2.77
   legs.forEach((a,j)=>a.rotation.x=.226*both[j]*s(o.stride))
 }
}
