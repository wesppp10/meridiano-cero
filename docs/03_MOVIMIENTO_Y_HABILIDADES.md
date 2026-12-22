# 03 — Movimiento Cinético y Habilidades Horológicas

> **Objetivo de Game Feel:** Que incluso en una sala vacía sin enemigos ni armas, correr, deslizarse, engancharse y rebobinar en *Meridiano Cero* se sienta tan adictivo como *Titanfall 2* o *ULTRAKILL*, pero con una identidad mecánica **100% propia** basada en física de relojería (**tensión, péndulo, rebobinado y estasis**).

---

## 1. Métricas Base del Jugador (`MovementConfigSO`)

| Parámetro | Valor inicial | Justificación de diseño |
|---|---|---|
| Altura de cápsula (normal / slide) | `1.85 m` / `0.95 m` | Estándar FPS con excelente despeje bajo portales |
| Radio de cápsula | `0.40 m` | Estrecho para fluir entre pilares sin atascarse |
| Velocidad base (`baseMoveSpeed`) | `8.5 m/s` | Acto 0 (sin sprint/slide); ágil pero contenido |
| Velocidad objetivo (`sprintSpeed`) | `11.5 m/s` | Flujo cómodo en arenas medianas |
| Tope cinético suave (`softSpeedCap`) | `28.0 m/s` | Permite cadenas de *Coil-Hop* y *Pendulum Slingshot* |
| Aceleración en suelo / aire | `65 m/s²` / `18 m/s²` | Control nítido en suelo, strafe aéreo generoso |
| Fricción en suelo (normal / slide) | `10.0` / `0.45` | El *slide* casi no frena en plano y acelera cuesta abajo |
| Altura de salto (`jumpHeight`) | `2.4 m` | Calcula `vY = sqrt(2 * g * h)` |
| Gravedad (subida / caída) | `24 m/s²` / `32 m/s²` | Caída ligeramente más rápida = sensación *snappy* |
| **Coyote Time** | `0.14 s` | Permite saltar justo después de dejar un borde |
| **Jump Buffer** | `0.15 s` | Registra el salto pulsado justo antes de tocar suelo |
| **FOV base → sprint → pico cinético** | `85° → 94° → 108°` | Vuelve legible la velocidad sin marear |
| **Camera Roll en Wall-Skim** | `±11°` | Feedback corporal inmediato |
| **Hitstop en crits / burst** | `0.035 s – 0.055 s` | Impacto táctil usando `Time.unscaledDeltaTime` |

---

## 2. Tabla de Desbloqueo Progresivo (Curva de Poder)

Empiezas con lo mínimo en el Foso y cada estrato añade un verbo que **transforma** cómo lees el mapa:

| # | Verbo / Habilidad | Tecla | Acto de Desbloqueo | Qué cambia en el gameplay |
|---|---|---|---|---|
| 0 | **Caminar + Salto Base** | `WASD` / `Espacio` | Acto 0 (inicio) | Vulnerable, peso táctico; enseña cobertura y puntería básica |
| 1 | **Resorte de Impulso (*Coil-Slide* + *Coil-Hop*)** | `Ctrl` / `C` + `Espacio` | Acto 1 (Taller de 02) | Deslizar carga el resorte (`Tensión`); saltar al pico conserva **105–120%** del momento |
| 2 | **Paso de Escapamiento (*Wall-Skim* + *Double-Tick*)** | `Espacio` en muro de latón | Acto 1 (Jardines) | Correr lateralmente por placas de latón con gravedad reducida y salto doble que se resetea en muro |
| 3 | **Gancho de Péndulo (*Pendulum Tether*)** | `E` | Acto 1 (Recompensa Boss Vael) | Ancla angular a nodos de latón o escudos pesados; **conserva momento tangencial** para hacer *slingshot* |
| 4 | **Giro de Muelle (*Rewind Blink*)** | `Q` | Acto 2 (Núcleo de 05) | **FIRMA #1:** Rebobina 2.0 s tu posición y velocidad **conservando daño hecho y munición** |
| 5 | **Parada de Segundo (*Stasis Strike*)** | `F` | Acto 2 (Recompensa Áurea & Azogue) | **FIRMA #2:** Congela área de enemigos y balas 3.0 s; todo el daño se acumula y detona `×1.5` |
| 6 | **Eco de Disonancia (*Resonance Slam*)** | `Ctrl` en aire | Acto 3 (Archivo de Cuarzo) | **FIRMA #3:** Caída vertical brutal que eleva enemigos (*juggle slow-fall*) y da crítico armónico |
| 7 | **Polaridad de Manecilla (*Axis Zero*)** | `Shift` (en losas cobalto) | Acto 3 (Recompensa Memoria-04) | **FIRMA #4:** Invierte o rota el eje de gravedad local `90° / 180°` en pistas de cuarzo |

---

## 3. Diseño Detallado de las 4 Habilidades Firma (Nuevas)

### A. *Coil-Slide* + *Coil-Hop* (Resorte de Impulso)
- Al mantener `Ctrl` corriendo (`speed >= 6 m/s`), el jugador entra en deslizamiento bajo (`0.95 m`).
- Un **resorte interno** (`coilTension` de `0.0` a `1.0`) se carga en `0.75 s` (o el doble de rápido en pendientes descendentes!).
- **Ventana dulce:** Si pulsas `Espacio` cuando `coilTension >= 0.65`, el juego libera el resorte:
  - Impulso horizontal = `max(velocidadActual * 1.12, 16.5 m/s)` (siempre clamped a `softSpeedCap`).
  - Sonido de *clack-zumbido* de reloj de cuerda + destello ámbar en los bordes del visor.
