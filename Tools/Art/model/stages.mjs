import {T,V,group,mesh,box,cylinder,ring,ball,wire,rod,face,bake,halo,oval,texture,plane,sign,random,TAU,cream,gold,amber,white,cyan,red,ruby,navy,ink,blue,sea,metal,slate,copper,steel,both,s,c,sat,ease,part,cap,hardhat,wheel,star,boot,glove,fabric,button,coil,wrench,scarf,clothArm,pinstripe} from './parts.mjs'

// Draw the floor at world scale, including the border exactly outside the walkable area.
// The centre stays dark enough to see the signal wires, hazard warnings and yellow coat.
const frost='#a3c5dd',snow='#c6e0f4',wood='#653927',lit='!#ffdc8e',whiteIce='!#9ffaff'
function flooring() {}
function fir(p,x,z,h,r){
 const a=group(p,x,0,z);a.rotation.y=r()*3
 cylinder(a,0,h*.25,0,h*.047,h*.55,wood,7)
 for(let i=0;i<3;i++){
   const w=h*(.244-i*.045)
   cylinder(a,0,h*(.388+i*.179),0,w,h*.5,i===1?'#1b3d55':'#163247',7,.001)
   cylinder(a,0,h*(.43+i*.179),0,w*.91,h*.46,i===1?'#759ab7':'#6182a2',7,.001)
 }
}
function winter(parent,rail){
 const r=random(514)
 part(parent,0,0,0,p=>{
   for(let j=-9;j<=9;j++){
     const x=j*4.33
     ball(p,x,.4,-34-r()*6,9,4.68+r()*5,7,'#17304b')
   }
   for(let j=0;j<56;j++)fir(p,(r()-.5)*57,-17-r()*16,3+r()*7,r)
   for(const k of both)for(let i=0;i<14;i++)fir(p,k*(14.75+r()*5),-14+i*1.65,4+r()*6,r)
   for(let i=0;i<150;i++){
     const side=i%2?-1:1
     const x=i%3?side*(10.16+r()*3.82):(r()-.5)*28
     const z=i%3?(r()-.5)*16:side*(rail?7.84+r()*2.07:6.68+r()*2.51)
     ball(p,x,.023,z,.5+r(),.13+r()*.21,.46+r()*.72,i%2?'#6f94ad':'#84abc6',1)
   }
   for(let i=0;i<125;i++){
     const x=(r()-.5)*22,z=(i%2?-1:1)*(5.74+r()*.74)
     ball(p,x,.03,z,r()*.36+.04,r()*.12+.02,r()*.35+.09,'#9fb9ce',0)
   }
   for(const k of both){
     for(let i=0;i<5;i++){
       const x=k*10.52,z=i*2.77-5.5
       cylinder(p,x,.59,z,.082,1.21,navy,6)
       ball(p,x,1.194,z,.131,.122,.117,rail?lit:cyan,1)
       if(i!==4)for(const h of [.37,.94,1.02])box(p,x,h,z+1.392,.075,.074,2.79,h>1?frost:navy)
     }
   }
 })
}

