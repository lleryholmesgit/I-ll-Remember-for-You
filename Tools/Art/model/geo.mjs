import * as T from 'three'
import {mergeGeometries} from 'three/addons/utils/BufferGeometryUtils.js'
export {T}
export const TAU=Math.PI*2
const cube=new T.BoxGeometry(),geoCache=new Map(),mats=new Map()
export const V=(x=0,y=0,z=0)=>new T.Vector3(x,y,z)
export function group(p,x=0,y=0,z=0){const o=new T.Group();p.add(o);o.position.set(x,y,z);return o}
export function random(seed=222){return ()=>{seed=(1664525*seed+1013904223)>>>0;return seed/4294967296}}
function cached(id,make){if(!geoCache.has(id))geoCache.set(id,make());return geoCache.get(id)}
export function material(color,lit=true) {
  if(color?.isMaterial)return color
  if(typeof color==='string'&&color.startsWith('!')){lit=false;color=color.slice(1)}
  const k=color+Number(lit)
  if(!mats.has(k))mats.set(k,lit?new T.MeshLambertMaterial({color,flatShading:true}):new T.MeshBasicMaterial({color}))
  return mats.get(k)
}
export function mesh(p,g,m,x=0,y=0,z=0){
  const o=new T.Mesh(g,material(m));o.position.set(x,y,z);p.add(o);return o
}
export function box(p,x,y,z,w,h,d,m,rx=0,ry=0,rz=0){
  let o=mesh(p,cube,m,x,y,z);o.scale.set(w,h,d);o.rotation.set(rx,ry,rz);return o
}
export function cylinder(p,x,y,z,r,h,m,n=10,rt=r){
  const g=cached('cyl'+n+'/'+rt/r,()=>new T.CylinderGeometry(rt/r,1,1,n,1,false))
  let o=mesh(p,g,m,x,y,z);o.scale.set(r,h,r);return o
}
export function ball(p,x,y,z,w,h,d,m,n=1){
  let o=mesh(p,cached('ico'+n,()=>new T.IcosahedronGeometry(1,n)),m,x,y,z)
  o.scale.set(w,h,d);return o
}
export function ring(p,x,y,z,r,t,m,n=28,flat=false) {
  const o=mesh(p,cached('t'+n+':'+t/r,()=>new T.TorusGeometry(1,t/r,5,n)),m,x,y,z)
  o.scale.setScalar(r);if(flat)o.rotation.x=Math.PI*.5;return o
}
export function rod(p,a,b,r,m,n=7,rt=r) {
  const x=V(...a),y=V(...b),d=y.clone().sub(x)
  let o=cylinder(p,...x.add(y).multiplyScalar(.5).toArray(),r,d.length(),m,n,rt)
  o.quaternion.setFromUnitVectors(V(0,1,0),d.normalize());return o
}
export function wire(p,pts,r,m,n=10){
  let path=new T.CatmullRomCurve3(pts.map(a=>V(...a)));return mesh(p,new T.TubeGeometry(path,n,r,5,false),m)
}
export function face(p,arr,m){
  let g=new T.BufferGeometry(),idx=[]
  for(let i=2;i<arr.length;i++)idx.push(0,i-1,i)
  g.setAttribute('position',new T.Float32BufferAttribute(arr.flat(),3));g.setIndex(idx);g.computeVertexNormals()
  const o=mesh(p,g,m)
  return o
}
const mergedLit=new T.MeshLambertMaterial({vertexColors:true,flatShading:true,side:T.DoubleSide})
const mergedBright=new T.MeshBasicMaterial({vertexColors:true,side:T.DoubleSide})
// Flatten static components once. Small joint groups stay independent for animation.
export function bake(root){
  root.updateWorldMatrix(true,true)
  const inv=root.matrixWorld.clone().invert(), batches=[[],[]],done=[]
  root.traverse(obj=>{
    if(!obj.isMesh||obj.material.map||obj.material.transparent||obj.material.vertexColors||!obj.material.color)return
    const g=obj.geometry.index?obj.geometry.toNonIndexed():obj.geometry.clone()
    g.applyMatrix4(new T.Matrix4().multiplyMatrices(inv,obj.matrixWorld))
    for(const k in g.attributes)if(!['normal','position'].includes(k))g.deleteAttribute(k)
    if(!g.attributes.normal)g.computeVertexNormals()
    const count=g.attributes.position.count,colors=new Float32Array(count*3),c=obj.material.color
    for(let i=0;i<count*3;i+=3){colors[i]=c.r;colors[i+1]=c.g;colors[i+2]=c.b}
    g.setAttribute('color',new T.BufferAttribute(colors,3));batches[obj.material.isMeshBasicMaterial?1:0].push(g)
    done.push(obj)
  })
  for(const o of done)o.removeFromParent()
  for(let i=0;i<2;i++)if(batches[i].length){
    const geo=mergeGeometries(batches[i],false);geo.computeBoundingSphere()
    mesh(root,geo,i?mergedBright:mergedLit)
    for(const g of batches[i])g.dispose()
  }
  function prune(g){
    for(const c of [...g.children])if(c.isGroup&&!c.userData.keep){prune(c);if(!c.children.length)c.removeFromParent()}
  }
  prune(root)
  return root
}
// Lighting, floor projection and typography are authored at runtime in Unity.
export function texture() {return new T.Texture()}
export function halo(p,x,y,z) {const g=group(p,x,y,z);g.material=new T.MeshBasicMaterial();return g}
export const oval=halo
export function plane(p,x,y,z,w,h,c,flat=false) {
  const o=mesh(p,cached('plane',()=>new T.PlaneGeometry()),c,x,y,z)
  o.scale.set(w,h,1);if(flat)o.rotation.x=-Math.PI/2
  return o
}
export const sign=halo
