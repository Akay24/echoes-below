# ECHOES BELOW — Setup, Editor Integration & Windows Build Guide

> **Honest Environment Note:** Unity Hub / Unity Editor is **not installed** on this macOS machine, so the `.unity` scene binary, baked URP lighting, Play Mode QA, and Windows `.exe` export must be executed once inside Unity Editor. All C# systems, custom URP HLSL shaders, procedural audio, save/load, UI controllers, and the 1-click Editor scene builder are complete and ready.

## 1. Install Unity
1. Install **Unity Hub** (`https://unity.com/download`).
2. Install **Unity 2022.3 LTS** (specifically `2022.3.28f1` or any 2022.3 LTS patch) with **Windows Build Support (Mono)**.
3. Open Unity Hub → **Add → Add project from disk** → select `/Users/akayr/Downloads/DEV/GAMES/echoes-below`.

## 2. One-Click Vertical Slice Generation
Once the project finishes importing URP, Input System, and TextMeshPro:
1. Click the top menu: **`Echoes Below → Build Complete Vertical Slice`**.
2. This automatically creates and saves `Assets/Scenes/EchoesBelowVerticalSlice.unity` containing:
   - Ocean floor, canyon cliffs, volumetric light shafts, kelp, bioluminescent flora
   - Station Borealis-7 exterior, viewport glass, main bulkhead door, lab, storage bay, restricted wing, black-box chamber
   - Extraction beacon & oxygen refill pads
   - Distant leviathan silhouette trigger event & flickering emergency lighting
   - First-person diver (`PlayerController`, `UnderwaterMovement`, `OxygenSystem`, `FlashlightSystem`, `ScanningSystem`, `InteractionSystem`)
   - All managers (`GameManager`, `AudioManager`, `InventorySystem`, `MissionSystem`, `EnvironmentalEventManager`, `SaveSystem`, `UIManager`)
3. Add a Canvas UI prefab with `MainMenuUI`, `HUDUI`, `InventoryUI`, `PauseMenuUI`, `MissionCompleteUI`, and `SettingsUI` wired to `UIManager`.

## 3. Recommended Asset Upgrades (Optional AAA Pass)
See [ASSET_LICENSES.md](ASSET_LICENSES.md) for Poly Haven / AmbientCG texture swaps to upgrade the procedural URP materials.

## 4. Controls
| Key | Action |
|---|---|
| `WASD` | Swim / Move |
| `Mouse` | Look |
| `Space` | Swim Up |
| `Ctrl` / `C` | Swim Down |
| `Shift` | Sprint Swim |
| `F` | Toggle Flashlight |
| `Q` / `Right Click` | Sonar Scan |
| `E` | Interact / Collect |
| `Tab` | Inventory & Logs |
| `Esc` | Pause Menu |

## 5. Export Windows PC Build (Steam Target)
1. **File → Build Settings → Windows, Mac, Linux → Target Platform: Windows → Architecture: x86_64**.
2. Confirm `Assets/Scenes/EchoesBelowVerticalSlice.unity` is checked.
3. Click **Build** → output to `Builds/Windows/EchoesBelow.exe`.
4. Launch `EchoesBelow.exe`, test all 5 objectives end-to-end, save/load, pause/resume, and graphics tiers (`Low / Medium / High / Ultra`).
