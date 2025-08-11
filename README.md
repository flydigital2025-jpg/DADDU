# HorseRush - Playable Demo (Unity 2022.3 LTS)
This is a small playable demo skeleton for Horse Rush.

How to run:
1. Install Unity 2022.3 LTS.
2. Open Unity Hub -> Add -> select this folder as a project.
3. Let Unity compile scripts. Open Scenes/MainMenu and press Play.
   - Click anywhere (or press Space) on the Main Menu to start the Race.
4. In Race scene the horse will auto-run. You can control forward/back with W/S or Up/Down arrows.

Notes:
- UI is implemented with OnGUI (so no Canvas wiring required).
- Scripts will add a Rigidbody at runtime if missing to avoid "Missing Component" issues.
- Replace placeholder files in Assets/Art and Assets/Audio with real assets as needed.
- If Unity complains about missing scenes in Build Settings, open File->Build Settings and add both scenes (MainMenu, RaceScene).
