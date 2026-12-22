# MERIDIANO CERO

![Meridiano Cero — Key Art](art/key_art/meridiano_cero_key_art.jpg)

> **Un FPS de movimiento cinético y manipulación horológica ambientado en la Ciudadela-Reloj de Heliopolis: un observatorio celestial suspendido sobre un mar de nubes doradas, congelado en el segundo `23:59:59`.**

Desarrollado como base de producción modular para **Unity 6 (URP)** + **Cinemachine 3** + **New Input System**, preparado con arte conceptual y hojas ortográficas generadas con **Nano Banana 3** (listas para Blender / Meshy / Tripo) y una arquitectura C# pensada para escalar junto a **Claude**.

---

## La Premisa en 20 Segundos

Despiertas en el fondo oscuro del **Foso de Lastre** con la memoria fragmentada, un reloj de bolsillo roto marcando **`23:59:59`** y apenas una remachadora de latón (**Punzó-I**). Eres **Vesper (Unidad Cartógrafa-09)**, el último mensajero-relojero despierto de Heliopolis.

La voz archivista **Lira** te guía a través de las campanas: debes ascender por cuatro estratos monumentales, derrotar a los guardianes que retienen los **Contrapesos Planetarios**, desbloquear nuevas armas y habilidades temporales, y llegar a la **Aguja del Cenit** antes de que la cúpula solar colapse… solo para descubrir la terrible verdad sobre por qué tu propio mentor, el **Maestro Alcor (Cronócrata Solaris)**, detuvo el tiempo.

---

## Pilares del Juego

| Pilar | Qué lo hace único |
|---|---|
| **Movimiento Cinético Acumulativo** | Empiezas caminando y saltando; terminas encadenando *Coil-Slide*, *Wall-Skim*, *Pendulum Tether* angular y *Axis Zero* (correr boca abajo en gravedad invertida) preservando >100% de momento. |
| **Habilidades Temporales Inéditas** | **Giro de Muelle** (rebobinas 2 s de tu trayectoria *conservando* el daño hecho y munición), **Parada de Segundo** (congelas balas y enemigos para apilar daño que detona al unísono ×1.5) y **Eco de Disonancia** (slam que eleva enemigos y sobrepotencia tu cargador). |
| **Sistema de Riesgo-Recompensa "El Compás"** | Sin regeneración pasiva detrás de coberturas. Encadenar acción rítmica sube tu rango (`F → C → B → A → S → Ω`) y acertar la recarga o impulso en el *tic* dorado activa **Sobrecuerda** (+velocidad, +recarga instantánea, curación agresiva). |
| **Progresión Real (De Cero a Dios Cinético)** | 6 armas con fuego primario, fuego alternativo combinable y 3 niveles de mejora con **Piñones de Oro**. Los enemigos escalan de simples peones de cuerda a **Serafines de Bronce** y **5 combates de jefe multifase**. |
| **Estética "Solar Brasspunk"** | Alabastro marfil, latón martillado, cobre verdín, pizarra obsidiana, ámbar solar, cuarzo cobalto y mercurio carmesí. Legibilidad figura-fondo altísima para combate aéreo a alta velocidad. |

---

## Galería de Arte y Hojas de Modelo (Nano Banana 3)

| Protagonista — Vesper | Guantelete de Escape |
|---|---|
| ![Vesper Turnaround](art/models_turnaround/vesper_protagonist_sheet.jpg) | ![Escapement Gauntlet](art/models_turnaround/escapement_gauntlet_sheet.jpg) |

| Punzó-I (Inicio) | Bramador (Escopeta Vapor) |
|---|---|
| ![Punzó-I](art/models_turnaround/weapon_punzo_rivet_sheet.jpg) | ![Bramador](art/models_turnaround/weapon_bramador_shotgun_sheet.jpg) |

| Aguja-VII (Rifle de Huso) | Diapasón (Lanzadiscos) | Crisol Solar (Mercurio) |
|---|---|---|
| ![Aguja-VII](art/models_turnaround/weapon_aguja_rail_sheet.jpg) | ![Diapasón](art/models_turnaround/weapon_diapason_disc_sheet.jpg) | ![Crisol Solar](art/models_turnaround/weapon_crisol_mercury_sheet.jpg) |

| Peón Autómata | Guardia de Escudo | Sabueso de Resorte | Serafín de Bronce |
|---|---|---|---|
| ![Peón](art/models_turnaround/enemy_automaton_pawn_sheet.jpg) | ![Bulwark](art/models_turnaround/enemy_pendulum_bulwark_sheet.jpg) | ![Coil Hound](art/models_turnaround/enemy_coil_hound_sheet.jpg) | ![Serafín](art/models_turnaround/enemy_brass_seraph_sheet.jpg) |

| Boss 2 — Áurea y Azogue | Boss 3 — El Archivista de Espejos |
|---|---|
| ![Áurea y Azogue](art/bosses/boss_02_aurea_azogue.jpg) | ![Orrery Savant](art/bosses/boss_03_orrery_savant.jpg) |

> **Nota transparente sobre los modelos 3D:** Nano Banana 3 genera imágenes 2D de alta precisión (no mallas `.fbx`/`.glb` directas). Todas las hojas de `art/models_turnaround/` fueron creadas con **vistas ortográficas sobre fondo blanco puro y luz neutra** específicamente para alimentar **Meshy**, **Tripo AI**, **Rodin** o **Blender** siguiendo la guía [`docs/07_PIPELINE_3D_NANO_BANANA.md`](docs/07_PIPELINE_3D_NANO_BANANA.md). Además incluimos [`tools/blender/generate_blockout_kit.py`](tools/blender/generate_blockout_kit.py) para generar al instante un kit modular 3D `.glb`/`.fbx` real de plataformas y arenas en Blender.

