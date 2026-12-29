import {T,V,group,mesh,box,cylinder,ring,ball,wire,rod,face,bake,halo,oval,texture,plane,sign,random,TAU} from './geo.mjs'
const brass='#c68c4c',wood='#594033',deep='#172039',pale='!#ffe6a7',twine='#28273b',steel='#435064',bulbs=['!#ffb95b','!#ff8962','!#fff2ae','!#90e4d8','!#ffc980']

function house(p,x,z,r){
  const o=group(p,x,0,z);o.rotation.y=(r()-.5)*.5
  let w=3.6+r()*1.4,h=2.2+r(),d=3.4
  box(o,0,h/2,0,w,h,d,'#283849')
  for(const s of [-1,1])box(o,w*.255*s,h+.44,0,w*.61,.2,d+.56,'#152540',0,0,-s*.47)
  face(o,[[-w*.5,h,d*.501],[0,h+w*.25,d*.501],[w*.5,h,d*.501]],'#354353')
  for(const a of [-1,1])for(const b of [-1,1])box(o,a*.92+b*.19,1.5,d*.51,.31,.84,.05,r()>.2?'!#eb9a54':deep)
  box(o,-w*.25,h+.58,0,.46,1.95,.54,'#394458')
}
function pine(p,x,z,h,r) {
  cylinder(p,x,h*.37,z,h*.034,h*.74,'#181c29',5)
  for(let i=0;i<3;i++)cylinder(p,x,h*(.4+i*.18),z,h*(.23-i*.037),h*(.55-i*.05),['#112439','#122841','#17354a'][i],6,0)
}
function festoon(p,a,b,dip,num,flags=false){
  let fn=t=>[a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t-dip*4*t*(1-t),a[2]+(b[2]-a[2])*t]
  wire(p,[fn(0),fn(.25),fn(.5),fn(.75),fn(1)],.023,twine,18)
  for(let i=1;i<num;i++){
    const t=i/num,[x,y,z]=fn(t)
    if(flags&&i%2===0){
      const a1=fn(t-.32/num),a2=fn(t+.32/num)
      face(p,[a1,a2,[x+.075,y-.4,z+.05]],['#db6652','#e7b358','#389898','#fcdda2','#ad384b'][i%5])
    }else{
      cylinder(p,x,y-.054,z,.026,.12,deep,5)
      ball(p,x,y-.14,z,.056,.083,.056,bulbs[i%5],0)
    }
  }
}

