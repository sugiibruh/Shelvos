# Shelvos

VR tag horror fan game inspired by SCP-3008.

## Set up in Unity
1. Unzip, then drag the whole `Shelvos` folder into your project's `Assets` window.
2. Wait for the import to finish.
3. Open an empty scene and click **Shelvos > Build Lobby** in the top menu.
4. URP projects: select your URP Asset and set **Lighting > Additional Lights > Per Object Limit** to 8.

## What's inside
- `Models/ShelvosLobby.fbx`: 16 x 24 m warehouse, about 7 m high, about 119k triangles.
- `Models/ShelvosMonkey.fbx`: player model, about 31k triangles, with bones for head, body, arms and hands (no finger bones).
- `Textures/`: all textures.
- `Editor/ShelvosSetup.cs`: builds materials, colliders and purple lights.

## Not included yet
VR rig, hand-push movement, tag rules, multiplayer and the horror enemies.

## Performance
For a standalone headset, bake the lighting and test the frame rate early.
The lobby has many real-time lights.

## Credit
SCP-3008 comes from the SCP Wiki, which is licensed CC BY-SA 3.0.
If you publish the game, credit the article and its authors, and check the license terms.
