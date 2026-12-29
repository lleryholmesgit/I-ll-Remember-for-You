# I'll Remember for You · 替你记得

June has a broken flashlight. Hum has a porch light where his heart should be.
Every time he lights up the town, he gives June one of his memories to keep.

A single-player 3D action adventure built in Unity 6 for landscape iPhone, iPad and Mac. The game runs offline. English and Simplified Chinese are included.

![June and Hum at home in Harlan Creek](Docs/Porch.jpg)

## Play the short encounter

Select **One more hug** on the title screen, or press **T** on Mac. Fight the same four enemies twice. After the first encounter, keep the memory and face the Carousel King, or hold the flame to skip the boss. Watch what Hum does the next time a red sweep crosses the floor. The encounter ends at a mirror cabinet and the county fair fireworks. Practice and chapter rehearsals have separate state from the story.

| Action | Mac | iPhone and iPad |
| --- | --- | --- |
| Move | WASD or arrows | Drag on the left |
| Attack | Hold J | Hold Strike |
| Dash | K or Space | Dash |
| Anchor, recall, reconnect or interact | E | Context button |
| Burn a memory | Hold F for two seconds | Hold the flame for two seconds |
| Talk or continue | Enter or J | Tap the scene |
| Choose a card or turn a mirror | Number key or click | Tap the object |
| Pause or return | Esc | Pause or Back |

Anchor Hum beside an enemy to break its armor. Walk past a lamp so the wire touches it. Turn to put the enemy inside the triangle, then recall Hum. A wire in the path of an incoming shot reflects it. Without the wire, Hum may turn and intercept it himself.

During a memory decision, release before the two seconds are up to cancel. In an optional boss fight you may still use the flame. Taking a direct hit interrupts the hold. A completed burn is saved before the light show.

![A mirror puzzle at the fair](Docs/Mirrors.jpg)

## 试玩说明

标题页按 **L** 或点右上角切换中英文。进入“操作和设置”可开启轻松战斗、减少动态效果、调整声音。Mac 还可以显示触屏按钮。第一次建议试“再抱一次”，然后回到“开始故事”。

* 主线共十章，包含 17 段街道、9 段场景互动、23 波常规战斗和 17 道接线、转镜、回声与窗灯谜题。第八章要把 Hum 引回家。主线会记录每一次选择。
* 20 位守夜人分为打烊人、空衣裳、发条游行和夜班工人四组。到“自由试玩”里的“四夜图鉴”可以转动模型、查看招式和应对方法，也可以单独试招。
* 手记记录已经讲过的往事。路旁带蓝星的物件会补充右页。已解锁章节可从手记进入试演。战斗中退出会从这一波开始，街道互动会保留完成的步骤。
* 这是 0.3.0 试玩版本。十章可以从头走到结尾，仍在调整篇幅、难度和演出。当前使用双语字幕与环境音、配乐、音效。

## Open in Unity

1. Install Unity **6000.3.24f1** with iOS Build Support for mobile builds. Open this directory as a project.
2. Open **Porch Light → Open Harlan Creek** or `Assets/Scenes/Harlan Creek.unity`. Press Play. The scene contains a bootstrap object. It creates the camera, runtime meshes, lighting, character rigs and interface when the game starts.
3. To rehearse a chapter in the editor, select **Harlan Creek** and set **Rehearse Chapter** to 1–10. Set it back to 0 for the title screen. The field is editor-only.
4. Use **Porch Light → Mac playtest** or **Porch Light → iOS Xcode project**. For Apple silicon simulators select **iOS simulator project**. Exported projects and binaries go in `Builds/` unless `PORCH_OUTPUT` is set.
5. Open the exported `Unity-iPhone.xcodeproj` using the `Unity-iPhone` scheme. A physical iPhone or iPad build needs your Apple signing team and a suitable bundle ID. This project uses the built-in render pipeline and Unity's legacy input manager.

The Unity project includes all baked art, fonts, shaders and audio. The authoring tools are optional. See [development notes](Docs/Development.md) and [playtest checks](Docs/Testing.md).
