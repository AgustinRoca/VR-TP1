# VR-TP1: Vuelo por aros

Primer trabajo práctico de Realidad Virtual (ITBA, segundo cuatrimestre de 2021), grupo 4: Agustín Roca
([@AgustinRoca](https://github.com/AgustinRoca)), Tatiana Goldstein y Benjamin Lin.

Una experiencia de velocidad en realidad virtual para Google Cardboard: la cámara avanza a 1 m/s en la dirección en la
que se mira y hay que pasar por los diez aros del mundo. Cada aro suma un punto la primera vez que se atraviesa y pasa
de rojo a azul; un marcador queda siempre delante de la cámara. El diseño está en
[TP1 Speed VR Design.pdf](TP1%20Speed%20VR%20Design.pdf).

## Requisitos

- Unity 2020.3.15f2 (`Unity Project/ProjectSettings/ProjectVersion.txt`), con el módulo Android Build Support para
  instalar en un teléfono.
- [Cardboard XR Plugin](https://github.com/googlevr/cardboard-xr-plugin) v1.7.0. Unity lo descarga solo desde GitHub
  (está declarado en `Unity Project/Packages/manifest.json`), así que hace falta `git` en el `PATH`.

## Abrir y ejecutar

1. En Unity Hub, "Open" y elegir la carpeta `Unity Project/`.
2. Abrir la escena `Assets/Scenes/SampleScene.unity` (la única de la build) y darle Play.
   En el editor se puede mirar alrededor manteniendo apretado Control izquierdo y moviendo el mouse.
3. Para el teléfono: File > Build Settings > Android > Build And Run, y usar el visor Cardboard.

## Estructura

- `Unity Project/Assets/Scripts/`: `RigidbodyController` (avance en la dirección de la mirada), `CameraController`
  (cámara que sigue al jugador y control con mouse en el editor) y `TextController` (detección de aros y puntaje).
- `Unity Project/Assets/Prefabs/Ring.prefab`, `Colors/`: el aro y sus materiales.
- `Unity Project/Assets/XR/`, `Assets/Plugins/Android/`: configuración de XR Plug-in Management y de la build Android.
- `TP1 Speed VR Design.pdf`: documento de diseño entregado.
- `.github/`: CI que compila los scripts contra las DLL de UnityEngine 2020.3.15f2 de la imagen del editor de
  [GameCI](https://game.ci), sin abrir Unity (no hace falta licencia). No prueba el juego.

## Estado

Trabajo práctico terminado; no se mantiene.

## Licencia

El código está bajo la [licencia MIT](LICENSE).
