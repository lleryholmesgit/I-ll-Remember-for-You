import {T,V,group,mesh,box,cylinder,ring,ball,wire,rod,face,bake,halo,oval,texture,plane,sign,random,TAU,cream,gold,amber,white,cyan,red,ruby,navy,ink,blue,sea,metal,slate,copper,steel,both,s,c,sat,ease,part,cap,hardhat,wheel,star,boot,glove,fabric,button,coil,wrench,scarf,clothArm,pinstripe} from './parts.mjs'

const enamel='#0d5860',scarlet='#d9253b',pine='#146060',blush='#ee715d',yellow='#ffbf38',dark='#342039'
function tinFace(g,x,y,z,r){
 const p=group(g,x,y,z)
 ball(p,0,0,0,r,r,r,'#ffcc8f',2)
 for(const i of both){
   ball(p,i*r*.372,.076*r,.931*r,r*.089,r*.169,r*.057,ink)
   ball(p,i*r*.596,-.192*r,.795*r,r*.159,r*.133,r*.053,blush)
   ball(p,i*r*.845,.26*r,0,r*.249,r*.536,r*.545,navy)
   ball(p,i*r*.194,-r*.269,r*.986,r*.26,r*.095,r*.077,dark).rotation.z=i*.297
 }
 ball(p,0,-r*.09,r*1.05,r*.139,r*.114,r*.122,'#df875a')
}
function key(g,x,y,z,k=1){
 const p=group(g,x,y,z);p.scale.setScalar(k)
 for(let i of both)ring(p,.11*i,0,0,.119,.035,gold,13)
 rod(p,[0,0,-.038],[0,0,.27],.037,gold)
}
export function drum(root){
 const tin=part(root,0,.45,0,g=>{
   cylinder(g,0,.494,0,.302,.81,red,14,.396)
   for(let j=0;j<=3;j++){
     box(g,0,.412+j*.115,.358,.553,.031,.037,gold)
     for(let i of both)button(g,i*.26,.412+j*.115,.386,.029)
   }
   tinFace(g,0,1.168,0,.371)
   cap(g,0,1.391,0,.416,.453,enamel);star(g,0,1.618,.448,.108,amber)
   ball(g,0,1.917,-.006,.121,.193,.103,red)
   cylinder(g,0,.364,.587,.473,.498,enamel,18)
   for(let j=0;j<12;j++){
     const a=j*TAU/12,b=(j+1)*TAU/12
     rod(g,[s(a)*.478,j%2?.14:.56,.587+c(a)*.478],[s(b)*.478,j%2?.56:.14,.587+c(b)*.478],.022,gold)
   }
   for(let y of [.126,.606])cylinder(g,0,y,.587,.509,.074,scarlet,18)
   cylinder(g,0,.656,.587,.456,.018,cream,18)
   key(g,0,.647,-.551)
 })
 const legs=both.map(i=>part(root,.174*i,.596,0,g=>boot(g,0,-.583,0,1.039,navy)))
 const arms=both.map(i=>part(tin,i*.414,.737,.014,g=>{
   ball(g,0,0,0,.16,.16,.16,gold)
   rod(g,[0,0,0],[i*.174,-.134,.446],.104,red)
   ball(g,i*.174,-.134,.446,.135,.128,.13,cream)
   rod(g,[i*.223,-.137,.361],[-i*.236,.086,.757],.033,copper)
   ball(g,-i*.236,.085,.751,.078,.078,.078,white)
 }))
 return (t,o)=>{
   tin.rotation.x=-.1+.044*c(6.18*t)
   arms.forEach((a,k)=>{
     a.rotation.x=(.039+.446*s(t*9.71+k*3.14))*(1+.576*o.pose)
     legs[k].rotation.x=both[k]*s(o.stride)*.51
   })
 }
}
export function spring(root){
 const rear=part(root,0,.659,-.479,g=>{
   ball(g,0,0,0,.387,.33,.43,red)
   wire(g,[[0,0,-.27],[0,.08,-.62],[0,.456,-.76],[.08,.494,-.64]],.038,navy)
   ball(g,.08,.494,-.64,.105,.107,.119,gold)
   key(g,0,.452,0)
 })
 const chest=part(root,0,.644,.331,g=>{
   ball(g,0,0,0,.422,.406,.413,red)
   cylinder(g,0,.16,.084,.395,.161,enamel)
   wheel(g,0,.093,.402,.093,.053,amber)
 })
 const head=part(chest,0,.474,.211,g=>{
   ball(g,0,0,0,.421,.391,.444,'#ef9935',2)
   for(let i of both){
     ball(g,i*.401,-.102,0,.143,.415,.173,navy,1).rotation.z=i*.236
     ball(g,i*.183,.056,.388,.064,.1,.046,ink)
     ball(g,i*.173,.083,.423,.019,.025,.011,white,0)
   }
   ball(g,0,-.125,.44,.292,.227,.26,cream)
   ball(g,0,-.077,.635,.141,.12,.13,ink)
   ball(g,.084,-.314,.546,.089,.143,.048,blush)
 })
 const sp=part(root,0,.629,-.478,g=>coil(g,[0,0,0],[0,0,.84],.252,6,.039,gold))
 const legs=[]
 for(let z of [rear,chest])for(let i of both)legs.push(part(z,i*.298,-.12,0,g=>{
   rod(g,[0,0,0],[0,-.298,0],.106,yellow)
   ball(g,0,-.373,.078,.159,.129,.235,cream)
 }))
 return (t,o)=>{
   const l=1+.258*s(t*4.01)-.44*o.wind+.701*o.rush
   chest.position.z=.42*l-.031;rear.position.z=-.42*l-.031;sp.position.z=rear.position.z;sp.scale.z=l
   head.rotation.z=-.146+.171*c(t*2.4)
   root.position.y=Math.max(0,s(6.81*t))*.061+o.rush*.238
   legs.forEach((a,k)=>a.rotation.x=both[k%2]*s(o.stride+k*3.12)*.374)
 }
}
export function doll(root){
 const d=part(root,0,.573,0,g=>{
   ball(g,0,.114,0,.679,.719,.679,scarlet,3)
   cylinder(g,0,.098,0,.697,.145,enamel,24)
   for(let y of [.019,.179])ring(g,0,y,0,.688,.027,gold,24,true)
   cylinder(g,0,.624,0,.471,.151,cream,18)
   star(g,0,.324,.667,.186,gold,6)
   ball(g,0,.992,-.056,.5,.504,.497,red,2)
   ball(g,0,.99,.144,.412,.437,.415,cream,2)
   for(let i of both){
     ball(g,i*.142,1.044,.52,.048,.074,.055,ink)
     ball(g,i*.248,.927,.447,.072,.065,.059,blush)
     ball(g,i*.547,.453,0,.159,.17,.16,cream)
   }
   wire(g,[[-.104,.912,.537],[0,.84,.527],[.12,.918,.54]],.021,ruby)
   cylinder(g,0,1.53,0,.273,.362,enamel,12,.04)
   ball(g,0,1.728,0,.097,.107,.107,gold)
 })
 return (t,o)=>{
   d.rotation.z=(.221+.601*o.pose)*s(t*3.13)-.25*o.work
   d.rotation.x=.165*c(t*3.13)
 }
}
export function jack(root){
 const base=part(root,0,.46,0,g=>{
   box(g,0,0,0,1.01,.892,.958,enamel)
   for(let i of both){
     box(g,0,i*.383,0,1.056,.115,1.014,gold)
     for(let j of both)box(g,.445*i,0,.436*j,.113,.779,.115,scarlet)
   }
   box(g,0,.452,0,.833,.04,.832,navy)
   for(let i=0;i<4;i++){
     const f=group(g);f.rotation.y=i*TAU/4
     wheel(f,0,0,.501,.278,.036,red)
     ring(f,0,0,.528,.28,.027,gold,18)
     star(f,0,0,.55,.216,cream)
   }
 })
 const lid=part(base,0,.47,-.48,g=>{
   box(g,0,.027,.473,1.047,.079,.978,red)
   box(g,0,.07,.473,.882,.043,.794,ruby)
 })
 const neck=part(root,0,.846,0,g=>coil(g,[0,0,0],[0,.642,0],.158,5,.039,gold))
 const head=part(root,0,1.708,0,g=>{
   ball(g,0,0,0,.398,.407,.386,'#fff0d4',2)
   for(let i of both){
     ball(g,i*.139,.09,.367,.045,.105,.049,ink)
     ball(g,i*.36,0,0,.173,.238,.256,red)
   }
   ball(g,0,.009,.404,.097,.095,.113,scarlet)
   wire(g,[[-.177,-.137,.326],[-.005,-.23,.33],[.213,-.137,.308]],.024,red)
   cylinder(g,.061,.481,0,.251,.459,red,12,.022).rotation.z=-.164
   ball(g,.108,.722,0,.079,.077,.08,gold)
   for(let n=0;n<9;n++)ball(g,c(n*TAU/9)*.272,-.285,s(n*TAU/9)*.27,.124,.084,.124,n%2?gold:cream)
 })
 return (t,o)=>{
   const l=.8+.14*c(t*3)+.224*o.pose-.694*o.wind
   neck.scale.y=l;head.position.y=1.122+.656*l
   head.rotation.z=.224*s(t*2.2)
   lid.rotation.x=-2.04-.398*l
   base.rotation.z=.061*s(t*6.3)
 }
}


