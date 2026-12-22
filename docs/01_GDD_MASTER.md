# 01 — Game Design Document (GDD) Maestro: *Meridiano Cero*

## 1. Ficha Ejecutiva

| Campo | Valor |
|---|---|
| **Título** | **Meridiano Cero** (*Zero Meridian*) |
| **Género** | First-Person Movement Shooter (FPS cinético con manipulación temporal) |
| **Plataforma principal** | PC (Steam / Itch.io), teclado+ratón prioritario, soporte mando via New Input System |
| **Duración objetivo** | Campaña lineal con inicio y final cerrados: **6–8 horas** (alta rejugabilidad por rangos `Ω` y Time-Trial) |
| **Motor** | **Unity 6 (URP)** |
| **Referentes clave** | *Titanfall 2* (momento y wall-run), *ULTRAKILL* (expresividad de combos y curación agresiva), *Control* (verticalidad y poderes físicos), *Dishonored 2* (arquitectura relojera), *Returnal* (legibilidad de telegraphs y bosses) |

---

## 2. ¿Por qué Primera Persona (FPS)?

1. **Inmersión cinética:** En primera persona, el *wall-run*, el *slingshot* de péndulo, el rebobinado hacia atrás de **Giro de Muelle** y el aumento dinámico de FOV (`85° → 108°`) producen una sensación visceral inigualable en tercera persona.
2. **Viabilidad para equipo indie + Claude:** Evita el enorme coste de animación corporal completa (*locomotion blend trees*, IK de pies en escaleras/muros, *root motion* con gravedad invertida). Solo requiere **viewmodels con resortes procedurales** (sway, recoil, tilt, inspección) + enemigos con siluetas muy legibles.
3. **Identidad de Vesper intacta:** El traje completo de Vesper (`vesper_protagonist_sheet.jpg`) se luce en menú principal (diorama 3D), secuencias de ascensor/reflejos de mercurio, modo foto y arte promocional.

---

## 3. Los Cuatro Pilares de Diseño

1. **Velocidad es Supervivencia (Cinética primero):**
   Quedarse quieto detrás de una pared es la peor decisión posible. La movilidad siempre recompensa al jugador con daño, energía temporal y reparación.
2. **Mecánicas que Hablan Entre Sí (Sistemas entrelazados):**
   Inspirado en lo que hace legendarios a *Titanfall 2* y *ULTRAKILL*, ninguna habilidad es un botón aislado:
   - *Clavo Guía* de `Punzó-I` + *Orbe de Mercurio* de `Crisol Solar` = refracción prismática automática.
   - *Parada de Segundo* + *Ráfaga de Bramador* = bomba retardada `×1.5`.
   - *Giro de Muelle* en pleno salto al vacío + *Disparo a la espalda de un Guardia* = ataque fantasma con retorno seguro.
3. **Escalado Dramático ("De nada a dios del tiempo"):**
   El Prólogo te despierta casi indefenso con un destornillador-remachadora lento (`Punzó-I`) y sin dash ni wall-run. En el Acto 4 corres boca abajo por manecillas de catedral gigantes volando alrededor de un sol artificial.
4. **Legibilidad Implacable (Visual clarity > ruido):**
   En un shooter rápido, el jugador jamás debe preguntarse *"¿qué me mató?"* ni *"¿por dónde subo?"*. Cada superficie interactiva tiene un color, brillo y material único.

---

## 4. Dirección de Arte: *Solar Brasspunk / Brutalismo Celestial*

Evitamos los clichés saturados (ciudades cyberpunk moradas, pasillos militares grises, infierno rojo plano). *Meridiano Cero* mezcla **arquitectura monumental limpia de porcelana/alabastro**, **maquinaria de latón martillado**, **cielo dorado diurno** y **contrastes quirúrgicos**.

### Paleta de Colores Funcional (Semiótica de Gameplay)

| Material / Color | Hex Referencia | Uso estricto en gameplay |
|---|---|---|
| **Alabastro Marfil** | `#EAE4D7` | Suelos transitables, armadura de porcelana, arquitectura monumental |
| **Pizarra Obsidiana** | `#1F242B` | Estructuras no escalables, fondos profundos, contraste negativo |
| **Latón Martillado** | `#C69749` | **Superficies `Wall-Skim`**, anclajes de gancho, rampas cinéticas |
| **Cobre Verdín** | `#4E8A7F` | Acueductos, zonas de descanso, vegetación mineral, tuberías |
| **Ámbar Solar** | `#FFAE2B` | Energía de avance temporal, `Tensión`, *Sobrecuerda*, jump-pads |
| **Cuarzo Cobalto** | `#3B8DFF` | Poderes de manipulación temporal (`Giro`, `Estasis`, `Eje Cero`) |
| **Mercurio Carmesí** | `#FF2E43` | **EXCLUSIVO** de enemigos, puntos débiles, láseres y peligro |

> **Regla de oro:** Si brilla **carmesí**, mátalo o esquívalo. Si brilla **ámbar/latón**, úsalo para acelerar. Si brilla **cobalto**, altera el tiempo o la gravedad.

---

## 5. Core Loop de Combate y el Sistema **"EL COMPÁS"**

