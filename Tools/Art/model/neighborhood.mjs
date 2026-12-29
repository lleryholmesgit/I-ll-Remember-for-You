// Walkable story props. Coordinates are in the same scale as the character rigs.
import {group as G, box as B, cylinder as C, ball as S, ring as O, rod as R, both,
  navy, cream, copper, white, cyan, gold, red, amber, sea, slate, steel, ink} from './parts.mjs'
const oak='#79453a',pine='#23625a',paper='#ffe1aa',glass='#234057',rust='#a63b39'
function mailbox(p,col,up){
  B(p,0,.59,0,.14,1.16,.15,oak)
  B(p,0,1.09,.074,.19,.11,.93,cream)
  B(p,0,1.32,.08,.647,.43,.91,col)
  C(p,0,1.473,.08,.317,.935,col,12).rotation.x=Math.PI/2
  O(p,0,1.44,.55,.269,.028,cream,12)
  B(p,0,1.318,.552,.581,.35,.042,col)
  B(p,0,1.486,.588,.379,.062,.028,ink)
  B(p,0,1.633,.586,.164,.059,.063,cream)
  const flag=G(p,.354,1.368,.08)
  B(flag,0,.288,0,.059,.57,.081,gold)
  B(flag,0,.574,.083,.069,.227,.281,red)
  flag.rotation.x=up?0:-1.48
  for(let i=0;i<5;i++){
    const f=G(p,.109*i-.204,.074,.146*Math.sin(i*1.38))
    S(f,0,.11,0,.068,.29,.059,pine,0).rotation.z=.32*(i-2)
    S(f,0,.284,0,.086,.124,.069,i%2?cream:gold,0)
  }
}
function satchel(p){
  B(p,0,.47,0,1.11,.883,.593,'#be652c')
  B(p,0,.887,0,1.19,.144,.666,gold)
  for(let k of both){
    B(p,.284*k,.47,0,.09,.856,.664,oak)
    B(p,.284*k,.615,.356,.142,.12,.055,cream)
  }
  O(p,0,.922,0,.213,.055,oak,12)
  B(p,-.145,.456,.391,.426,.294,.055,paper,.17,0,.12)
  B(p,-.064,.506,.426,.092,.082,.026,red)
}
function stall(p){
  B(p,0,.58,0,2.927,1.16,1.65,sea)
  B(p,0,1.15,0,3.255,.133,1.788,oak)
  for(let k of both)B(p,k*1.38,1.71,0,.142,1.911,.13,cream)
  for(let i=-4;i<=4;i++){
    const col=i%2?'#c0414a':paper
    for(let k of both)B(p,i*.396,2.787,.594*k,.396,.135,1.38,col,k*.526)
    S(p,i*.396,2.431,1.155,.205,.25,.081,col,0)
    if(i%2)S(p,i*.396,2.131,1.142,.065,.065,.065,amber)
  }
  for(let i=0;i<4;i++)for(let j=0;j<2;j++){
    C(p,(i-1.5)*.638,1.29,j*.613-.186,.139,.29,i%2?red:cream,8,.178)
    S(p,(i-1.5)*.638,1.524,j*.613-.186,.185,.154,.176,j%2?gold:paper)
  }
  B(p,0,.654,.86,2.02,.497,.064,navy)
  for(let k of both)S(p,k*.806,.635,.917,.113,.123,.057,amber)
}
function seat(p){
  for(let k of both)for(let s of both)B(p,k*.986,.386,s*.271,.09,.784,.09,navy)
  for(let i=-1;i<=1;i++)B(p,0,.718,.23*i,2.85,.091,.21,oak)
  for(let k of both)B(p,k*.986,1.03,-.308,.09,.93,.09,navy,.136)
  for(let i=0;i<2;i++)B(p,0,1.017+i*.276,-.351,2.85,.242,.09,'#ad5d41',.136)
  for(let k of both)B(p,k*.846,.77,0,.987,.126,.711,'#cde5ec')
  B(p,0,1.457,-.331,2.873,.104,.147,'#cde5ec')
}
function clock(p,hour=3,minute=0){
  C(p,0,1.13,0,.128,2.26,navy,8)
  C(p,0,.128,0,.423,.26,slate,8,.26)
  C(p,0,1.773,0,.517,.216,cream,20).rotation.x=1.571
  O(p,0,1.773,.103,.512,.068,oak,20)
  for(let k=0;k<12;k++){
    const a=k*Math.PI/6
    S(p,.414*Math.sin(a),1.773+.414*Math.cos(a),.124,.03,.032,.02,oak,0)
  }
  const hands=G(p,0,1.773,.148)
  for(const [angle,len,w] of [[(hour+minute/60)*Math.PI/6,.249,.069],[minute*Math.PI/30,.371,.038]]){
    const h=G(hands);h.rotation.z=-angle
    B(h,0,len*.5,0,w,len,.035,ink)
  }
  S(hands,0,0,.023,.055,.055,.02,copper)
}
function door(p){
  B(p,0,1.262,0,1.627,2.525,.191,glass)
  B(p,0,1.179,.093,1.411,2.36,.07,sea)
  B(p,0,1.663,.163,.831,.671,.053,'#94bfbc')
  for(let k of both)B(p,.701*k,1.223,.162,.143,2.521,.098,cream)
  B(p,0,2.447,.15,1.55,.16,.12,cream)
  B(p,0,.31,.172,1.26,.442,.054,steel)
  B(p,.463,.942,.193,.241,.084,.137,copper)
  B(p,0,2.733,0,.441,.241,.25,amber)
}
function tent(p){
  for(let k of both){
    B(p,k*.561,.783,0,.139,1.889,1.483,pine,0,0,.692*k)
    for(let n of both)R(p,[0,1.58,.762*n],[k*1.19,.014,.762*n],.058,cream)
  }
  R(p,[0,1.611,-.799],[0,1.611,.799],.051,oak)
  S(p,0,.278,.417,.219,.27,.17,amber)
}
function settings(p){
  B(p,0,.783,0,2.066,.128,1.113,'#802d39')
  for(let s of both)for(let k of both)B(p,.721*s,.39,k*.41,.16,.78,.152,oak)
  C(p,0,.895,0,.376,.097,cream,18,.419)
  O(p,0,.945,0,.32,.022,gold,22,true)
  C(p,.725,.977,-.212,.131,.301,steel,10,.151)
  B(p,-.627,.897,0,.263,.035,.713,paper)
  B(p,-.617,.936,0,.064,.044,.53,steel)
  C(p,.06,1.013,0,.213,.16,copper,8,.191)
  S(p,.054,1.099,0,.218,.074,.197,gold)
}
function cottage(p){
  B(p,0,.724,0,1.772,1.448,1.3,sea)
  for(let k of both)B(p,k*.51,1.714,0,1.274,.125,1.542,navy,0,0,-k*.49)
  B(p,-.272,.487,.674,.52,.973,.085,oak)
  B(p,.404,.86,.697,.502,.623,.07,amber)
  B(p,.402,.86,.743,.072,.631,.04,cream)
  B(p,0,1.327,.682,1.817,.075,.14,cream)
  B(p,.561,1.98,-.34,.247,.793,.196,red)
}
function firstAid(p){
  B(p,0,.52,0,1.499,.956,.667,sea)
  B(p,0,.979,0,1.593,.126,.74,slate)
  B(p,0,1.133,0,.548,.214,.084,steel)
  B(p,0,.52,.351,.189,.681,.062,white)
  B(p,0,.52,.354,.663,.189,.061,white)
  for(let k of both)B(p,.554*k,.923,.387,.132,.216,.059,gold)
}
export const neighborhood={
 BoxRed:p=>{mailbox(p,rust,true)},BoxBlue:p=>{mailbox(p,'#2965a4',false)},
 BoxGreen:p=>{mailbox(p,pine,false)},Bag:satchel,Stall:stall,Bench:seat,
 Clock:clock,Six:p=>clock(p,6),Eight:p=>clock(p,8),HalfPast:p=>clock(p,5,30),QuarterTo:p=>clock(p,6,45),Clinic:door,Tent:tent,Plate:settings,House:cottage,Kit:firstAid
}
