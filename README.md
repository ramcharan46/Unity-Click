# Unity Click

A 2D clicker prototype built around keeping a progress bar filled as progress decays and each click becomes less effective.

## Open in Unity

1. Install Unity Hub and Unity Editor **6000.2.8f1**, as pinned in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
2. Clone the repository and add its root folder as a project in Unity Hub.
3. Open the project and allow Unity to import assets and resolve [package dependencies](Packages/manifest.json).
4. Open **Start** from [Assets/Scenes](Assets/Scenes) and enter Play mode.

## Play

Start the game from the title screen and click the on-screen control to restore progress. The game caps how far clicking can fill the bar and scales each click based on the remaining distance. Try sustaining the bar and observe how the pacing changes.

## Project layout

| Path | Purpose |
| --- | --- |
| [Assets/Scenes](Assets/Scenes) | Start, Game and EndScreen scenes |
| [game.cs](Assets/scripts/game.cs) | Click response and progress logic |
| [Assets/scripts](Assets/scripts) | Title button, progress bar and end screen scripts |
| [Assets](Assets) | Images, sounds, animations and TextMesh Pro assets |

## Build

Open **File → Build Profiles**, select an installed platform module, and check the scene list before building. Use the start scene above for an end-to-end playthrough.