function booth(p,x,z,w,co,co2='#ffd99a',angle=0){
  const o=group(p,x,0,z);o.rotation.y=angle
  box(o,0,.55,0,w,1.1,1.9,co)
  box(o,0,.6,.96,w*.93,.74,.085,'#873f38')
  box(o,0,.61,1.01,w*.89,.59,.07,co2)
  box(o,0,1.15,.16,w+.25,.17,2.27,'#d4985d')
  for(const k of [-1,1])for(const l of [-1,1])cylinder(o,k*(w/2-.1),1.6,l*.86,.056,3.1,brass,6)
  for(let i=0;i<10;i++){
    const x=w*(i/10-.45),tone=i%2?co2:co
    box(o,x,2.96,.57,w*.1+.015,.11,1.57,tone,.46)
    box(o,x,2.96,-.57,w*.1+.015,.11,1.57,tone,-.46)
    box(o,x,2.49,1.24,w*.1,.29,.12,tone)
    ball(o,x,2.38,1.24,w*.049,.14,.06,tone,0)
    ball(o,x,2.49,1.315,.044,.043,.04,pale,0)
    if(i>0&&i<9){
      cylinder(o,x,1.4,.3,.096,.38,i%3?'#d15b41':'#4fcaba',6,.115)
      cylinder(o,x,1.635,.3,.048,.13,brass,6)
    }
  }
  rod(o,[-w/2-.13,3.36,0],[w/2+.13,3.36,0],.055,wood)
  box(o,0,1.77,-1,w,.93,.14,'#1f2433')
  for(let i=-2;i<=2;i++)ball(o,i*w*.16,1.8,-.9,.18,.18,.14,i%2?'#ee8955':'#edd89f')
}
function tent(p,x,z,rad,c){
  const o=group(p,x,0,z)
  const n=14
  for(let i=0;i<n;i++){
    const v=a=>[Math.cos(a*TAU/n)*rad,2.28,Math.sin(a*TAU/n)*rad]
    face(o,[v(i),[0,2.35+rad,0],v(i+1)],i%2?c:'#f1cd9b')
    const a=v(i),b=v(i+1)
    face(o,[a,b,[b[0],.06,b[2]],[a[0],.06,a[2]]],i%2?c:'#cab288')
  }
  cylinder(o,0,2.5+rad,0,.032,1.25,wood,6)
  face(o,[[0,3.1+rad,0],[.98,2.95+rad,.1],[0,2.65+rad,0]],'#fa7351')
}
function lamp(p,scene,x,z,h=3.8){
  const o=group(p,x,0,z)
  cylinder(o,0,h*.47,0,.075,h*.94,steel,9,.048)
  cylinder(o,0,.16,0,.23,.36,deep,8,.17)
  cylinder(o,0,h-.37,0,.18,.13,brass,8,.26)
  cylinder(o,0,h,0,.17,.63,'!#ffe3a6',6,.24)
  cylinder(o,0,h+.39,0,.34,.22,deep,6,.07)
  for(let a=0;a<6;a++)rod(o,[Math.cos(a*TAU/6)*.17,h-.3,Math.sin(a*TAU/6)*.17],[Math.cos(a*TAU/6)*.24,h+.32,Math.sin(a*TAU/6)*.24],.018,wood,4)
  halo(scene,x,h,z+.18,2.65,2.65,'#ff943a',.69);oval(scene,x,z,6.75,6.75,'#ff7433',.3,true,.018)
}