function station(p){
 flooring(p,'C');winter(p,true)
 part(p,0,0,0,k=>{
   // A worn timber depot and a lit ticket window beyond the railway.
   box(k,0,2.27,-14.2,22,4.74,5.17,'#70463d')
   for(let x=-10.8;x<=10.8;x+=.43)box(k,x,2.17,-11.558,.39,4.41,.16,'#8a5443')
   for(let j=-4;j<=4;j++){
     const x=j*2.21
     box(k,x,1.69,-11.43,1.81,2.3,.153,navy)
     for(let a of both)for(let b of both)box(k,x+a*.381,1.79+b*.49,-11.32,.7,.894,.115,(j+Math.sign(b))%3?'!#ffc47f':'!#facba4')
     box(k,x,.626,-11.263,1.94,.14,.43,frost)
     box(k,x,2.896,-11.197,1.98,.12,.317,navy)
     cylinder(k,x+1.136,1.92,-10.23,.104,3.87,metal,8)
   }
   for(let a of both){
     box(k,0,4.99,-14.08+2.62*a,23,.28,5.9,slate,.344*a)
     box(k,0,5.173,-14.08+2.62*a,23.05,.14,5.94,snow,.344*a)
   }
   box(k,0,4.04,-8.86,23,.19,.22,wood)
   for(let i=-21;i<=21;i++)ball(k,i*.527,3.86,-8.83,.06,.103,.06,lit)
   for(let i=-25;i<=25;i++)box(k,i*.61,.07,-7.76,.29,.168,2.42,wood)
   for(let d of both)box(k,0,.2,-7.76+d*.8,39,.16,.109,metal)
   for(let j of both){
     const x=j*7.55,z=-6.07
     cylinder(k,x,1.83,z,.084,3.73,slate,7)
     for(let y of [.16,.41,2.87,3.86])cylinder(k,x,y,z,.17,.146,gold)
     cylinder(k,x,3.46,z,.196,.89,lit,7,.27)
     cylinder(k,x,4,z,.455,.34,navy,8,.04)
     cylinder(k,x,4.1,z,.437,.31,snow,8,.014)
     box(k,x-j*.72,2.439,z,1.55,.62,.11,navy)
     // A signal on a counterweighted hinge.
     const X=j*10.5
     rod(k,[X,0,-8.62],[X,4.93,-8.62],.133,navy)
     box(k,X-j*.76,4.59,-8.53,1.7,.317,.21,red,0,0,.25*j)
     ball(k,X,4.41,-8.38,.183,.183,.13,'!#ff5840')
   }
 })
 for(let j of both){
   halo(p,j*7.55,3.46,-5.984,3.7,3.7,'#ff944e',.76)
   oval(p,j*7.55,-5.99,8,8,'#ffb165',.39,true,.018)
   sign(p,j*6.83,2.439,-5.989,1.57,.629,j===1?'EAST':'WEST')
   halo(p,j*4,1.84,-10.4,7.82,5.94,'#ff8245',.35)
 }
 sign(p,0,4.15,-8.669,5.35,1.07,'HARLAN',cream,'#223747')
 const train=part(p,0,0,-7.76,k=>{
   for(let j=-1;j<=1;j++){
     const car=group(k,j*8.966,0,0)
     box(car,0,.649,0,8.99,.27,1.882,ink)
     box(car,0,1.622,0,8.599,1.878,2.21,j===0?'#822c36':'#224757')
     box(car,0,2.644,0,8.839,.277,2.53,navy)
     box(car,0,2.829,0,8.928,.129,2.51,snow)
     box(car,0,2.48,1.13,8.637,.083,.092,gold)
     box(car,0,1.347,1.13,8.587,.108,.093,gold)
     for(let i=-3;i<=3;i++){
       let x=i*1.146
       box(car,x,1.902,1.129,1,.91,.096,slate)
       box(car,x,1.902,1.192,.878,.792,.085,i%2?'!#ffa14f':'!#ffe4a2')
       box(car,x,2.047,1.25,.87,.067,.051,slate)
       if((i+j)%3===0)ball(car,x+.117,1.58,1.255,.244,.377,.043,'#774239')
     }
     for(const i of [-3.51,-2.68,2.68,3.51]){
       rod(car,[i,.561,.69],[i,.561,1.17],.417,ink,12)
       ball(car,i,.56,1.189,.159,.157,.043,metal)
     }
   }
 })
 const bench=part(p,0,0,-2.27,k=>{
   for(let i=-1;i<=1;i++){
     box(k,0,.51,i*.235,3.02,.145,.219,i===0?'#bf7143':'#a65d36')
     box(k,0,.96+i*.241,-.351,3.08,.211,.126,'#a75835')
   }
   for(const a of both){
     const x=a*1.217
     for(let q of both)rod(k,[x,.05,q*.28],[x,.547,q*.206],.076,navy)
     box(k,x,.879,-.446,.135,1.237,.15,navy)
     rod(k,[x,.863,-.4],[x,.863,.281],.065,navy)
     rod(k,[x,.871,.28],[x,.508,.285],.067,navy)
     ball(k,x,.881,.289,.081,.074,.075,gold)
   }
   box(k,0,1.386,-.343,3.149,.124,.21,snow)
   for(let j=0;j<15;j++)ball(k,-1.438+j*.204,1.432,-.349,.184,.06+.044*c(j*2),.136,snow)
   box(k,-.527,.592,.025,1.981,.11,.693,snow)
   ball(k,-1.19,.632,.11,.424,.144,.282,snow)
   ball(k,1.373,.601,.012,.21,.084,.324,snow)
 })
 const dry=part(p,-.18,.644,-2.095,k=>{
   box(k,-.203,.102,.04,1.428,.237,.757,'#225a66',0,-.034)
   box(k,-.173,.213,.05,1.313,.149,.721,'#337783',0,-.034)
   box(k,-.62,.17,.055,.117,.294,.795,gold,0,-.034)
   box(k,-.497,.17,.05,.063,.311,.779,frost,0,-.034)
   box(k,.14,-.071,.334,.41,.563,.192,'#307584',-.219,.26,-.14)
   box(k,.154,-.203,.369,.449,.096,.216,gold,-.217,.261,-.14)
   hardhat(k,-.371,.379,-.02,.419,'#ffc046',false)
 })
 const beam=oval(p,0,-2.07,6.61,4.71,'#ffaf49',.44,true,.021)
 const key=new T.PointLight('#ffc389',0,5.8,1.6);key.position.set(.67,2.21,-1.52);p.add(key)
 return (g,t)=>{
   const q=g.trial,close=g.state==='resolve'||g.state==='nightend',focus=!!q&&g.state==='trial'
   const k=close?ease((g.pt-1.09)/1.09):0
   const at=focus?q.timer:close?1.7+g.pt:t*.72
   const a=at/3.8,dir=Math.floor(a)%2?1:-1
   train.position.x=((a%1)-.5)*dir*55
   train.visible=!close||g.pt<1.87
   bench.visible=dry.visible=beam.visible=k>0
   bench.scale.setScalar(k);dry.scale.setScalar(ease((k-.37)/.63))
   key.intensity=6*k
 }
}

