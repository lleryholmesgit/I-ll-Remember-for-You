import {T,V,group,box,mesh,ball,cylinder,rod,ring,wire,face,bake,halo,oval,TAU,plane} from './geo.mjs'
const wood='#985437',grain='#67392e',edge='#ca8052',steel='#26323c',green='#305657',patina='#467673',brass='#dc8c47',copper='#b75c32',gold='!#ffd985',core='!#fff1b8',cyan='!#9eeff1',boots='#37212a'
function sleeve(p,y,r,w,c=steel){
  cylinder(p,0,y,0,r,w,c,10)
  cylinder(p,0,y-w*.43,0,r*1.015,w*.1,brass,10)
  cylinder(p,0,y+w*.43,0,r*1.015,w*.1,brass,10)
}
function hand(p,s){
  const o=group(p,0,-.61,0)
  ball(o,0,0,0,.212,.237,.184,grain)
  for(let n=-1;n<=1;n++){
    box(o,.103*n,-.13,.059,.088,.224,.193,wood,.25,0,.058*n)
    box(o,.103*n,-.231,.12,.081,.112,.107,patina,.4)
  }
  ball(o,-s*.171,-.035,.127,.098,.15,.097,green)
  return o
}
export function giant(parent) {
  const root=group(parent),body=group(root,0,1.12,0)
  const shell=group(body)
  // A strapped bundle of old cedar poles, copper coils and a little porch on his chest.
  cylinder(shell,0,.37,0,.442,.94,grain,10,.616)
  for(let i=0;i<10;i++){
    const a=i*TAU/10,cos=Math.cos(a),sin=Math.sin(a)
    rod(shell,[cos*.317,.01,sin*.3],[cos*.492,1.048,sin*.45],.144,i%2?wood:edge,7,.163)
  }
  sleeve(shell,.165,.504,.158)
  sleeve(shell,.91,.633,.157,green)
  for(let i=-1;i<=1;i++)box(shell,0,.11+i*.035,.51,.268,.016,.04,brass)
  for(let i=0;i<4;i++)ring(shell,0,.276+i*.049,0,.514+i*.012,.024,copper,16,true)
  for(const s of [-1,1]){
    box(shell,.555*s,.91,0,.39,.345,.717,patina,0,0,-s*.12)
    box(shell,.56*s,1.098,0,.419,.062,.738,brass,0,0,-s*.12)
    ball(shell,.571*s,.921,.367,.067,.067,.04,brass)
    box(shell,.42*s,.634,-.455,.147,.92,.139,steel,0,0,-.19*s)
    wire(shell,[[.42*s,1.19,-.49],[.65*s,1.48,-.54],[.85*s,1.22,-.45],[.75*s,.84,-.24]],.044,copper)
    wire(shell,[[.37*s,.106,.295],[.525*s,.362,.5],[.456*s,.71,.426],[.388*s,.884,.23]],.039,green)
    rod(shell,[.308*s,.362,.683],[.308*s,.992,.683],.044,brass,6)
    box(shell,.163*s,1.055,.584,.438,.086,.388,green,0,0,-s*.475)
    ball(shell,.168*s,.36,.73,.034,.033,.031,brass)
  }
  box(shell,0,.66,.521,.691,.673,.248,steel)
  box(shell,0,.641,.661,.547,.531,.14,'#cf6833')
  box(shell,0,.35,.611,.742,.084,.313,green)
  box(shell,0,.305,.618,.616,.043,.267,brass)
  cylinder(shell,0,1.17,0,.25,.35,steel)
  for(let i=0;i<4;i++)cylinder(shell,0,1.075+i*.048,0,.262,.02,copper)
  // The crossarm wraps around his shoulders like a yoke.
  box(shell,0,1.21,-.395,2.185,.124,.209,wood)
  for(let s of [-1,1]){
    box(shell,.878*s,1.219,-.398,.117,.185,.25,brass)
    cylinder(shell,.956*s,1.428,-.394,.037,.412,brass,6)
    for(let n=0;n<3;n++)cylinder(shell,.956*s,1.395+n*.079,-.394,.112,.048,n===2?patina:'#8bb0a1',7,.075)
    wire(shell,[[s*.948,1.58,-.394],[s*.732,1.209,-.68],[s*.25,.945,-.658],[0,1.25,-.488]],.025,steel)
    wire(shell,[[s*.958,1.38,-.39],[s*1.069,.831,-.358],[s*.69,.387,-.586],[s*.306,.624,-.5]],.024,copper)
  }
  bake(shell)
  const light=group(body,0,.65,.75)
  box(light,0,0,0,.47,.471,.054,gold);ball(light,0,0,.03,.17,.188,.042,core)
  for(let s of [-1,1])box(light,s*.124,.006,.044,.017,.48,.032,grain)
  box(light,0,.128,.045,.47,.015,.03,grain);bake(light)
  const glow=halo(light,0,0,.08,2.5,2.5,'#ff9531',.88)
  const head=group(body,0,1.28,0)
  box(head,0,.292,.046,.962,.55,.701,wood)
  box(head,0,.28,.387,.88,.436,.092,steel)
  box(head,0,.28,.442,.773,.329,.051,'#172028')
  box(head,0,.529,.125,1.047,.128,.777,green)
  box(head,0,.615,.016,.86,.086,.671,patina)
  box(head,0,.47,.49,1.07,.047,.205,brass,.126)
  box(head,0,.04,.06,.84,.106,.683,grain)
  box(head,0,.03,.43,.478,.065,.052,copper)
  for(let s of [-1,1]){
    cylinder(head,s*.511,.237,.036,.208,.128,brass,10).rotation.z=1.571
    cylinder(head,s*.583,.237,.036,.153,.059,green,10).rotation.z=1.571
    ball(head,s*.613,.237,.036,.04,.081,.081,patina)
    for(let n of [-1,1])ball(head,s*.422,.287+n*.163,.452,.027,.028,.023,brass,0)
  }
  rod(head,[.251,.639,-.136],[.371,.907,-.19],.023,steel,5)
  ball(head,.374,.914,-.19,.052,.058,.052,gold)
  bake(head)
  const eyes=group(head,0,.275,.483)
  for(let s of [-1,1]){
    ball(eyes,s*.179,0,0,.053,.103,.036,core,2)
    halo(eyes,s*.179,0,.019,.56,.54,'#ffb645',.68)
  }
  const arms=[],legs=[]
  for(let s of [-1,1]){
    const pivot=group(body,s*.744,.904,0)
    const upper=group(pivot)
    ball(upper,0,0,0,.25,.272,.259,steel)
    cylinder(upper,0,-.298,0,.154,.499,wood,8,.201)
    sleeve(upper,-.211,.203,.106,green);sleeve(upper,-.447,.188,.101)
    ball(upper,0,-.555,0,.174,.156,.17,copper)
    for(let a=-1;a<=1;a++)wire(upper,[[.08*s,.025,.062*a],[s*(.25+a*.04),-.211,.063*a],[s*.189,-.435,.085*a],[.035*s,-.57,.062*a]],.022,a?copper:steel)
    bake(upper)
    const fore=group(pivot,0,-.56,0)
    cylinder(fore,0,-.278,0,.217,.48,wood,8,.171)
    for(let n=0;n<5;n++)cylinder(fore,0,-.136-n*.038,0,.197+n*.009,.022,n%2?brass:copper,8)
    sleeve(fore,-.431,.236,.178,green);hand(fore,s);bake(fore)
    arms.push({pivot,fore,s})
    const thigh=group(root,.301*s,1.132,0)
    ball(thigh,0,0,0,.216,.17,.215,steel)
    cylinder(thigh,0,-.269,0,.165,.467,wood,7,.205)
    sleeve(thigh,-.337,.218,.114);ball(thigh,0,-.483,.045,.204,.19,.214,brass)
    const shin=group(thigh,0,-.487,0)
    cylinder(shin,0,-.247,0,.217,.428,grain,8,.178)
    sleeve(shin,-.219,.213,.208,patina)
    const toe=group(shin,0,-.44,0)
    box(toe,0,-.048,.074,.471,.267,.694,steel)
    box(toe,0,-.119,.1,.5,.135,.749,grain)
    box(toe,0,.013,.3,.491,.137,.295,patina,.2)
    box(toe,0,-.071,.456,.448,.04,.034,brass)
    bake(toe);bake(shin);bake(thigh);legs.push({thigh,shin,toe,s})
  }
  const foot=oval(root,0,0,2.75,1.94,'#050816',.85),pool=oval(root,0,.5,3.2,3.8,'#f09b3d',.23,true,.029)
  const lamp=new T.PointLight(0xff9a37,3.45,4.85,2);lamp.position.set(0,.69,1.12);body.add(lamp)
  const socket=group(arms[0].fore,0,-.625,.14)
  const shoulder=group(body,-.68,1.105,.305)
  return {root,body,head,light,eyes,arms,legs,glow,foot,pool,lamp,socket,shoulder}
}