---

## Estructura del Repositorio

```text
meridiano-cero/
├── README.md                              # Esta portada
├── CLAUDE.md                              # Guía maestra de handoff y backlog técnico para Claude
├── docs/
│   ├── 01_GDD_MASTER.md                   # Diseño maestro, pilares, estética, El Compás, HUD, audio
│   ├── 02_GUION_Y_LORE.md                 # Guion completo (Prólogo, Actos 1–4, Cintas de Bronce, 2 finales)
│   ├── 03_MOVIMIENTO_Y_HABILIDADES.md     # Física, métricas y fórmulas de las 7 mecánicas de movimiento/tiempo
│   ├── 04_ARMAS_Y_PROGRESION.md           # Las 6 armas, combos entre armas y árbol de Piñones de Oro
│   ├── 05_ENEMIGOS_Y_BOSSES.md            # 10 arquetipos enemigos + 4 jefes (5 combates) multifase
│   ├── 06_DISENO_DE_NIVELES.md            # Los 5 biomas, ritmo, verticalidad y métricas arquitectónicas
│   ├── 07_PIPELINE_3D_NANO_BANANA.md      # Flujo Nano Banana → Meshy/Tripo → Blender → Unity 6 URP
│   └── 08_GUIA_UNITY_SETUP.md             # Setup exacto de Unity 6, capas, Cinemachine 3 y vertical slice
├── art/
│   ├── README.md                          # Índice visual
│   ├── PROMPTS_NANO_BANANA.md             # Prompts usados + prompts listos para los 7 artes pendientes
│   ├── key_art/                           # Key art oficial
│   ├── models_turnaround/                 # 11 hojas ortográficas listas para 3D
│   ├── bosses/                            # Conceptos de jefes
│   └── environments/                      # Reservado para las 5 vistas de biomas (prompts incluidos)
├── tools/blender/
│   └── generate_blockout_kit.py           # Generador Python de piezas modulares 3D (rampas, muros, anclajes)
└── unity/MeridianoCero/Assets/_Project/
    ├── Scripts/Core/                      # Interfaces, GameEvents, CadenceSystem, ProgressionState
    ├── Scripts/Data/                      # ScriptableObjects (Movement, Weapon, Ability, Enemy)
    ├── Scripts/Player/                    # PlayerMotor, PlayerLookCamera, PendulumTether, Rewind, Stasis, Slam
    ├── Scripts/Weapons/                   # WeaponBase, WeaponController (con Sobrecuerda)
    ├── Scripts/Enemies/                   # EnemyBase, BossBase
    └── Scripts/Editor/                    # MeridianoAssetFactory (genera SOs + escena graybox con 1 clic)
```

---

## Cómo Empezar (Rápido)

1. Lee [`docs/01_GDD_MASTER.md`](docs/01_GDD_MASTER.md) y [`docs/02_GUION_Y_LORE.md`](docs/02_GUION_Y_LORE.md) para entender la visión completa.
2. Si vas a generar el kit modular 3D de pruebas, ejecuta [`tools/blender/generate_blockout_kit.py`](tools/blender/generate_blockout_kit.py) dentro de Blender (ver [`assets_source/blender/README.md`](assets_source/blender/README.md)).
3. Crea un proyecto nuevo en **Unity 6 (URP 3D Template)** y copia `unity/MeridianoCero/Assets/_Project/` (ver [`docs/08_GUIA_UNITY_SETUP.md`](docs/08_GUIA_UNITY_SETUP.md)).
4. Ejecuta el menú de Unity **`Meridiano Cero → Setup → Crear Assets Base y Escena Graybox`**.
5. Abre este repositorio con **Claude Code / Claude** — [`CLAUDE.md`](CLAUDE.md) ya contiene toda la hoja de ruta exacta por sprints para programar los prototipos jugables.

---

## Roadmap de Producción

- [x] **Fase 0 — Preproducción Maestra:** Concepto, GDD, guion completo, diseño de progresión, 10 enemigos, 5 combates de jefe, 14 artes/turnarounds con Nano Banana 3 y arquitectura C# base.
- [ ] **Fase 1 — Vertical Slice "Foso + Jardines" (Semanas 1–3):** `PlayerMotor` afinado, `Punzó-I`, `Bramador`, *Coil-Slide*, *Wall-Skim*, *Peón Autómata* y arena graybox jugable.
- [ ] **Fase 2 — Poderes Horológicos (Semanas 4–6):** *Pendulum Tether*, *Giro de Muelle* (Rewind), *Parada de Segundo* (Stasis), *Eco de Disonancia* y Boss 1 (*Vael*).
- [ ] **Fase 3 — Modelos 3D y Verticality Art Pass (Semanas 7–10):** Conversión de las 11 hojas a `.fbx`/`.glb` con Meshy/Tripo + limpieza en Blender + shaders URP (latón, porcelana, cuarzo, mercurio).
- [ ] **Fase 4 — Campaña Completa (Semanas 11–18):** Actos 2–4, armas restantes, *Áurea & Azogue*, *Memoria-04*, *Cronócrata Solaris*, audio adaptativo y *Cintas de Bronce*.
- [ ] **Fase 5 — Pulido y Demo Steam/Itch (Semanas 19–22):** Balance de *El Compás*, optimización 120 FPS, accesibilidad, modo Time-Trial y build final.
