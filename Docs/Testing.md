# Playtest checks

## Gameplay simulation

On macOS with Unity 6000.3.24f1 installed through Hub, run these from the project root. For a different installation, set `UNITY_ROOT` to the editor's `Unity.app/Contents` directory. The script uses Unity's bundled Mono compiler and runs the same 60 Hz gameplay code used by the player.

```sh
bash Tests/run.sh
bash Tests/run.sh all
bash Tests/run.sh trace
```

The first command checks the two extreme routes in Story and One more hug. The second covers all 128 combinations of the seven optional burns, all 20 individual opponents, four night challenges, four rounds of Watch, both short encounter routes and the circuit and mirror practice sets. The third prints a step trace for the two story routes.

Every run also checks the following behavior.

- A street task resumes after each completed action across all nine tasks.
- An old button press cannot carry into a memory choice. Releasing after 119 ticks cancels the burn. Holding for 120 ticks commits it. Restarting during ignition preserves the decision.
- All seven optional bosses can be resumed and the choice can still be changed during combat.
- Hum looks toward danger and approaches an injured June. The post-wave checkpoint preserves the hug count and shield state if the player leaves during the animation.
- Practice and chapter rehearsals leave story saves alone.
- Hints lead to the star from all 272 starting mirror arrangements across the six boards.

### Reference results for 0.3.0

| Story route | Hugs returned | June left waiting | Fourth-hit chains | Catches | Shots blocked | Lifts |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Keep all optional memories | 24 | 0 | 12 | 20 | 12 | 8 |
| Burn all optional memories | 6 | 18 | 0 | 4 | 4 | 3 |

These are event counts from the scripted routes. Some protective actions occur before the corresponding memory is lost. The two runs took 898 and 861 simulated seconds with fast dialogue advance and a solver for puzzles. Player completion time needs a separate playtest.

## Touch and resume checks

1. Build **Porch Light → iOS simulator project**. Run the exported `Unity-iPhone` scheme on a fresh Apple silicon iOS simulator. Leave the installed game with its default bundle ID `com.ellery.Porchlight`.
2. Add [GameUITests.swift](../Tests/iOS/GameUITests.swift) to an Xcode iOS UI testing target. It launches the installed Unity app by bundle ID. Use a dedicated simulator because the story check creates a save and the mirror check switches languages.
3. Run on a landscape iPhone and iPad. Open the attachments in the Xcode test report. Assertions check launch, orientation and foreground state. Review the visual results separately.

| Test | What to look for in the attachments |
| --- | --- |
| testMirrors | Language changes, a highlighted mirror turns, the beam changes and the next board appears |
| testPractice | Strike and dash respond, Hum anchors and the action button switches to Recall |
| testStory | The first lamp opens June's dialogue, Pause returns to the title, and Continue after relaunch restores the next lamp |

## Build checks

For this playtest the simulator checks ran on iPhone 17 and iPad (A16). The device export was unpacked and compiled against the iPhoneOS SDK in Release for arm64 with code signing disabled. Signing and hardware performance still need device testing. The Mac package was verified after extraction with `codesign --verify --deep --strict` and launched without focus to check the first frame. It uses a local ad hoc signature.
