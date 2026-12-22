# Assets Fuente de Blender — *Meridiano Cero*

Guarda aquí tus archivos `.blend` maestros antes de exportarlos a `unity/MeridianoCero/Assets/_Project/`.

## Convenciones de Exportación a Unity 6
- **Escala:** `1.0 unit = 1.0 meter` (`Ctrl+A → Apply All Transforms` antes de exportar).
- **Ejes FBX/GLB:** Forward `-Z`, Up `Y` (Blender → Unity convierte automáticamente a `+Z` forward).
- **Nomenclatura:**
  - `SM_` = Static Mesh (`SM_WallRun_Plate_12x4.glb`)
  - `SK_` = Skeletal Rigged Mesh (`SK_Enemy_PawnAutomaton.fbx`)
  - `M_` = Material (`M_Brass_Hammered`)
  - `T_` = Texture (`T_Brass_Hammered_Albedo.png`)

## Generar el Kit Modular 3D Graybox (Automático)
Desde la raíz del repo, ejecuta:
```bash
blender --background --python tools/blender/generate_blockout_kit.py
```
Esto exportará 7 piezas modulares reales en formato `.glb` a `assets_source/blender/export/`:
- `SM_Platform_8x8.glb`
- `SM_Ramp_CoilSlide.glb`
- `SM_WallRun_Plate.glb`
- `SM_Pendulum_Node.glb`
- `SM_Pillar_Fluted.glb`
- `SM_Giant_Gear.glb`
- `SM_Gravity_Strip.glb`