export function june(parent){
  const root=group(parent),body=group(root,0,.485,0),shell=group(body)
  const hair='#582c28',lightHair='#7f3f2b',skin='#f8bb8b',rain='#ffb51e',scarlet='#d93b31',sock='#fff6dc',ink='#291d26'
  cylinder(shell,0,.206,0,.289,.546,rain,14,.19)
  cylinder(shell,0,-.035,0,.298,.048,'#ffd457',14,.29)
  cylinder(shell,0,.495,0,.116,.171,skin,10)
  ring(shell,0,.415,-.033,.213,.058,'#f39c0e',14,true)
  for(let i=0;i<3;i++)ball(shell,0,.061+i*.12,.268-i*.024,.024,.024,.029,'#87452a',0)
  for(let s of [-1,1])box(shell,s*.151,.105,.203,.119,.085,.043,'#e48a0f',.22,s*.55,-s*.18)
  box(shell,0,.195,-.242,.37,.39,.196,'#2f5b64',.1)
  box(shell,0,.256,-.341,.401,.174,.073,'#498485',.05)
  box(shell,0,.196,-.383,.064,.098,.019,brass)
  for(const s of [-1,1])rod(shell,[s*.164,.06,-.14],[s*.153,.49,.011],.032,boots)
  cylinder(shell,0,.48,.015,.24,.113,scarlet,12,.219)
  ball(shell,-.128,.444,.199,.085,.082,.072,'#ed5240')
  bake(shell)
  const scarf=group(body,0,.465,-.152)
  box(scarf,.08,-.04,-.234,.146,.039,.503,scarlet,-.19,-.27)
  box(scarf,-.075,-.026,-.164,.111,.04,.345,'#ed5038',-.18,.31)
  bake(scarf)
  const head=group(body,0,.541,.02)
  ball(head,0,.265,.031,.361,.36,.334,skin,3)
  for(let s of [-1,1]){
    ball(head,s*.321,.224,.035,.072,.092,.056,'#e6926b')
    ball(head,s*.203,.171,.302,.065,.028,.025,'#f09173')
    rod(head,[s*.084,.34,.358],[s*.185,.336,.318],.012,hair,6)
  }
  ball(head,0,.19,.363,.025,.026,.021,'#e29770')
  wire(head,[[-.047,.133,.342],[-.006,.128,.35],[.043,.134,.342]],.0075,'#9b4e3a',5)
  ball(head,0,.348,-.064,.405,.401,.364,hair,2)
  ball(head,.004,.188,-.162,.367,.284,.28,hair,2)
  for(let i=-2;i<=2;i++){
    let x=i*.135,y=.51-Math.abs(i)*.019
    ball(head,x,y,.233-.019*i*i,.154,.123+(i===-1?.056:0),.135,i%2?hair:lightHair,1).rotation.z=-.39
  }
  for(let s of [-1,1]){
    ball(head,s*.321,.318,.137,.087,.205,.115,hair,1)
    ball(head,s*.344,.081,-.156,.119,.205,.134,hair,1).rotation.z=-s*.21
    for(let i=0;i<3;i++)ball(head,s*(.347+i*.015),-.018-i*.077,-.183,.094-i*.01,.081,.095,hair,1)
    ball(head,s*.38,-.199,-.179,.077,.035,.067,scarlet)
    ball(head,s*.39,-.242,-.174,.064,.064,.063,lightHair)
  }
  ball(head,0,.528,-.067,.428,.292,.378,rain,2)
  ring(head,0,.542,-.044,.389,.059,'#ffd65a',24,true)
  ball(head,.032,.811,-.093,.074,.059,.071,'#eb7e12')
  // A small paper star pinned to her cap.
  for(let i=0;i<5;i++){
    const a=i*TAU/5
    face(head,[[.237+Math.sin(a)*.083,.595+Math.cos(a)*.083,.36],[.237+Math.sin(a+1.9)*.035,.595+Math.cos(a+1.9)*.035,.35],[.237+Math.sin(a-1.9)*.035,.595+Math.cos(a-1.9)*.035,.35]],'!#fff3a8')
  }
  bake(head)
  const eyes=group(head,0,.249,.334)
  for(let s of [-1,1]){
    ball(eyes,s*.132,0,.006,.034,.053,.025,ink,2)
    ball(eyes,s*.132-.009,.021,.029,.011,.014,.009,'!#fff8f4')
  }
  bake(eyes)
  const arms=[],legs=[]
  for(let s of [-1,1]){
    const a=group(body,s*.224,.423,.01)
    ball(a,0,0,0,.096,.112,.104,rain)
    cylinder(a,0,-.142,0,.09,.28,rain,9,.097)
    cylinder(a,0,-.279,0,.097,.064,'#ffd364')
    ball(a,0,-.352,.02,.079,.092,.084,skin)
    ball(a,-s*.061,-.335,.056,.04,.049,.046,skin)
    if(s<0){
      cylinder(a,0,-.394,.023,.067,.396,'#305566',10,.06)
      cylinder(a,0,-.551,.023,.108,.16,'#336375',10,.076)
      cylinder(a,0,-.622,.023,.117,.063,brass,10)
      cylinder(a,0,-.66,.023,.097,.021,'!#f6ffdd')
    }
    bake(a);arms.push(a)
    const thigh=group(root,.122*s,.489,0)
    cylinder(thigh,0,-.104,0,.069,.226,'#364156',8,.082)
    ball(thigh,0,-.196,.02,.071,.072,.072,'#364156')
    const shin=group(thigh,0,-.193,0)
    cylinder(shin,0,-.096,0,.064,.199,sock,8,.068)
    for(let i=0;i<2;i++)cylinder(shin,0,-.04-i*.046,0,.069,.026,scarlet,8)
    cylinder(shin,0,-.189,0,.081,.176,boots,8,.089)
    cylinder(shin,0,-.129,0,.097,.034,'#9d4732')
    ball(shin,0,-.227,.052,.094,.074,.151,'#89412b')
    box(shin,0,-.272,.044,.182,.044,.248,boots)
    bake(shin);bake(thigh);legs.push({thigh,shin,s})
  }
  const socket=group(arms[0],0,-.692,.02)
  const glow=halo(socket,0,0,0,.83,.83,'#ffed9d',.95)
  const foot=oval(parent,0,0,1.65,1.08,'#080a16',.95)
  const lamp=new T.PointLight(0xffe3a3,1.27,3.12,1.75);lamp.position.set(0,-.16,0);socket.add(lamp)
  return {root,body,head,arms,legs,scarf,eyes,socket,glow,foot,lamp}
}


export function beacon(parent){
  const root=group(parent)
  cylinder(root,0,.12,0,.369,.235,steel,9,.32)
  cylinder(root,0,.235,0,.286,.066,brass,9)
  cylinder(root,0,.459,0,.154,.469,green,8,.113)
  cylinder(root,0,.725,0,.255,.15,brass,9,.32)
  cylinder(root,0,1.257,0,.37,.193,green,8,.083)
  ball(root,0,1.382,0,.082,.137,.082,brass)
  for(let i=0;i<4;i++)cylinder(root,Math.cos(i*TAU/4)*.25,.986,Math.sin(i*TAU/4)*.25,.027,.42,steel,5)
  bake(root)
  const glass=cylinder(root,0,.994,0,.231,.408,new T.MeshBasicMaterial({color:'#ffe6ab'}),8,.263)
  const glow=halo(root,0,1,.1,2.88,2.88,'#ffaf49',.82)
  const spot=oval(root,0,0,3,3,'#ffa04e',.43,true)
  return {root,glass,glow,spot}
}
