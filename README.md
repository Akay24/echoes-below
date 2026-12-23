# ECHOES BELOW
### The ocean remembers everything.

A modular **Unity 2022.3 LTS (URP)** first-person 3D underwater exploration, salvage, and atmospheric storytelling vertical slice targeting **Windows PC / Steam**.

## Included Systems
- **Core:** `GameManager`, `EventBus`, `GameState`, `IInteractable` / `IScannable` / `ISaveable`
- **Data (ScriptableObjects):** `ItemData`, `ObjectiveData`, `AudioLogData`, `GraphicsQualityPreset`
- **Player:** `PlayerController`, `UnderwaterMovement`, `OxygenSystem`, `FlashlightSystem`, `ScanningSystem`, `InteractionSystem`, `DiverCameraEffects`
- **Gameplay & Events:** `InventorySystem`, `MissionSystem`, `ObjectiveManager`, `EnvironmentalEventManager`, `OxygenRefillStation`, `SalvagePickup`, `PowerSwitch`, `BulkheadDoor`, `ExtractionZone`, `AudioLogTrigger`, `DistantSilhouetteEvent`, `LightFlickerEvent`
- **Environment & Shaders:** `EchoesBelowLevelBuilder` (9 interconnected zones), `KelpSway`, `BioluminescentPulse`, plus 3 custom URP HLSL shaders (`UnderwaterLightShaft`, `BioluminescentFlora`, `ScannerHighlight`)
- **Audio & Save:** `ProceduralUnderwaterAudio` (runtime `AudioClip.Create`), `AudioManager`, `SaveSystem` (JSON persistence)
- **UI:** `UIManager`, `MainMenuUI`, `HUDUI`, `InventoryUI`, `PauseMenuUI`, `MissionCompleteUI`, `SettingsUI` (`Low / Medium / High / Ultra`)
- **Editor Tool:** `Echoes Below → Build Complete Vertical Slice` (`Assets/Editor/EchoesBelowProjectSetup.cs`)

See [docs/SETUP_AND_BUILD.md](docs/SETUP_AND_BUILD.md) for opening the project in Unity and building the Windows executable.
