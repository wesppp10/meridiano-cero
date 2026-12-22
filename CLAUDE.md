# CLAUDE.md — Guía de Ingeniería para Meridiano Cero (Unity 6)

Este documento está diseñado para que **Claude** (o cualquier agente/programador) continúe la implementación de **Meridiano Cero** sin perder coherencia arquitectónica, de diseño ni de *game feel*.

## 1. Contexto del Proyecto

- **Título:** Meridiano Cero (`Zero Meridian`)
- **Género:** First-Person Movement Shooter (FPS cinético + manipulación temporal/horológica)
- **Motor objetivo:** **Unity 6** (6000.x LTS) con **URP** (Universal Render Pipeline), **New Input System** (`com.unity.inputsystem`) y **Cinemachine 3** (o cámara FPS propia `PlayerLookCamera` para máximo control de latencia).
- **Idioma del diseño/lore:** Español.
- **Idioma del código C#:** Inglés para tipos, métodos, campos y namespaces (`MeridianoCero.*`); comentarios XML breves pueden ir en español o inglés (mantener consistencia en cada archivo).

## 2. Reglas de Arquitectura (Obligatorias)

1. **Namespaces:**
   - `MeridianoCero.Core` — interfaces, bus de eventos, progresión, `CadenceSystem`.
   - `MeridianoCero.Data` — `ScriptableObject` definitions (nunca hardcodear balance en `MonoBehaviour`!).
   - `MeridianoCero.Player` — movimiento, cámara, grapple, habilidades temporales.
   - `MeridianoCero.Weapons` — lógica de disparo, alt-fire, combos entre armas, active reload.
   - `MeridianoCero.Enemies` — IA, telegraphs, weak spots, máquinas de estado y `BossBase`.
   - `MeridianoCero.Editor` — herramientas de editor bajo `#if UNITY_EDITOR`.
