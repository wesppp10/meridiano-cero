# 07 — Pipeline de Modelos 3D: Nano Banana → 3D → Blender → Unity 6

> **Claridad técnica importante:** **Nano Banana 3** genera **imágenes 2D** (arte conceptual, hojas ortográficas, texturas, recortes limpios), **no mallas `.fbx`/`.glb` directamente**. Todas las hojas de `art/models_turnaround/` están diseñadas expresamente para convertirlas a modelos 3D listos para Unity en minutos con calidad profesional.

---

## 1. Flujo Completo (De Imagen a Prefab Animado en Unity)

```text
[1] Nano Banana 3 (Hojas ortográficas en art/models_turnaround/)
         │   (Fondo blanco puro, luz neutra, pose A simétrica, 0 sombras)
         ▼
[2] Generación de Malla 3D (Image-to-3D)
         │   Opciones 2026: Meshy 4/5 • Tripo AI HD • Rodin AI • Hunyuan3D
         │   (O modelado manual en Blender usando las vistas como Image Planes!)
         ▼
[3] Limpieza y Optimización en Blender 4.x
         │   • Escala real (1u = 1m), Apply Transforms (Ctrl+A)
         │   • Remesh / Decimate a presupuesto de polígonos (ver tabla abajo)
         │   • UVs limpias + Bake de Normal/AO si se esculpió
         │   • Rigging (Mixamo / AccuRIG / Rigify) para personajes bípedos
         ▼
[4] Exportación (.FBX o .GLB)
         │   • Forward: -Z / Up: Y → al importar a Unity queda +Z forward!
         │   • Embed Textures o texturas PBR separadas en Materials/Textures/
         ▼
[5] Unity 6 (URP)
         • Material URP/Lit con Metallic/Smoothness Mask Map
         • Emission HDR en: Ámbar Solar (#FFAE2B), Cuarzo Cobalto (#3B8DFF), Carmesí (#FF2E43)
         • Prefab con colliders, HitboxWeakSpot y scripts correspondientes
```

---

## 2. Cómo Cortar las Hojas de Turnaround Antes de Subirlas a Meshy / Tripo

Las 11 imágenes en `art/models_turnaround/` tienen 3 vistas alineadas horizontalmente (ej.: frente / perfil / espalda).
- **Para Tripo Multi-View / Rodin / Hunyuan3D:** Recorta cada vista en **3 imágenes cuadradas separadas** (`1024×1024` centrando el objeto sobre fondo blanco puro):
  - `asset_front.png`
  - `asset_side.png`
  - `asset_back.png`
  - *(Esto multiplica muchísimo la precisión de la espalda del arma o el núcleo dorsal del Guardia!)*
- **Para Single-Image (Meshy rápido):** Usa el recorte `3/4` o `front` más limpio.
- **Para Blender manual:** Importa la hoja completa como `Image → Reference` en vistas Front (`1`), Right (`3`) y Back (`Ctrl+1`).

---

## 3. Presupuesto de Polígonos Recomendado (Objetivo: 120 FPS en PC)

| Categoría | Triángulos (LOD0) | Textura | Rig / Pivote |
|---|---|---|---|
| **Armas FPS (Viewmodel)** | `8,000 – 18,000 tris` | `2048×2048` PBR | Pivote en empuñadura; huesos separados para tambor/gatillo/disco |
| **Guantelete de Escape** | `6,000 – 12,000 tris` | `2048×2048` PBR | Rig básico de dedos + hueso para cristal cobalto giratorio |
| **Vesper (Menú / Cutscenes)** | `20,000 – 30,000 tris` | `2048×2048` PBR | Humanoide estándar Unity (Avatar compatible Mixamo) |
| **Enemigos estándar (Peón, Hound)** | `5,000 – 10,000 tris` | `1024×1024` PBR | Humanoide/cuadrúpedo; sub-mesh para `WeakSpot` emisivo |
| **Enemigos élite (Bulwark, Seraph)** | `10,000 – 16,000 tris` | `2048×2048` PBR | Escudo del Bulwark como objeto hijo separable! |
| **Bosses (Vael, Áurea, Solaris)** | `25,000 – 50,000 tris` | `4096×4096` (o 2 sets `2K`) | Partes débiles en sub-meshes independientes para hit-flash |
| **Módulos de Entorno (Walls/Ramps)** | `200 – 2,500 tris` | Trim-sheet `2048×2048` | Generable con `tools/blender/generate_blockout_kit.py` |

---

## 4. Receta de Shaders / Materiales URP para el Look *Solar Brasspunk*

Con solo **4 materiales maestros** bien calibrados, todo el juego se ve de estudio AAA:
1. **`M_Porcelain_Alabaster`:** Albedo `#EAE4D7`, Metallic `0.0`, Smoothness `0.62–0.75` (ligero barniz cerámico), Normal sutil de microgrietas en enemigos.
2. **`M_Brass_Hammered`:** Albedo `#C69749`, Metallic `0.95`, Smoothness `0.58`, Normal de martillado fino. *(Para placas `Wall-Skim`: añadir bandas sutiles verticales de desgaste ámbar que comuniquen dirección!)*
3. **`M_Verdigris_Copper`:** Albedo base cobre con máscara de oxidación `#4E8A7F`, Metallic `0.65` (en zonas limpias) / `0.0` (en óxido).
4. **`M_Emission_Core` (HDR):** Un shader/material configurable por `MaterialPropertyBlock`:
   - Solar Amber (`#FFAE2B`, intensity `3.5`)
   - Cobalt Quartz (`#3B8DFF`, intensity `4.0` + Fresnel)
   - Crimson Mercury (`#FF2E43`, intensity `4.5` — solo peligro/enemigos!)

---

## 5. Kit 3D Modular Incluido en Este Repo

Ejecuta [`tools/blender/generate_blockout_kit.py`](../tools/blender/generate_blockout_kit.py) desde Blender (interfaz gráfica o CLI) para exportar automáticamente **7 piezas modulares reales `.glb`** (y `.fbx` opcional) a `assets_source/blender/export/`:
- `SM_Platform_8x8` (losa alabastro)
- `SM_Ramp_CoilSlide` (rampa de `22°` con borde de latón)
- `SM_WallRun_Plate` (panel de `Wall-Skim` de `12 m × 4 m` con biseles de latón)
- `SM_Pendulum_Node` (anillo ancla para `Pendulum Tether`)
- `SM_Pillar_Fluted` (columna de arena de `10 m`)
- `SM_Giant_Gear` (engranaje decorativo monumental de `16 m`)
- `SM_Gravity_Strip` (losa de cuarzo cobalto para `Axis Zero`)

Ver instrucciones exactas en [`assets_source/blender/README.md`](../assets_source/blender/README.md).
