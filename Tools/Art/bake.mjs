// Offline authoring tool. Runtime data contains triangles and joint samples only.
import fs from 'node:fs'
import {gzipSync} from 'node:zlib'
import {fileURLToPath} from 'node:url'
import {T,group} from './model/geo.mjs'
import {giant,june,beacon} from './model/figures.mjs'
import {neighborhood} from './model/neighborhood.mjs'
import {cast} from './model/catalog.mjs'
import * as A from './model/crew.mjs'
import * as C from './model/winter.mjs'
import * as E from './model/parade.mjs'
import * as F from './model/workers.mjs'
import {fair} from './model/fair.mjs'
import {station,parade,substation} from './model/stages.mjs'
import {town} from './model/town.mjs'
import {shadows} from './model/shadows.mjs'
const path=fileURLToPath(new URL('../../Assets/Resources/Art/',import.meta.url))
fs.mkdirSync(path,{recursive:true})
const factories={...A,...C,...E,...F,steel:F.steelBoots,copper:F.copperDancer}
const color=new T.Color(),v=new T.Vector3()
function pack(name,root,bones={},animate=null,steps=1) {
  root.updateMatrixWorld(true)
  const entries=[['origin',root],...Object.entries(bones)]
  const partIndex=new Map(entries.map(([,o],i)=>[o,i]))
  const partOf=o=>{while(o&&!partIndex.has(o))o=o.parent;return o?partIndex.get(o):-1}
  const chunks=entries.map(([label,node])=>({label,node,p:partOf(node.parent),verts:[],keys:[]}))
  root.traverseVisible(o=>{
    const mat=o.material
    if(!o.isMesh||mat.transparent||mat.map||mat.isShaderMaterial)return
    const index=partOf(o),chunk=chunks[index],g=o.geometry,co=g.attributes.color,pos=g.attributes.position
    const transform=chunk.node.matrixWorld.clone().invert().multiply(o.matrixWorld)
    const count=g.index?g.index.count:pos.count
    const data=Buffer.allocUnsafe(count*10)
    for(let k=0;k<count;k++){
      let i=g.index?g.index.getX(k):k
      v.fromBufferAttribute(pos,i).applyMatrix4(transform)
      if(co)color.fromBufferAttribute(co,i)
      else color.copy(mat.color)
      color.convertLinearToSRGB()
      const z=k*10,byte=x=>Math.min(255,Math.max(0,Math.round(x*255)))
      for(let j=0;j<3;j++){
        const u=Math.round(v.getComponent(j)*512)
        if(!(u>=-32768&&u<=32767))throw Error('invalid coordinate in '+name)
        data.writeInt16LE(u,z+2*j)
      }
      data[z+6]=byte(color.r);data[z+7]=byte(color.g);data[z+8]=byte(color.b);data[z+9]=mat.isMeshBasicMaterial?255:0
    }
    chunk.verts.push(data)
  })
  const tr=new T.Vector3(),rot=new T.Quaternion(),size=new T.Vector3()
  for(let i=0;i<steps;i++){
    if(animate)animate(i)
    root.updateMatrixWorld(true)
    for(const chunk of chunks){
      const {node,p}=chunk
      const tf=p<0?new T.Matrix4():chunks[p].node.matrixWorld.clone().invert().multiply(node.matrixWorld)
      tf.decompose(tr,rot,size)
      const key=[...tr,...rot,...size]
      if(key.some(x=>!Number.isFinite(x))) throw Error('invalid pose in '+name)
      chunk.keys.push(...key)
    }
  }
  const buffers=[],int=n=>{const b=Buffer.alloc(4);b.writeInt32LE(n);buffers.push(b)}
  int(0x334c5250);int(chunks.length);int(steps)
  let num=0
  for(const c of chunks){
    buffers.push(Buffer.from([c.label.length]),Buffer.from(c.label));int(c.p)
    buffers.push(Buffer.from(Float32Array.from(c.keys).buffer))
    const bytes=Buffer.concat(c.verts);int(bytes.length/10);buffers.push(bytes);num+=bytes.length/30
  }
  const zip=gzipSync(Buffer.concat(buffers),{level:9})
  fs.writeFileSync(path+name+'.bytes',zip)
  console.log(name,chunks.length,num+' tris',Math.round(zip.length/1024)+'KiB')
}
for(const [name,builder] of [['Hum',giant],['June',june]]){
  const o=builder(new T.Group()), {body,head,eyes,arms,legs}=o
  let joints={body,head,eyes}
  if(o.light)joints.lamp=o.light
  if(o.scarf)joints.scarf=o.scarf
  for(const [i,s] of ['L','R'].entries()){
    joints['arm'+s]=arms[i].pivot||arms[i]
    if(arms[i].fore)joints['elbow'+s]=arms[i].fore
    joints['thigh'+s]=legs[i].thigh;joints['shin'+s]=legs[i].shin
    if(legs[i].toe)joints['toe'+s]=legs[i].toe
  }
  joints.tip=o.socket
  pack(name,o.root,joints)
}
const post=beacon(new T.Group())
pack('Lamp',post.root,{glass:post.glass})
for(const [name,desc] of Object.entries(cast)){
  const root=new T.Group(),rig=group(root),pose=factories[name](rig)
  function frame(n){
    const f=n%12/12,a=f*Math.PI*2,t=f*1.38,wind=+(n>=12&&n<24),rush=+(n>=24)
    pose(t,{finish:0,showcase:false,wind,work:0,weak:0,rush,pose:wind?.8+.155*Math.cos(a):rush?.6:.24+.17*Math.sin(a),
      open:null,stride:a,act:wind,time:t,resolved:false,trial:null,overhead:0})
  }
  frame(0)
  // Retain articulated groups, including pieces animated on non-trivial hierarchies.
  const joints={}
  root.traverseVisible(o=>{if(o!==root&&o.isGroup&&o.children.some(m=>m.isMesh&&!m.material.transparent))joints['part'+Object.keys(joints).length]=o})
  pack(name,root,joints,frame,36)
}
for(const [name,build] of Object.entries({Fair:fair,Station:station,Carousel:parade,Grid:substation})){
  const root=new T.Group(),f=build(root,{cast:{}})
  if(name==='Fair')f(0,1,'A');else f({state:'fight',pt:0},2.64)
  const joints={}
  if(name==='Fair'){
    const wheel=root.children[0].children.find(g=>g.isGroup&&g.position.y===6.02)
    if(wheel){joints.wheel=wheel;let i=0;for(const c of wheel.children)if(c.isGroup)joints['pod'+(i++)]=c}
  }
  if(name==='Station'){
    const before=root.children.map(o=>o.position.x)
    f({state:'fight',pt:0},2.65)
    const train=root.children.find((o,i)=>o.position.x!==before[i])
    if(train)joints.train=train
  }
  pack(name,root,joints)
}
for(const [name,builder] of Object.entries({...town,...shadows,...neighborhood})){
  const root=new T.Group(),joints=builder(root)||{}
  pack(name,root,joints)
}
const out=fileURLToPath(new URL('../../Assets/Scripts/Game/Cast.cs',import.meta.url))
const q=JSON.stringify
const items=Object.entries(cast).map(([key,v])=>'            new Role('+[key,v.family,...v.name,...v.move,...v.counter].map(x=>q(x)).join(', ')+', '+v.height+'f, '+v.width+'f)').join(',\n')
fs.writeFileSync(out,`// Exported by Tools/Art/bake.mjs from the original cast.
namespace Porch
{
    public static class Cast
    {
        public static readonly Role[] All = {
${items}
        };
    }
}
`)
