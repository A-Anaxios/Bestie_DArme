# Bestie D'Arme v29 — Combo, IA dei bot e controlli multitocco

Evoluzione di `Prototype_v28` (Unity 2022.3.62f1). v27 e v28 restano invariate nelle loro cartelle.
Nessun modello esterno: la grafica resta quella provvisoria a primitive.

## Gameplay
**Combo del giocatore (3 colpi)**
- Colpo 1: 20 danni. Colpo 2: 25 danni. Colpo 3 (finale): 35 danni, portata 3,6 invece di 2,6, arco molto piu' ampio e spinta all'indietro.
- Attesa minima fra i colpi: 0,38 s / 0,42 s / 0,70 s. Poi si ha ancora 0,7 s per concatenare: in totale circa 1,1 s dal colpo precedente.
- Se si aspetta troppo la combo riparte dal primo colpo. Dopo il terzo colpo la catena si chiude.
- Un tocco = un solo colpo (evento sul primo contatto). Un tocco arrivato fino a 0,18 s prima della fine dell'attesa viene eseguito una volta sola appena possibile.
- Prima di colpire il personaggio si gira verso il nemico piu' vicino (entro 3,4 unita') per rendere la mira possibile su mobile.

**Abilita' e schivata**
- Carica (5 s), Martello (8 s), Fortezza (12 s): effetti come in v27, ora con cooldown visibili.
- Schivata: scatto breve con 0,55 s di invulnerabilita' e cooldown di 0,9 s (in v27/v28 non aveva cooldown).

**IA dei bot**
- Si avvicinano fino a ~2,9 unita', poi girano attorno al giocatore mantenendo ~2,3 unita'. Non attraversano mai il giocatore ne' gli altri bot e restano nei limiti dell'arena.
- Alternano attacco e pausa: segnale di 0,6 s (disco rosso a terra che cresce fino al raggio del colpo + corpo arancione), colpo unico, pausa di recupero, poi nuova attesa di 1,5-2,5 s.
- Il colpo fa 10 danni solo se il giocatore e' nel raggio e non e' in schivata. Al massimo 2 bot attaccano contemporaneamente; dopo ogni colpo subito il giocatore ha 0,3 s di grazia contro danni multipli.
- Colpire un bot durante il segnale interrompe l'attacco e lo stordisce per 0,22 s.

## Feedback e HUD
- Barre della vita e flash rosso di v28 mantenuti.
- Tre quadrati combo che si accendono + barra della finestra rimasta + scritta "FINALE!" dopo il terzo colpo.
- Scintilla d'impatto a ogni colpo a segno, taglio e onda arancione distinti per il terzo colpo, scintilla azzurra per un attacco schivato.
- Cooldown di schivata e abilita' con riempimento e secondi rimasti; bordo dorato quando sono pronte.
- Joystick virtuale visibile.

## Controlli
- **Mobile:** joystick flottante sul lato sinistro; pulsanti a destra. I tocchi sono letti uno per uno (fingerId): movimento, attacco, schivata e abilita' funzionano insieme.
- **PC (test):** WASD/frecce, J o click = attacco, Spazio = schivata, 1-3 = abilita', R/Invio = ricomincia.

## Correzioni a problemi presenti in v27/v28 (solo in v29)
- Il pulsante RIPROVA lasciava la scena vuota: l'avvio automatico scatta una volta sola. Ora la partita viene ricreata a ogni caricamento di scena.
- Alla sconfitta il giocatore veniva distrutto e la schermata di fine partita spariva dopo 0,8 s. Ora il giocatore resta valido.
- I pulsanti IMGUI accettano un solo tocco alla volta: con il dito sul joystick i pulsanti non rispondevano. Sostituiti dalla lettura dei tocchi grezzi.
- Bot e abilita' non usano piu' `OverlapSphere` ne' `FindObjectsOfType`: niente fisica e niente allocazioni per frame.

## Non incluso
- Respawn del giocatore: la fine partita offre "RIPROVA" (nuova partita), come in v27.
- Modelli Meshy e grafica definitiva.

## Stato di verifica
Compilazione e APK sono verificati dalla GitHub Action "Android APK v29". Bilanciamento, leggibilita' e fluidita'
vanno provati su un telefono reale.
