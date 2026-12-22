# 06 — Diseño de Niveles y Arquitectura de los 5 Biomas

> **Principio Espacial:** Cada bioma de *Meridiano Cero* se siente como una **máquina colosal viva** construida hacia arriba. Siempre ves la **Aguja del Cenit** y el sol fracturado encima de ti como faro visual natural (*leading line* vertical), y siempre ves tu destino de la siguiente sala antes de entrar.

---

## 1. Métricas Arquitectónicas para Level Design (`1u = 1m`)

Estas métricas garantizan que cada salto, `Wall-Skim` y `Coil-Slide` funcione con precisión en graybox **y** en el arte final:

| Elemento | Dimensión mínima / estándar | Nota técnica |
|---|---|---|
| Pasillo estándar / puerta | `4 m` ancho × `4.5 m` alto | Espacio cómodo para no chocar cámara al entrar rápido |
| Brecha de salto base (Acto 0) | `≤ 5.5 m` horizontal, `≤ 2.1 m` alto | Alcanzable sin `Coil-Hop` |
| Brecha con `Coil-Hop` (Acto 1+) | `8 m – 13 m` horizontal | Enseña a encadenar slide → salto |
| Placa de `Wall-Skim` (latón) | `6 m – 14 m` largo × `4 m` alto | Separación máxima entre muros paralelos: `9 m – 12 m` |
| Radio de alcance de `PendulumNode` | `26 m` | Destacar visualmente desde `35 m` con halo ámbar/latón |
| Rampa de `Coil-Slide` | `18° – 28°` de inclinación | Permite alcanzar `softSpeedCap` (`28 m/s`) en `~1.5 s` |
| Arena estándar de combate | `28 m × 36 m` (mínimo 2 alturas) | Siempre navegación **circular**, cero callejones sin salida |
| Cobertura baja / media / alta | `1.1 m` / `1.6 m` / `3.2 m` | Alta siempre escalable o rodeable con `Wall-Skim` |

---

## 2. Los 5 Biomas (Progresión Vertical Completa)

### Bioma 0 — **El Foso de Lastre** (`Prólogo`, ~20 min)
- **Paleta:** Pizarra obsidiana húmeda, hierro oxidado, rayos estrechos de luz ámbar cenital, neblina fría azul-gris.
- **Emoción:** Despertar claustrofóbico, misterio, fragilidad inicial.
- **Verbos:** Caminar, saltar, disparar `Punzó-I`, apuntar a puntos débiles.
- **Hit visual clave:** El engranaje maestro detenido de `40 m` cubriendo el techo + una gota de lluvia congelada frente al visor.
- **Secuencia:** Sala de despertar → pasillo inundado → primer encuentro (2 Zánganos + 1 Peón) → Cinta #01 → compuerta al sol cegador (*Title Drop: MERIDIANO CERO*).

### Bioma 1 — **Los Jardines de Escapamiento** (`Acto 1`, ~75 min)
- **Paleta:** Alabastro marfil luminoso, cobre verdín con agua turquesa, árboles minerales blancos, péndulos de latón brillante, cielo dorado.
- **Emoción:** Libertad repentina, asombro vertical, primera risa de velocidad.
- **Verbos:** *Coil-Slide*, *Coil-Hop*, *Wall-Skim*, `Bramador` (`Descarga de Retroceso`).
- **Hit visual clave:** Acueducto exterior sobre el mar de nubes donde corres por muros curvos de latón mientras enormes contrapesos oscilan a tu lado.
- **Cierre:** Patio inundado circular → **Boss 1: El Carcelero de Engranes (Vael)** → desbloqueo de `Pendulum Tether`.

### Bioma 2 — **La Fundición de Mercurio** (`Acto 2`, ~90 min)
- **Paleta:** Basalto volcánico negro, acero bruñido, ríos incandescentes de plata líquida (mercurio brillante), fogonazos ámbar y vapor blanco.
- **Emoción:** Tensión industrial, verticalidad extrema, calor y urgencia.
- **Verbos:** `Pendulum Tether` angular sobre abismos, `Giro de Muelle` (`Rewind Blink`), `Aguja-VII`.
- **Hit visual clave:** Ascenso por una chimenea vertical de `80 m` donde pistones gigantes suben/bajan y usas ganchos + `Rewind Blink` si fallas un salto.
- **Cierre:** Catedral del Crisol → **Boss 2: Áurea y Azogue** → desbloqueo de `Stasis Strike` y `Crisol Solar`.

### Bioma 3 — **El Archivo de Cristal y Cuarzo** (`Acto 3`, ~90 min)
- **Paleta:** Crepúsculo índigo profundo, estanterías flotantes de mármol alabastro, prismas de cuarzo cobalto translúcidos, constelaciones doradas en la bóveda.
- **Emoción:** Asombro cósmico, desorientación lúdica (puzles de gravedad), peso dramático de la verdad.
- **Verbos:** `Diapasón`, `Resonance Slam` (`Eco de Disonancia`), introducción suave a `Axis Zero` (gravedad en lozas de cuarzo).
- **Hit visual clave:** Biblioteca planetaria donde los libros y columnas cuelgan boca abajo y tus balas se reflejan en prismas colosales.
- **Cierre:** Planetario orbital → **Boss 3: Memoria-04** → giro narrativo + `Axis Zero` completo.

### Bioma 4 — **La Aguja del Cenit** (`Acto 4 / Final`, ~45 min)
- **Paleta:** Estratosfera diurna casi blanca, mármol oro-marfil, el **Sol Artificial Fracturado** ámbar gigante ocupando un tercio del cielo, nubes infinitas debajo.
- **Emoción:** Épica emocional, culminación de dominio, silencio trascendente tras la tormenta.
- **Verbos:** **TODOS** los verbos encadenados sin restricciones (`Coil-Hop` + `Wall-Skim` + `Pendulum` + `Rewind` + `Stasis` + `Slam` + `Axis Zero` + `Corazón Ω`).
- **Hit visual clave:** Una carrera de aproximación por las tres líneas de luz que convergen desde los Contrapesos que reparaste, culminando en el **reloj de catedral de 60 m**.
- **Cierre:** **Boss Final: Cronócrata Solaris** → Decisión interactiva de los **2 Finales**.

---

## 3. Regla de Ritmo de Encuentros (*Pacing Curve*)

En cada bioma, repetir un ciclo sano de **~10–14 minutos**:
1. **Respiro / Exploración cinética (2 min):** Parkour placentero, vista panorámica, Cinta de Bronce o Piñón oculto.
2. **Arena Escalada 1 (3 min):** Enemigos básicos + 1 nuevo arquetipo introducido en entorno controlado.
3. **Banco de Relojero / Seguridad (1 min):** Mejoras de armas, breve diálogo de Lira/Alcor.
4. **Arena Clímax vertical (4 min):** Combate intenso con rutas circulares y trampas/jump-pads del bioma.
5. **Conector de velocidad (1.5 min):** Rampa larga de `Coil-Slide` + secuencia de `Pendulum` (*reward lap* para sentir lo rápido que eres).

---

## 4. Secretos Que Premian la Curiosidad (No Solo "Detrás de una Caja")
- **Bóvedas de Piñón:** Colocadas siempre *arriba* o *detrás* de una ruta obvia de `Wall-Skim`. Si la ves desde el suelo y te preguntas *"¿podré llegar hasta allá con Bramador + Pendulum?"*, **la respuesta debe ser SÍ.**
- **Pruebas de Péndulo (Time-Trial):** Cada bioma desbloquea una versión opcional cronometrada al terminar la campaña para pelear por medallas `Ω`.
