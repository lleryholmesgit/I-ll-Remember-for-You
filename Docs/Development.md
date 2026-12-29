# Development notes

## Source map

| Path | Purpose |
| --- | --- |
| `Assets/Scripts/Game/Story.cs` | Chapters, conditional dialogue and independent practice routes |
| `Assets/Scripts/Game/Journey.cs` | Fixed-step simulation, checkpoints, decisions and endings |
| `Assets/Scripts/Game/Combat.cs`, `Threats.cs`, `Watchmen.cs` | Enemy behavior, hit tests and individual bosses |
| `Assets/Scripts/Game/Partners.cs`, `Roads.cs`, `Errands.cs` | June's controls, Hum's reactions, broken lights and story interactions |
| `Assets/Scripts/Game/Puzzles.cs` | Circuits, mirrors, radio and window logic |
| `Assets/Scripts/Presentation/` | Runtime staging, articulated poses, camera, effects and interface |
| `Assets/Scripts/Platform/` | Unity entry point, audio, input, persistence and development-only capture |
| `Assets/Editor/Build.cs` | Project configuration and reproducible build menu |

Gameplay runs on a 60 Hz fixed step with the same input struct for keyboard, multi-touch and the simulation tests. Visual transforms are sampled separately. Street tasks checkpoint successful steps. Combat checkpoints the start of a wave, and a completed burn is persisted before its animation. Rehearsal and practice never call the story save callback. To preserve saves, avoid silently reordering chapter steps. Adjust the save version and provide a migration when changing the format.

### Batch builds on macOS

Run from the repository root with a licensed editor.

```sh
UNITY=/Applications/Unity/Hub/Editor/6000.3.24f1/Unity.app/Contents/MacOS/Unity
"$UNITY" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Porch.Editor.Build.Mac -logFile -
"$UNITY" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget iOS -executeMethod Porch.Editor.Build.Phone -logFile -
"$UNITY" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget iOS -executeMethod Porch.Editor.Build.Simulator -logFile -
```

Use a separate working copy for different build targets if the editor is already open. The simulator export targets ARM64 and uses the development player. Choose the device export for the iPhoneOS SDK. Signing profiles, derived data and exported products are local to the developer.

## Art and audio

The project keeps the original character and town geometry source under `Tools/Art`. To rebake, run `npm install` and then `npm run bake` inside that directory. The tool uses Three.js 0.188.0 to export quantized geometry, rigs, motion samples and the enemy catalog. The [Three.js MIT notice](../Tools/Art/Three-LICENSE.txt) is included. Unity reads these assets directly from `Assets/Resources/Art`. Runtime color, outlines, sky and lighting use the shaders in `Assets/Resources/Shaders`. The earlier project supplied the game icon, score and copper sound reel.

## Typography

The three static subsets are renamed, and the full SIL Open Font License texts travel with the player in [StreamingAssets/Notices](../Assets/StreamingAssets/Notices). Sources are the Google Fonts repositories for [Nunito](https://github.com/google/fonts/tree/main/ofl/nunito), [Lora](https://github.com/google/fonts/tree/main/ofl/lora) and [Noto Sans SC](https://github.com/google/fonts/tree/main/ofl/notosanssc).

For a new language pass, install `fonttools` and put the variable font files and their respective OFL.txt files in a working directory. Rename the pairs to `Nunito.ttf` and `Nunito.txt`, `Lora.ttf` and `Lora.txt`, and `NotoSansSC.ttf` and `NotoSansSC.txt`. Run `python3 Tools/Typography/subset.py /path/to/fonts`. This checks the characters in the C# sources and writes CreekSans, JuneSerif and PorchSC to the project.