export function pony(g,k=1,coat='#ffeac9',accent=red,royal=false){
 const p=group(g);p.scale.setScalar(k)
 // Carved carousel horse. Elevated forelegs and a swept layered mane give it a clear profile in motion.
 ball(p,0,0,0,.224,.269,.535,coat,2)
 ball(p,0,.049,.246,.214,.27,.316,coat)
 ball(p,0,.328,.376,.172,.434,.233,coat,1).rotation.x=.33
 ball(p,0,.631,.531,.188,.225,.253,coat,2)
 ball(p,0,.53,.754,.161,.153,.207,coat)
 cylinder(p,0,.284,.345,.237,.071,accent,14).rotation.x=.36
 wheel(p,0,.201,.612,.077,.04,gold)
 for(let i of both){
   ball(p,.096*i,.814,.489,.058,.135,.06,coat,1).rotation.z=-i*.25
   ball(p,.162*i,.671,.626,.028,.035,.039,ink)
   ball(p,.067*i,.539,.942,.024,.025,.023,navy,0)
   rod(p,[.179*i,.704,.554],[.148*i,.485,.792],.018,accent)
   wire(p,[[.151*i,.473,.794],[.229*i,.248,.32],[.197*i,.263,-.093]],.017,gold)
   const j=i===1?.13:-.04
   const a=[i*.154,-.065,.28],b=[i*.151,-.191+j,.56],d=[i*.158,-.379+j,.424]
   rod(p,a,b,.081,coat,8,.065)
   rod(p,b,d,.071,coat,7,.049)
   ball(p,...b,.073,.08,.074,coat)
   box(p,d[0],d[1],d[2],.107,.105,.119,accent,-.35)
   const e=[i*.148,-.037,-.28],f=[i*.136,-.277,-.387],h=[i*.163,-.557,-.509-j]
   rod(p,e,f,.125,coat,8,.076);rod(p,f,h,.073,coat,7,.054)
   box(p,h[0],h[1],h[2],.126,.124,.131,accent,-.32)
   box(p,i*.211,.021,-.098,.054,.22,.391,accent,0,0,i*.27)
   ball(p,i*.235,.025,-.128,.037,.068,.052,gold)
 }
 for(let j=0;j<6;j++){
   const y=.721-j*.107
   ball(p,0,y,.326-.043*j,.173,.158,.145,j%2?gold:accent,1).rotation.x=.373
 }
 for(let i of [-1,0,1])wire(p,[[i*.063,.077,-.366],[i*.059,.112,-.598],[i*.034,-.113,-.783],[i*.11,-.138+i*.055,-.96]],.061,i?accent:gold)
 ring(p,0,.537,.79,.155,.024,gold,14).rotation.x=.42
 ball(p,0,.224,-.114,.244,.112,.271,accent)
 if(royal){
   const crown=group(p,0,.808,.576)
   crown.rotation.x=-.087
   cylinder(crown,0,.031,0,.186,.127,gold,12,.215)
   for(let i=0;i<7;i++){
     const a=i*TAU/7
     cylinder(crown,.182*s(a),.119,.182*c(a),.089,.231,gold,6,.012)
     ball(crown,.182*s(a),.234,.182*c(a),.032,.036,.032,amber)
   }
   ball(crown,0,.084,.215,.041,.064,.037,red)
 }
 return p
}
export function carouselBody(root){
 const stage=part(root,0,.35,0,g=>{
   for(let [y,r,h,m] of [[-.182,1.61,.253,navy],[0,1.86,.198,red],[.09,1.916,.067,gold],[.162,1.872,.106,cream]])cylinder(g,0,y,0,r,h,m,32)
   for(let i=0;i<36;i++)ball(g,1.876*s(i*TAU/36),.007,1.876*c(i*TAU/36),.042,.042,.042,white,0)
   cylinder(g,0,1.239,0,.27,2.337,enamel,20)
   for(let j=0;j<8;j++)rod(g,[.271*s(j*.785),.125,.271*c(j*.785)],[.271*s(j*.785),2.49,.271*c(j*.785)],.027,gold)
 })
 const roof=part(root,0,3.226,0,g=>{
   for(let j=0;j<18;j++){
     const a=j*TAU/18,b=(j+1)*TAU/18
     const pt=(a,y,r)=>[r*s(a),y,r*c(a)]
     face(g,[pt(a,0,2.033),pt(b,0,2.033),[0,.88,0]],j%2?scarlet:cream)
     rod(g,pt(a,.022,2.026),[0,.878,0],.021,gold,5)
     const v=group(g);v.rotation.y=a
     ball(v,0,-.147,1.911,.39,.292,.154,j%2?red:enamel,1)
     star(v,0,-.16,2.061,.15,amber)
     ball(v,0,-.407,1.92,.055,.083,.058,white)
   }
   cylinder(g,0,-.067,0,2.047,.096,gold,36)
   cylinder(g,0,.887,0,.087,.518,gold)
   ball(g,0,1.167,0,.083,.092,.088,amber)
   face(g,[[0,1.112,0],[.582,1.017,.083],[0,.876,0]],red)
   for(let j=0;j<5;j++){
     const a=j*TAU/5
     rod(g,[.527*s(a),-.433,.527*c(a)],[.344*s(a),.436,.344*c(a)],.043,gold)
   }
 })
 return {stage,roof}
}
export function king(root){
 const {stage,roof}=carouselBody(root)
 const axle=group(root)
 const horses=Array.from({length:6},(_,j)=>{
   const a=group(axle);a.rotation.y=j*TAU/6
   const slot=group(a,0,0,1.518)
   const pole=part(slot,0,0,0,g=>{
     cylinder(g,0,1.736,0,.045,2.468,gold)
     for(let i of [1,2])cylinder(g,0,i===1?.686:2.654,0,.103,.162,amber)
   })
   const horse=part(slot,0,1.316,0,g=>{pony(g,1.046,j%2?cream:'#77baba',j%2?red:navy).rotation.y=1.52})
   return {slot,pole,horse}
 })
 const royal=part(root,0,1.296,1.01,g=>{
   const h=pony(g,1.72,'#ffc156','#a82c43',true);h.rotation.y=-.66
 })
 return (t,o)=>{
   let u=o.finish
   roof.position.y=3.25+.057*s(t*2.17)-.49*u
   roof.rotation.y=-t*.167+u*3.5
   axle.rotation.y=o.showcase?t*.967+o.pose*2.32:o.resolved?3.5*Math.min(o.time,1.97)+2.3*ease((o.time-1.37)/1.42):o.trial?(o.trial.locked?-Math.abs(o.trial.rotation):t*1.37):t*.79
   royal.position.y=1.397+.105*c(t*3.37)+s(u*Math.PI)*.704
   royal.position.z=1.738
   royal.rotation.x=-.143+.109*s(2*t)-.47*u
   for(let [j,{slot,pole,horse}]of horses.entries()){
     const z=o.resolved?ease((o.time-j*.1)/1.19):0
     slot.position.z=1.523+.198*s(t*3+j)+s(Math.PI*z)*2.94-1.38*z
     horse.position.y=1.381+.22*s(3*t+j)+s(z*Math.PI)*.975-.51*z
     pole.scale.y=1-z*.937
     horse.scale.setScalar(1-ease((z-.77)/.23))
     horse.rotation.y=z*Math.PI
   }
 }
}
