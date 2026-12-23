# ECHOES BELOW — Asset Licenses & Replacement Guide

All code, custom URP HLSL shaders, and synthesized Web/Unity audio (`ProceduralUnderwaterAudio.cs`) in this repository are original and licensed under the **MIT License**. No copyrighted or unlicensed assets are included.

## Procedural Baseline (Included)
- **Audio:** Ocean ambience, sonar scan ping, collect chime, power-on rumble, low-oxygen pulse, and discovery chord generated procedurally at runtime via `AudioClip.Create`.
- **Shaders:** `UnderwaterLightShaft.shader`, `BioluminescentFlora.shader`, `ScannerHighlight.shader`.
- **Geometry:** Procedural vertical-slice architecture built by `EchoesBelowLevelBuilder.cs` so the project runs cleanly out of the box.

## Recommended Commercial-Safe External Replacements (Not Bundled)
When doing the final art pass inside Unity Editor, you can replace the procedural materials/meshes with CC0 assets from:
- **Poly Haven** (`https://polyhaven.com/textures`, CC0): wet rock, rusted painted metal, seafloor sand.
- **AmbientCG** (`https://ambientcg.com/`, CC0): brushed steel, industrial grates, concrete, cable normal maps.
- **Unity Asset Store**: underwater caustic decals, high-poly modular sci-fi station corridors, rigged diver arms.