function porcelain(p,x,y,z,h){
 cylinder(p,x,y+h*.49,z,.074,h,metal)
 for(let i=0;i<6;i++)cylinder(p,x,y+i*h/6+.05,z,.188,.11,i%2?'#5b8b95':'#b8dfdf',9,.125)
 cylinder(p,x,y+h,z,.131,.119,copper)
}
function substation(p,view){
 flooring(p,'F');winter(p,false)
 const r=random(303)
 const banks=[-7,6.9,0],lights=[]
 part(p,0,0,0,k=>{
   for(const j of both){
     const x=j*11.65
     for(let a of both){
       rod(k,[x+a*1.86,0,-9.61],[x+a*.469,8.267,-9.61],.139,metal)
       for(let n=0;n<5;n++)
         rod(k,[x+a*(1.86-n*.273),n*1.613,-9.61],[x-a*(1.58-n*.28),(n+1)*1.613,-9.61],.071,metal)
     }
     for(let i=0;i<2;i++){
       box(k,x,5.4+i*2.32,-9.58,5.42,.241,.292,metal)
       box(k,x,5.56+i*2.32,-9.58,5.47,.108,.337,snow)
       for(let a of both)porcelain(k,x+2.11*a,5.4+i*2.32,-9.58,.86)
     }
     for(let i=0;i<4;i++){
       const z=-9.585+i*.17,h=6.28+i%2*2.32
       wire(k,[[x-2.111*j,h,z],[-1,4.1+i*.84,z-.9],[j*-9.539,h,z]],.029,i%2?slate:'#588196',17)
       wire(k,[[x-2.111*j,h,z],[12.25*j,3.56,-1.8],[12.4*j,5.476,6.24]],.034,slate,16)
     }
     for(const z of [-3.35,3.41]){
       cylinder(k,10.94*j,2.14,z,.132,4.266,metal)
       box(k,10.94*j,4.06,z,1.75,.19,.31,slate)
       box(k,10.214*j,3.78,z,.57,.4,.716,navy)
       box(k,10.153*j,3.633,z+.257,.545,.223,.361,whiteIce)
     }
   }
   for(const x of banks){
     const z=-7.834
     box(k,x,1.367,z,4.693,2.692,2.461,'#274258')
     for(let i=0;i<14;i++)box(k,x-2.14+i*.329,1.351,z+1.336,.11,2.135,.256,i%2?metal:slate)
     box(k,x,2.692,z,5.12,.254,2.778,metal)
     box(k,x,2.85,z,5.17,.121,2.896,frost)
     box(k,x,.271,z,5.02,.34,2.66,navy)
     for(let i=0;i<3;i++){
       const X=x+(i-1)*1.553
       porcelain(k,X,2.83,z,1.131)
       wire(k,[[X,3.99,z],[X+.46,4.614,z-1],[X+1.51,4.2,-10.79]],.052,copper)
     }
     for(let n=0;n<19;n++){
       const d=r()*.633+.133
       cylinder(k,x-2.43+n*.27,2.847-d/2,z+1.47,.003,d,'#8ab4d0',5,.067+r()*.073)
     }
     box(k,x,1.388,z+1.644,1.068,1.13,.18,navy)
     face(k,[[x-.431,1.054,z+1.75],[x+.431,1.054,z+1.75],[x,1.836,z+1.75]],gold)
     box(k,x,1.393,z+1.779,.089,.266,.04,ink);ball(k,x,1.184,z+1.785,.059,.054,.034,ink)
   }
   for(let j=-8;j<=8;j++){
     const x=j*1.393
     cylinder(k,x,.58,-5.998,.067,1.183,slate)
     ball(k,x,1.16,-5.998,.099,.105,.101,frost)
   }
   for(const h of [.36,1.11])box(k,0,h,-5.998,23,.072,.12,metal)
 })
 for(const x of banks){
   const y=2.478,z=-6.21
   const bulb=ball(p,x,y,z,.281,.138,.131,new T.MeshBasicMaterial({color:'#cf6348'}))
   const glare=halo(p,x,y,z+.139,3.17,2.39,'#ffc255')
   const footprint=oval(p,x,-5.9,6.71,8.71,'#ffaf43',.23,true,.021)
   const tower=part(p,x,0,0,k=>{
     for(const v of [-1,1])for(let i=0;i<5;i++){
       ball(k,v*(1.14+i*.245),2.496,-6.46,.076,.089,.085,amber)
     }
     for(let i=0;i<3;i++)ball(k,(i-1)*1.553,3.937,-7.834,.182,.131,.175,lit)
   })
   lights.push({bulb,glare,footprint,tower})
 }
 for(const j of both)for(let z of [-3.35,3.41])halo(p,10.153*j,3.63,z+.44,2.87,2.37,'#86faff',.52)
 const boxSet=group(p),ringing=group(p)
 const fuses=banks.map(()=>{
   const f=part(boxSet,0,0,0,k=>{
     box(k,0,.308,0,.664,.594,.477,slate)
     box(k,0,.317,.221,.558,.5,.114,blue)
     cylinder(k,0,.691,0,.171,.194,metal)
     for(const j of both)box(k,j*.125,.314,.344,.067,.217,.067,copper)
     box(k,0,.39,.352,.328,.081,.073,cream)
   })
   f.top=ball(f,0,.824,0,.131,.172,.124,new T.MeshBasicMaterial({color:'#ff4949'}))
   f.glow=halo(f,0,.828,0,1.525,1.536,'#ffac54')
   oval(f,0,0,1.78,1.43)
   return f
 })
 // A red telephone. The receiver, the cord and the base move independently.
 const tel=group(ringing,0,0,3.32)
 part(tel,0,0,0,k=>{
   cylinder(k,0,.111,0,.377,.199,navy,12,.312)
   cylinder(k,0,.541,0,.113,.848,metal)
   for(const y of [.164,.78,.85])cylinder(k,0,y,0,.184,.091,gold)
   box(k,0,.939,0,1.076,.127,.727,slate)
   box(k,0,1.041,0,.861,.126,.56,'#ab182e')
   box(k,0,1.181,0,.823,.196,.548,red,.19)
   for(let i of both)box(k,i*.28,1.288,-.073,.146,.237,.266,red)
   const dial=group(k,0,1.286,.088);dial.rotation.x=-1.38
   ring(dial,0,0,0,.146,.044,ink,16)
   for(let i=0;i<10;i++)ball(dial,c(i*.628)*.134,s(i*.628)*.134,.031,.022,.022,.017,cream)
   ball(dial,0,0,.01,.088,.088,.021,gold)
 })
 const rec=part(tel,0,1.412,-.085,k=>{
   wire(k,[[-.384,-.035,0],[-.269,.019,0],[0,.051,0],[.268,.018,0],[.377,-.041,0]],.085,'#f22736',13)
   for(let d of both){
     ball(k,d*.382,-.015,0,.156,.14,.134,'#f32c35')
     cylinder(k,d*.382,-.119,0,.171,.119,'#e51b2f',12,.143)
     cylinder(k,d*.382,-.177,0,.121,.037,ink)
   }
 })
 const glow=halo(tel,0,1.31,0,2.59,2.45,'#ff5025',.51)
 const cordPts=new Float32Array(36*3)
 const cordGeo=new T.BufferGeometry();cordGeo.setAttribute('position',new T.BufferAttribute(cordPts,3))
 const cord=new T.Line(cordGeo,new T.LineBasicMaterial({color:'#fc8060'}));cord.frustumCulled=false;tel.add(cord)
 const receiverEnd=V()
 const groundTool=part(ringing,1.884,.077,2.959,k=>wrench(k,0,0,0,1.15))
 groundTool.rotation.order='YXZ';groundTool.rotation.x=-1.55;groundTool.rotation.y=.44
 const light=new T.PointLight('#ff6e38',0,4.61,1.39);light.position.set(0,2.21,3.33);ringing.add(light)
 return (g,t)=>{
   const q=g.trial,final=g.state==='resolve'||g.state==='nightend',qtime=final?g.pt:0
   boxSet.visible=!!q&&g.state==='trial'
   ringing.visible=!!q&&g.state!=='overture'
   lights.forEach(({bulb,glare,footprint,tower},i)=>{
     const on=final||q&&q.act>i
     tower.visible=!!on;glare.visible=footprint.visible=!!on
     bulb.material.color.set(on?'#ffe680':'#819bb5')
     if(boxSet.visible){
       const f=fuses[i],l=g.lamps[i]
       f.position.set(l.x,0,l.z);f.top.material.color.set(l.lit?'#ffde74':i===q.act?'#65f7ed':'#5b7391')
       f.glow.visible=l.lit||q.act===i
       f.glow.material.color.set(l.lit?'#ffb844':'#51ffed')
     }
   })
   if(!ringing.visible)return
   const answer=ease((qtime-2.55)/1.05),buzz=(final?1-answer:q.locked?1:.1)
   glow.material.opacity=(.17+.4*(.5+.5*s(t*21)))*buzz
   light.intensity=2.9*buzz
   const socket=view.cast.grip
   groundTool.visible=final&&qtime>=2.77
   if(groundTool.visible){
     const fall=ease((qtime-2.77)/.362)
     groundTool.position.y=.088+.47*(1-fall)
     groundTool.rotation.x=-1.571*fall;groundTool.rotation.z=-1.797*(1-fall)
   }
   rec.position.set(0,1.412+.013*s(t*54)*buzz,-.085)
   rec.rotation.z=answer*1.367+.028*s(t*54)*buzz;rec.rotation.x=.22*answer;rec.rotation.y=.27*answer
   rec.scale.setScalar(1+.39*answer)
   if(socket&&final){
     const finalHold=socket.body.localToWorld(V(-.924,2.203,.92))
     rec.position.lerp(tel.worldToLocal(finalHold),answer)
     rec.position.x-=.397*s(answer*Math.PI);rec.position.z+=.236*s(answer*Math.PI)
     const grip=tel.localToWorld(rec.position.clone().add(V(-.127*answer,-.126*answer,-.041)))
     socket.reach(grip,ease((qtime-1.736)/.804))
   }
   rec.updateMatrix();receiverEnd.set(-.362,-.09,0).applyMatrix4(rec.matrix)
   for(let i=0;i<36;i++){
     const x=i/35,h=s(Math.PI*x)
     cordPts[i*3]=-.41+(receiverEnd.x+.41)*x-h*(.21+.483*answer)+.03*s(x*106)
     cordPts[i*3+1]=1.04+(receiverEnd.y-1.04)*x-h*(.64+.317*answer)
     cordPts[i*3+2]=.05+(receiverEnd.z-.05)*x+h*.162+.038*c(x*106)
   }
   cordGeo.attributes.position.needsUpdate=true
 }
}