export function fair(scene){
  const r=random(42)

  const festival=group(scene);scene=festival
  const town=group(scene)
  for(let i=-7;i<=7;i++){
    const x=i*5.8;ball(town,x,.5,-34-r()*5,9,3.8+r()*3,6,'#102238',1)
    house(town,x,-22-r()*4,r)
  }
  for(let i=0;i<72;i++)pine(town,(r()-.5)*57,-15-r()*16,3+r()*5,r)
  for(let k of [-1,1]){
    for(let i=0;i<21;i++)pine(town,k*(14+r()*5),-15+r()*26,3+r()*6,r)
  }
  for(const k of [-1,1]){
    const x=k*9.8
    for(let i=0;i<3;i++){
      let z=-8+i*6.7
      cylinder(town,x,2.85,z,.14,5.7,wood,8,.104)
      box(town,x,5.35,z,1.58,.15,.17,wood)
      for(let s of [-1,1])cylinder(town,x+s*.61,5.54,z,.083,.31,'#62818c')
      if(i>0)festoon(town,[x,5,z],[x,5,z-6.7],.88,12,true)
    }
    for(let j=-5;j<=5;j++){
      const p=group(town,k*10.35,0,j*1.12)
      cylinder(p,0,.62,0,.079,1.24,wood,6)
      ball(p,0,1.24,0,.09,.09,.09,j%2?pale:bulbs[1],0)
      box(p,0,.89,0,.08,.15,1.14,'#8b5b45');box(p,0,.45,0,.08,.15,1.14,'#624539')
    }
    lamp(town,scene,k*7.9,-6.7)
    lamp(town,scene,k*10.45,.4,3.46)
    lamp(town,scene,k*10.3,6.27,3.7)
    booth(town,k*5.45,-9.56,3.7,k>0?'#b9363f':'#227d85','#efa95f',k*-.11)
    booth(town,k*12.35,-3.66,3.86,k>0?'#24646e':'#ad3349','#fdd88f',k*-1.08)
    tent(town,k*10.9,-11.75,k>0?3.5:3.14,k>0?'#d4523a':'#b83d57')
    for(let i=0;i<8;i++)box(town,k*(2.45+i),.42,-7.25,.96,.84,.43,i%2?'#722f33':'#ccc3ac')
    festoon(town,[k*10,5,-7.5],[k*2.22,4.14,-7.62],1.15,17,true)
    for(let i=0;i<9;i++){
      const x=k*(r()*8+2.58)
      box(town,x,.35,-6.84,.66,.65,.6,'#765340',0,r()*.3)
      box(town,x,.23,-6.51,.59,.07,.064,'#aa7950')
    }
  }
  for(let s of [-1,1]){
    box(town,s*2.35,2.1,-8,.26,4.2,.26,'#aa4b36')
    box(town,s*2.35,.47,-8,.48,.94,.48,'#eef1cd')
    for(let n=0;n<7;n++)ball(town,s*2.35,1.21+n*.42,-7.82,.063,.063,.063,pale,0)
    rod(town,[s*2.35,2.85,-8],[s*1.44,3.88,-8],.115,wood)
  }
  box(town,0,3.89,-8,5.62,1.05,.3,'#63283a')
  for(let i=0;i<20;i++)for(let s of [-1,1])ball(town,-2.64+.279*i,3.89+s*.447,-7.77,.063,.063,.056,i%3===1?bulbs[0]:pale,0)
  sign(scene,0,3.89,-7.81,5.41,.81,'C O U N T Y   F A I R','#ffe797','#662531')
  const wx=-4.8,wy=6.02,wz=-15.8
  const wheel=group(scene,wx,wy,wz);wheel.rotation.y=.16
  for(let s of [-1,1])for(let v of [-1,1])rod(town,[wx,wy,wz+v*.55],[wx+s*3.2,0,wz+v*1.37],.14,'#ac6447',6)
  for(let s of [-1,1]){
    ring(wheel,0,0,s*.37,5.25,.09,'#9e5753',54)
    ring(wheel,0,0,s*.37,4.93,.039,'!#b36655',54)
  }
  for(let i=0;i<96;i++){
    let a=i*TAU/96,s=Math.sin(a),c=Math.cos(a)
    ball(wheel,5.25*c,5.25*s,.49,.067,.067,.067,bulbs[i%5],0)
    if(i%6===0){
      rod(wheel,[0,0,.01],[5.23*c,5.23*s,.01],.052,'#cb9471',5)
      for(let j=1;j<9;j++)ball(wheel,j*.57*c,j*.57*s,.11,.052,.052,.049,i%12===0?'!#ffaa64':'!#8bccc8',0)
      const x=5.1*c,y=5.1*s
      rod(wheel,[x,y,-.52],[x,y,.52],.076,brass)
    }
  }
  ring(wheel,0,0,.49,1.02,.084,'!#fcab56')
  ring(wheel,0,0,.48,2.43,.032,'!#b14a42',40)
  ball(wheel,0,0,.59,.59,.59,.22,'!#ffc969');bake(wheel)
  const pods=[]
  for(let i=0;i<16;i++){
    const q=group(wheel)
    cylinder(q,0,-.75,0,.36,.48,i%2?'#be5144':'#46868d',8,.49)
    cylinder(q,0,-.44,0,.5,.104,'!#f4ad5e')
    cylinder(q,0,.02,0,.5,.22,i%2?'#db6654':'#589aa5',8,.26)
    for(let s of [-1,1])cylinder(q,.32*s,-.2,0,.037,.49,brass,5)
    bake(q);pods.push(q)
  }
  halo(scene,wx,wy,wz+1,5.5,5.5,'#ffa353',.48)
  bake(town)
  return (time,fade,family)=>{
    festival.visible=family!=='F'&&family!=='C'
    wheel.rotation.z=time*.065
    for(let i=0;i<16;i++){
      const a=i*TAU/16,p=pods[i]
      p.position.set(5.25*Math.cos(a),5.25*Math.sin(a),0);p.rotation.z=-wheel.rotation.z+Math.sin(time+i)*.035
    }
  }
}