- **Anti-frustración:** Mantener la inercia en el aire usando *air strafing* estilo Source/Quake, pero mucho más accesible.

### B. *Pendulum Tether* (Gancho de Péndulo Angular)
- A diferencia de los ganchos lineales que te tiran en línea recta y te matan la velocidad al llegar, el **Pendulum Tether** funciona con **restricción de cuerda elástica + conservación tangencial**:
  - Si te enganchas a un **Nodo de Péndulo** lateral/superior, entras en arco de péndulo: cuanto más perpendicular entres, más rápido oscilas.
  - Al soltar `E` o pulsar `Espacio` en la parte ascendente del arco, obtienes un impulso **Slingshot** (+`20%` velocidad vertical/frontal).
  - Si apuntas al **escudo de un Guardia (`Pendulum Bulwark`)** o a los **escudos de Vael**, el gancho actúa como extractor: arranca la placa y expone su punto débil.
- Cooldown: `2.5 s` (se reduce a `0.8 s` si ejecutas un *Slingshot* en rango `A–Ω`!).

### C. *Giro de Muelle* — `Rewind Blink` (Firma Temporal #1)
- Un **ring buffer** sin alocaciones GC registra cada `0.05 s` (40 muestras = `2.0 s`):
  - `position` (`Vector3`)
  - `velocity` (`Vector3`)
  - `rotation` (`Quaternion` — opcional/configurable para no marear)
- Un holograma sutil (**Eco de Cuarzo**) marca tu posición de hace `2.0 s` cuando hay peligro cerca (o se muestra el rastro al activar).
- Al pulsar `Q`:
  1. **Rebobinas** en `0.22 s` (animación ultra rápida con efecto visual de agujas girando atrás y FOV invertido `-10°` → `+8°`) hasta el nodo de hace `2.0 s`.
  2. **CONSERVAS:** la munición actual, la carga de `Tensión`, tu rango `El Compás` y **TODO el daño que ya infligiste a los enemigos**.
  3. **Giro defensivo:** cualquier proyectil enemigo que atraviese el radio de `2.5 m` de tu rastro temporal se **invierte** y vuela de vuelta contra el atacante!
  4. **Regla de velocidad:** sales del rebobinado con la velocidad de entrada **o** la guardada (la mayor de las dos), premiando usar *Rewind* de forma agresiva.
- Cooldown: `7.0 s` (reducido en `-0.8 s` por cada baja en el aire).

### D. *Parada de Segundo* — `Stasis Strike` (Firma Temporal #2)
- Lanzas un pulso/orbe de **Cuarzo-Freno** que crea una cúpula cobalto de `6.0 m` de radio durante `3.0 s`.
- Todo objeto `IStasisTarget` dentro (enemigos, granadas, rayos lentos, discos `Diapasón`!) queda **completamente detenido en el aire**.
- Durante esos `3.0 s`, cada impacto del jugador **NO baja la vida al instante**: pinta grietas brillantes ámbar-cobalto sobre el objetivo y acumula el daño en `pendingDamage`.
- Al terminar los `3.0 s` (o al detonarlo antes pulsando `F` de nuevo), se escucha un **estallido de cristal y campana**, `hitstop` de `0.045 s`, y todo el daño acumulado impacta a la vez multiplicado por **`1.5x`**.
- Además, si congelas el **proyectil de un enemigo**, puedes caminar hacia un lado y dejarlo suspendido para que impacte a otro enemigo cuando se descongele.
- Cooldown: `9.0 s`.

### E. *Eco de Disonancia* — `Resonance Slam` (Firma Cinética #3)
- En el aire (`altura > 2.2 m`), mantener `Ctrl` te dispara en picado a `-34 m/s`.
- Al impactar el suelo:
  - Radio de onda = `6.5 m` (escala hasta `10 m` si caíste desde `> 12 m`).
  - Lanza enemigos medianos/ligeros hacia arriba (`+11 m/s`) con gravedad reducida durante `1.8 s` (**juggling aéreo gratis** para usar `Bramador` o `Aguja-VII`!).
  - Otorga **Crit Armónico** (`+35%` daño dorado) al siguiente cargador.
  - Activa *Placas de Resonancia* en los puzles verticales de los Actos 3 y 4.

### F. *Polaridad de Manecilla* — `Axis Zero` (Firma Gravitatoria #4)
- En las **Lozas de Cuarzo (`Layer 14: GravityStrip`)** del Archivo y la Aguja del Cenit, pulsar `Shift` rota suavemente el vector `up` de Vesper (`0.35 s` de interpolación con amortiguación de horizonte para evitar cinetosis!).
- Permite pelear corriendo en paredes verticales o **boca abajo** bajo puentes flotantes mientras disparas a los puntos débiles inferiores de `Memoria-04` y `Cronócrata Solaris`.

---

## 4. Sinergias de Movimiento Recomendadas (Techo de Habilidad)

1. **Péndulo Fantasma:** Salta al vacío → dispara `Bramador` a la espalda de un *Bulwark* → `Q (Rewind Blink)` → reapareces en la cornisa alta con la baja confirmada.
2. **Almuerzo Congelado:** `Resonance Slam` (todos los enemigos flotan) → `F (Stasis Strike)` → lanza `Crisol Solar` + dispara con `Punzó` → detonación prismática `×1.5` sincronizada.
3. **Cohete de Vapor:** `Coil-Slide` cuesta abajo → `Espacio (Coil-Hop)` → gira hacia atrás → *Alt-Fire* de `Bramador` (*Descarga de Retroceso*) = impulso supersónico de `26+ m/s` instantáneo.
