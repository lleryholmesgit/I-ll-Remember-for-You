import {T,V,group,mesh,box,cylinder,ring,ball,wire,rod,face,bake,halo,oval,texture,plane,sign,random,TAU} from './geo.mjs'
export {T,V,group,mesh,box,cylinder,ring,ball,wire,rod,face,bake,halo,oval,texture,plane,sign,random,TAU}
export const cream='#ffe7b1',gold='#efa956',amber='!#ffbc5e',white='!#fff3c5',cyan='!#7ffcfc',red='#ce3945',ruby='#7e2036',navy='#17223a',ink='#101322',blue='#326b86',sea='#268686',metal='#54708a',slate='#263349',copper='#be6639',steel='#b3d2cd'
export const both=[-1,1],s=Math.sin,c=Math.cos
export const sat=t=>Math.min(1,Math.max(0,t)),ease=t=>sat(t)**2*(3-2*sat(t))
export function part(root,x,y,z,draw){
 const g=group(root,x,y,z)
 draw(g);return bake(g)
}
export function cap(g,x,y,z,r,h,color=red,trim=gold){
 const p=group(g,x,y,z)
 cylinder(p,0,h*.51,0,r*.89,h,color,18,r*1.025)
 cylinder(p,0,h*.91,0,r*1.045,h*.13,trim,18,r*1.012)
 cylinder(p,0,h*.12,0,r*.95,h*.25,navy,18)
 ball(p,0,h*.05,r*.56,r*.85,h*.108,r*.79,ink,1).rotation.x=.115
 rod(p,[-r*.58,h*.26,r*.76],[r*.58,h*.26,r*.76],.021,trim)
 ball(p,0,h*.51,r*.974,r*.23,h*.256,.044,trim)
 return p
}
export function hardhat(g,x,y,z,r,color=gold,glow=true){
 const p=group(g,x,y,z)
 ball(p,0,.12*r,0,r*.97,r*.76,r*.98,color,2)
 cylinder(p,0,0,0,r*1.095,r*.11,color,18)
 ball(p,0,-.018*r,r*.43,r*1.06,.094*r,1.0*r,color)
 cylinder(p,0,.18*r,0,r*.997,.13*r,cream,20)
 for(const i of [-1,0,1])ball(p,r*.26*i,r*.19,0,.078*r,.76*r,.89*r,color)
 if(glow){
   wheel(p,0,r*.43,r*.98,r*.323,r*.17,slate)
   wheel(p,0,r*.43,r*1.09,r*.235,r*.119,white)
 }
 return p
}
export function wheel(g,x,y,z,r,d,col,n=16){const q=cylinder(g,x,y,z,r,d,col,n);q.rotation.x=Math.PI/2;return q}
export function star(p,x,y,z,r,mat=gold,n=5){
 for(let i=0;i<n;i++){
   const pt=(a,l)=>[x+s(a)*r*l,y+c(a)*r*l,z]
   face(p,[[x,y,z+r*.15],pt((i-.5)*TAU/n,.5),pt(i*TAU/n,1),pt((i+.5)*TAU/n,.5)],mat)
 }
}
export function boot(g,xx,yy,zz,k,col=navy,sole=ink,trim=gold){
 const p=group(g,xx,yy,zz);p.scale.setScalar(k)
 cylinder(p,0,.32,-.02,.174,.36,col,12,.211)
 cylinder(p,0,.501,-.02,.218,.065,trim,12)
 ball(p,0,.18,.085,.217,.173,.318,col)
 ball(p,0,.188,.26,.221,.133,.18,col)
 ball(p,0,.081,.108,.238,.085,.36,sole)
 box(p,0,.063,-.042,.34,.075,.263,sole)
 for(const i of [0,1])box(p,0,.328-i*.055,.152+.056*i,.229,.025,.063,trim,.45)
 return p
}
export function glove(g,x,y,z,k=1,sign=1,col=cream,open=.48){
 const p=group(g,x,y,z);p.scale.set(k*sign,k,k)
 cylinder(p,0,.193,0,.19,.122,col,12,.169)
 cylinder(p,0,.261,0,.192,.031,gold,12)
 ball(p,0,0,0,.208,.242,.157,col,1)
 for(let i=-1.5;i<=1.5;i++){
   const l=.138+.068*(1-Math.abs(i)*.56)
   const f=group(p,i*.087,-.116,0);f.rotation.z=i*.19*open;f.rotation.x=-.16-.76*(1-open)
   ball(f,0,-l*.66,0,.064,l,.098,col,1)
   if(open<.5)ball(f,0,-l*.97,.037,.069,.089,.089,col)
 }
 ball(p,-.184,-.019,.079,.095,.193,.096,col,1).rotation.z=-.56
 for(let i=-1;i<=1;i++)rod(p,[i*.059,.077,.149],[i*.074,-.046,.156],.008,'#ad8053',5)
 return p
}
// Tailored elliptical rings. Asymmetric offsets put real folds, hems and a dark opening into each garment.
export function fabric(p,rows,cols,wave=.026,folds=7,steps=28){
 const cloud=rows.map(([y,w,d,x=0,z=0,k=1],j)=>Array.from({length:steps},(_,i)=>{
   const a=i*TAU/steps
   const f=wave*(s(a*folds+.3*j)+.46*s(a*3-.35*j))*k
   return [x+s(a)*(w+f),y+f*.24,z+c(a)*(d+f)]
 }))
 const arr=[]
 for(let j=0;j<rows.length-1;j++){
   const color=Array.isArray(cols)?cols[j%cols.length]:cols
   const coords=[]
   for(let i=0;i<steps;i++){
     const m=(i+1)%steps
     coords.push(...cloud[j][i],...cloud[j][m],...cloud[j+1][m],...cloud[j][i],...cloud[j+1][m],...cloud[j+1][i])
   }
   const g=new T.BufferGeometry()
   g.setAttribute('position',new T.Float32BufferAttribute(coords,3));g.computeVertexNormals()
   arr.push(mesh(p,g,color))
 }
 return arr
}
export function button(p,x,y,z,r=.04,color=gold){
 wheel(p,x,y,z,r,r*.48,color,9)
 for(let i of both)ball(p,x+i*r*.27,y,z+r*.27,r*.107,r*.113,.006,navy,0)
}
export function coil(p,from,to,r,n,thick,col,phase=0){
 const u=V(...from),v=V(...to),dir=v.clone().sub(u).normalize()
 const e=dir.clone().cross(Math.abs(dir.y)>.8?V(0,0,1):V(0,1,0)).normalize()
 const f=dir.clone().cross(e).normalize(),pts=[]
 const steps=n*10
 for(let i=0;i<=steps;i++){
   const a=i/steps*TAU*n+phase
   pts.push(u.clone().lerp(v,i/steps).addScaledVector(e,c(a)*r).addScaledVector(f,s(a)*r).toArray())
 }
 wire(p,pts,thick,col,steps)
}
export function wrench(p,x,y,z,k=1){
 const w=group(p,x,y,z);w.scale.setScalar(k)
 box(w,0,.5,0,.126,1.28,.093,steel)
 box(w,0,.5,.052,.053,.91,.012,metal)
 box(w,0,.13,0,.154,.46,.129,'#b8452c')
 ring(w,0,-.12,0,.113,.047,metal,12)
 wheel(w,0,1.06,0,.202,.138,steel,9)
 for(let i of both){
   box(w,i*.179,1.21,0,.097,.295,.139,steel,0,0,-i*.19)
   box(w,i*.19,1.34,0,.1,.089,.143,steel)
 }
 return w
}
export function scarf(p,r,y,c1='#d94436',c2=cream){
 const g=group(p,0,y,0)
 for(const [i,m] of [c1,c2,c1].entries()){
   const o=ring(g,0,.064*i,0,r,i===1?.039:.064,m,20,true)
   o.scale.y*=.82
 }
 for(let i=0;i<6;i++){
   box(g,r*.68-.023*i,-i*.103,r*.8+.024*i,.16,.116,.069,i%3===2?c2:c1,-.22,0,-.18)
 }
}
export function clothArm(p,side,x,y,l,r,color,trim,skin=null){
 return part(p,side*x,y,0,a=>{
   fabric(a,[[-l,r*1.15,r*.96,side*.08,.06],[-l*.89,r*1.15,r,side*.09,.061],[-l*.72,r,r,side*.062,.034],[-l*.41,r*1.1,r,side*.024,.03],[0,r*1.18,r*1.09]], [trim,color,color,color],.013,4,12)
   ball(a,0,0,0,r*1.2,r*.86,r*1.12,color)
   cylinder(a,side*.08,-l+.012,.06,r*.89,.022,ink)
   if(skin)glove(a,side*.08,-l-.147,.052,r*4.45,side,skin,.61)
 })
}
export function pinstripe(p,y1,y2,w1,w2,d1,d2,mat,n=12){
 for(let i=0;i<n;i++){
   const a=TAU*(i+.5)/n
   rod(p,[s(a)*w1,y1,c(a)*d1],[s(a)*w2,y2,c(a)*d2],.012,mat,5)
 }
}
