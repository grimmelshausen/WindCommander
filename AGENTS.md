Read @README.md first; this file only adds what the README does not say.

# WindCommander3D

## Layout

- `Assets/Scripts/`: the game code. `Physics/` (wind, sail, keel and rudder forces), `Game/` (cannonballs, water, cameras, tutorials), `Exploration/` (ship parts, cannons), `Strategy/` (towns, trade routes), `Gui/`, `Common/`, plus loose scripts in the folder root. A few more game scripts sit directly in `Assets/` (`GameShip.cs`, `CannonController.cs`, ...).
- `Assets/Shaders/`: the game's own shaders. `Water.shader` ("Game/Water") is the water the scenes use.
- `Assets/NGUI/`: NGUI 2.6.2, a third-party UI kit from 2013, patched to compile on Unity 6.
- `Assets/Standard Assets/`: Unity 4 standard assets (water, particles, skyboxes, image-effect shaders).
- `Assets/TerrainToolkit/`: third-party terrain editor tool. Its sources are Windows-1252 encoded, so edit them with a tool that preserves the encoding.
- `Assets/_TerrainAutoUpgrade/`: TerrainLayer assets that Unity generated from the old terrain textures. The terrain references them; do not delete the folder.
- `Assets/Scenes/`: `MainScreen` and `FreeExplore` are in the build. The `depricated_*` scenes are kept for reference only.
- `*Settings.lighting` files next to the scenes were created by Unity during the conversion and are referenced by the scenes.

## Conventions

- Assets are text-serialized (Force Text) with visible meta files.
- Built-in render pipeline, gamma color space, legacy Input Manager (no Input System package).
- C# only. Unity no longer supports UnityScript: the `.js` standard-asset scripts that were in use were ported to C# under the same GUIDs, and the unused `.js` image effects were removed (they are in git history up to commit `1805e24`).
- There are no automated tests. To check that the project imports and compiles, run the editor in batch mode: `Unity.exe -batchmode -quit -projectPath WindCommander3D -logFile <log>` and look for `error CS` and `Shader error` in the log.

## What the Unity 6 conversion changed

- Removed Unity APIs were replaced throughout (`renderer`, `rigidbody` and the other component shortcuts, `GetInstanceID`, `active`, `Application.LoadLevel`, ...).
- `Assets/Shaders/MultiplyNoAlpha.shader` and `ReplaceColor.shader` were fixed-function projector shaders. They are now CG shaders that read the `unity_Projector` matrix.
- The water shaders used `unity_Scale`, which no longer exists. `Water.shader` and `FX-Water.shader` now derive the object scale from `unity_ObjectToWorld`. The water plane is scaled (200, 1, 200), and `Game/Water.cs` passes `_OffsetScale` in world units, so both depend on that scale being applied in the shader. The shaders apply it to the vertex position used for the UVs and to the object-space view direction used for the Fresnel term.
- Legacy particle emitters do not exist anymore. The cannonball smoke (`Models/Cannonball`), the lighthouse flame (`Models/Lighthouse`) and the stock prefabs under `Standard Assets/Particles` were rebuilt as `ParticleSystem` components from the original values. `Cannonball.smokeEmitter` is a `ParticleSystem` now. The stock prefabs are approximations (damping and tangent velocity have no exact equivalent) and nothing in the game uses them.
- `Exploration/ShipSail.cs` is an empty `MonoBehaviour` on purpose. Its logic was already commented out, but the ship prefabs still carry the component, and Unity refuses to save a prefab whose script has no class.
- NGUI's Direct3D 9 half-pixel offset is a no-op (`NGUIMath.ApplyHalfPixelOffset`), because Unity has no Direct3D 9 renderer anymore.
- Unity 6 drops scene objects, without any log message, when it loads a Unity 4 binary scene in which a script component that it cannot map to a class references them. That is the case for a `MonoBehaviour` whose script is missing and for one whose script file contains no class (`Tutorial1Sail`, `SailRopeController`, ...). The five scenes in `Assets/Scenes` lost `Animation` components, script components and a GameObject that way. They were repaired: copies of the original binaries with those references blanked were converted, and the references were then written back into the text scenes. Text scenes do not have the problem; Unity loads and saves the repaired scenes unchanged. Data of fields that a class no longer serializes (for example `SailBlow.wind`, which is private now) is not kept.

## Known issues that predate the conversion

- `MainScreen` logs `NullReferenceException`s every frame from `SailBlow`, `PlayerWindParticle`, `ShipTrail` and `WCMainMenuButton`. The decorative ship there has unassigned references, and the scene's `Wind` object is inactive and untagged.
- Several scene objects ("Pirate", "Player Ship", "Tilt") and most NGUI example scenes reference scripts, shaders or materials that were never committed. Unity reports them as missing scripts.
- The `depricated_*` scenes throw exceptions every frame in play mode. They were last saved before fields such as `ShipTrail.playerShip`, `LagRotation.playerShip` and `ShipRudderForce.rudderForcePos` existed, and their tutorial scripts are commented out.
- `Assets/NGUI/Examples/Models/Orc/Orc.prefab` and `Assets/NGUI/Examples/Other/Storage Icon Template.prefab` cannot be re-saved because of such missing scripts.

## Open points

- The built-in render pipeline is deprecated as of Unity 6.5. `Projector` and `FlareLayer`, which the game uses, are flagged obsolete. A later Unity version will need a move to URP.
- Remaining compiler warnings are obsolete-API warnings, mostly in the NGUI and TerrainToolkit editor tools (for example `SplatPrototype`, `WWW`, `Font.textureRebuildCallback`).

# WindCommander2D

Untouched Unity 4 project. Do not open it with a current Unity version unless the goal is to convert it: opening it rewrites the project. Its scene is a Unity 4 binary, so a conversion can lose objects silently in the way described above. Compare the objects of the scene before and after.