2. **Desacoplamiento:** Usar `GameEvents` (eventos estáticos tipados C#) y las interfaces `IDamageable`, `IStasisTarget`, `IRewindable`. No usar `FindObjectOfType` en `Update`.
3. **Unity 6 APIs:**
   - Evitar APIs obsoletas (`FindObjectOfType` → `FindFirstObjectByType`, `Rigidbody.velocity` → `Rigidbody.linearVelocity` si se usa Rigidbody).
   - El controlador del jugador usa **`CharacterController` + física cinemática propia en `PlayerMotor.cs`** (más determinista y predecible para wall-run, coil-slide y rewind que `Rigidbody` puro).
4. **Game Feel no negociable:**
   - **Coyote Time:** `0.14 s`
   - **Jump Buffer:** `0.15 s`
   - **Preservación de momento aéreo:** Nunca clappear la velocidad horizontal a `baseMoveSpeed` al saltar o caer si el jugador trae exceso de velocidad (`Coil-Hop` / `Pendulum Tether` / `Bramador recoil`).
   - **Hitstop / Freeze-frame:** `0.03 s – 0.06 s` en crits de `Sobrecuerda`, parries/stasis burst y muertes de élite (usar `Time.unscaledDeltaTime`).
   - **Input buffering** también en recarga activa (`Sobrecuerda`) y `RewindBlink`.
5. **Rewind Determinista:** `RewindBlink` almacena snapshots en un *ring buffer* de tamaño fijo (`duration / sampleInterval`, cero alocaciones GC en `FixedUpdate`). Al rebobinar, **NO** restaura munición ni revierte el daño infligido al enemigo — solo posición, velocidad y proyectiles que crucen el eco.
6. **Stasis Stack:** `StasisStrike` congela cualquier objeto `IStasisTarget` (enemigos + proyectiles). El daño recibido durante estasis se acumula en un buffer y se aplica de golpe con multiplicador `1.5f` al terminar la estasis.

## 3. Documentos de Referencia (Leer antes de implementar cada sistema)

- `docs/01_GDD_MASTER.md` — Visión, estética, "El Compás", HUD diegético.
- `docs/02_GUION_Y_LORE.md` — Historia, progresión narrativa y diálogos.
- `docs/03_MOVIMIENTO_Y_HABILIDADES.md` — Parámetros exactos de cada verbo de movimiento y habilidad.
- `docs/04_ARMAS_Y_PROGRESION.md` — Daños, cadencias, alt-fires y sinergias entre armas.
- `docs/05_ENEMIGOS_Y_BOSSES.md` — Comportamientos, telegraphs y fases de jefes.
- `docs/06_DISENO_DE_NIVELES.md` — Métricas espaciales (`jumpHeight`, `wallRunGap`, tamaños de arena).
- `docs/08_GUIA_UNITY_SETUP.md` — Layers, Physics Matrix, Input Actions, prefabs.

## 4. Backlog Técnico Priorizado para Claude (Sprints)

### Sprint 1 — Feel de Movimiento Base (Vertical Slice)
- [ ] Revisar/completar `PlayerMotor.cs` + `PlayerLookCamera.cs` y conectar `PlayerInput` (New Input System `.inputactions`).
- [ ] Implementar **Coil-Slide** en pendientes (aceleración por ángulo de superficie) y **Coil-Hop** (preservación de momento).
- [ ] Implementar **Wall-Skim** (detección lateral por `SphereCast`, rotación suave de roll de cámara `±11°`, salto de muro con impulso normal + forward).
- [ ] Añadir HUD mínimo temporal (velocidad en m/s, barra de `Tensión`, indicador `El Compás` F→Ω, retícula con ventana de `Sobrecuerda`).

### Sprint 2 — Armas Iniciales y Combate Base
- [ ] Subclases concretas de `WeaponBase`: `PunzoWeapon` (clavo guía + ricochet crítico garantizado) y `BramadorWeapon` (escopeta de vapor + *Descarga de Retroceso* que impulsa al jugador en el aire).
- [ ] Implementar `HitboxWeakSpot` (multiplicador crítico `×2.0`, chispas ámbar y sonido de campana aguda).
- [ ] Pool de proyectiles / trazadores (`ObjectPool<T>` nativo de Unity) — cero `Instantiate`/`Destroy` en ráfagas rápidas.
- [ ] Implementar `PawnAutomatonAI` (patrulla, telegraph láser/sonoro de `0.45 s`, ráfaga lenta, weak-spot en pecho y espalda).

### Sprint 3 — Poderes Horológicos Firma
- [ ] Conectar `PendulumTether` con detección visual de nodos ancla (UI diegética en pantalla) y `LineRenderer` de cuerda de latón/cobalto.
- [ ] Completar `RewindBlink` con prefab visual de **Eco de Cuarzo** (silueta fantasma) y rebobinado de proyectiles enemigos cercanos al eco.
- [ ] Completar `StasisStrike` con esfera visual shader URP (`Fresnel` azul cobalto + reloj radial) y explosión diferida `×1.5`.
- [ ] Completar `ResonanceSlam` (impacto al suelo con onda de choque radial + lanzamiento vertical `slow-fall` para juggling).

### Sprint 4 — Arsenal Restante + Boss 1
- [ ] Implementar `AgujaWeapon` (beam de enlace entre 2 enemigos, daño compartido `120%`), `DiapasonWeapon` (disc reboteador + recall magnético que recarga al volver) y `CrisolWeapon` (orbe de mercurio disparable con otras armas para refracción de 6 rayos).
- [ ] Implementar `BulwarkAI` (escudo desmontable con `PendulumTether`), `CoilHoundAI` y `BrassSeraphAI`.
- [ ] Implementar `BossVaelController` heredando de `BossBase` (2 fases, anillos de wall-run, maza péndulo con telegraphs de `0.85 s`, escudos arrancables).

### Sprint 5 — Progresión, Campaña y Pulido
- [ ] `UpgradeStationUI` (gasto de `Piñones de Oro` en 3 tiers por arma).
- [ ] `AudioLogTrigger` para las 8 `Cintas de Bronce` y subtítulos cortos de `Lira` (sin frenar el movimiento del jugador).
- [ ] `SaveSystem` JSON en `Application.persistentDataPath` (checkpoint por sala, desbloqueos, récords de tiempo).
- [ ] `AxisZeroGravityZone` (`Polaridad de Manecilla`) para Acto 3–4 y bosses `AureaAzogue`, `Memoria04` y `ChronocratSolaris`.

## 5. Capas de Física Esperadas (Unity Tags & Layers)

- Layer `6`: `Player`
- Layer `7`: `Environment` (geometría sólida general)
- Layer `8`: `WallRunSurface` (placas de latón cepillado)
- Layer `9`: `PendulumNode` (anillos/nodos de gancho)
- Layer `10`: `Enemy`
- Layer `11`: `EnemyWeakSpot`
- Layer `12`: `ProjectilePlayer`
- Layer `13`: `ProjectileEnemy`
- Layer `14`: `GravityStrip` (lozas de cuarzo para Axis Zero)

## 6. Convenciones de Assets 3D y Nomenclatura

- `SM_<Nombre>` — Static Mesh (`SM_WallRunPanel_4x6`)
- `SK_<Nombre>` — Skeletal / Rigged Mesh (`SK_Enemy_PawnAutomaton`)
- `M_<Nombre>` — Material URP (`M_Brass_Hammered`)
- `T_<Nombre>_<Albedo|Normal|Mask>` — Texturas PBR (`Mask`: R=Metallic, G=AO, B=Detail, A=Smoothness)
- `SO_<Tipo>_<Nombre>` — ScriptableObject instance (`SO_Weapon_PunzoI`)
- Escala estricta: `1 unidad Unity = 1 metro`, eje forward `+Z`, pivote en la base para personajes y props de suelo, en la empuñadura para armas FPS.