function parade(p){
 flooring(p,'E')
 const ticker=group(p)
 const bulb=[]
 part(p,0,0,0,g=>{
   for(const k of both){
     const x=k*8.61,z=-6.62
     cylinder(g,x,2.11,z,.161,4.21,'#af5a37')
     for(let i=0;i<7;i++)cylinder(g,x,.35+i*.584,z,.167,.281,i%2?gold:cream)
     cylinder(g,x,4.04,z,.37,.57,red,8,.035)
     ball(g,x,4.43,z,.161,.169,.149,lit)
     for(let z of [-4.9,-2.62,-.34,1.94,4.22]){
       const a=group(g,k*9.976,0,z)
       cylinder(a,0,.433,0,.336,.854,red,12)
       for(let y of [.09,.859])cylinder(a,0,y,0,.391,.155,gold,12)
       ball(a,0,1.094,0,.225,.28,.243,lit)
     }
   }
   const poly=[]
   for(let i=-12;i<=12;i++){
     const x=i*.712,y=3.49+.677*(i/12)**2
     poly.push([x,y,-6.62])
     face(g,[[x-.3,y,-6.6],[x,y-(i%2?.54:.7),-6.59],[x+.3,y,-6.6]],i%3===0?'#f5ba54':i%3===1?red:sea)
     ball(g,x-.32,y,-6.58,.057,.097,.053,lit)
   }
   wire(g,poly,.027,copper,28)
   // Keep the dance floor clear. Warnings are projected by the player.
 })
 for(let i=0;i<9;i++){
   const a=TAU*i/9
   bulb.push(oval(ticker,s(a)*4.71,c(a)*4.71,1.68,1.68,'#ff8a2c',.37,true,.027))
 }
 sign(p,0,3.825,-6.485,5.51,.915,'ONE MORE RIDE','#ffe0a0',ruby)
 return (g,t)=>{ticker.rotation.y=g.trial?.locked?-g.trial.rotation:t*.39}
}
export {station,parade,substation}
