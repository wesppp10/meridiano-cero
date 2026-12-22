# 08 — Guía de Setup en Unity 6 (URP) y Vertical Slice

Esta guía deja el proyecto listo en **menos de 10 minutos** para que tú y Claude puedan presionar **Play** y probar el movimiento cinético de *Meridiano Cero*.

---

## 1. Creación del Proyecto Unity

1. Abre **Unity Hub** e instala **Unity 6 (6000.0 LTS o superior)**.
2. Crea un proyecto nuevo con la plantilla **`Universal 3D (URP)`** llamado `MeridianoCero`.
3. Instala desde **Window → Package Manager**:
   - **Input System** (`com.unity.inputsystem`) — cuando pregunte, activa el nuevo Input System (o *Both*).
   - **Cinemachine 3** (opcional; `PlayerLookCamera.cs` ya funciona directamente con cero dependencias, y puedes migrarlo a Cinemachine si deseas transiciones de cámara de jefe).
   - **ProBuilder** (`com.unity.probuilder`) — imprescindible para editar graybox rápido dentro de Unity.
   - **TextMeshPro** (incluido por defecto en Unity 6).
4. Copia la carpeta `unity/MeridianoCero/Assets/_Project/` de este repositorio dentro de `Assets/_Project/` de tu proyecto Unity.

---

## 2. Configuración de Capas (Tags & Layers)

Ve a **Edit → Project Settings → Tags and Layers** y crea exactamente estos índices (coinciden con `PlayerMotor` y `CLAUDE.md`):

| Índice | Nombre | Uso |
|---|---|---|
| `6` | `Player` | Cápsula del jugador |
| `7` | `Environment` | Suelos, techos, rampas |
| `8` | `WallRunSurface` | Placas de latón para *Wall-Skim* |
| `9` | `PendulumNode` | Nodos ancla de gancho angular |
| `10` | `Enemy` | Cuerpo principal de enemigos |
| `11` | `EnemyWeakSpot` | Cabezas, núcleos y balance wheels (`×2.0` crit) |
| `12` | `ProjectilePlayer` | Balas/discos/orbes del jugador |
| `13` | `ProjectileEnemy` | Proyectiles carmesí enemigos (rebobinables) |
| `14` | `GravityStrip` | Lozas de cuarzo cobalto (`Axis Zero`) |

### Physics Collision Matrix (Edit → Project Settings → Physics)
- Desactiva colisión entre `Player` ↔ `ProjectilePlayer`.
- Desactiva colisión entre `Enemy` ↔ `ProjectileEnemy`.
- Permite colisión entre `ProjectilePlayer` ↔ `Enemy`, `EnemyWeakSpot`, `Environment`, `WallRunSurface`.
- Permite colisión entre `ProjectileEnemy` ↔ `Player`, `Environment`, `WallRunSurface`.

---

## 3. Auto-Generación de Assets Base (1 Clic)

Una vez que Unity compile los scripts sin errores:
1. Ve al menú superior **`Meridiano Cero → Setup → Crear Assets Base y Escena Graybox`**.
2. El script `MeridianoAssetFactory.cs` creará automáticamente:
   - `SO_Movement_Default.asset` (con todas las métricas afinadas de `docs/03_MOVIMIENTO_Y_HABILIDADES.md`).
   - Los 5 `WeaponDataSO` iniciales (`Punzó-I`, `Bramador`, `Aguja-VII`, `Diapasón`, `Crisol Solar`).
   - Una escena **Graybox de prueba (`Gym_Movement.unity`)** con:
     - Suelo alabastro
     - Rampa de `Coil-Slide` (`22°`)
     - Corredor paralelo de placas `Wall-Skim` (latón)
     - 3 `PendulumNode` suspendidos
     - 4 maniquíes de prueba (`IDamageable` / `IStasisTarget`)
     - Jugador `Vesper_Player` totalmente configurado con `PlayerMotor`, `PlayerLookCamera`, `PendulumTether`, `RewindBlink`, `StasisStrike`, `ResonanceSlam` y `WeaponController`.
3. Presiona **Play** y prueba la física de movimiento.

---

## 4. Importación de Arte 3D Generado (Opcional en Sprint 1)

- Para las primeras 2 semanas **NO esperes a los modelos 3D**: afina primero el *game feel* con las formas modulares de ProBuilder o con los `.glb` de `tools/blender/generate_blockout_kit.py`.
- Luego ve sustituyendo cada placeholder usando las mallas exportadas desde Meshy/Tripo/Blender (`docs/07_PIPELINE_3D_NANO_BANANA.md`).

---

## 5. Checklist de Primer Test con Claude

Al abrir este repo con Claude, puedes darle directamente este prompt inicial:
> *"Lee `CLAUDE.md` y los scripts en `unity/MeridianoCero/Assets/_Project/Scripts/`. Completa el Sprint 1: añade un HUD minimalista temporal en pantalla (velocidad m/s, Tensión de resorte, rango El Compás F→Ω, cooldowns de Q/F/E y retícula con tick de Sobrecuerda) y conecta las subclases `PunzoWeapon` y `BramadorWeapon`."*
