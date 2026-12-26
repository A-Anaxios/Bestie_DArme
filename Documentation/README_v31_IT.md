# Bestie D'Arme v31 — Selezione armi, abilità dinamiche e puntamento visivo

Evoluzione di `Prototype_v30` (Unity 2022.3.62f1, Android ARM64). La v30 resta invariata in `Prototype_v30/`.
Ramo: `feature/v31-weapon-selection-ability-targeting` — progetto: `Prototype_v31/Bestie_DArme_v31_Offline_Arena/`.

## Funzionalità implementate
**Armi (15)** — ogni personaggio ha 3 armi, tutte disponibili subito:
- Orso: Martello del Guardiano, Ascia da Guerra, Maglio Corazzato.
- Lupo: Arco Lungo, Arco Ricurvo, Balestra.
- Cervo: Spada e Scudo, Spadone, Lancia.
- Volpe: Doppio Pugnale, Artigli, Lama Ricurva.
- Gufo: Bastone Arcano, Scettro, Grimorio.

La scelta dell'arma cambia: modello provvisorio (anche nell'anteprima 3D del menu), statistiche del colpo base (moltiplicatore di danno,
di velocità d'attacco e bonus di portata) e le **tre abilità**. Si salva subito (PlayerPrefs, una per personaggio) e vale in arena.

**Abilità (45)** — tre per arma, nomi in 4 lingue. Ogni abilità mostra nel menu: icona, nome, tipo, descrizione, danno/effetto,
distanza massima, area, ampiezza del cono, tempo di preparazione, canalizzazione e ricarica (testi costruiti dai parametri reali).

**Puntamento (in partita)** — si tiene premuto il pulsante dell'abilità: compare subito l'indicatore sul terreno.
- *Direzionali* (raggi, frecce, affondi, scatti): fascio dal personaggio, lungo quanto la portata massima, orientato dal trascinamento.
- *Ad area*: cerchio col raggio reale che segue il dito entro portata minima/massima, con linea dal personaggio.
- *A cono*: spicchio con ampiezza e portata reali, orientato dal trascinamento.
- *Senza puntamento* (potenziamenti, colpi attorno a sé): anello/cerchio attorno al personaggio, nessun trascinamento richiesto.
- Anello bianco della portata massima attorno al personaggio per le abilità mirate.

**Cast time e colori** — l'indicatore parte **ROSSO**, si riempie con l'avanzamento, diventa **VERDE** a cast completato.
Il pulsante si riempie dal basso e mostra i secondi rimasti, poi "RILASCIA"; lo stesso conto alla rovescia compare sul terreno.
Rosso anche se il bersaglio non è valido (fuori portata con il mouse).

**Rilascio e annullamento**
- Rilascio da verde: esegue. Il tempo di ricarica parte **solo all'esecuzione**.
- Rilascio prima della fine: annulla senza effetto né ricarica (se `CanCancel`); se l'abilità non è annullabile continua e si esegue da sola a fine cast.
- Annullare di proposito: dopo aver trascinato, riportare il dito sul pulsante e rilasciare.
- Interruzione: se il giocatore subisce danno durante la preparazione e l'abilità è `Interruptible`, il cast salta e la ricarica è il 25%. Da verde non si interrompe più.
- Fuori portata (mouse oltre la portata massima): indicatore rosso, esecuzione negata, messaggio "FUORI PORTATA".
- `ReleaseMode = OnReady`: l'abilità parte da sola a cast completato (usata da "Concentrazione").
- Movimento durante la preparazione: configurabile per abilità (`MovementWhileCasting`, `MovementSpeedMultiplier`, `CanRotateWhileCasting`).

**Controlli**
- *Touch*: tieni premuto, trascina, rilascia. Il dito della mira è indipendente da quello del joystick (multitouch per `fingerId`).
- *PC*: tieni premuto il pulsante (o il tasto 1/2/3 configurabile) e muovi il mouse: l'indicatore segue il puntatore sul terreno; rilascia per eseguire.
- Senza trascinare (tocco rapido) l'abilità usa la mira assistita sul nemico più vicino, se attiva, altrimenti la direzione corrente.

## Parametri configurabili per ogni abilità (`BestieAbility`, in `BestieWeapons.cs`)
`CastTime`, `MaxRange` (campo `Range`), `MinRange`, `AreaRadius` (`Radius`), `ConeAngle`, `Targeting` (Self/Direction/Ground/Cone),
`MovementWhileCasting`, `MovementSpeedMultiplier`, `CanRotateWhileCasting`, `CanCancel`, `Interruptible`,
`ChannelDuration` (`Duration`), `Cooldown`, `ReleaseMode`, `IndicatorType`. Identificativi stabili: `orso_hammer`, `orso_hammer_1`...
Nessuna distanza o tempo è scritta nel codice dei pulsanti. Il sistema dati è quello già presente (classi statiche), non ScriptableObject.

## Architettura (nomi adattati al progetto)
| Richiesto | Classe |
|---|---|
| WeaponSelectionController | `BestieWeaponSelection` + schermata `BestieCharacterScreen` |
| AbilityLoadoutController | `BestieLoadout` |
| AbilityPreviewController | `BestieAbilityPreview` + `BestieIcons` |
| AbilityTargetingController | `BestieAbilityTargeting` (logica pura) + lettura input in `BestieV29Input` |
| AbilityCastController | `BestieCastState` (logica pura) + integrazione in `BestiePlayerController` |
| AbilityIndicatorRenderer | `BestieAbilityIndicator` (mesh e linee generate da codice, shader `Sprites/Default`) |

Mantenuti: movimento, attacchi normali e combo, schivata, IA nemica, HUD, arena offline, modalità, menu, impostazioni, salvataggi, controlli touch e mouse/PC.
Le abilità base dei personaggi (`BestieCharacter.Abilities`) coincidono con la prima arma di ciascuno.

## Verifiche automatiche (eseguite a ogni build, la build si ferma se falliscono)
71 controlli, tutti superati nell'ultima build: dati (15 armi, 45 abilità, id unici e stabili, parametri coerenti, punti di nascita liberi),
traduzioni (tutte le chiavi nelle 4 lingue), salvataggi (impostazioni, scelta dell'arma, profilo, XP, classifica), cambio arma = cambio delle 3 abilità,
macchina del cast (0,0 s rosso, 0,5 s e 1,0 s ancora rosso, 1,5 s verde, rilascio esegue, rilascio anticipato annulla, annullamento col dito sul pulsante,
non annullabile, OnReady, interruzione, nessuna interruzione da verde, nessun cast time), puntamento (limite di portata massima, distanza minima,
mira fuori portata, direzione, nessun puntamento, coni).

## Non verificato (serve una prova su telefono)
- Aspetto e leggibilità degli indicatori sul terreno e del pannello armi/abilità su schermi diversi.
- Tocco reale: trascinamento, annullamento sul pulsante, multitouch con joystick e mira insieme.
- Mouse e tastiera su PC.
- Bilanciamento di danni, tempi e armi; fluidità su Android.
- Interruzione da parte dei nemici in partita (la logica è testata, non il caso reale).

## Limiti e problemi noti
- Le descrizioni delle abilità sono generate dal tipo e dai parametri (stesso testo base per i tipi uguali), non scritte una per una.
- I bot usano sempre l'attacco ravvicinato di base: le loro armi sono solo estetiche e non lanciano abilità.
- Icone semplici e procedurali (una per tipo); modelli delle armi provvisori a primitive.
- Il pannello personaggio è molto denso: su schermi molto piccoli o con testi grandi (Accessibilità) il testo può sovrapporsi.
- Il passaggio rosso/verde è anche sul pulsante e sul terreno, ma con "Daltonismo" attivo i colori restano rosso/verde (le palette alternative riguardano solo squadre e barre).
- Il file `ProjectSettings.asset` del pacchetto è minimale: Unity lo ignora e le impostazioni Android sono fissate da `BestieBuild.cs`.

## Come provare
1. Installa l'APK dalla Release `build-v31-1` (disinstalla prima le versioni precedenti: firma diversa).
2. PERSONAGGI: scegli un personaggio, tocca le tre armi e guarda cambiare modello, statistiche e abilità. Tocca SELEZIONA.
3. GIOCA o ADDESTRAMENTO. Tieni premuto un pulsante abilità: indicatore rosso, trascina per mirare, attendi il verde, rilascia.
4. Prova ad annullare (rilascio anticipato; oppure trascina e torna sul pulsante), a muoverti col joystick mentre miri e a farti colpire durante il cast.
