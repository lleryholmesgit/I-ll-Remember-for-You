// Exported by Tools/Art/bake.mjs from the original cast.
namespace Porch
{
    public static class Cast
    {
        public static readonly Role[] All = {
            new Role("gloves", "A", "收灯手", "The Lamplighters", "摘灯", "Lights out", "追向亮灯并摘走灯泡。冲刺撞开它，或让金线扫过灯座。", "They pluck a bulb from a lit lamp. Dash into them or sweep the lamp with your wire.", 1.56f, 2.22f),
            new Role("punch", "A", "检票员", "The Conductor", "咬断金线", "Ticket punch", "冲锋时剪断电线。趁钳口张开迎面冲刺，或提前收线。", "His punch snips the wire. Dash into his charge or recall Hum before the jaws close.", 2.12f, 1.87f),
            new Role("roller", "A", "卷街人", "The Street Roller", "卷起路面", "Roll up the street", "滚筒横扫宽路，留下凸起的路脊。从侧面闪开，再拉线拦它。", "The drum leaves dangerous ridges in its wake. Dodge sideways and trip it with the wire.", 2.09f, 2.42f),
            new Role("drape", "A", "拉幕者", "The Curtain Call", "合幕", "Final curtain", "红幕从两侧合拢。从青光标出的缺口穿过，或拉出金线挡住幕后的飞钉。", "Twin curtains close from the sides. Slip through the gap and reflect the brass tacks.", 2.38f, 2.45f),
            new Role("warden", "A", "最后的管理员", "The Last Keeper", "数影子", "Count the shadows", "先让 Hum 停在左侧光圈，自己走进右圈。避开卷帘，等他数完两道影子。", "Anchor Hum in the left pool. Stand in the right one. Avoid the shutters until he counts two shadows.", 4.85f, 4.2f),
            new Role("wellies", "C", "小雨靴", "Puddle Jumpers", "踩水", "Splash", "它踩过的积水会带电。横闪离开脚印，等它落地再回击。", "The boots leave live puddles. Sidestep the trail and strike on landing.", 1.35f, 1.92f),
            new Role("sleeve", "C", "长袖先生", "Mr. Longsleeves", "拖拽", "Sleeve snare", "它抓住灯柱，把你拖向袖口。朝袖口冲刺，或用拉紧的金线解围。", "It holds a lamp and draws you in. Dash into the cuffs or sweep the post with your wire.", 2.22f, 3.03f),
            new Role("apron", "C", "围裙太太", "Sunday Apron", "回旋餐盘", "Second helping", "瓷盘飞出去还会折返。找准回程，把盘子弹回去。", "The plates return for a second pass. Bounce them back with the wire.", 2.13f, 2.06f),
            new Role("passenger", "C", "雪中乘客", "The Snowbound", "扑雪", "Snow drift", "厚大衣越过站台时掀起两股雪浪。从它侧后方进攻。", "A heavy coat throws snow to either side of its rush. Get behind it.", 2.48f, 1.95f),
            new Role("coat", "C", "最后一件工装", "The Waiting Coat", "等下一班车", "One last train", "站进星圈点灯。大衣张开双臂时，冲过逐道袭来的雪浪，替它接住那班车。", "Reach the marked pools. Dash through the snowy gusts as the coat opens its arms for the passing train.", 4.45f, 5.28f),
            new Role("drum", "E", "铁皮鼓手", "Tin Drummer", "双拍鼓点", "Double beat", "鼓槌连敲两次。朝扩散的圆环冲刺，或在波及前收线击倒鼓手。", "Two beats send out two rings. Dash across the crests or recall Hum to knock the drum over.", 2.36f, 1.92f),
            new Role("spring", "E", "弹簧狗", "Springer", "二段弹跳", "Double bounce", "压缩后飞扑两次。第一次横移，留一次冲刺躲开回扑。", "It springs twice. Sidestep the first jump. Save a dash for the rebound.", 1.46f, 2.34f),
            new Role("doll", "E", "不倒翁", "Roly-Poly", "反弹", "Rock and roll", "它扑向路灯。撞开它的护罩，它会倒着弹回去，撞倒沿路的玩具。", "It rolls at a lamp. Break its shield to send it bowling through the other toys.", 2.03f, 1.51f),
            new Role("jack", "E", "小丑礼盒", "Jack-in-the-Box", "弹出惊喜", "Surprise!", "礼盒在脚下按顺序弹开。等最后一个标记落下再穿过空隙。", "Boxes pop up in the marked spots. Wait for the last marker, then move into a gap.", 2.35f, 1.73f),
            new Role("king", "E", "木马国王", "The Carousel King", "反转木马", "Reverse the ride", "在金圈定桩。穿过转轴挂线，绕外圈反转木马。迎面冲刺可以把木马弹回去。", "Anchor at the gold mark. Cross the axle to hook your line. Circle the hub. Dash into a horse to knock it back.", 4.35f, 5.84f),
            new Role("steel", "F", "巡线靴", "Line Boots", "震地", "Live step", "重踏落地会震出电环。拉线拦下冲锋，或冲过余波。", "Each heavy landing sends out a charged ring. Trip the boots or dash through the pulse.", 1.67f, 2.14f),
            new Role("breaker", "F", "断路工", "Cutout", "拉闸", "Cut the power", "拉闸后灯旁会积蓄电流。冲刺撞开它，或从远处收线。", "A thrown switch electrifies the lamp. Dash into the worker or recall Hum from outside the ring.", 2.16f, 1.95f),
            new Role("copper", "F", "铜线舞者", "Copper Dancer", "旋转电鞭", "Spinning wire", "两端的电鞭扫过地面。跟着它转，或冲刺穿过亮线。", "Two copper whips sweep the ground. Circle with them or dash across the live wire.", 2.48f, 2.86f),
            new Role("lift", "F", "高空维修员", "Cable Rider", "沿线落电", "Line drop", "它会沿空中缆绳滑行。地面落点依次闪红，走出光圈再回击。", "It slides along an overhead cable. Step off the red markers before the tools fall.", 2.58f, 2.6f),
            new Role("foreman", "F", "永不下班的人", "The Man Still on Shift", "最后一通电话", "The last call", "用金线扫亮保险丝盒，再将电送回红电话，停留片刻。让他能放下工具。", "Sweep the wire over each fuse. Carry the light back to the red phone so he can put his tools down.", 5.12f, 4.55f)
        };
    }
}
