# Reglas de diseño de niveles

Valen para todos los niveles, actuales y nuevos. Un nivel se compone de prefabs (`PlataformaManager`, `CuerdaManager`, `Vaso*`, `Pilar`, `Contenedor`, `EnemigoPerro*`) sobre una cuadrícula de 1 unidad, con `Main Camera` ortográfica en `(0,0,-10)` y tamaño 5.

## Suelo y cuerdas

- La fila del suelo (Y=-4) ocupa todo el ancho del `Tilemap` de ladrillos (ahora X de -9 a 9), sin huecos.
- El suelo cubre también los puntos de salto de lado a lado de `ScreenWrapper` (aproximadamente X = ±9,1). Compruébalo con un raycast en esas posiciones.
- El tramo superior de una cuerda nunca coincide con una plataforma que no tenga nada más encima en esa columna: la cuerda termina una unidad **por debajo**. Solo llega a la altura de una plataforma intermedia si otra cuerda continúa subiendo desde allí.

## Colocación

- Un solo objeto por casilla (vaso, contenedor, pilar, enemigo, tramo de cuerda o inicio del jugador). Comprueba que no haya posiciones repetidas.
- Ni vasos ni contenedores en casillas con cuerda.
- Vasos en la zona segura: X de -8 a 8 e Y de -4 a 3.
- Los contenedores no tapan el único camino ni encierran al jugador o a un enemigo.

## Pilares

Solo dos configuraciones válidas:

- Sin nada encima: romperlo solo elimina el pilar.
- Con una plataforma justo encima (1 unidad), que se destruye con él. Si también debe caer un contenedor, va **a la misma altura que la plataforma**, nunca flotando sobre un pilar sin plataforma (como en `Level3`).

## Cantidades

- Enemigos: de 0 a 6, mezclando `EnemigoPerro1` y `EnemigoPerro2`.
- Vasos: al menos 1, sin máximo, todos visibles y alcanzables.
- Pilares y contenedores: los que se quiera, siempre que el nivel se pueda completar aunque se rompa o no cualquier pilar.

## Registrar un nivel nuevo

- Añade el nombre en `escenasJugables` (componente `GameManager` de cada escena jugable y de `MenuPrincipal`). Mejor editando el YAML: abrir la escena en el Editor hace que `PlataformaManager` y `CuerdaManager` regeneren sus hijos y ensucien el diff.
- Añade la escena a Build Settings justo antes de `GameCompleted`.
