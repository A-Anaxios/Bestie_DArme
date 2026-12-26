# Bestie D'Arme v30 — Menu principale e struttura di gioco

Ramo: `feature/v30-main-menu` — progetto: `Prototype_v30/Bestie_DArme_v30_Offline_Arena/` (Unity 2022.3.62f1, Android ARM64). v29 resta invariata.

## Funzionalità implementate
- **Menu principale** medievale/fantasy con sfondo 3D (fortezza, torce, nebbia) e 10 voci: GIOCA, PERSONAGGI, MODALITÀ, MAPPE, ADDESTRAMENTO, COLLEZIONE, PROFILO, CLASSIFICHE, OPZIONI, CREDITI. Ogni pulsante apre una schermata funzionante.
- **5 personaggi** (Orso, Lupo, Cervo, Volpe, Gufo) con schede complete (ruolo, vita, velocità, danno, 3 abilità con danno/durata/ricarica, punti di forza e debolezze) e anteprima 3D rotabile a 360° (modelli provvisori a primitive; hook per prefab FBX in `Resources/Characters/<id>`).
  La scelta viene salvata e determina vita, velocità, combo e abilità del personaggio in partita.
- **Modalità**: 3 contro 3 (offline contro bot), Difendi il Re (5 ondate con vita e danni crescenti, barra vita del Re), Arena libera (combattimento v29), Addestramento (manichini e tutorial a passi). Ogni scheda indica cosa manca.
- **Mappe**: Cortile della Fortezza (completa) e tre mappe giocabili in versione *preliminare* (Foresta Maledetta, Sotterranei, Fortezza Ghiacciata: stessa meccanica, ostacoli con collisione e atmosfera proprie, nessun pericolo ambientale). Anteprima della pianta, dimensioni, ostacoli e pericoli.
- **Opzioni** (salvate con PlayerPrefs): audio (generale, musica, effetti, voce), grafica (qualità, ombre, particelle, distanza visiva, risoluzione), prestazioni (30/60/90/120 FPS se supportati, risparmio energetico), controlli (dimensione e posizione dei pulsanti, modalità mancini, sensibilità joystick, tasti PC riassegnabili), gameplay (vibrazione, mira assistita, numeri dei danni, barre vita nemici, cooldown, suggerimenti), accessibilità (dimensione testi, contrasto, daltonismo), lingua (italiano, inglese, tedesco, spagnolo).
- **Altro**: pausa, vittoria/sconfitta, profilo (nome, livello, XP), statistiche, missioni giornaliere (si azzerano ogni giorno), collezione con 3 skin per personaggio (sblocco per livello, nessun acquisto), classifiche locali, schermata di caricamento con suggerimenti, tutorial iniziale, crediti.
- **Architettura**: `BestieGameManager`, `BestieMainMenu`, `BestieCharacterSelection`, `BestieGameModeManager`, `BestieMapSelection`, `BestieSettings`, `BestieSave`, `BestieAudio` (suoni e musica sintetizzati da codice), `BestieSceneTransition`, `BestieLoc` (lingue), `BestieServices` (interfacce per account, classifiche e matchmaking online futuri).
- Due scene (`BestieMenu`, `BestieArena`) create dallo script di build; tutto il resto nasce da codice.

## Verifiche
A ogni build 35 controlli automatici (dati, traduzioni in 4 lingue, salvataggio impostazioni/scelte/profilo/XP/missioni/classifica, logica di base) — tutti superati; la build si ferma se falliscono. Compilazione senza errori né avvisi.

## Non verificato (serve una prova su telefono)
Disegno e usabilità dei menu, tocco e multitouch reali, pause/ritorno al menu, bilanciamento, prestazioni, vibrazione, risoluzione e FPS sul dispositivo.

## Da sviluppare
Multiplayer online, account e matchmaking (solo interfacce); ondate infinite e scelta della difficoltà; pericoli ambientali delle mappe; modelli 3D definitivi (FBX riggati; i GLB richiedono un pacchetto aggiuntivo); voci registrate (il canale voce controlla per ora gli annunci di vittoria/sconfitta sintetici); respawn del giocatore; bot alleati/nemici con abilità e armi.

## Problemi noti
Il pannello personaggio e le schermate dense possono sovrapporre il testo con "Testo molto grande"; il campo nome usa la tastiera di sistema (non provato); il disegno dei menu usa IMGUI.

## Come provare
Installa l'APK (disinstalla prima le versioni precedenti), tocca PERSONAGGI → scegli → SELEZIONA, OPZIONI → cambia lingua e volume, chiudi e riapri l'app (le scelte restano), GIOCA, mettiti in pausa, esci al menu.
