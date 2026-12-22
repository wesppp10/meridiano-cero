# 05 — Enemigos y Bosses Multifase: *Meridiano Cero*

> **Principio de Diseño:** Un enemigo nunca es una esponja de balas. Cada uno **plantea una pregunta táctica** que se responde con un arma o habilidad de movimiento, y **todo ataque peligroso** se telegrafa claramente con **silueta + color carmesí + firma de audio** (`0.45 s – 0.90 s` antes del impacto).

---

## 1. Los 10 Arquetipos Enemigos (Escalado por Acto)

| # | Enemigo | Acto Inicial | HP Base | Rol / Amenaza | Punto Débil & Counter Ideal |
|---|---|---|---|---|---|
| **1** | **Zángano de Cuerda** *(Winder Drone)* | Acto 0 | `40` | Dron farol aéreo; dispara cuentas carmesí lentas | Lente frontal (`×2`); ideal para recargar `El Compás` en el aire |
| **2** | **Autómata Peón** *(Pawn Automaton)* ![ref](../art/models_turnaround/enemy_automaton_pawn_sheet.jpg) | Acto 0 | `90` | Soldado de porcelana bípedo; ráfagas telegrafiadas de 3 disparos | Núcleo circular en pecho y válvula trasera (`×2.0`); fácil con `Punzó` o `Bramador` |
| **3** | **Guardia de Escudo** *(Pendulum Bulwark)* ![ref](../art/models_turnaround/enemy_pendulum_bulwark_sheet.jpg) | Acto 1 | `240` | Escudo torre frontal casi indestructible; embiste si te quedas quieto | Arrancar escudo con **`Pendulum Tether`**, flanquear con `Coil-Slide` o rebotar `Clavo Guía` al volante trasero |
| **4** | **Crisolero** *(Cinder Lobber)* | Acto 2 | `160` | Lanza morteros de mercurio fundido que dejan charcos en el suelo | Te obliga a usar `Wall-Skim` y aire; vulnerable durante recarga del tanque dorsal |
| **5** | **Sabueso de Resorte** *(Coil Hound)* ![ref](../art/models_turnaround/enemy_coil_hound_sheet.jpg) | Acto 2 | `150` | Cuadrúpedo ultrarrápido; carga un láser rojo `0.6 s` y embiste en línea recta | **`Stasis Strike`** lo congela en pleno salto o **`Rewind Blink`** te saca de su trazada y deja expuesto su costado |
| **6** | **Francotirador de Péndulo** *(Zenith Marksman)* | Acto 2 | `110` | Se posa en columnas altas; haz láser fino que pasa de ámbar a carmesí | Cerrar brecha con **`Pendulum Tether`** o rebotar disco `Diapasón` a su cobertura |
| **7** | **Tejedor de Prisma** *(Prismatic Weaver)* | Acto 3 | `200` | Enlace protector que cura/blinda a 2 aliados cercanos y parte rayos frontales | Romper su vínculo con **`Resonance Slam`**, **`Aguja-VII` link** o explosión `Crisol Solar` |
| **8** | **Eco Errático** *(Temporal Wraith)* | Acto 3 | `180` | Hace *blink* cada `2.5 s` dejando fantasmas púrpuras-carmesí | Muy letal si no lo fijas; **`Stasis Strike`** anula su bucle temporal y lo vuelve blanco fácil |
| **9** | **Coloso de Horno** *(Furnace Juggernaut)* | Acto 3 | `520` | Bípedo pesado con doble cañón de mercurio; blindaje frontal grueso | Esperar a que ventile tras ráfaga: dos chimeneas giratorias ámbar-carmesí en su espalda (`×2.5`) |
| **10** | **Serafín de Bronce** *(Brass Seraph)* ![ref](../art/models_turnaround/enemy_brass_seraph_sheet.jpg) | Acto 4 | `380` | Ángel mecánico alado; combina haces de prisma, escudos y 2 zánganos | Prueba definitiva de movimiento aéreo: enganchar sus alas con `Pendulum`, golpear el rombo del pecho en rango `Ω` |

---

## 2. Los 4 Jefes Principales (5 Encuentros Memorables)

---

### Jefe 1 — `EL CARCELERO DE ENGRANES` (*Gear-Warden Vael*)
- **Ubicación:** Contrapeso I (Patio circular inundado de los Jardines de Escapamiento).
- **Escala:** `12 m` de altura; coloso semianclado al eje central.
- **Arena:** Radio de `28 m` con agua somera (sin freno), rodeado por un anillo exterior continuo de **placas de latón `Wall-Skim`** y 4 pilares con nodos de gancho en altura.
- **Vida Total:** `2,400 HP` (Fase 1: `100% → 55%` | Fase 2: `55% → 0%`).
- **Telegraphs y Patrones:**
  - *Barrido de Péndulo:* Maza encadenada roja cruza el suelo (`windup 0.85 s` + campana grave) → saltar o hacer `Wall-Skim` alto.
  - *Onda de Escarcha de Latón:* Golpe vertical que expande un anillo de choque rasante → `Coil-Hop` sobre el anillo.
  - *Fase 2 (Coraza Giratoria):* Despliega 3 escudos de engranaje que orbitan su pecho. **Al activar los anclajes de las cadenas (`E`)** y tirar de ellos, arrancas un escudo dejando expuesto su **muelle solar gigante (`×2.5` crítico)**.
- **Recompensa:** **Gancho de Péndulo** (`Pendulum Tether`) + `+3 Piñones de Oro`.

---