```text
[EXPLORACIÓN VERTICAL]
   Correr / Coil-Slide / Wall-Skim / Leer Cintas de Bronce
          │
          ▼
[ARENA DE COMBATE]
   Observar siluetas desde punto elevado → Elegir ruta circular
   Alternar armas + usar Poderes Horológicos (Rewind / Stasis / Slam)
          │
          ▼
[EL COMPÁS — Medidor de Ritmo: F → C → B → A → S → Ω]
   • Acciones rápidas, aéreas y sin repetir la misma arma suben el rango.
   • Acertar la recarga o salto en el "Tic Dorado" activa SOBRECUERDA:
       + Recarga instantánea
       + +25% velocidad de proyectil y daño durante 3 s
       + +15% impulso de movimiento
       + Suelta Fragmentos de Reparación (no hay regen pasiva escondido!)
          │
          ▼
[RECOMPENSA Y PROGRESIÓN]
   Recoger Piñones de Oro (mejoras de armas) + Avanzar al siguiente Contrapeso
```

### Curación Agresiva ("Reparación por Tensión")
- Vesper **no regenera vida automáticamente** detrás de muros.
- Matar enemigos **en el aire**, golpear **puntos débiles**, activar **Sobrecuerda** o reventar una **Parada de Segundo** hace que los enemigos liberen **Esquirlas de Ámbar** que vuelan hacia ti dentro de un radio de `10 m` (más amplio cuanto más alto sea tu rango de *El Compás*).

---

## 6. Experiencia de Audio Reactivo ("La Sinfonía del Reloj")

- **Base sonora:** Orquesta de cuerdas tensas + percusión mecánica real (tictacs, escape de áncora, carrillones, campanas de catedral, pistones de vapor) + sintetizadores analógicos sutiles.
- **Audio adaptativo por rango `El Compás`:**
  - `F–C`: Pulso de reloj suave y ambiente ventoso.
  - `B–A`: Entran cuerdas staccato y tambores de latón sincronizados a **124 BPM**.
  - `S–Ω (MERIDIANO)`: Coro celestial agudo + repique de campanas armónicas. El tictac de fondo se vuelve el metrónomo subliminal para encadenar *Sobrecuerda*!
- **Diegesis de telegraphs:** Cada ataque enemigo tiene una firma sonora **distinta** previa al impacto (`0.45 s – 0.90 s`), permitiendo esquivar incluso a espaldas del atacante.

---

## 7. HUD Diegético y Minimalista

No queremos una pantalla saturada de cajas de texto ni barras gigantes:
- **Retícula central dinámica:** Dos arcos curvos de latón finos alrededor del punto de mira:
  - Arco izquierdo: **Tensión de Resorte / Carga de Habilidad**.
  - Arco derecho: **Munición actual** + una pequeña **marca dorada móvil** para el *tic* de **Sobrecuerda** al recargar.
- **Guantelete de Escape (en mano izquierda visible en pantalla):**
  - El cristal de **cuarzo cobalto** brilla sólido cuando `Giro de Muelle` está listo; se oscurece y gira hacia atrás durante el cooldown.
  - Los tubos laterales ámbar se llenan visualmente con la velocidad actual y energía `Ω`.
- **Reloj de bolsillo diegético (esquina superior sutil):** Solo aparece en transiciones de acto y bosses mostrando el contador narrativo (`23:59:59 → 00:00:00`).
- **Indicador de `El Compás` (esquina derecha):** Una única letra romana caligrafiada (`F`, `C`, `B`, `A`, `S`, `Ω`) rodeada por un aro que se vacía progresivamente si dejas de moverte o atacar.

---

## 8. Controles Por Defecto (Teclado + Ratón / Gamepad)

| Acción | Teclado + Ratón | Gamepad |
|---|---|---|
| Moverse | `W A S D` | Stick Izquierdo |
| Mirar | Ratón | Stick Derecho |
| Saltar / Wall-Jump / Coil-Hop | `Espacio` | `A / Cross` |
| Agacharse / Coil-Slide / Slam (en aire) | `Ctrl` o `C` | `B / Circle` |
| Disparo Primario | `Click Izq.` | `RT / R2` |
| Disparo Alternativo (Crono-Modo) | `Click Der.` | `LT / L2` |
| Recargar / *Sobrecuerda* (pulso en tic) | `R` | `X / Square` |
| Gancho de Péndulo (`Pendulum Tether`) | `E` o `Botón Lat. Ratón 1` | `LB / L1` |
| Giro de Muelle (`Rewind Blink`) | `Q` | `RB / R1` |
| Parada de Segundo (`Stasis Strike`) | `F` | `Y / Triangle` |
| Polaridad de Manecilla (`Axis Zero` — Acto 3+) | `Shift` (toggle en losa) | `R3` |
| Cambiar arma / Rueda de armas | `1–5` / `Rueda` | `D-Pad / Hold Y` |
| Sobrecarga Horológica (`Ω`, Acto 4) | `V` | `L3 + R3` |

---

## 9. Métricas de Éxito del Vertical Slice (Antes de Escalar)

Antes de construir los Actos 2–4 o modelar los 20 props restantes, el **Vertical Slice** (`Foso → primer jardín + arena con 3 tipos enemigos`) debe cumplir:
- [ ] **120 FPS estables** en PC gama media con URP y blockout.
- [ ] Encadenar `Sprint → Coil-Slide → Coil-Hop → Wall-Skim → Wall-Jump` se siente increíble *incluso sin enemigos ni armas*.
- [ ] Un jugador nuevo entiende qué superficies son escalables y qué es peligro en **< 5 segundos** sin leer un tutorial largo.
- [ ] Matar 5 enemigos seguidos usando *Sobrecuerda* + `Bramador` produce satisfacción inmediata (audio, FOV, hitstop, partículas).
