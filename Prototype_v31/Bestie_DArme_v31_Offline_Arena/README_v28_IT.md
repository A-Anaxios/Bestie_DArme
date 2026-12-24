# Bestie D'Arme v28 — Feedback di combattimento

Evoluzione di `Prototype_v27` (Unity 2022.3.62f1). La v27 resta invariata in `Prototype_v27/`.

## Novita'
- Barra della vita sopra Orso (verde) e ogni bot (rossa), aggiornata in tempo reale quando si subisce danno.
- Flash rosso breve (0,12 s) sul corpo quando un personaggio viene colpito.
- Nessun collider sulle barre: non interferiscono con attacchi, abilita' e fisica.

## File modificati rispetto alla v27
- `Assets/Scripts/BestieActor.cs` — sostituito (richiama il feedback al danno; rimosso `SetBody`, non piu' usato).
- `Assets/Scripts/BestieV27Factory.cs` — sostituito (aggiunge il componente v28 a Orso e ai bot).
- `Assets/Scripts/BestieV28CombatFeedback.cs` — nuovo.

Invariati: scena generata, controller, IA dei bot, HUD, camera, package, ProjectSettings e script di build Android.

## Revisione tecnica dell'integrazione
Il commit iniziale del ramo contiene i tre file della patch cosi' come ricevuti. Un commit successivo corregge
`BestieV28CombatFeedback.cs`:

1. **Riempimento della barra:** nella patch `fill.localScale` veniva reimpostata a ogni frame a `(hp, 1, 1)`,
   cancellando altezza e spessore e trasformando il riempimento in un cubo alto 1 unita'. Ora cambia solo la larghezza.
2. **Camera:** la camera di gioco non ha il tag `MainCamera`, quindi `Camera.main` e' null e la barra non si orientava.
   Ora si usa la prima camera trovata e la barra segue la rotazione della camera.
3. **Visibilita' in landscape:** con camera ortografica di size 12.5 le misure originali davano una barra di circa 5 px
   (riempimento circa 3 px a 1080p, circa 2 px a 720p). Ora la barra e' larga 1,6 e alta 0,24 unita'
   (circa 10 px a 1080p, 7 px a 720p) e il riempimento ha emissione per restare leggibile con qualsiasi luce.
4. **Morte:** la barra non restava ferma all'ultimo valore: viene nascosta quando la vita arriva a zero.
5. **Prestazioni Android:** `WaitForSeconds` riusato (nessuna allocazione per colpo), nessuna ombra sulle barre,
   aggiornamento della scala solo quando la vita cambia, collider rimossi subito con `DestroyImmediate`.

## Stato di verifica
Compilazione e APK vengono verificati dalla GitHub Action "Android APK". Il comportamento su telefono
(leggibilita' della barra, flash, fluidita') va provato su dispositivo reale.