### Jefe 2 — `LA FUNDIDORA DÚO: ÁUREA Y AZOGUE` (*Twin Crucibles*)
![Áurea y Azogue](../art/bosses/boss_02_aurea_azogue.jpg)
- **Ubicación:** Contrapeso II (Catedral volcánica de la Fundición de Mercurio).
- **Concepto:** Dos jefes simultáneos con **Barra de Resonancia Compartida**.
  - **Áurea** (Dorada, alada, rifle solar): Se reposiciona entre balcones altos disparando rayos dorados con haz de aviso `0.90 s`.
  - **Azogue** (Obsidiana y plata líquida, cuchillas dobles): Persigue agresivamente por pasarelas bajas y libera olas de mercurio carmesí.
- **Arena:** Vertical (`3 niveles` conectados por *jump-pads* ámbar y `Wall-Skim` lateral; suelo inferior inunda periódicamente de mercurio caliente).
- **Vida:** `1,800 HP` cada uno.
- **Giro Único (Resonancia):**
  - Si matas a uno mientras el otro sigue con vida, el sobreviviente entra en **`SOBRECUERDA FURIA`** durante `12 s` y resucita al caído con `40% HP` si no terminas el trabajo a tiempo.
  - **Truco maestro:** Usa **`Hilo de Huso` (`Aguja-VII`)** para enlazarlos a ambos o congela a Azogue con **`Stasis Strike`** mientras rematas a Áurea en el aire.
- **Recompensa:** **Parada de Segundo** (`Stasis Strike`) + **Crisol Solar** + `+3 Piñones de Oro`.

---

### Jefe 3 — `EL ARCHIVISTA DE ESPEJOS` (*Orrery Savant, Memoria-04*)
![Orrery Savant](../art/bosses/boss_03_orrery_savant.jpg)
- **Ubicación:** Contrapeso III (Planetario de gravedad cero en el Archivo de Cristal).
- **Aspecto:** Icosaedro monumental de cuarzo cobalto envuelto por anillos astrolábicos de latón y 6 espejos protectores flotantes.
- **Arena:** Islas flotantes en 3 alturas con **Lozas de Cuarzo (`GravityStrip`)** en la cara inferior de los puentes superiores.
- **Vida:** `3,000 HP` (2 Fases).
- **Giro Único:**
  - *Fase 1 — Bucle Temporal:* Cada `12 s`, Memoria-04 intenta **rebobinar su propia vida y posición** usando 3 *Nodos de Ancla* orbitales. Romper al menos 2 nodos (fácil con `Diapasón` rebotando) cancela el rebobinado y lo aturde `4 s`!
  - *Fase 2 — Cielo Invertido:* Los 6 espejos giran en diagonal y se protegen desde arriba; debes invertir tu gravedad en las **`Lozas de Cuarzo`** (`Shift`) para disparar **boca abajo** a su ojo central descubierto.
- **Recompensa:** **Polaridad de Manecilla** (`Axis Zero`) + Revelación de la verdad de Vesper + `+3 Piñones de Oro`.

---

### Jefe Final — `CRONÓCRATA SOLARIS` (*El Relojero Cero — Maestro Alcor*)
- **Ubicación:** Contrapeso IV (`La Aguja del Cenit`, sobre el mar de nubes doradas).
- **Escenario:** Un reloj de catedral gigantesco al aire libre frente al sol artificial agrietado. Dos enormes manecillas de alabastro giran lentamente sirviendo de suelo y pasarelas aéreas.
- **Vida Total:** `4,500 HP` (**3 Fases épicas**, sin puntos de relleno).

#### Fase 1 — *"El Duelo del Aprendiz"* (`100% → 65%`)
- Combate íntimo y veloz en la plataforma circular central.
- Alcor usa una versión especular de **tus propios movimientos**: hace `dash`, rebota en columnas, lanza abanicos de esquirlas de oro y te embiste con el mandoble de minutero (telegraph `0.65 s` en postura cruzada + tañido de campana).
- **Parry/Counter interactivo:** Usar `Stasis Strike` o `Rewind Blink` justo cuando cruza tu posición deja un *Eco de Alcor* aturdido `1.5 s`.

#### Fase 2 — *"La Fractura del Minutero"* (`65% → 30%`)
- Alcor se eleva y rompe el borde de la arena; ahora debes saltar y hacer **`Wall-Skim`** y **`Pendulum Tether`** entre las **manecillas giratorias** en movimiento.
- Dispara haces solares que barren el reloj completo (esquivable invirtiendo gravedad a la cara inferior de una manecilla o saltando en arco).
- Invoca **Ecos de los 3 Jefes anteriores** (1 barrido de péndulo fantasma de Vael, 1 haz de Áurea, 1 pulso de estasis de Memoria-04) — el examen definitivo de todo lo aprendido en la campaña.

#### Fase 3 — *"00:00:00 — Amanecer"* (`30% → 0%`)
- El **Gran Péndulo** atraviesa directamente el centro de la arena marcando el ritmo musical a **138 BPM**.
- Gravedad global reducida (`70%`), viento dorado ascendente.
- Tu medidor `Ω - MERIDIANO` se recarga el doble de rápido; Alcor te suplica que te detengas mientras desata tormentas radiales hermosas y legibles (*bullet-hell aéreo 3D*).
- Al bajar su vida a `0%`, no explota: cae de rodillas ante el pedestal del **Sello del Cenit** y empieza la escena interactiva de los **2 Finales**.

---

## 3. Checklist de Fair Play para Todos los Bosses
- [ ] Ningún ataque *hitscan* instantáneo sin al menos `0.65 s` de haz visible o carga sonora previa.
- [ ] La arena siempre ofrece al menos **2 salidas circulares** y una ruta vertical de escape.
- [ ] En cada transición de fase, el jefe **no es invulnerable más de `3.5 s`** y suelta `Esquirlas de Ámbar` para recompensar el ritmo agresivo.
- [ ] Checkpoint instantáneo (`< 0.5 s` de reinicio) justo a la puerta de cada jefe.
