# BESTIE D'ARME — Progettazione definitiva del sistema delle 75 armi (V1)

**Stato:** bozza di design per la tua revisione. **Nessuna modifica al codice, a v31, a `main`, nessuna release.**
Documento su branch separato `docs/weapon-design-v1`, creato da `feature/v31-weapon-selection-ability-targeting`.

**Legenda:** ✅ = decisione confermata dal brief · 🆕 = proposta da approvare · ⚠️ = lacuna o discrepanza segnalata.
**Unità:** 1 U = 1 unità di gioco (circa 1 metro). Valori numerici = *valori guida* di partenza per il bilanciamento, da tarare in playtest.

---

## Parte A — Regole generali

### A.0 Stato del repository (analisi eseguita prima del design)
- ✅ **Personaggi documentati:** `Documentation/HERO_ROSTER.md` elenca solo i 5 originali, con una sola arma e le 3 abilità ciascuno. ⚠️ I 20 nuovi personaggi **non compaiono in nessun documento né nei 26 pacchetti storici** (149 file esaminati): per loro esiste solo il concept del brief. Tutto il resto della Parte C è 🆕 proposta.
- **Codice v31 (sola lettura):** 15 armi / 45 abilità per i 5 originali, con parametri `CastTime`, `MaxRange`, `AreaRadius`, `ConeAngle`, `Targeting`, `Cooldown`, ecc. Tipi di effetto esistenti: scatto, area, linea, zona a terra, cono, potenziamento. Puntamento: tieni premuto, trascina, rilascia; cast rosso → verde.
- ⚠️ **Armi del codice ≠ armi originali del brief.** Nel codice le armi di partenza sono: Orso *Martello del Guardiano*, Lupo *Arco Lungo*, **Cervo *Spada e Scudo*** (il brief dice *lancia e scudo a goccia*), **Volpe *Doppio Pugnale*** (il brief dice *katana e spada corta*), Gufo *Bastone Arcano* (il brief: *bastone di cristallo*). Questo documento segue il brief e tratta le armi del codice come materiale riutilizzabile, non come decisioni definitive.
- ⚠️ **Schivata:** nel codice è **una sola schivata identica per tutti** (scatto 0,12 s, invulnerabilità 0,55 s, ricarica 0,9 s). La schivata personalizzata per personaggio (Parte A.5) è quindi tutta da implementare. *Ombra Furtiva* della Volpe non esiste ancora.
- ⚠️ **Combo:** il codice contiene ancora il danno crescente (`ComboMult = 1 / 1,25 / 1,75`, terzo colpo "finale" con effetti propri). Il brief dice che è **sospeso**: questo design non lo usa e non lo reintroduce. Richiede una decisione/azione sul codice in fase di implementazione.
- **Sistemi che oggi non esistono** e che il design richiede: evocazioni, trappole/mine persistenti, strutture (muri, torrette), invisibilità/mimetismo, parata e contrattacco, trascinamento/aggancio, teletrasporto, silenzio/interruzione, marchi e rivelazione, zone persistenti con effetti, bersagli fantasma (illusioni). Sono elencati in A.9.

### A.1 Principi di design
1. **Ogni arma è un modo diverso di giocare**, non un insieme di numeri: cambia verbo (cosa fa il personaggio), distanza, ritmo e rischio.
2. **Tre armi per personaggio, scelte prima del match**, bloccate fino alla fine. Non si cambia in partita.
3. **Ogni arma cambia 4 cose:** attacco base e le tre abilità. Le tre abilità occupano sempre gli stessi tre slot e ne mantengono la *funzione di slot* (vedi A.3) ma con meccanica diversa.
4. **Nessuna abilità suprema.** Solo tre abilità per personaggio, tutte nella stessa fascia di potenza (A.6 e Parte D).
5. **Leggibilità:** ogni effetto importante ha un'indicazione visiva e un tempo di reazione.
6. **Fattibilità in Unity:** ogni arma ha una stima di complessità (Bassa / Media / Alta).

### A.2 Selezione e blocco dell'arma
- Si sceglie nel menu di selezione personaggio (già presente in v31, 3 armi per personaggio). Tutte e tre sono disponibili da subito.
- All'inizio del match l'arma viene **bloccata** per quel giocatore: nessun cambio in partita, nemmeno dopo la morte o in un'eventuale rinascita.
- Il nemico vede l'arma scelta (modello 3D riconoscibile): è informazione pubblica e fa parte del counterplay.
- Compagni e avversari possono scegliere la stessa arma dello stesso personaggio (nessun limite di unicità in questa fase 🆕).

### A.3 Anatomia di un'arma e "funzione di slot"
Ogni arma definisce: **Attacco base**, **Abilità 1**, **Abilità 2**, **Abilità 3**. Per mantenere comprensibile il personaggio, ogni slot ha una funzione ricorrente 🆕:
- **Slot 1 — "Iniziativa":** l'abilità con cui il personaggio apre o impone il combattimento (scatto, trappola, colpo a distanza, aggancio).
- **Slot 2 — "Controllo/Colpo":** l'abilità che colpisce o limita l'avversario nello spazio (area, cono, linea, zona).
- **Slot 3 — "Sopravvivenza/Utilità":** l'abilità che protegge, cura, sposta o cambia le regole attorno al personaggio.
Per i cinque originali le tre abilità originali (Parte B, arma originale) sono la **base confermata**; le altre due armi ne propongono varianti nella stessa funzione di slot.

### A.4 Attacco base e combo
- L'attacco base di ogni arma ha forma, cadenza e **un comportamento proprio** (es. spinge, marchia, perfora, applica un effetto, cambia modalità di tiro).
- **Combo = solo animazione.** Una sequenza di colpi può avere animazioni diverse, ma **ogni colpo infligge lo stesso danno** e ha le stesse regole. Non esistono colpi finali più forti, né carica di "colpi speciali", né bonus che crescono con la serie di colpi. ✅ (La meccanica a danno crescente è sospesa.)
- Danno guida dell'attacco base: **7–12 PV per colpo** (su 100 PV di riferimento), compensato da cadenza e portata. Valori per arma nella scheda.

### A.5 Schivata (indipendente dall'arma)
- Ogni personaggio ha **una sola schivata personalizzata**, fissa: non occupa uno dei tre slot, non cambia con l'arma, ricarica 5–8 s 🆕.
- Funzioni previste (tutte diverse fra loro, vedi tabella in Parte E): riposizionamento difensivo, finta/esca, volo, mimetismo, riduzione danni con contatto, rotolata offensiva, immunità breve a effetti, scambio di posizione, ecc.
- ✅ **Volpe — *Ombra Furtiva* vs *Scatto Invisibile*:** la schivata è un **passo laterale difensivo di 2,5 U che lascia un'immagine residua (esca) per 1 s**, con 0,2 s di invulnerabilità e senza mimetismo. L'abilità *Scatto Invisibile* è invece uno **scatto offensivo lungo** (5 U in linea) che **dà mimetismo** (non bersagliabile dalla mira assistita e invisibile oltre 6 U, finché non attacca) e **nessuna invulnerabilità**. Una serve per sopravvivere a un colpo, l'altra per aggredire.

### A.6 Niente abilità supreme (regole vincolanti)
1. Solo **tre abilità** per personaggio. Nessuna "quarta" abilità speciale, nessuna carica di energia che sblocca poteri.
2. **Ricarica massima 16 s.** Nessun effetto globale su tutta la mappa, nessuna eliminazione istantanea, nessuna resurrezione.
3. **Nessun controllo duro oltre 1,2 s** (Parte D) e nessuna catena di controlli senza pausa ("Respiro", D.4).
4. **Nessuna abilità decide da sola il combattimento:** il danno massimo di una singola abilità è limitato (D.1).
5. Le tre abilità di un'arma stanno nella stessa fascia di potenza: ricarica più lunga = effetto più locale/rischioso, non più forte in assoluto.

### A.7 Glossario degli stati
| Stato | Significato |
|---|---|
| **Rallentamento** | −X% velocità di movimento. |
| **Radice** | Non può muoversi; può attaccare, usare abilità e schivare. |
| **Stordimento** | Non può agire né muoversi. |
| **Silenzio** | Non può usare le tre abilità; può muoversi, attaccare e schivare. |
| **Disarmo** | Non può usare l'attacco base; può muoversi, usare abilità e schivare. |
| **Sanguinamento / Bruciatura / Veleno** | Danno nel tempo; non si somma: un nuovo effetto dello stesso tipo rinnova la durata. |
| **Marchio / Rivelazione** | Il bersaglio è visibile (anche in mimetismo o fuori vista) e segnalato; non infligge danno da solo. |
| **Spinta / Trascinamento** | Spostamento forzato breve; non ignora i limiti dell'arena. |
| **Scudo** | Assorbe un certo danno per un tempo massimo; non si cumula con altri scudi (vale il più alto). |
| **Mimetismo** | Invisibile oltre 6 U; si rivela attaccando, subendo danno o entrando in un'area di Rivelazione. |
| **Preavviso** | Tempo fra la comparsa dell'indicatore e l'effetto, durante il quale si può reagire. |

### A.8 Leggibilità e counterplay
- Ogni attacco con danno ≥ 14 PV mostra un **indicatore a terra** (linea, area o cono) per almeno **0,4 s** (≥ 0,7 s per aree grandi o effetti di controllo).
- Trappole, mine, torrette ed evocazioni sono **visibili** (colore squadra, contorno) e hanno **punti vita bassi**: si possono distruggere.
- Ogni meccanica elencata ha un counterplay indicato nella scheda: tempo di reazione, distruzione, interruzione, schivata, portata, pulizia dagli effetti o posizionamento.

### A.9 Sistemi tecnici nuovi richiesti (per stima di fattibilità)
1. **Entità persistenti** (trappole, mine, torrette, totem, strutture): oggetto con vita, durata, squadra, trigger.
2. **Evocazioni semplici:** piccoli attori con IA minima e durata breve.
3. **Stati:** radice, silenzio, disarmo, marchio/rivelazione, scudo, mimetismo.
4. **Spostamenti forzati:** spinta, trascinamento, aggancio, scambio di posizione, teletrasporto.
5. **Parata / controllo a finestra temporale** (postura con eventi di colpo).
6. **Illusioni:** bersagli falsi che attirano la mira assistita.
7. **Proiettili con comportamenti** (perforanti, rimbalzanti, ritardati, richiamabili).
Complessità indicata per arma: **Bassa** = riusa tipi esistenti; **Media** = richiede 1–2 sistemi nuovi semplici; **Alta** = richiede evocazioni/strutture/stati complessi.

---

## Parte B — I cinque personaggi originali

> Identità e nomi dei cinque originali ✅ confermati. La **prima arma** di ciascuno è l'**arma originale ✅** con le **tre abilità originali** invariate nel nome e nell'idea (il dettaglio numerico è 🆕). Le altre due armi sono 🆕 e propongono varianti delle abilità, nella stessa funzione di slot.

### B.1 Orso — Guardia del Re
- **Categoria:** Melee · **Ruolo:** Tank · **Distanza:** corta (1–4 U).
- **Identità tattica:** la linea del Re — regge lo spazio, respinge, resiste. Lento ma impossibile da ignorare.
- **Punti di forza:** molta vita, spinte e aree, immunità alle spinte in postura.
- **Debolezze:** lento, facile da tenere a distanza, aree con lungo preavviso.
- **Schivata 🆕 — *Spallata Corazzata*:** spallata in avanti di 2,2 U; per 0,4 s riduce i danni del 50% e spinge di 1 U i bersagli leggeri toccati. Nessuna invulnerabilità. Ricarica 7 s.

#### B.1.1 Martello Doppio da Guerra ✅ originale
- **Aspetto e descrizione:** grande martello a due teste d'acciaio brunito, manico corto, nome del Re inciso.
- **Identità tattica:** schiacciare e respingere. Chi lo affronta deve valutare il tempo dei suoi colpi lenti.
- **Attacco base modificato:** colpo dall'alto lento (0,8 s) ad arco di 120° con spinta di 0,8 U sul bersaglio. 10 PV per colpo, uguale in ogni colpo della sequenza.
- **Abilità 1 — Carica Devastante (CD 9 s):** preavviso 0,4 s con linea di 6 U; l'Orso scatta e **sposta di lato** chi attraversa; al termine un impatto a terra (r 2 U) infligge 22 PV e spinge di 1,5 U. Non stordisce.
- **Abilità 2 — Martellata ad Area (CD 10 s):** cerchio r 3,5 U attorno a lui con preavviso 0,9 s; 26 PV e spinta di 3 U verso l'esterno.
- **Abilità 3 — Fortezza del Re (CD 12 s):** postura di 2,5 s: −60% ai danni subiti, **immune alle spinte**, velocità −50%. Alla fine rilascia un'onda r 2,5 U che spinge di 1,5 U (nessun danno).
- **Punti di forza:** respinge, protegge la linea, forte contro i corpo a corpo.
- **Debolezze:** tutto è telegrafato e lento; un nemico mobile lo evita facilmente.
- **Counterplay:** uscire dall'area durante il preavviso; tenere la distanza; attendere la fine della Fortezza (movimento ridotto) per aggirarlo.
- **Complessità di implementazione Unity:** **Bassa** (scatto, area, buff già esistenti; solo la regola "immune alle spinte" è nuova).

#### B.1.2 Ascia da Guerra 🆕
- **Aspetto e descrizione:** ascia a lama larga con uncino sul dorso, manico lungo e legato in cuoio.
- **Identità tattica:** spezzare le difese e **trascinare** i nemici dentro la mischia.
- **Attacco base modificato:** fendente laterale rapido (0,5 s) ad arco di 90°, 9 PV; **infligge il doppio del danno a scudi e barriere** (strutture comprese).
- **Abilità 1 — Carica Squarciante (CD 9 s, variante di Carica Devastante):** scatto di 4 U che **aggancia con l'uncino il primo nemico toccato e lo trascina** fino al punto d'arrivo (14 PV, nessuno stordimento).
- **Abilità 2 — Turbine d'Acciaio (CD 10 s, variante di Martellata):** canalizzazione di 1,6 s: colpisce r 3 U ogni 0,4 s per 8 PV (4 colpi); l'Orso si muove al 40%. Si interrompe se stordito.
- **Abilità 3 — Grido di Guerra (CD 11 s, variante di Fortezza):** preavviso 0,4 s; spinge di 1,5 U i nemici r 4 U, **rimuove rallentamenti e radici** dall'Orso e gli dà +25% velocità per 3 s. Nessuna riduzione danni.
- **Punti di forza:** counter delle difese (Tartaruga, Elefante, Tasso), mobilità media, aggancio.
- **Debolezze:** meno protezione del martello; il turbine è interrompibile; danni singoli bassi.
- **Counterplay:** stordirlo durante il turbine; non farsi agganciare vicino a trappole; schivare la linea di 4 U.
- **Complessità di implementazione Unity:** **Media** (aggancio/trascinamento, canalizzazione interrompibile, danno extra contro strutture).

#### B.1.3 Maglio Corazzato 🆕
- **Aspetto e descrizione:** maglio da assedio con testa cubica rivestita di piastre; ogni colpo lascia il terreno crepato.
- **Identità tattica:** **controllo del terreno** — l'Orso non insegue, decide dove si combatte.
- **Attacco base modificato:** colpo lentissimo (1,1 s), 11 PV, che lascia una **Crepa** (2×2 U, 2 s) che rallenta del 25% chi la attraversa.
- **Abilità 1 — Carica Sismica (CD 9 s, variante di Carica):** invece di scattare, pianta il maglio: un'onda corre in linea per 8 U (preavviso 0,7 s), 18 PV, lascia Crepe lungo il percorso.
- **Abilità 2 — Terremoto (CD 11 s, variante di Martellata):** zona r 3 U a distanza fino a 5 U, preavviso 1,2 s: 20 PV e **solleva per 0,7 s** (i sollevati non possono agire ma sono colpibili).
- **Abilità 3 — Armatura di Pietra (CD 12 s, variante di Fortezza):** scudo da 45 PV per 4 s; se viene **spezzato** esplode r 2,5 U e spinge di 2 U. Durante la durata velocità −25%.
- **Punti di forza:** zone persistenti, ottimo in difesa di un punto o di un Re.
- **Debolezze:** velocità e lentezza; richiede lettura del campo; poco efficace contro bersagli veloci.
- **Counterplay:** uscire dalle zone, spezzare lo scudo da lontano, usare la portata.
- **Complessità di implementazione Unity:** **Media** (zone persistenti con rallentamento, sollevamento come stato, scudo con esplosione).

### B.2 Lupo — Arciere
- **Categoria:** Ranged · **Ruolo:** Fighter · **Distanza:** media-lunga (5–11 U).
- **Identità tattica:** cacciatore di campo aperto — occupa lo spazio con frecce, sceglie quando ingaggiare.
- **Punti di forza:** portata, mobilità decente, danno a distanza costante.
- **Debolezze:** poca vita, vulnerabile a chi si avvicina, lenta ricarica delle abilità.
- **Schivata 🆕 — *Balzo Indietro*:** balzo di 3,5 U **solo all'indietro** rispetto al nemico più vicino; 0,15 s di invulnerabilità. Ricarica 6 s.

#### B.2.1 Arco di Legno ✅ originale
- **Aspetto e descrizione:** arco semplice in legno chiaro, corda di crine; faretra a tracolla.
- **Identità tattica:** tiratore versatile: zona, perforazione e velocità.
- **Attacco base modificato:** una freccia a velocità media, gittata 9 U, 9 PV, cadenza 0,6 s; si può sparare camminando a velocità normale.
- **Abilità 1 — Pioggia di Frecce (CD 10 s):** zona r 2,8 U fino a 7 U, preavviso 0,6 s; 4 raffiche in 1,6 s da 7 PV.
- **Abilità 2 — Freccia Perforante (CD 7 s):** carica 0,8 s con linea visibile di 10 U; 30 PV a **tutti** i bersagli in linea.
- **Abilità 3 — Passo del Predatore (CD 10 s):** 3 s di +40% velocità e 0,25 s di invulnerabilità all'inizio; non può attaccare nei primi 0,3 s.
- **Punti di forza:** flessibile, ottima controllo dello spazio.
- **Debolezze:** nessuna abilità di fuga potente; la pioggia è facilmente evitabile.
- **Counterplay:** uscire dall'area durante il preavviso; chiudere la distanza durante la carica della Perforante (non può muoversi mentre carica).
- **Complessità di implementazione Unity:** **Bassa** (zona con colpi, linea perforante, buff di velocità: tutto già in v31).

#### B.2.2 Arco Ricurvo 🆕
- **Aspetto e descrizione:** arco corto e flessuoso con punte rinforzate in osso, per tiri rapidi in corsa.
- **Identità tattica:** **schermagliatore mobile** — spara muovendosi, non sta mai ferma.
- **Attacco base modificato:** **Tiro in corsa**: due frecce ravvicinate a ventaglio stretto (la cadenza è 0,5 s per coppia); gittata 7 U; **non rallenta mai** il movimento; 5 PV per freccia (10 se entrambe colpiscono).
- **Abilità 1 — Raffica Mobile (CD 8 s, variante di Pioggia):** cono 40° davanti a sé, 5 frecce in 0,9 s mentre si muove indietro al 60%; 5 PV ciascuna.
- **Abilità 2 — Freccia Rimbalzante (CD 7 s, variante di Perforante):** una freccia che **rimbalza una volta** su un secondo bersaglio entro 4 U; 22 PV al primo, 14 PV al secondo.
- **Abilità 3 — Capriola del Predatore (CD 9 s, variante di Passo):** rotolata di 4 U che termina con un tiro automatico al nemico più vicino (8 PV); nessuna invulnerabilità.
- **Punti di forza:** mobilità, difficile da colpire, pressione costante.
- **Debolezze:** portata minore del longbow; danni bassi singoli; nessun controllo.
- **Counterplay:** usare trappole e aree larghe; ostacoli che bloccano i rimbalzi; stordire/radicare (non ha fuga con invulnerabilità).
- **Complessità di implementazione Unity:** **Media** (proiettile rimbalzante, due proiettili ravvicinati).

#### B.2.3 Balestra 🆕
- **Aspetto e descrizione:** balestra pesante con staffa e leva di ricarica; dardi corti e spessi.
- **Identità tattica:** **cecchino di posizione** — pochi colpi forti, trappole, piazzamento.
- **Attacco base modificato:** dardo potente da 14 PV, cadenza 1,0 s, gittata 10 U; **caricatore da 3 dardi**, poi **ricarica manuale 1,4 s** durante la quale non può sparare.
- **Abilità 1 — Tagliola (CD 11 s, variante di Pioggia):** posa una trappola (arma in 1,2 s, invisibile ai nemici oltre 2 U) che **radica 1,0 s** chi la calpesta; dura 8 s; massimo 1 attiva.
- **Abilità 2 — Dardo Inchiodante (CD 8 s, variante di Perforante):** dardo con carica 0,9 s, gittata 11 U, 24 PV; se il bersaglio è a ≤1,5 U da un muro/ostacolo viene **inchiodato** (radice 0,9 s).
- **Abilità 3 — Postazione (CD 12 s, variante di Passo):** posa un **pavese** (3 U larghezza, 4 s) davanti a sé: **blocca proiettili** frontali; il Lupo può sparare ma non muoversi, +2 U di gittata.
- **Punti di forza:** forte punizione dell'errore, controllo del piazzamento.
- **Debolezze:** ricarica manuale, nessuna mobilità, danneggiabile in postazione.
- **Counterplay:** aggirare il pavese; cercare le trappole (si vedono a 2 U); sfruttare la ricarica per avvicinarsi.
- **Complessità di implementazione Unity:** **Media** (munizioni/ricarica, trappola persistente, struttura che blocca proiettili).

### B.3 Cervo — Paladino
- **Categoria:** Melee · **Ruolo:** Fighter (ibrido con Tank) · **Distanza:** corta-media (2–5 U).
- **Identità tattica:** cavaliere nobile: reach, guardia e cariche precise. Bilancia attacco e difesa.
- **Punti di forza:** portata in mischia, guardia direzionale, buona mobilità.
- **Debolezze:** vulnerabile ai fianchi e alle spalle; poco danno ad area.
- **Schivata 🆕 — *Passo del Cavaliere*:** passo laterale di 2,5 U seguito da 0,3 s di **guardia frontale** che blocca un colpo. Ricarica 6 s.

#### B.3.1 Lancia e Scudo a Goccia ✅ originale
- **Aspetto e descrizione:** lancia a punta larga e grande scudo a goccia con bordi di ferro.
- **Identità tattica:** controllo della distanza e guardia.
- **Attacco base modificato:** affondo in linea di 3,5 U, 9 PV, cadenza 0,6 s; tenendo lo scudo il Cervo non è rallentato.
- **Abilità 1 — Affondo della Lancia (CD 8 s):** scatto in linea di 6 U (preavviso 0,4 s) che trafigge: 26 PV al primo bersaglio.
- **Abilità 2 — Scudo Protettivo (CD 11 s):** sollevato per 1,5 s: **blocca tutti i colpi frontali** (proiettili inclusi); i colpi alle spalle passano; velocità −40%.
- **Abilità 3 — Carica del Paladino (CD 10 s):** carica di 4,5 U con scudo avanti: **spinge di lato** chi tocca e infligge 18 PV al termine.
- **Punti di forza:** portata, guardia contro ranged, buona risposta ai tiratori.
- **Debolezze:** la guardia è solo frontale; slot difensivo breve.
- **Counterplay:** colpire alle spalle; aspettare la fine della guardia; usare effetti ad area.
- **Complessità di implementazione Unity:** **Media** (guardia direzionale, scudo che blocca proiettili).

#### B.3.2 Spada e Scudo 🆕
- **Aspetto e descrizione:** spada diritta e scudo tondo bombato; sguardo "da duellante".
- **Identità tattica:** **parata e contrattacco** — vince chi legge l'avversario.
- **Attacco base modificato:** fendente rapido (0,45 s), 8 PV; tenendo premuto lo scudo il Cervo entra in **guardia** (−30% danni dal fronte, velocità −30%).
- **Abilità 1 — Affondo di Spada (CD 7 s, variante di Affondo):** affondo breve di 3 U (preavviso 0,3 s), 20 PV, termina in guardia.
- **Abilità 2 — Parata Perfetta (CD 10 s, variante di Scudo):** finestra di **0,5 s**: se subisce un colpo di mischia frontale, **annulla il colpo e stordisce l'attaccante 0,6 s**; a vuoto ha 1,0 s di recupero.
- **Abilità 3 — Carica d'Onore (CD 9 s, variante di Carica):** scatto di 3 U con colpo di scudo che spinge di 2 U e **disarma 1,0 s**.
- **Punti di forza:** ottimo duellante di mischia, punisce aggressioni prevedibili.
- **Debolezze:** inutile contro attacchi ad area e distanza; richiede tempismo.
- **Counterplay:** attacchi a distanza, aree, finte (colpire dopo la finestra), attaccare alle spalle.
- **Complessità di implementazione Unity:** **Media** (finestra di parata, evento di colpo, stati stordimento/disarmo).

#### B.3.3 Spadone 🆕
- **Aspetto e descrizione:** spadone a due mani con crociera ampia, lama lunga e semplice.
- **Identità tattica:** **commitment e copertura per gli alleati** — colpi grandi e un'aura di protezione.
- **Attacco base modificato:** fendente lento (1,0 s) a cono largo 140°, 12 PV, spinta di 1 U.
- **Abilità 1 — Fendente Mezzaluna (CD 9 s, variante di Affondo):** cono 100° gittata 4 U, preavviso 0,8 s, 24 PV.
- **Abilità 2 — Falciata Bassa (CD 10 s, variante di Scudo):** spazza il suolo (cono 120°, 3 U, preavviso 0,7 s): 14 PV e **abbatte 0,6 s** i nemici colpiti.
- **Abilità 3 — Voto del Paladino (CD 12 s, variante di Carica):** per 3 s gli **alleati entro 4 U subiscono −15% danni**; il Cervo è più lento del 25%. Nessuno scatto.
- **Punti di forza:** protegge la squadra, buoni abbattimenti.
- **Debolezze:** lento e telegrafato; senza scudo, nessun blocco.
- **Counterplay:** schivare i colpi lenti; non raggrupparsi al margine; aggredire quando l'abilità 3 lo rallenta.
- **Complessità di implementazione Unity:** **Bassa-Media** (coni esistenti, aura, stato abbattimento).

### B.4 Volpe — Ladra
- **Categoria:** Melee · **Ruolo:** Assassin · **Distanza:** corta (1–4 U), con scatti.
- **Identità tattica:** colpire dove l'avversario non guarda; entrare, colpire, uscire.
- **Punti di forza:** mobilità, burst rapido, mimetismo.
- **Debolezze:** poca vita; punita se scoperta; nessun controllo duro.
- **Schivata ✅ 🆕 — *Ombra Furtiva*:** passo laterale di 2,5 U che lascia un'**immagine residua** per 1 s (la mira assistita la preferisce) e dà 0,2 s di invulnerabilità. Ricarica 6 s. *Funzione difensiva e di inganno, distinta dallo Scatto Invisibile (A.5).*

#### B.4.1 Katana e Spada Corta ✅ originale
- **Aspetto e descrizione:** katana nera nella mano destra, spada corta con elsa dorata nella sinistra.
- **Identità tattica:** duellante agile con due lunghezze di lama.
- **Attacco base modificato:** colpi alternati katana (arco 2,8 U) e spada corta (stoccata 2 U), **sempre 8 PV**, cadenza 0,4 s. L'alternanza è solo animazione e forma.
- **Abilità 1 — Doppio Fendente (CD 6 s):** due tagli in 0,5 s (r 2,8 U, preavviso 0,3 s), 11 PV ciascuno.
- **Abilità 2 — Scatto Invisibile (CD 9 s):** scatto di 5 U (preavviso 0,2 s), **mimetismo 1,5 s** (non bersagliabile dalla mira assistita, invisibile oltre 6 U; si rivela attaccando o subendo danno); nessuna invulnerabilità.
- **Abilità 3 — Danza delle Lame (CD 12 s):** canalizzazione 1,8 s, r 3 U, 6 colpi da 6 PV; movimento al 60%.
- **Punti di forza:** versatile, ottima in apertura e in fuga.
- **Debolezze:** fragile; la danza è interrompibile.
- **Counterplay:** aree che rivelano o colpiscono dove atterra lo scatto; stordire durante la danza.
- **Complessità di implementazione Unity:** **Media** (mimetismo, alternanza dei colpi).

#### B.4.2 Doppio Pugnale 🆕
- **Aspetto e descrizione:** due pugnali a lama stretta, impugnatura invertita.
- **Identità tattica:** **colpire alle spalle** — gioco di posizione e sanguinamento.
- **Attacco base modificato:** pugnalate rapide (0,3 s), 6 PV; **colpire da dietro (arco 120° posteriore) applica Sanguinamento 3 s** (4 PV totali) invece di danno extra.
- **Abilità 1 — Taglio Incrociato (CD 6 s, variante di Doppio Fendente):** croce davanti (r 2,5 U), 12 PV e **Marchio 3 s** (rivela e segnala).
- **Abilità 2 — Passo alle Spalle (CD 9 s, variante di Scatto):** **teletrasporto** dietro al nemico più vicino entro 5 U (preavviso 0,3 s), 8 PV; nessun mimetismo.
- **Abilità 3 — Danza dei Pugnali (CD 12 s, variante di Danza):** due pugnali **orbitano** attorno a lei per 2 s: bloccano un proiettile ciascuno e infliggono 6 PV a chi li tocca.
- **Punti di forza:** apre da dietro, forte contro chi si distrae.
- **Debolezze:** corto raggio, nessun mimetismo, controllo nullo.
- **Counterplay:** muoversi con la schiena coperta; aree attorno a sé; il teletrasporto ha preavviso.
- **Complessità di implementazione Unity:** **Media** (teletrasporto mirato, orbitali).

#### B.4.3 Artigli 🆕
- **Aspetto e descrizione:** artigli retrattili su guanti di cuoio, graffi lunghi.
- **Identità tattica:** **inseguimento e frenesia** — pressione costante e anti-cura.
- **Attacco base modificato:** graffi velocissimi (0,3 s), 5 PV, corta portata 2 U; ogni graffio applica **Lacerazione**: −40% alle cure ricevute per 3 s (non si somma).
- **Abilità 1 — Graffio Doppio (CD 5 s, variante di Doppio Fendente):** cono 90° (3 U) in due colpi da 8 PV.
- **Abilità 2 — Balzo del Predatore (CD 9 s, variante di Scatto):** balzo di 5,5 U sul nemico più vicino; se stava canalizzando o caricando, **viene interrotto** (non stordito).
- **Abilità 3 — Frenesia Felina (CD 12 s, variante di Danza):** 4 s: +25% velocità d'attacco e +20% velocità di movimento, ma **+10% danni subiti**.
- **Punti di forza:** insegue, interrompe, soffoca le cure.
- **Debolezze:** danni singoli minimi, esposta durante la frenesia.
- **Counterplay:** punirla durante la frenesia; difese e controlli; restare vicino a compagni.
- **Complessità di implementazione Unity:** **Media** (interruzione, stato anti-cura).

### B.5 Gufo — Mago
- **Categoria:** Mage · **Ruolo:** Fighter (danno a distanza) · **Distanza:** media-lunga (5–10 U).
- **Identità tattica:** padrone del campo con magie arcane; si muove con il volo.
- **Punti di forza:** portata, area, fuga.
- **Debolezze:** poca vita, lunghi preavvisi, vulnerabile a chi lo raggiunge.
- **Schivata 🆕 — *Planata*:** 4 U di volo radente per 0,5 s: **immune a trappole e effetti a terra** durante il volo; nessuna invulnerabilità ai colpi. Ricarica 6 s.

#### B.5.1 Bastone di Cristallo ✅ originale
- **Aspetto e descrizione:** bastone di legno nero con cristallo azzurro luminoso sulla sommità.
- **Identità tattica:** raggi precisi, volo e grandi esplosioni ad area.
- **Attacco base modificato:** sfera di cristallo rapida (0,6 s), 8 PV, gittata 8 U.
- **Abilità 1 — Dardo Arcano (CD 6 s):** raggio di 9 U (preavviso 0,4 s) che attraversa i nemici: 26 PV.
- **Abilità 2 — Volo Mistico (CD 10 s):** volo di 5 U con 0,8 s di invulnerabilità; non attacca durante il volo.
- **Abilità 3 — Esplosione Arcana (CD 14 s):** area r 3,6 U fino a 5 U, **preavviso 1,5 s** visibile a tutti; 32 PV e spinta di 3 U.
- **Punti di forza:** punto di riferimento del mago: portata e fuga.
- **Debolezze:** l'esplosione è molto leggibile; fragile.
- **Counterplay:** uscire dall'esplosione; raggiungerlo fra una abilità e l'altra.
- **Complessità di implementazione Unity:** **Bassa** (v31 ha già queste tre abilità).

#### B.5.2 Scettro 🆕
- **Aspetto e descrizione:** scettro d'argento con sfera lunare, fulmini bianchi.
- **Identità tattica:** **catene e barriere** — danno che salta tra i bersagli e protezione a tempo.
- **Attacco base modificato:** fulmine corto (0,7 s), 6 PV, gittata 6 U, **salta su un secondo bersaglio entro 3 U** (stesso danno).
- **Abilità 1 — Catena di Fulmini (CD 7 s, variante di Dardo):** fulmine che salta fino a 3 bersagli entro 3 U (preavviso 0,3 s), 10 PV ciascuno.
- **Abilità 2 — Passo Lunare (CD 9 s, variante di Volo):** **teletrasporto** di 5 U e, dietro di sé, una **barriera a mezzaluna** (3 U) che blocca proiettili per 1,5 s.
- **Abilità 3 — Tempesta Arcana (CD 14 s, variante di Esplosione):** **zona persistente** r 3 U per 2,4 s con 6 impulsi da 5 PV (preavviso 1,0 s).
- **Punti di forza:** salti di danno, difesa contro ranged, zone.
- **Debolezze:** danni singoli bassi; i fulmini saltano solo se i nemici sono vicini.
- **Counterplay:** distanziarsi fra bersagli; aggirare la barriera; non restare nella zona.
- **Complessità di implementazione Unity:** **Media** (catena, barriera, zona con impulsi).

#### B.5.3 Grimorio 🆕
- **Aspetto e descrizione:** libro rilegato in cuoio rosso con rune d'oro, pagine che si sfogliano da sole.
- **Identità tattica:** **magia lenta e cura di squadra** — ibrido mago/supporto.
- **Attacco base modificato:** pagina-sfera lenta (0,9 s), gittata 7 U, 8 PV, **esplode in piccola area r 1,2 U**.
- **Abilità 1 — Sfera Oscura (CD 8 s, variante di Dardo):** sfera lenta (velocità 4 U/s) fino a 7 U; esplode a contatto r 2,2 U: 28 PV (preavviso: traiettoria visibile).
- **Abilità 2 — Lettura in Volo (CD 12 s, variante di Volo):** si **solleva 1,5 s** (immune a effetti a terra, non attacca) e cura di 20 PV totali gli alleati r 3 U sotto di sé.
- **Abilità 3 — Onda del Sapere (CD 9 s, variante di Esplosione):** cono 80° (5,5 U, preavviso 0,8 s): 24 PV e Rallentamento 25% per 2 s.
- **Punti di forza:** unica opzione di cura del gruppo originale, area affidabile.
- **Debolezze:** tutto lento; cura piccola; richiede posizione sicura.
- **Counterplay:** interrompere/aggredire durante la lettura; la sfera si evita lateralmente.
- **Complessità di implementazione Unity:** **Media** (proiettile esplosivo lento, cura ad area, stato "sollevato").

---

## Parte C — I venti nuovi personaggi

> Per i 20 nuovi personaggi esiste solo il **concept del brief ✅** (nome e titolo). Categoria, ruolo, schivata e tutte le armi sono 🆕 **proposte** da approvare. Nessuna informazione precedente nel repository (⚠️ vedi A.0).

### C.1 Corvo — Cecchino Nero
- **Categoria:** Ranged · **Ruolo:** Assassin · **Distanza:** lunga (8–14 U).
- **Identità tattica:** sceglie un bersaglio e lo elimina da lontano; vive di **precisione, informazione (Segno) e posizione**.
- **Punti di forza:** portata massima, danno concentrato su un solo bersaglio, vede ciò che gli altri non vedono.
- **Debolezze:** fragilissimo da vicino; mentre mira è immobile e leggibile.
- **Schivata 🆕 — *Dissolvenza di Piume*:** scatto di 3 U in qualsiasi direzione che lascia una **nuvola di piume** (r 1,2 U, 1 s) che oscura la vista del bersaglio; nessuna invulnerabilità. Ricarica 7 s.

#### C.1.1 Arco da Cecchino "Becco Nero" 🆕
- **Aspetto e descrizione:** arco lungo nero con impugnatura a becco, corda di tendine, mirino di osso.
- **Identità tattica:** cecchino classico: segna, carica, colpisce.
- **Attacco base modificato:** tiro mirato — tenendo premuto fino a 0,6 s la freccia diventa più veloce; gittata 13 U, 10 PV, cadenza 0,9 s. Un colpo applica **Segno** per 3 s (non si somma).
- **Abilità 1 — Occhio del Corvo (CD 9 s):** area r 1,5 U a distanza massima 12 U (preavviso 0,5 s): chi è dentro viene **Rivelato per 4 s** (anche dietro coperture e in mimetismo).
- **Abilità 2 — Tiro Mirato (CD 8 s):** carica 1,2 s con **linea laser visibile** verso la direzione di tiro (non può muoversi); 28 PV. Contro un bersaglio Segnato la freccia **ignora scudi frontali e coperture leggere**.
- **Abilità 3 — Piume Taglienti (CD 8 s):** difesa ravvicinata: cono 60° (3 U), 3 piume da 6 PV, spinta 1,5 U.
- **Punti di forza:** punisce chi si ferma; informazione per la squadra.
- **Debolezze:** inerme se raggiunto; il Tiro Mirato è molto leggibile.
- **Counterplay:** spezzare la linea di vista, muoversi durante la carica, assalirlo; ostacoli che bloccano la freccia.
- **Complessità di implementazione Unity:** **Media** (Segno/Rivelazione, laser di mira, proiettile che ignora scudi).

#### C.1.2 Archibugio Nero 🆕
- **Aspetto e descrizione:** archibugio da caccia con canna lunga annerita e calcio intagliato.
- **Identità tattica:** **colpo unico, rumoroso e di rottura** — potente ma rivela la posizione.
- **Attacco base modificato:** un solo colpo da 15 PV, cadenza 1,3 s, gittata 10 U, spinta 1 U; **ricarica 0,8 s dopo ogni colpo**. Ogni sparo causa **Boato**: Corvo è visibile con contorno ai nemici entro 10 U per 1,5 s.
- **Abilità 1 — Doppietta (CD 8 s):** due colpi in 0,3 s su cono stretto (15°), gittata 7 U, 12 PV ciascuno.
- **Abilità 2 — Cartuccia Fumogena (CD 11 s):** lancia una fumogena (r 3 U, 2,5 s) fino a 7 U: **dentro il fumo non si può essere bersagliati dalla mira assistita dall'esterno**; i proiettili passano.
- **Abilità 3 — Calcio d'Archibugio (CD 7 s):** colpo in mischia (cono 2 U): 10 PV, spinta di 3 U e stordimento 0,4 s.
- **Punti di forza:** burst, ottima difesa ravvicinata, controllo della vista.
- **Debolezze:** il Boato lo espone; ricarica dopo ogni colpo; poco sostenuto.
- **Counterplay:** avvicinarsi subito dopo il Boato; evitare il cono stretto della Doppietta; sfruttare la ricarica.
- **Complessità di implementazione Unity:** **Media** (ricarica, rivelazione temporanea, zona fumo con regola sulla mira assistita).

#### C.1.3 Cerbottana Avvelenata 🆕
- **Aspetto e descrizione:** lunga canna di bambù con piume nere e dardi intinti in veleno viola.
- **Identità tattica:** **cecchino mobile con veleno e ritardo** — pressione continua, danno nel tempo.
- **Attacco base modificato:** dardo 4 PV, cadenza 0,5 s, gittata 9 U; applica **Veleno** 3 s (4 PV totali, non si somma).
- **Abilità 1 — Dardo Narcotico (CD 9 s):** dardo (preavviso 0,3 s); dopo **1,8 s** il bersaglio è stordito 0,8 s. L'effetto ritardato ha icona sopra la testa; **la pulizia da effetti o una cura lo annulla**.
- **Abilità 2 — Dardo Rivelatore (CD 8 s):** colpisce un bersaglio fino a 11 U: **Rivelazione 5 s** (vede anche attraverso i muri) senza danno.
- **Abilità 3 — Antidoto del Corvo (CD 9 s):** rimuove veleni e danni nel tempo da sé e cura 12 PV in 2 s.
- **Punti di forza:** pressione a distanza, informazione, resistenza ai veleni.
- **Debolezze:** danno diretto basso; Narcotico visibile e rimovibile.
- **Counterplay:** cure o purificazioni; muoversi in copertura; ostruire la linea di vista.
- **Complessità di implementazione Unity:** **Media** (effetti ritardati, stati e pulizie).

### C.2 Camaleonte — Predatore Invisibile
- **Categoria:** Melee con elementi Mage (illusioni) · **Ruolo:** Assassin · **Distanza:** corta (1–5 U).
- **Identità tattica:** **mimetismo e agguato** — fermo diventa quasi invisibile (distorsione nell'aria entro 4 U), sceglie quando apparire. Colpisce con inganni e controllo di posizione.
- **Punti di forza:** agguati, controllo di singolo bersaglio, anti-informazione.
- **Debolezze:** nulla se scoperto; poca vita; danno basso se non da mimetismo.
- **Schivata 🆕 — *Cambio di Tinta*:** diventa invisibile (**Mimetismo**) per 0,8 s e +25% velocità; **nessuna invulnerabilità**. Ricarica 8 s.

#### C.2.1 Pugnale Mimetico 🆕
- **Aspetto e descrizione:** pugnale corto dalla lama scagliata che cambia colore con lo sfondo.
- **Identità tattica:** **assassino da imboscata** — colpisce una volta e sparisce.
- **Attacco base modificato:** pugnalata 7 PV, cadenza 0,4 s, portata 2 U. **Il primo colpo che parte dal Mimetismo applica Silenzio 0,8 s** (invece di danno extra).
- **Abilità 1 — Colpo dall'Ombra (CD 8 s):** balzo silenzioso di 3 U (visibile solo entro 2 U) con 16 PV.
- **Abilità 2 — Sparizione (CD 10 s):** Mimetismo immediato per 2,5 s a velocità ridotta (60%); si rivela attaccando o subendo danno.
- **Abilità 3 — Sangue Freddo (CD 9 s):** **rimuove Marchio e Rivelazione** e rende immuni a nuove Rivelazioni per 1,5 s; +10% velocità.
- **Punti di forza:** apre il combattimento a scelta propria, sfugge alle informazioni.
- **Debolezze:** nessun controllo; punizione immediata se rivelato.
- **Counterplay:** aree di Rivelazione (Lince, Pipistrello, Corvo), restare in gruppo, osservare la distorsione.
- **Complessità di implementazione Unity:** **Media** (mimetismo con visibilità per distanza, silenzio).

#### C.2.2 Frusta di Lingua 🆕
- **Aspetto e descrizione:** lunga frusta muscolare che parte dalla bocca del Camaleonte, con punta adesiva.
- **Identità tattica:** **controllo a media distanza** — prende, trascina, disarma.
- **Attacco base modificato:** scudisciata in linea di 5 U, 6 PV, cadenza 0,6 s, **attira il bersaglio di 0,5 U**.
- **Abilità 1 — Lingua Rapace (CD 9 s):** proiettile in linea fino a 6 U (preavviso 0,5 s): se colpisce, **trascina il bersaglio a 1,5 U da sé**, 10 PV. Si evita o si blocca (bloccato da muri/strutture).
- **Abilità 2 — Schiocco Disarmante (CD 8 s):** cono 120° (3,5 U, preavviso 0,4 s): 8 PV e **Disarmo 1,2 s**.
- **Abilità 3 — Aggancio (CD 10 s):** si aggancia al terreno/ostacolo più vicino entro 7 U e **si trascina fin lì** (scatto 7 U).
- **Punti di forza:** impone la distanza, nega l'attacco base.
- **Debolezze:** abilità bloccabili da strutture; poco burst.
- **Counterplay:** schivare la linea; usare ostacoli; abilità senza attacco base.
- **Complessità di implementazione Unity:** **Media** (proiettile con trascinamento, disarmo, grapple).

#### C.2.3 Bastone Prismatico 🆕
- **Aspetto e descrizione:** bastone con prisma di cristallo cangiante.
- **Identità tattica:** **inganno e illusioni** — il nemico non sa quale sia la vera Camaleonte.
- **Attacco base modificato:** raggio breve (6 U) da 7 PV, cadenza 0,6 s; **ogni illusione attiva spara lo stesso raggio, senza danno**, mimando l'attacco.
- **Abilità 1 — Immagine Speculare (CD 10 s):** crea 2 illusioni per 3 s (1 PV, 0 danno) che si muovono attorno a lei e imitano i suoi movimenti.
- **Abilità 2 — Lampo Cromatico (CD 9 s):** cono 90° (4 U, preavviso 0,5 s): **Accecamento 1,5 s** (visione ridotta a 3 U, mira assistita disattivata), nessun danno.
- **Abilità 3 — Scambio di Colori (CD 10 s):** **scambia posizione** con una delle sue illusioni (fino a 6 U); senza illusioni ne crea una e arretra di 3 U.
- **Punti di forza:** confusione, difesa tramite inganno.
- **Debolezze:** danno basso, vulnerabile ad aree (distruggono tutte le illusioni).
- **Counterplay:** aree, bersagliare chi si muove in modo "reale", rivelazioni.
- **Complessità di implementazione Unity:** **Alta** (illusioni con IA minima, visione ridotta, scambio).

### C.3 Cinghiale — Bombardiere
- **Categoria:** Ranged/Melee ibrido · **Ruolo:** Fighter · **Distanza:** media (3–8 U, tiri ad arco) con cariche brevi.
- **Identità tattica:** **esplosivi** — fa saltare tutto, si propelle con le proprie esplosioni, vive di aree.
- **Punti di forza:** danno ad area, controllo di zona, spostamenti brevi violenti.
- **Debolezze:** tiri prevedibili (archi), lenta ricarica delle abilità, vulnerabile da vicino.
- **Schivata 🆕 — *Rotolo a Palla*:** rotola 4 U; 0,25 s di invulnerabilità; chi viene toccato subisce 5 PV. Ricarica 7 s.

#### C.3.1 Barili Esplosivi 🆕
- **Aspetto e descrizione:** barili di polvere con miccia, legati in cintura e carretto.
- **Identità tattica:** **bombe a tempo** e trappole esplosive.
- **Attacco base modificato:** lancia un barile piccolo ad arco (gittata 6 U, miccia 0,8 s, r 1,5 U), 8 PV, cadenza 0,9 s.
- **Abilità 1 — Barile a Miccia (CD 8 s):** posa un barile a terra; **esplode dopo 2,5 s o se colpito** (da chiunque) r 2,2 U, 18 PV, spinta 2 U. **Ha 15 PV**: si distrugge, scoppia lo stesso.
- **Abilità 2 — Barile Rotolante (CD 9 s):** barile che rotola per 7 U (preavviso 0,4 s) ed esplode al contatto r 2 U, 16 PV.
- **Abilità 3 — Barile di Pece (CD 10 s):** chiazza r 2,5 U per 4 s: **Rallentamento 35%**.
- **Punti di forza:** zona, interruzione dei movimenti, danni ad area.
- **Debolezze:** esplosioni leggibili e distruttibili.
- **Counterplay:** colpire i barili da lontano, uscire dalla zona, evitare le miccie.
- **Complessità di implementazione Unity:** **Media** (oggetti esplosivi con vita e miccia).

#### C.3.2 Trombone 🆕
- **Aspetto e descrizione:** trombone di ottone dalla bocca larga.
- **Identità tattica:** **spazzata corta e violenta** con rinculo che muove il Cinghiale.
- **Attacco base modificato:** scarica a cono 60° (4 U), 12 PV, cadenza 1,0 s; **il rinculo lo spinge indietro di 0,8 U**.
- **Abilità 1 — Scarica Doppia (CD 8 s):** due scariche in 0,3 s, 9 PV ciascuna.
- **Abilità 2 — Colpo di Rinculo (CD 9 s):** scarica a cono e **si lancia indietro di 4 U** (spostamento), 14 PV.
- **Abilità 3 — Pioggia di Piombo (CD 11 s):** lancia in alto una raffica: dopo 1,0 s cade su un'area r 2 U (fino a 7 U), 16 PV.
- **Punti di forza:** ottimo da vicino, mobilità imprevedibile.
- **Debolezze:** inefficace oltre 4 U (tranne Sbarramento); preavvisi chiari.
- **Counterplay:** tenerlo a distanza; schivare la scarica; uscire dall'area dello Sbarramento.
- **Complessità di implementazione Unity:** **Bassa-Media** (coni, auto-spinta).

#### C.3.3 Mazza Chiodata e Mine 🆕
- **Aspetto e descrizione:** mazza di ferro chiodata e borsa piena di mine a molla.
- **Identità tattica:** **trappole e mischia** — controlla il terreno con le mine, carica e detona.
- **Attacco base modificato:** colpo ad arco corto 9 PV, cadenza 0,6 s.
- **Abilità 1 — Mina Chiodata (CD 7 s):** posa una mina (arma in 1 s; massimo 2; visibile entro 2 U); a contatto 20 PV, r 1,5 U.
- **Abilità 2 — Carica a Testa Bassa (CD 10 s):** carica di 6 U (preavviso 0,5 s) che termina con colpo di mazza: 16 PV.
- **Abilità 3 — Detonatore (CD 12 s):** **fa esplodere tutte le sue mine e barili** (spingendolo).
- **Punti di forza:** zone minate, combo di carica e mine.
- **Debolezze:** mine distruttibili; carica con lunga lettura.
- **Counterplay:** cercare le mine (visibili da vicino), spezzare la carica con controllo, distruggere le mine da lontano.
- **Complessità di implementazione Unity:** **Media** (mine persistenti, detonazione remota).

### C.4 Riccio — Ingegnere
- **Categoria:** Ranged ibrido (strumenti) · **Ruolo:** Support · **Distanza:** media (3–7 U).
- **Identità tattica:** **ingegneria meccanica** — torrette, trappole, molle e funi. Controlla il campo e aiuta gli alleati.
- **Punti di forza:** controllo persistente, utilità di squadra.
- **Debolezze:** tempo di preparazione, poca vita, strutture distruggibili.
- **Schivata 🆕 — *Palla di Aculei*:** si chiude a palla per 0,6 s: −70% danni subiti, **riflette 4 PV** agli attaccanti in mischia, si muove al 30%. Ricarica 8 s.

#### C.4.1 Chiave Inglese e Torretta 🆕
- **Aspetto e descrizione:** grossa chiave inglese e zaino con bulloni e ingranaggi.
- **Identità tattica:** **torretta e riparazioni** — presidia un punto.
- **Attacco base modificato:** colpo di chiave 7 PV, portata 2,5 U, cadenza 0,5 s; **riparare una struttura alleata con la chiave** le restituisce 5 PV al colpo.
- **Abilità 1 — Torretta a Balestra (CD 11 s):** schiera una torretta (40 PV, 8 s, massimo 1) che spara 4 PV ogni 0,6 s entro 7 U.
- **Abilità 2 — Saldatura (CD 9 s):** dà agli alleati r 3 U uno **scudo da 20 PV per 3 s** e ripara 30 PV alla torretta.
- **Abilità 3 — Rilocazione (CD 10 s):** **sposta istantaneamente** la torretta in un punto entro 6 U (rimontaggio 0,6 s).
- **Punti di forza:** zona fissa difendibile, supporto in mischia.
- **Debolezze:** torretta fragile, poca vita propria.
- **Counterplay:** distruggere la torretta (40 PV), colpirlo da fuori portata, ignorare e puntare l'ingegnere.
- **Complessità di implementazione Unity:** **Alta** (struttura con IA di tiro, scudi, rilocazione).

#### C.4.2 Kit Trappole 🆕
- **Aspetto e descrizione:** cintura con molle, tagliole e filo spinato.
- **Identità tattica:** **trappole a innesco** — prepara, aspetta, punisce.
- **Attacco base modificato:** lancia chiodi (gittata 6 U, 5 PV, cadenza 0,5 s).
- **Abilità 1 — Morsa a Scatto (CD 9 s):** si arma in 1,2 s, visibile entro 2 U; **radice 1,0 s**.
- **Abilità 2 — Trappola a Molla (CD 9 s):** quando calpestata **lancia il bersaglio di 3 U** nella direzione di posa.
- **Abilità 3 — Filo Spinato (CD 11 s):** linea di 5 U per 6 s: Rallentamento 30% e 3 PV/s a chi la tocca. Massimo 1 attiva.
- **Punti di forza:** zone di rifiuto, preparazione.
- **Debolezze:** nessuna mobilità; trappole visibili da vicino.
- **Counterplay:** esplorare, distruggere trappole con danni/ad area, aggirare.
- **Complessità di implementazione Unity:** **Media** (entità trigger, spinta).

#### C.4.3 Molle e Ingranaggi 🆕
- **Aspetto e descrizione:** guanto a molla e una ruota dentata che ronza.
- **Identità tattica:** **mobilità di squadra e controllo dello spazio** — porta gli alleati dove servono.
- **Attacco base modificato:** pugno a molla 6 PV, portata 2,5 U, cadenza 0,5 s, spinta 1 U.
- **Abilità 1 — Trampolino (CD 10 s):** piattaforma (r 1 U, 5 s): chi la calpesta è **lanciato di 5 U** in direzione di posa (alleati e nemici).
- **Abilità 2 — Cavo d'Acciaio (CD 10 s):** collega un alleato entro 7 U per 3 s: entrambi +15% velocità; può **attirare l'alleato** a sé.
- **Abilità 3 — Scudo a Molla (CD 11 s):** barriera di 2 U larga per 3 s che **spinge indietro di 2 U** chi la tocca (nessun danno).
- **Punti di forza:** riposizionamento della squadra, anti-aggressione.
- **Debolezze:** nessun danno diretto significativo.
- **Counterplay:** non entrare nei trampolini; distruggere le strutture; ignorare il supporto e puntarlo.
- **Complessità di implementazione Unity:** **Media-Alta** (lanci e collegamenti con alleati).

### C.5 Lince — Cacciatore
- **Categoria:** Ranged · **Ruolo:** Fighter · **Distanza:** media (4–9 U).
- **Identità tattica:** **inseguitore** — traccia, intrappola, smaschera. È il contromisura dei personaggi furtivi.
- **Punti di forza:** informazione, controllo mobile, vince contro mimetismo.
- **Debolezze:** danno concentrato basso; richiede lettura del bersaglio.
- **Schivata 🆕 — *Balzo Felino*:** balzo di 4,5 U che **supera ostacoli bassi**; atterraggio silenzioso (non rivela); nessuna invulnerabilità. Ricarica 6 s.

#### C.5.1 Giavellotti 🆕
- **Aspetto e descrizione:** fascio di giavellotti con punta d'osso e cinghia a tracolla.
- **Identità tattica:** **lanci richiamabili** — gioca con i giavellotti conficcati a terra.
- **Attacco base modificato:** lancio 10 PV, gittata 8 U, cadenza 0,7 s; il giavellotto **resta conficcato 4 s** (visibile).
- **Abilità 1 — Lancio Doppio (CD 7 s):** due giavellotti paralleli (8 U): 10 PV ciascuno.
- **Abilità 2 — Giavellotto Inchiodante (CD 9 s):** carica 0,5 s: 18 PV e **radice 0,8 s** se colpisce.
- **Abilità 3 — Richiamo (CD 8 s):** tutti i giavellotti conficcati **tornano al Lince in linea retta**, 8 PV ciascuno ai bersagli lungo il percorso.
- **Punti di forza:** zone create dai giavellotti, doppio colpo di andata e ritorno.
- **Debolezze:** richiede piazzamento; pochi giavellotti disponibili.
- **Counterplay:** muoversi fuori dalle linee; interrompere la fase di richiamo spezzando la posizione del Lince.
- **Complessità di implementazione Unity:** **Media** (proiettili persistenti e richiamabili).

#### C.5.2 Reti e Bolas 🆕
- **Aspetto e descrizione:** reti di corda e bolas con sfere di piombo.
- **Identità tattica:** **cattura e controllo** a media distanza.
- **Attacco base modificato:** lancia bolas (7 U): 5 PV e **Rallentamento 20% per 1 s**.
- **Abilità 1 — Rete Pesante (CD 10 s):** rete ad arco, atterra dopo 0,6 s in r 1,8 U: **radice 1,0 s**.
- **Abilità 2 — Bolas Rotanti (CD 8 s):** linea di 6 U: **trascina il primo bersaglio di 2,5 U verso il Lince**, 8 PV.
- **Abilità 3 — Occhio Felino (CD 11 s):** per 3 s **rivela tutti i nemici entro 8 U** (mimetismo incluso) e dà +20% velocità.
- **Punti di forza:** contro assassini furtivi, controllo.
- **Debolezze:** danno basso; abilità evitabili.
- **Counterplay:** schivare la rete durante la caduta (0,6 s); non restare vicino alle linee.
- **Complessità di implementazione Unity:** **Media**.

#### C.5.3 Archetto da Tracciatore 🆕
- **Aspetto e descrizione:** arco corto da caccia con frecce a punta luminosa.
- **Identità tattica:** **tracciamento** — la squadra vede dove vanno i nemici.
- **Attacco base modificato:** freccia 6 PV, gittata 9 U, cadenza 0,5 s, lascia **Traccia**: il bersaglio è visibile per 3 s e lascia impronte luminose.
- **Abilità 1 — Freccia Tracciante (CD 8 s):** **Marchio 5 s**: bersaglio visibile attraverso muri e percorso evidenziato.
- **Abilità 2 — Salva a Ventaglio (CD 8 s):** cono 60° (5 U), 4 frecce da 6 PV.
- **Abilità 3 — Appostamento (CD 11 s):** 2 s fermo: +30% gittata, immune alle spinte.
- **Punti di forza:** informazione di squadra, caccia agli evasivi.
- **Debolezze:** fermo durante l'Appostamento.
- **Counterplay:** rompere la linea di vista, sfruttare gli attimi fra le raffiche.
- **Complessità di implementazione Unity:** **Bassa-Media**.

### C.6 Tartaruga — Bastione
- **Categoria:** Melee · **Ruolo:** Tank · **Distanza:** corta (1–3 U).
- **Identità tattica:** **fortezza che cammina** — decide dove passa e dove no.
- **Punti di forza:** difesa elevatissima, controllo di spazio, protezione degli alleati.
- **Debolezze:** è la più lenta; poco danno; subisce molto da stati che la rallentano ancora.
- **Schivata 🆕 — *Ritrazione*:** per 0,5 s si ritira nel guscio: **invulnerabile ma immobile e senza azioni**. Ricarica 10 s.

#### C.6.1 Scudo-Guscio 🆕
- **Aspetto e descrizione:** metà guscio fissata al braccio con bordo di ferro.
- **Identità tattica:** **muro personale** — blocca e protegge.
- **Attacco base modificato:** colpo di scudo 7 PV, portata 2 U, cadenza 0,7 s, spinta 0,6 U; durante l'attacco il guscio resta davanti (−30% danni frontali).
- **Abilità 1 — Muro di Guscio (CD 11 s):** pianta una parete (3 U larga, 60 PV, 3 s) che blocca proiettili e movimento; lei si muove al 40%.
- **Abilità 2 — Tana (CD 12 s):** 1,5 s di rifugio: −70% danni, immobile, **riflette 3 PV** agli attaccanti.
- **Abilità 3 — Rotolamento (CD 10 s):** 1,2 s di corsa a guscio al 70% velocità: **spinge di lato** i nemici piccoli, immune alle spinte.
- **Punti di forza:** protezione, avanzata sicura, copertura.
- **Debolezze:** lenta; i muri si distruggono.
- **Counterplay:** distruggere il muro; evitarla con mobilità; non attaccare durante la Tana (è inutile).
- **Complessità di implementazione Unity:** **Media** (strutture con vita, riflesso).

#### C.6.2 Lancia-Torre 🆕
- **Aspetto e descrizione:** picca lunghissima con base pesante e stendardo.
- **Identità tattica:** **negazione dello spazio** con portata enorme.
- **Attacco base modificato:** affondo lungo (4 U), 9 PV, cadenza 0,9 s.
- **Abilità 1 — Palizzata (CD 11 s):** tre picche emergono in linea (3 U) dopo 0,6 s; bloccano il movimento 4 s; chi tocca subisce 6 PV una volta.
- **Abilità 2 — Parapetto (CD 10 s):** per 3 s assorbe i **proiettili frontali** (arco 4 U) a protezione degli alleati dietro; si muove al 30%.
- **Abilità 3 — Sbarramento (CD 12 s):** zona r 4 U per 3 s attorno a lei: **Rallentamento 25%**.
- **Punti di forza:** blocca accessi, protegge i ranged alleati.
- **Debolezze:** danno basso; strutture distruggibili; molto lenta.
- **Counterplay:** aggirare, colpire dall'alto/lato, abilità ad area.
- **Complessità di implementazione Unity:** **Media**.

#### C.6.3 Campana da Guerra 🆕
- **Aspetto e descrizione:** grande campana di bronzo portata con catena e batacchio.
- **Identità tattica:** **tank di supporto** — interrompe, rinfranca, protegge.
- **Attacco base modificato:** colpo di campana 8 PV, portata 2 U, cadenza 0,8 s; **interrompe i lanci in corso** del bersaglio.
- **Abilità 1 — Rintocco (CD 9 s):** onda r 3 U (preavviso 0,4 s): 5 PV e **interruzione** di canalizzazioni e preparazioni.
- **Abilità 2 — Richiamo alle Armi (CD 11 s):** alleati r 5 U: +20% velocità per 2 s e **rimozione dei rallentamenti**.
- **Abilità 3 — Campana di Guardia (CD 12 s):** installa una campana per 5 s: ogni 2 s dà agli alleati r 3 U uno **scudo da 12 PV** (3 impulsi).
- **Punti di forza:** supporto in prima linea, antilanci.
- **Debolezze:** nessun controllo duro; la campana è distruggibile.
- **Counterplay:** distruggere la campana; evitare le abilità di canalizzazione quando è vicina.
- **Complessità di implementazione Unity:** **Media**.

### C.7 Pipistrello — Cantore Oscuro
- **Categoria:** Mage · **Ruolo:** Support (offensivo) · **Distanza:** media (4–9 U).
- **Identità tattica:** **disturbo, informazione e rubare vita** — rende la vita impossibile ai nemici invece di curare. (Distinto da Elefante, difensivo: vedi Parte D.5.)
- **Punti di forza:** silenzio, rivelazione, drenaggio.
- **Debolezze:** danno diretto basso; fragile; abilità a bersaglio vicino.
- **Schivata 🆕 — *Volo Radente*:** volo di 4 U con 0,2 s di invulnerabilità; l'**eco** rivela i nemici entro 6 U per 1 s. Ricarica 7 s.

#### C.7.1 Liuto Funebre 🆕
- **Aspetto e descrizione:** liuto a forma di ala di pipistrello, corde nere.
- **Identità tattica:** **zone sonore** — silenzia, rivela, rallenta.
- **Attacco base modificato:** onda sonora a cono breve (4 U), 6 PV, **Rallentamento 15% per 1 s**, cadenza 0,7 s.
- **Abilità 1 — Nota Stonata (CD 8 s):** cono 60° (5 U): 10 PV e **Silenzio 1,0 s**.
- **Abilità 2 — Eco Rivelatore (CD 10 s):** impulso r 8 U: **rivela tutti** (mimetismo incluso) per 3 s.
- **Abilità 3 — Ninna Nanna Funebre (CD 12 s):** zona r 3 U (fino a 7 U) per 2,5 s: Rallentamento 35%.
- **Punti di forza:** contro assassini e incantatori.
- **Debolezze:** danno basso; richiede posizione sicura.
- **Counterplay:** uscire dai coni; abilità senza lancio; attaccarlo per primo.
- **Complessità di implementazione Unity:** **Media**.

#### C.7.2 Flauto Ipnotico 🆕
- **Aspetto e descrizione:** flauto d'osso con note che fluttuano come fumo.
- **Identità tattica:** **controllo di singolo bersaglio** — incanta, dissolve, fugge.
- **Attacco base modificato:** tre note in ventaglio stretto (3 PV ciascuna, gittata 7 U, cadenza 0,8 s).
- **Abilità 1 — Melodia Ipnotica (CD 10 s):** cast 0,8 s su un bersaglio entro 7 U: **incanto 0,8 s** (cammina verso di lui; si può comunque attaccare; **il danno ricevuto lo spezza**).
- **Abilità 2 — Trillo Acuto (CD 9 s):** impulso r 3 U: 8 PV e **dissolve uno scudo** attivo.
- **Abilità 3 — Fuga di Note (CD 10 s):** vola indietro di 4 U lasciando una zona r 2 U per 2 s con Rallentamento 25%.
- **Punti di forza:** rompe gli scudi, ferma i caricatori.
- **Debolezze:** incanto breve e spezzabile; danni bassi.
- **Counterplay:** colpire l'incantato spezza l'effetto; evitare il cast da 0,8 s.
- **Complessità di implementazione Unity:** **Media-Alta** (incanto con movimento forzato).

#### C.7.3 Violino Spettrale 🆕
- **Aspetto e descrizione:** violino traslucido con archetto di luce verde.
- **Identità tattica:** **drenaggio e sostegno** — ruba vita e la passa.
- **Attacco base modificato:** **fascio canalizzato** (tenendo premuto) di 5 U: 4 PV ogni 0,4 s, **cura il Pipistrello del 40% del danno inflitto**.
- **Abilità 1 — Arcata Drenante (CD 9 s):** collega un bersaglio entro 6 U per 1,5 s: 15 PV totali e cura equivalente; si rompe oltre 7 U o senza linea di vista.
- **Abilità 2 — Vibrato (CD 8 s):** cono 70° (5 U): 12 PV e Rallentamento 30% per 2 s.
- **Abilità 3 — Danza Macabra (CD 12 s):** 3 s di **+10% furto di vita** per alleati entro 4 U.
- **Punti di forza:** autosufficienza, sostegno di squadra.
- **Debolezze:** deve restare vicino al bersaglio (collegamento).
- **Counterplay:** rompere la linea di vista; distanziarsi oltre 7 U; interrompere con controllo.
- **Complessità di implementazione Unity:** **Media**.

### C.8 Tasso — Martello di Ferro
- **Categoria:** Melee · **Ruolo:** Tank · **Distanza:** corta (1–4 U).
- **Identità tattica:** **fabbro da guerra** — erige strutture di ferro e lega i nemici. Differenza da Mangusta: **strutture e controllo del campo**, non duello (Parte D.5).
- **Punti di forza:** strutture, catene, resistenza.
- **Debolezze:** lento, strutture distruggibili, poca mobilità.
- **Schivata 🆕 — *Scavata*:** si infila nel terreno per 0,4 s (**non bersagliabile**) e riemerge entro 3 U, lasciando un piccolo cumulo (0,5 U). Ricarica 8 s.

#### C.8.1 Martello da Forgia e Incudine 🆕
- **Aspetto e descrizione:** martello da fabbro e incudine portatile sulla schiena.
- **Identità tattica:** **strutture utili** — copertura, danno nel tempo, protezione.
- **Attacco base modificato:** martellata 10 PV, arco 90°, cadenza 0,7 s.
- **Abilità 1 — Incudine (CD 11 s):** posa un'incudine (60 PV, 6 s) che funge da copertura; **colpirla** con l'attacco base genera un'onda in linea (4 U): 12 PV.
- **Abilità 2 — Ferro Rovente (CD 10 s):** per 4 s l'attacco base applica **Bruciatura 3 s** (non si somma).
- **Abilità 3 — Armatura Forgiata (CD 12 s):** scudo da 35 PV per 4 s; chi lo colpisce in mischia subisce 4 PV di rimbalzo.
- **Punti di forza:** copertura, danno nel tempo.
- **Debolezze:** incudine statica.
- **Counterplay:** distruggere l'incudine; non attaccare l'armatura in mischia.
- **Complessità di implementazione Unity:** **Media** (strutture, onda dall'incudine).

#### C.8.2 Tenaglie e Catene 🆕
- **Aspetto e descrizione:** grandi tenaglie da forgia e catene tintinnanti.
- **Identità tattica:** **cattura e controllo del posizionamento**.
- **Attacco base modificato:** frustata di catena in linea (3,5 U), 7 PV, cadenza 0,6 s, attira di 0,5 U.
- **Abilità 1 — Catena d'Ancoraggio (CD 10 s):** lega un bersaglio a un punto: non può allontanarsi oltre 4 U per 2,5 s (si può spezzare con distanza e danno).
- **Abilità 2 — Presa di Tenaglia (CD 9 s):** afferra un bersaglio entro 2,5 U (preavviso 0,4 s) e lo **lancia 3 U dietro di sé**: 12 PV.
- **Abilità 3 — Cintura di Catene (CD 11 s):** catene rotanti r 3 U per 2 s: **bloccano proiettili** e infliggono 5 PV.
- **Punti di forza:** isola un bersaglio dal gruppo, difesa anti-proiettili.
- **Debolezze:** abilità a corto raggio; la presa è leggibile.
- **Counterplay:** schivare la presa; spezzare l'ancoraggio; aggirare.
- **Complessità di implementazione Unity:** **Media**.

#### C.8.3 Piccone Minatore 🆕
- **Aspetto e descrizione:** piccone di ferro con lanterna appesa.
- **Identità tattica:** **scavo e terreno** — anti-trappole e creazione di crateri.
- **Attacco base modificato:** picconata 9 PV, cadenza 0,7 s; **distrugge istantaneamente trappole, mine, illusioni e strutture leggere nemiche**.
- **Abilità 1 — Spuntone di Roccia (CD 9 s):** linea di 6 U (preavviso 0,7 s): 18 PV e **sollevamento 0,6 s**.
- **Abilità 2 — Crollo (CD 11 s):** zona r 2,5 U fino a 5 U (preavviso 1,0 s): 16 PV e macerie con Rallentamento 30% per 3 s.
- **Abilità 3 — Puntello (CD 10 s):** innalza un muro di sostegno (2 U larghezza, 50 PV, 5 s).
- **Punti di forza:** contro Riccio, Cinghiale, Camaleonte; terreno.
- **Debolezze:** nessun controllo duro; lento.
- **Counterplay:** muoversi fuori dalle linee; distruggere il muro; usare abilità senza trappole.
- **Complessità di implementazione Unity:** **Media**.

### C.9 Ghiottone — Berserker
- **Categoria:** Melee · **Ruolo:** Fighter · **Distanza:** corta (1–3 U).
- **Identità tattica:** **brawler implacabile** — vive del combattimento ravvicinato, recupera vita colpendo, non si lascia rallentare quando è in furia.
- **Punti di forza:** autosostentamento, pressione, resistenza ai rallentamenti.
- **Debolezze:** nessuna arma a distanza, movimento in linea retta prevedibile, nessuna fuga.
- **Schivata 🆕 — *Ringhio*:** per 0,5 s resta fermo e si irrigidisce: **rimuove rallentamenti e radici** all'inizio e riduce i danni del 50%; non si sposta. Ricarica 8 s.

#### C.9.1 Mannaia Spezzaossa 🆕
- **Aspetto e descrizione:** mannaia larga da macellaio con lama dentellata e manico avvolto in pelle.
- **Identità tattica:** **colpo singolo che fa sanguinare** e premia chi insegue il ferito.
- **Attacco base modificato:** fendente pesante 11 PV, cadenza 0,8 s, portata 2,5 U; applica **Sanguinamento** 3 s (4 PV totali).
- **Abilità 1 — Balzo Famelico (CD 9 s):** balzo di 5 U su un bersaglio (preavviso 0,4 s), 14 PV; **se il bersaglio sanguina recupera 8 PV** (valore fisso).
- **Abilità 2 — Furia Cieca (CD 11 s):** 3 s di +25% velocità d'attacco e **immunità ai rallentamenti**, ma **+10% danni subiti**.
- **Abilità 3 — Ruggito (CD 10 s):** impulso r 3 U (preavviso 0,5 s): 6 PV, spinta 1,5 U e Rallentamento 25% per 2 s.
- **Punti di forza:** sostegno proprio, punisce i fuggitivi che sanguinano.
- **Debolezze:** si espone molto nella Furia; il balzo è telegrafato.
- **Counterplay:** evitare lo scontro prolungato; cure per annullare il sanguinamento; sfruttare il +10% danni in Furia.
- **Complessità di implementazione Unity:** **Bassa-Media** (sanguinamento già come DoT, cura condizionata).

#### C.9.2 Pugni di Ferro 🆕
- **Aspetto e descrizione:** guanti di ferro pesanti con nocche chiodate.
- **Identità tattica:** **boxe da risse** — colpi rapidi che tengono il nemico "alla giusta distanza".
- **Attacco base modificato:** jab velocissimi (0,35 s), 5 PV, portata 2 U; **ogni colpo spinge di 0,3 U** il bersaglio (lo tiene alla distanza giusta).
- **Abilità 1 — Raffica di Pugni (CD 8 s):** canalizzazione 1,2 s in linea (2,5 U): 4 colpi da 5 PV; velocità 50%.
- **Abilità 2 — Gancio Montante (CD 10 s):** gancio ravvicinato (preavviso 0,4 s) che **solleva 0,6 s**: 14 PV.
- **Abilità 3 — Guardia Pugilistica (CD 9 s):** 1,2 s di guardia: −60% danni frontali; il primo colpo di mischia subìto viene **restituito** con 8 PV.
- **Punti di forza:** tempo di reazione corto, guardia che premia.
- **Debolezze:** distanza corta, nessuna mobilità.
- **Counterplay:** tenerlo a distanza; colpirlo alle spalle durante la guardia; aree.
- **Complessità di implementazione Unity:** **Media**.

#### C.9.3 Falce da Mietitura 🆕
- **Aspetto e descrizione:** falce da campo lunga, lama curva e arrugginita.
- **Identità tattica:** **spazzata e riscossione** — colpisce molti, recupera vita sui folti.
- **Attacco base modificato:** spazzata 180° (3,5 U), 9 PV, cadenza 0,9 s.
- **Abilità 1 — Mietitura (CD 9 s):** spazzata 270° (preavviso 0,6 s): 16 PV; **recupera 3 PV per nemico colpito** (massimo 3).
- **Abilità 2 — Falce Lanciata (CD 8 s):** lancia la falce (7 U) che **ritorna**, colpendo due volte (10 PV ciascuna).
- **Abilità 3 — Mantello Lacero (CD 11 s):** 3 s: ogni colpo di mischia subìto **rimanda 3 PV** all'aggressore; +15% velocità.
- **Punti di forza:** forte contro gruppi, buona sostenibilità.
- **Debolezze:** la falce lanciata lo lascia senza arma per 1 s (non può usare l'attacco base).
- **Counterplay:** separarsi; evitare la spazzata a 270°; usare ranged.
- **Complessità di implementazione Unity:** **Media**.

### C.10 Donnola — Lama Silenziosa
- **Categoria:** Melee · **Ruolo:** Assassin · **Distanza:** corta (1–4 U).
- **Identità tattica:** **velocità e interruzione** — rapida, sfuggente, *senza mimetismo*. Ruba il momento in cui l'avversario prepara un'abilità. (Distinta da Camaleonte: nessuna invisibilità, solo mobilità e interruzioni.)
- **Punti di forza:** mobilità, interruzioni, caccia ai lanciatori.
- **Debolezze:** nessuna vita extra, nessuno stealth, danni bassi sui tank.
- **Schivata 🆕 — *Guizzo*:** **due cariche** da 2,5 U ciascuna con 0,25 s di invulnerabilità; ogni carica si ricarica in 6 s.

#### C.10.1 Stiletto Silenzioso 🆕
- **Aspetto e descrizione:** stiletto sottile e nero, quasi senza riflessi.
- **Identità tattica:** **interrompere i lanciatori**.
- **Attacco base modificato:** stoccata 6 PV, cadenza 0,35 s, portata 2,5 U; **colpire chi sta canalizzando o preparando un'abilità la interrompe**.
- **Abilità 1 — Fendente Zittente (CD 8 s):** scatto di 4 U che attraversa i nemici (preavviso 0,3 s): 12 PV e **Silenzio 1,0 s** al primo colpito.
- **Abilità 2 — Gomitata (CD 7 s):** colpo corto (1,5 U): 6 PV, spinta di 2 U, **interrompe**.
- **Abilità 3 — Passo Lesto (CD 10 s):** 2,5 s di +35% velocità e **rimozione dei rallentamenti**.
- **Punti di forza:** punisce incantatori e canalizzatori.
- **Debolezze:** inutile contro chi non prepara; vulnerabile se agganciata.
- **Counterplay:** abilità istantanee; difendere i lanciatori; controlli.
- **Complessità di implementazione Unity:** **Media** (interruzione e silenzio).

#### C.10.2 Falcetto e Catena 🆕
- **Aspetto e descrizione:** falcetto affilato con catena che si svolge.
- **Identità tattica:** **legare i bersagli mobili** — nega scatti e salti.
- **Attacco base modificato:** frustata in linea (4 U) 6 PV, cadenza 0,5 s.
- **Abilità 1 — Catena Avvolgente (CD 9 s):** lancia la catena (5 U): il bersaglio subisce **Legame 1,5 s** (non può usare scatti, salti, teletrasporti) e Rallentamento 40%.
- **Abilità 2 — Falcetto Vorticante (CD 8 s):** rotazione r 3 U (preavviso 0,3 s): 10 PV.
- **Abilità 3 — Strattone (CD 10 s):** se un bersaglio è legato, **si trascina fino a lui** (5 U).
- **Punti di forza:** anti-mobilità: contro Volpe, Mangusta, Camaleonte.
- **Debolezze:** se non incatena, poco impatto.
- **Counterplay:** schivare la catena; rimuovere con pulizia; restare in gruppo.
- **Complessità di implementazione Unity:** **Media** (stato Legame, trascinamento).

#### C.10.3 Lame da Tana 🆕
- **Aspetto e descrizione:** due lame cortissime a punta di sega.
- **Identità tattica:** **colpisci e torna a casa** — segna un punto e ci ritorna.
- **Attacco base modificato:** doppio taglio 5 PV, cadenza 0,3 s, portata 2 U.
- **Abilità 1 — Salto di Tana (CD 7 s):** salto di 4 U sopra ostacoli; atterra con un taglio r 1,8 U da 8 PV.
- **Abilità 2 — Ritorno alla Tana (CD 10 s):** segna la posizione; dopo 2,5 s (o riattivando) **torna lì** istantaneamente e recupera 8 PV.
- **Abilità 3 — Sciame di Lame (CD 9 s):** tre lame a ventaglio (5 U), 6 PV ciascuna.
- **Punti di forza:** ingaggio e ritiro sicuri.
- **Debolezze:** il ritorno è prevedibile (il segno è visibile a terra).
- **Counterplay:** inseguirla verso il segno prima del ritorno; colpire il segno (non fa nulla, ma si vede).
- **Complessità di implementazione Unity:** **Media**.

### C.11 Gorilla — Colosso
- **Categoria:** Melee · **Ruolo:** Tank · **Distanza:** corta (1–3 U).
- **Identità tattica:** **forza bruta** — afferra, scaglia, sposta. Mette gli avversari dove vuole. (Distinto da Orso: nessuna postura difensiva "di muro", ma **prese, lanci e provocazioni**.)
- **Punti di forza:** vita enorme, controllo con prese e spinte.
- **Debolezze:** lento, nessuna distanza.
- **Schivata 🆕 — *Salto Pesante*:** salto di 3 U con 0,25 s di invulnerabilità in volo; all'atterraggio un'onda r 1,5 U spinge di 1 U. Ricarica 8 s.

#### C.11.1 Guanti Colossali 🆕
- **Aspetto e descrizione:** guantoni di ferro enormi con nocche d'acciaio.
- **Identità tattica:** **prese e lanci**.
- **Attacco base modificato:** pugno lento 12 PV, cadenza 0,9 s, portata 2,5 U, spinta 1,2 U.
- **Abilità 1 — Afferra e Scaglia (CD 10 s):** presa entro 2,5 U (preavviso 0,5 s), lancia il bersaglio a 5 U: 14 PV; il bersaglio non agisce per 0,5 s.
- **Abilità 2 — Pestone (CD 9 s):** onda r 2,8 U (preavviso 0,8 s): 18 PV e Rallentamento 30% per 2 s.
- **Abilità 3 — Battito sul Petto (CD 12 s):** rimuove un controllo duro in corso e per 2,5 s riduce i danni subiti del 30%.
- **Punti di forza:** toglie bersagli dal combattimento, resistente.
- **Debolezze:** prese telegrafate; nessuna distanza.
- **Counterplay:** evitare la presa durante il preavviso; restare lontani; usare scudi di squadra.
- **Complessità di implementazione Unity:** **Media-Alta** (presa con spostamento controllato).

#### C.11.2 Tronco da Guerra 🆕
- **Aspetto e descrizione:** tronco d'albero scheggiato brandito a due mani.
- **Identità tattica:** **bulldozer** — spazza e spinge.
- **Attacco base modificato:** spazzata larga 160° (3,5 U), 12 PV, cadenza 1,0 s, spinta 1,5 U.
- **Abilità 1 — Spazzata (CD 9 s):** spazzata 220° (preavviso 0,8 s): 16 PV e spinta 2,5 U.
- **Abilità 2 — Tronco Rotolante (CD 9 s):** lancia un tronco che rotola 8 U spostando i nemici di lato: 12 PV; **resta come ostacolo per 3 s**.
- **Abilità 3 — Spinta del Colosso (CD 10 s):** per 3 s avanza al 60% **spingendo** chi gli sta davanti (5 PV al contatto); chi viene spinto contro un muro è stordito 0,4 s.
- **Punti di forza:** pulisce corridoi, protegge allineamenti.
- **Debolezze:** lento; aggirabile.
- **Counterplay:** evitare il corridoio; aggirarlo; superare il tronco.
- **Complessità di implementazione Unity:** **Media**.

#### C.11.3 Macigno e Catena 🆕
- **Aspetto e descrizione:** macigno legato a una grossa catena, che il Gorilla ruota come una fionda.
- **Identità tattica:** **pressione da media distanza** e provocazione.
- **Attacco base modificato:** lancia un sasso (6 U), 8 PV, cadenza 1,0 s.
- **Abilità 1 — Macigno (CD 9 s):** solleva e lancia un macigno (cast 0,6 s) su un'area r 1,8 U entro 7 U (preavviso 0,8 s): 20 PV.
- **Abilità 2 — Fionda di Catena (CD 10 s):** ruota il macigno r 3 U per 1,4 s: 3 colpi da 7 PV; movimento 40%.
- **Abilità 3 — Sfida del Colosso (CD 12 s):** 2,5 s: **la mira assistita e i proiettili guidati nemici lo preferiscono**; riduce i suoi danni inflitti del 25%.
- **Punti di forza:** protegge gli alleati dalle abilità guidate.
- **Debolezze:** inutile contro tiri non guidati; la Sfida non obbliga.
- **Counterplay:** mirare a mano; ignorare la provocazione; evitare il macigno.
- **Complessità di implementazione Unity:** **Media** (preferenza di bersaglio).

### C.12 Mangusta — Duellante
- **Categoria:** Melee · **Ruolo:** Fighter · **Distanza:** corta (1–3 U).
- **Identità tattica:** **duello uno contro uno** — tempo, posizione e risposte precise. Nessuna struttura (a differenza di Tasso), nessuna forza bruta: **lettura e riflessi**.
- **Punti di forza:** forte contro un bersaglio solo, ottima mobilità laterale.
- **Debolezze:** debole contro più nemici e aree; poca vita.
- **Schivata 🆕 — *Controguizzo*:** scatto di 3 U **attraverso** il nemico più vicino scambiando posizione (finisce alle sue spalle), 0,25 s di invulnerabilità; senza nemici scatta in avanti. Ricarica 6 s.

#### C.12.1 Sciabola da Duello 🆕
- **Aspetto e descrizione:** sciabola sottile con guardia a coppa.
- **Identità tattica:** **parata e risposta** su un bersaglio solo.
- **Attacco base modificato:** fendente rapido 8 PV, cadenza 0,45 s, arco 100°.
- **Abilità 1 — Parata e Risposta (CD 8 s):** finestra 0,5 s: se subisce un colpo di mischia **annulla il colpo e scatta alle spalle dell'attaccante** infliggendo 14 PV.
- **Abilità 2 — Affondo Rapido (CD 6 s):** affondo di 4 U (preavviso 0,3 s): 14 PV.
- **Abilità 3 — Passo Danzante (CD 9 s):** 2,5 s: +30% velocità e **−25% danni dal nemico più vicino**.
- **Punti di forza:** duello, gestione dell'avversario unico.
- **Debolezze:** contro gruppi e ranged la parata non funziona.
- **Counterplay:** attacchi a distanza e aree; finte nei tempi di recupero (1,0 s a vuoto).
- **Complessità di implementazione Unity:** **Media**.

#### C.12.2 Fioretto Lungo 🆕
- **Aspetto e descrizione:** fioretto lunghissimo con elsa ornata.
- **Identità tattica:** **distanza e colpo e fuga**.
- **Attacco base modificato:** stoccata in linea (3,5 U) 8 PV, cadenza 0,5 s.
- **Abilità 1 — Stoccata e Ritirata (CD 7 s):** affondo di 4 U poi balzo indietro di 3 U: 12 PV.
- **Abilità 2 — Scatto Frontale (CD 8 s):** affondo di 5 U (preavviso 0,3 s): 16 PV; 0,5 s di recupero scoperto.
- **Abilità 3 — Contratempo (CD 10 s):** finestra 0,4 s: se un nemico le scatta addosso, lo **interrompe** e si sposta di lato di 2 U.
- **Punti di forza:** anti-scatto, controllo della distanza.
- **Debolezze:** recupero scoperto dopo lo scatto.
- **Counterplay:** abilità senza scatto; punire il recupero.
- **Complessità di implementazione Unity:** **Media**.

#### C.12.3 Mantello e Daga 🆕
- **Aspetto e descrizione:** mantello pesante nella sinistra, daga lunga nella destra.
- **Identità tattica:** **inganno e deviazione**.
- **Attacco base modificato:** colpo di daga 7 PV, cadenza 0,4 s, portata 2 U.
- **Abilità 1 — Mantello Deflettore (CD 9 s):** finestra 1,2 s: **riflette il primo proiettile** subito verso il mittente.
- **Abilità 2 — Finta e Colpo (CD 8 s):** mostra per 0,4 s un'indicatore falso verso una direzione, poi attacca in cono 90° (3 U) in un'altra: 14 PV.
- **Abilità 3 — Daga Lanciata (CD 7 s):** lancia la daga (6 U): 12 PV.
- **Punti di forza:** contro ranged singoli e abilità guidate.
- **Debolezze:** il riflesso copre un solo proiettile.
- **Counterplay:** aree, proiettili multipli, aspettare la fine della finestra.
- **Complessità di implementazione Unity:** **Media** (riflesso di proiettili).

### C.13 Puzzola — Dispensatore
- **Categoria:** Ranged ibrido (Mage/alchimia) · **Ruolo:** Support · **Distanza:** media (3–7 U).
- **Identità tattica:** **alchimista** — dispensa pozioni agli amici e gas ai nemici. Controlla gli spazi con nuvole.
- **Punti di forza:** zone di aiuto e disturbo, versatile.
- **Debolezze:** fragile; le nuvole sono leggibili.
- **Schivata 🆕 — *Nube di Fuga*:** saltello di 2,5 U che lascia una **nube puzzolente** (r 1,5 U, 2 s) con Rallentamento 20%. Ricarica 7 s.

#### C.13.1 Fiale Maleodoranti 🆕
- **Aspetto e descrizione:** cintura piena di fiale colorate.
- **Identità tattica:** **zone chimiche** (danno nel tempo, malus, cura).
- **Attacco base modificato:** lancio di fiala ad arco (6 U) 6 PV, r 1,2 U, cadenza 0,8 s.
- **Abilità 1 — Fiala Nauseabonda (CD 9 s):** zona r 2,5 U per 3 s: i nemici dentro infliggono **−20% danni**.
- **Abilità 2 — Fiala Corrosiva (CD 9 s):** zona r 2 U per 3 s: 4 PV/s (12 totali).
- **Abilità 3 — Fiala Curativa (CD 10 s):** zona r 2,5 U per 3 s: **cura gli alleati 5 PV/s** (15 totali).
- **Punti di forza:** versatilità tripla, zona controllabile.
- **Debolezze:** le zone sono visibili e statiche.
- **Counterplay:** uscire dalla zona; aggredire.
- **Complessità di implementazione Unity:** **Media**.

#### C.13.2 Alambicco Portatile 🆕
- **Aspetto e descrizione:** alambicco di rame con tubicini e rubinetti.
- **Identità tattica:** **pozioni mirate** agli alleati.
- **Attacco base modificato:** spruzzo acido (6 U), 5 PV, cadenza 0,6 s.
- **Abilità 1 — Pozione di Velocità (CD 10 s):** lancia a un alleato (7 U): **+25% velocità per 3 s**.
- **Abilità 2 — Pozione Scudo (CD 10 s):** scudo da 25 PV per 3 s a un alleato.
- **Abilità 3 — Pozione Esplosiva (CD 9 s):** a un'area r 2 U (fino a 6 U, preavviso 0,6 s): 16 PV.
- **Punti di forza:** supporto diretto agli alleati; danno ad area.
- **Debolezze:** richiede alleati in vista.
- **Counterplay:** isolare la Puzzola dai compagni; colpire le pozioni in volo.
- **Complessità di implementazione Unity:** **Media** (proiettili con bersaglio alleato).

#### C.13.3 Soffietto Velenoso 🆕
- **Aspetto e descrizione:** grande soffietto portatile con serbatoio di gas verde.
- **Identità tattica:** **nuvole di gas e pulizia** del campo.
- **Attacco base modificato:** cono continuo (tenendo premuto, 3,5 U, 50°): 3 PV ogni 0,4 s; movimento al 60%.
- **Abilità 1 — Nuvola Tossica (CD 10 s):** nube r 3 U (entro 6 U) per 4 s: Veleno e **blocca la vista**.
- **Abilità 2 — Raffica di Vento (CD 9 s):** cono (4 U): spinta 3 U, **disperde nuvole** nemiche.
- **Abilità 3 — Maschera Antigas (CD 11 s):** 3 s **immunità a veleni e zone di gas**; rimuove i veleni.
- **Punti di forza:** controllo della visuale, counter ai gas.
- **Debolezze:** danno basso; cono corto.
- **Counterplay:** uscire dalla nuvola; distanziarsi.
- **Complessità di implementazione Unity:** **Media**.

### C.14 Ariete — Sfondatore
- **Categoria:** Melee · **Ruolo:** Tank · **Distanza:** corta con cariche (2–7 U).
- **Identità tattica:** **sfondare** — apre varchi, rompe barriere, spinge contro i muri. (Distinto da Tartaruga e Gorilla: prende iniziativa, non difende.)
- **Punti di forza:** iniziativa, anti-struttura, stordimento contro i muri.
- **Debolezze:** cariche prevedibili (linea retta), recupero scoperto.
- **Schivata 🆕 — *Slancio Frenato*:** se usata durante una carica la **ferma all'istante** con 0,25 s di invulnerabilità; altrimenti saltello di 2,5 U. Ricarica 7 s.

#### C.14.1 Corna Ferrate 🆕
- **Aspetto e descrizione:** corna ritorte rivestite di ferro.
- **Identità tattica:** **testate e cariche**.
- **Attacco base modificato:** testata 10 PV, cadenza 0,7 s, portata 2 U, spinta 1 U.
- **Abilità 1 — Carica d'Ariete (CD 9 s):** carica di 7 U (preavviso 0,5 s): 18 PV; **inchioda contro un muro/ostacolo e stordisce 0,6 s**.
- **Abilità 2 — Testata Fendente (CD 8 s):** onda r 2 U: 12 PV, spinta 2,5 U.
- **Abilità 3 — Pelle di Montone (CD 11 s):** 3 s: +30% velocità e immunità ai rallentamenti.
- **Punti di forza:** forte vicino ai muri, apre il combattimento.
- **Debolezze:** linea retta; recupero 0,5 s dopo la carica.
- **Counterplay:** schivare lateralmente; non farsi inchiodare; ostacoli.
- **Complessità di implementazione Unity:** **Bassa-Media**.

#### C.14.2 Ariete d'Assedio Portatile 🆕
- **Aspetto e descrizione:** tronco con testa d'ariete in metallo portato a spalla.
- **Identità tattica:** **demolizione** — rompe strutture e barriere.
- **Attacco base modificato:** affondo in linea (3 U) 11 PV, cadenza 1,0 s, **×3 danni alle strutture**.
- **Abilità 1 — Sfondamento (CD 9 s):** scatto di 5 U che **distrugge** strutture e barriere (preavviso 0,4 s): 16 PV.
- **Abilità 2 — Colpo d'Assedio (CD 9 s):** affondo stretto (4 U, preavviso 0,7 s): 24 PV, **stordisce le strutture** (le disattiva 2 s).
- **Abilità 3 — Ritirata Disciplinata (CD 11 s):** arretra di 4 U con l'ariete avanti: −50% danni frontali per 1,5 s.
- **Punti di forza:** contro Tartaruga, Tasso, Riccio, Cinghiale.
- **Debolezze:** pochi strumenti contro i mobili.
- **Counterplay:** mobilità; non fermarsi dietro una sola struttura.
- **Complessità di implementazione Unity:** **Media**.

#### C.14.3 Scudo da Sfondamento 🆕
- **Aspetto e descrizione:** grande scudo con punte e telaio d'acciaio.
- **Identità tattica:** **cariche protette** e sostegno agli alleati dietro.
- **Attacco base modificato:** colpo di scudo 8 PV, cadenza 0,6 s, spinta 1,5 U.
- **Abilità 1 — Carica di Scudo (CD 8 s):** carica di 5 U con scudo avanti (**blocca proiettili frontali durante la carica**); termina con spinta 2 U.
- **Abilità 2 — Spallata Doppia (CD 8 s):** due colpi consecutivi (cono 100°, 3 U) da 10 PV con spinta.
- **Abilità 3 — Tenuta (CD 12 s):** 2 s: immune alle spinte, −40% frontali; **gli alleati r 3 U ottengono lo stesso**.
- **Punti di forza:** apre varchi in sicurezza, protegge la squadra.
- **Debolezze:** nessuna distanza; poco danno.
- **Counterplay:** colpire alle spalle; abilità ad area.
- **Complessità di implementazione Unity:** **Media**.

### C.15 Serpente — Negromante
- **Categoria:** Mage · **Ruolo:** Fighter (evocatore) · **Distanza:** media (4–9 U).
- **Identità tattica:** **attrito e servitori** — consuma l'avversario con evocazioni, veleni e maledizioni.
- **Punti di forza:** pressione indiretta, doppia minaccia (lei e i servitori).
- **Debolezze:** servitori fragili, lei è bersaglio facile se isolata.
- **Schivata 🆕 — *Strisciata Silenziosa*:** scivola di 3,5 U con 0,2 s di invulnerabilità e per 1 s **ignora le zone di Rallentamento**. Ricarica 7 s.

#### C.15.1 Falce d'Ossa 🆕
- **Aspetto e descrizione:** falce con lama d'osso e catena di vertebre.
- **Identità tattica:** **scheletri da guerra** — evoca, comanda, sacrifica.
- **Attacco base modificato:** onda d'osso 7 PV, gittata 6 U, cadenza 0,7 s.
- **Abilità 1 — Scheletro Ammutinato (CD 10 s):** evoca uno scheletro (30 PV, 8 s, 5 PV ogni 0,8 s in mischia) entro 5 U; **massimo 2**.
- **Abilità 2 — Ordine Funebre (CD 9 s):** marca un nemico: per 4 s gli scheletri lo **attaccano in priorità** con +25% velocità.
- **Abilità 3 — Esplosione Macabra (CD 10 s):** **sacrifica** uno scheletro: esplosione r 2,5 U da 18 PV.
- **Punti di forza:** forza numerica, danno a distanza.
- **Debolezze:** gli scheletri muoiono facilmente; se non ne ha, ha poco da fare.
- **Counterplay:** uccidere gli scheletri (30 PV), ignorarli e puntare la Serpente.
- **Complessità di implementazione Unity:** **Alta** (evocazioni con IA).

#### C.15.2 Bastone Ofidico 🆕
- **Aspetto e descrizione:** bastone a forma di serpente attorcigliato.
- **Identità tattica:** **veleno e vipere**.
- **Attacco base modificato:** sputo velenoso 5 PV, gittata 7 U, cadenza 0,6 s; applica **Veleno** 3 s.
- **Abilità 1 — Serpe Strisciante (CD 8 s):** evoca una serpe che **striscia verso il nemico più vicino** (5 s, 15 PV): morso 8 PV + Veleno.
- **Abilità 2 — Nido di Vipere (CD 10 s):** zona r 2,5 U per 3,5 s (entro 7 U): 3 PV/s e Rallentamento 15%.
- **Abilità 3 — Pelle di Serpente (CD 11 s):** scudo 25 PV per 4 s e immunità ai veleni.
- **Punti di forza:** danno nel tempo, zone.
- **Debolezze:** danni diretti bassi; la serpe è fragile.
- **Counterplay:** pulizia dai veleni; uccidere la serpe; uscire dalle zone.
- **Complessità di implementazione Unity:** **Media-Alta**.

#### C.15.3 Teschio Rituale 🆕
- **Aspetto e descrizione:** teschio inciso con rune, sospeso a un bastone.
- **Identità tattica:** **maledizioni** — indebolisce invece di colpire.
- **Attacco base modificato:** proiettile di teschio 7 PV, gittata 7 U, cadenza 0,7 s.
- **Abilità 1 — Maledizione della Debolezza (CD 9 s):** bersaglio entro 7 U: **−25% danni inflitti** per 4 s (segno visibile).
- **Abilità 2 — Legame di Sangue (CD 10 s):** per 3 s, **il 30% dei danni che subisce** (massimo 20) viene inflitto anche al bersaglio legato (entro 6 U).
- **Abilità 3 — Sudario (CD 11 s):** scudo 30 PV per 3 s; se spezzato, Rallentamento 40% per 2 s ai nemici entro 3 U.
- **Punti di forza:** riduce il danno di bersagli pericolosi.
- **Debolezze:** nessun controllo duro.
- **Counterplay:** pulizia dai debuff; non restare legati; spezzare il legame fuori portata.
- **Complessità di implementazione Unity:** **Media**.

### C.16 Orso Polare — Signore del Gelo
- **Categoria:** Melee con elementi Mage · **Ruolo:** Fighter (controllo) · **Distanza:** corta-media (2–6 U).
- **Identità tattica:** **gelo progressivo** — la **Brina** (Rallentamento 20% per 3 s) prepara il **Congelamento** (radice 0,8 s) se colpisce di nuovo con un'abilità di gelo mentre è presente.
- **Punti di forza:** controllo di mischia, zone fredde.
- **Debolezze:** richiede due colpi di abilità per il controllo; lento.
- **Schivata 🆕 — *Scivolata sul Ghiaccio*:** scivola per 5 U senza sterzare; la scia rallenta del 20% per 1,5 s; nessuna invulnerabilità. Ricarica 7 s.

#### C.16.1 Alabarda di Ghiaccio 🆕
- **Aspetto e descrizione:** alabarda con lama di ghiaccio e asta di quercia nera.
- **Identità tattica:** **portata e gelo**.
- **Attacco base modificato:** affondo 9 PV, portata 3,5 U, cadenza 0,8 s, applica **Brina**.
- **Abilità 1 — Lancia di Brina (CD 8 s):** getta una lancia di ghiaccio (7 U): 14 PV + Brina.
- **Abilità 2 — Spaccata Gelida (CD 9 s):** cono 90° (4 U, preavviso 0,6 s): 14 PV; **se il bersaglio ha Brina, Congelamento 0,8 s**.
- **Abilità 3 — Pelle di Ghiaccio (CD 12 s):** scudo 30 PV per 3 s; chi lo colpisce in mischia subisce Brina.
- **Punti di forza:** doppio passaggio per controllare.
- **Debolezze:** lenta; Congelamento condizionato.
- **Counterplay:** evitare il secondo colpo; abilità che puliscono la Brina.
- **Complessità di implementazione Unity:** **Media**.

#### C.16.2 Artigli di Brina 🆕
- **Aspetto e descrizione:** artigli bianchi coperti di brina.
- **Identità tattica:** **aggressività fredda in mischia**.
- **Attacco base modificato:** due graffi 6 PV, cadenza 0,4 s, portata 2 U; applicano **Brina**.
- **Abilità 1 — Balzo Nevoso (CD 8 s):** balzo di 5 U: 8 PV in area r 2 U e **Brina**.
- **Abilità 2 — Vento Gelido (CD 10 s):** aura r 3 U per 2,5 s: 4 PV/s e Brina continua; **Congelamento** se i nemici entrano in Brina e rimangono 1,5 s.
- **Abilità 3 — Letargo (CD 12 s):** 2 s fermo: −50% danni subiti e cura 25 PV (l'effetto si interrompe con controllo duro).
- **Punti di forza:** ingaggio e sostentamento.
- **Debolezze:** immobile durante il Letargo; ravvicinato.
- **Counterplay:** colpirlo da lontano durante il Letargo; evitare l'aura.
- **Complessità di implementazione Unity:** **Media**.

#### C.16.3 Totem Glaciale 🆕
- **Aspetto e descrizione:** totem di ghiaccio con occhi azzurri.
- **Identità tattica:** **zona fredda difendibile**.
- **Attacco base modificato:** scheggia di ghiaccio 6 PV, gittata 6 U, cadenza 0,6 s.
- **Abilità 1 — Totem di Ghiaccio (CD 11 s):** totem (40 PV, 5 s): Rallentamento 25% in r 4 U.
- **Abilità 2 — Frattura (CD 9 s):** **frantuma il totem**: r 3 U, 20 PV e Congelamento 0,8 s se i nemici avevano Brina.
- **Abilità 3 — Tempesta Bianca (CD 12 s):** zona r 3 U (entro 6 U) per 3 s: Brina e **vista ridotta a 4 U**.
- **Punti di forza:** zona, trappola con esplosione.
- **Debolezze:** totem distruggibile; richiede preparazione.
- **Counterplay:** distruggere il totem; evitare la zona.
- **Complessità di implementazione Unity:** **Media-Alta**.

### C.17 Salamandra — Piromante
- **Categoria:** Mage/Ranged · **Ruolo:** Fighter · **Distanza:** media (3–8 U).
- **Identità tattica:** **fuoco ad area** — zone di fuoco e danno nel tempo. (Distinta da Corvo: **area e persistenza**, non precisione.)
- **Punti di forza:** zone di fuoco, pressione sul gruppo.
- **Debolezze:** danno singolo basso; il fuoco è visibile; si evita uscendo dalle zone.
- **Schivata 🆕 — *Scivolata di Cenere*:** scatto di 3 U con 0,2 s di invulnerabilità; il punto di partenza resta in fiamme (r 1 U, 1,5 s, Bruciatura a chi vi entra). Ricarica 7 s.

#### C.17.1 Bastone di Brace 🆕
- **Aspetto e descrizione:** bastone di legno annerito con una brace perenne.
- **Identità tattica:** **sfere e zone di fuoco**.
- **Attacco base modificato:** pallina di fuoco 8 PV, cadenza 0,7 s, gittata 8 U; applica **Bruciatura** 2 s (3 PV).
- **Abilità 1 — Palla di Fuoco (CD 8 s):** proiettile lento (8 U): esplosione r 2 U da 20 PV.
- **Abilità 2 — Terra Ardente (CD 10 s):** zona r 2,5 U (entro 6 U, preavviso 0,6 s) per 4 s: 4 PV/s.
- **Abilità 3 — Scudo di Fiamma (CD 11 s):** scudo 20 PV per 3 s; chi la tocca in mischia subisce Bruciatura.
- **Punti di forza:** classico mago del fuoco, polivalente.
- **Debolezze:** zone leggibili; proiettile lento.
- **Counterplay:** muoversi fuori dalle zone; schivare il proiettile lento.
- **Complessità di implementazione Unity:** **Bassa-Media**.

#### C.17.2 Spada Incandescente 🆕
- **Aspetto e descrizione:** spada con lama arroventata.
- **Identità tattica:** **piromante di mischia** — scatti infuocati e getti di fiamma.
- **Attacco base modificato:** fendente 9 PV, portata 2,5 U, cadenza 0,5 s; applica Bruciatura 2 s.
- **Abilità 1 — Scatto Infuocato (CD 8 s):** scatto di 5 U che lascia una **scia di fuoco** (2 s, 4 PV/s).
- **Abilità 2 — Fendente Rovente (CD 9 s):** cono 90° (4 U, preavviso 0,5 s): 16 PV.
- **Abilità 3 — Respiro Ardente (CD 10 s):** getto di fiamme per 1,2 s: cono 60° (3,5 U), 4 PV ogni 0,3 s.
- **Punti di forza:** pressione ravvicinata con fuoco.
- **Debolezze:** nessuna distanza; esposta.
- **Counterplay:** tenerla a distanza; evitare la scia.
- **Complessità di implementazione Unity:** **Media**.

#### C.17.3 Calderone Ardente 🆕
- **Aspetto e descrizione:** piccolo calderone di ferro appeso a una catena.
- **Identità tattica:** **zona di fuoco e vapore**.
- **Attacco base modificato:** lancia braci ad arco (6 U) 7 PV, r 1 U, cadenza 0,8 s.
- **Abilità 1 — Calderone (CD 11 s):** posa un calderone (40 PV, 5 s): **3 PV/s** a chi sta entro 2,5 U.
- **Abilità 2 — Pioggia di Braci (CD 10 s):** area r 3 U (entro 7 U) per 2,5 s: 4 impulsi da 5 PV.
- **Abilità 3 — Vapore (CD 11 s):** esplosione di vapore r 3 U (preavviso 0,6 s): 8 PV e **vista bloccata 2,5 s**.
- **Punti di forza:** zona persistente, controllo della visuale.
- **Debolezze:** struttura distruggibile.
- **Counterplay:** distruggere il calderone; uscire dal vapore.
- **Complessità di implementazione Unity:** **Media-Alta**.

### C.18 Scarabeo Cervo — Druido
- **Categoria:** Mage con elementi Melee (evocazione) · **Ruolo:** Support · **Distanza:** media (3–7 U).
- **Identità tattica:** **natura organica** — piante, spore e sciami. Cura, trattiene, protegge. (Distinto da Riccio: **materia viva, non meccanica**.)
- **Punti di forza:** rigenerazione di squadra, controllo naturale.
- **Debolezze:** effetti lenti a partire; danno basso.
- **Schivata 🆕 — *Corazza di Chitina*:** indurisce per 0,4 s e **annulla il primo colpo subìto entro 0,8 s**. Ricarica 8 s.

#### C.18.1 Bastone di Radici 🆕
- **Aspetto e descrizione:** bastone nodoso da cui spuntano foglie.
- **Identità tattica:** **radici e germogli**.
- **Attacco base modificato:** spina 6 PV, gittata 6 U, cadenza 0,6 s.
- **Abilità 1 — Radici Avvolgenti (CD 10 s):** zona r 2 U (entro 6 U) con preavviso 0,7 s: **radice 1,0 s**.
- **Abilità 2 — Germoglio Curativo (CD 9 s):** pianta un germoglio (20 PV, 6 s) che cura gli alleati r 2,5 U di 4 PV/s fino a 20 PV totali.
- **Abilità 3 — Fioritura Esplosiva (CD 11 s):** pianta un **bocciolo** (20 PV, entro 5 U) che **sboccia dopo 3 s o se viene distrutto**: area r 2,5 U che **cura 12 PV gli alleati e infligge 12 PV ai nemici** (preavviso visibile: il bocciolo si apre).
- **Punti di forza:** zona, supporto con cura.
- **Debolezze:** strutture fragili.
- **Counterplay:** distruggere il germoglio o il bocciolo (anche per annullarne la cura); evitare le radici.
- **Complessità di implementazione Unity:** **Media-Alta**.

#### C.18.2 Sacca di Spore 🆕
- **Aspetto e descrizione:** sacca di tessuto con spore luminose.
- **Identità tattica:** **nuvole di spore** (cura e sonno).
- **Attacco base modificato:** sbuffo di spore (cono 3 U) 4 PV, cadenza 0,5 s.
- **Abilità 1 — Spore Rigeneranti (CD 10 s):** nube r 3 U per 3 s: cura gli alleati di 4 PV/s (12 totali).
- **Abilità 2 — Spore Soporifere (CD 10 s):** nube r 2,5 U per 3 s: Rallentamento 35%; **se si resta 1,5 s dentro: stordimento 0,7 s**.
- **Abilità 3 — Fioritura (CD 12 s):** per 3 s gli alleati r 4 U rigenerano 3 PV/s.
- **Punti di forza:** cura continua, pressione su chi si ferma.
- **Debolezze:** nubi visibili.
- **Counterplay:** uscire dalla nube prima di 1,5 s.
- **Complessità di implementazione Unity:** **Media**.

#### C.18.3 Corno da Evocazione 🆕
- **Aspetto e descrizione:** corno ricurvo da scarabeo con intarsi di smeraldo.
- **Identità tattica:** **insetti evocati** — sciami e guardiani.
- **Attacco base modificato:** colpo di corno 7 PV, cadenza 0,6 s, portata 2,5 U.
- **Abilità 1 — Sciame di Cetonie (CD 9 s):** sciame che **segue un bersaglio** per 4 s: 3 PV/s e Rallentamento 15%.
- **Abilità 2 — Guardiano Coleottero (CD 11 s):** evoca un guardiano (45 PV, 8 s) che colpisce di 4 PV.
- **Abilità 3 — Carapace Condiviso (CD 11 s):** **20 PV di scudo** a sé e a un alleato entro 5 U per 3 s.
- **Punti di forza:** evocazioni leggere, scudo.
- **Debolezze:** evocazioni fragili.
- **Counterplay:** uccidere il guardiano; allontanare lo sciame.
- **Complessità di implementazione Unity:** **Alta**.

### C.19 Capra Nera — Mago delle Ombre
- **Categoria:** Mage · **Ruolo:** Fighter · **Distanza:** media (4–9 U).
- **Identità tattica:** **ombre e posizione** — teletrasporti, zone di buio, maledizioni di vista. (Distinta da Serpente: **spazio e visibilità** invece di servitori.)
- **Punti di forza:** mobilità magica, controllo della visuale.
- **Debolezze:** danno basso senza posizionamento; fragile.
- **Schivata 🆕 — *Doppio Passo*:** teletrasporto di 4 U; **entro 1,5 s si può riattivare** per tornare al punto di partenza. Ricarica 8 s.

#### C.19.1 Bastone Corneo 🆕
- **Aspetto e descrizione:** bastone a due corna nere con gemma viola.
- **Identità tattica:** **portali e raggi d'ombra**.
- **Attacco base modificato:** dardo d'ombra 8 PV, gittata 8 U, cadenza 0,7 s.
- **Abilità 1 — Portale d'Ombra (CD 10 s):** posa un portale (entro 6 U, 4 s); **riattivando** la Capra vi si teletrasporta.
- **Abilità 2 — Lama d'Ombra (CD 8 s):** raggio di 8 U (preavviso 0,4 s): 20 PV.
- **Abilità 3 — Zona d'Oscurità (CD 11 s):** area r 3 U attorno a lei per 3 s: i nemici dentro hanno la **vista ridotta a 3 U**.
- **Punti di forza:** fuga e riposizionamento.
- **Debolezze:** il portale è visibile; richiede preparazione.
- **Counterplay:** distruggere/occupare il portale; evitare l'area.
- **Complessità di implementazione Unity:** **Media**.

#### C.19.2 Pugnale Rituale 🆕
- **Aspetto e descrizione:** pugnale d'ossidiana con cerchio inciso.
- **Identità tattica:** **teletrasporto d'assalto**.
- **Attacco base modificato:** pugnalata 8 PV, portata 2 U, cadenza 0,45 s.
- **Abilità 1 — Segno d'Ombra (CD 9 s):** marca un nemico entro 7 U; **riattivando entro 3 s si teletrasporta** a 1,5 U da lui infliggendo 14 PV.
- **Abilità 2 — Cerchio di Sangue (CD 10 s):** cerchio r 2,2 U per 3 s: 6 PV/s a chi sta dentro.
- **Abilità 3 — Dissolvenza d'Ombra (CD 10 s):** 1,5 s: **non bersagliabile da proiettili e mira assistita**, velocità 80%, non attacca.
- **Punti di forza:** ingaggio e fuga.
- **Debolezze:** deve riattivare per colpire; evitabile in area.
- **Counterplay:** muoversi dopo il Segno; aree attorno al bersaglio.
- **Complessità di implementazione Unity:** **Media**.

#### C.19.3 Lanterna d'Ombra 🆕
- **Aspetto e descrizione:** lanterna con luce nera.
- **Identità tattica:** **controllo della visuale** — rende gli alleati difficili da vedere.
- **Attacco base modificato:** luce nera 6 PV, gittata 7 U, cadenza 0,6 s.
- **Abilità 1 — Lanterna Oscura (CD 10 s):** posa una lanterna (5 s): **entro r 3,5 U gli alleati sono in mimetismo** e i nemici sono rallentati del 15%.
- **Abilità 2 — Fiamma Spettrale (CD 9 s):** proiettile **che curva verso un bersaglio** (7 U): 14 PV.
- **Abilità 3 — Eclissi (CD 12 s):** **dissolve zone e totem nemici** entro 4 U.
- **Punti di forza:** counter-zona, copertura squadra.
- **Debolezze:** lanterna distruggibile; danno basso.
- **Counterplay:** rivelazioni; distruggere la lanterna.
- **Complessità di implementazione Unity:** **Media-Alta**.

### C.20 Elefante — Sacerdote Celeste
- **Categoria:** Mage ibrido (sacro) con mischia leggera · **Ruolo:** Support (difensivo) · **Distanza:** corta-media (2–6 U).
- **Identità tattica:** **protezione e guarigione** — scudi, cure, purificazioni. (Distinto da Pipistrello: **difende e cura**, non disturba.)
- **Punti di forza:** sostegno di squadra, resistenza.
- **Debolezze:** danno basso, lento, dipende dal gruppo.
- **Schivata 🆕 — *Barrito*:** 0,4 s: **rimuove rallentamenti e radici** a sé e agli alleati r 3 U; spinge di 1 U i nemici r 2 U; non si muove. Ricarica 9 s.

#### C.20.1 Turibolo Celeste 🆕
- **Aspetto e descrizione:** turibolo dorato su catena, fumo dorato.
- **Identità tattica:** **cure ad area**.
- **Attacco base modificato:** lancia un getto di fumo (6 U): **cura gli alleati di 5 PV** o infligge 6 PV ai nemici; cadenza 0,7 s.
- **Abilità 1 — Incenso Curativo (CD 10 s):** nube r 3 U per 3,5 s: cura 4 PV/s (14 totali).
- **Abilità 2 — Soffio Purificante (CD 9 s):** cono (4 U): **rimuove i debuff** degli alleati e spinge di 2 U i nemici.
- **Abilità 3 — Benedizione (CD 12 s):** scudo 25 PV per 4 s a un alleato entro 7 U.
- **Punti di forza:** doppia funzione, cura sostenuta.
- **Debolezze:** nuvole leggibili; danno basso.
- **Counterplay:** colpire l'Elefante; anti-cura (Artigli).
- **Complessità di implementazione Unity:** **Media**.

#### C.20.2 Scettro Solare 🆕
- **Aspetto e descrizione:** scettro con disco solare dorato.
- **Identità tattica:** **raggio e cupola**.
- **Attacco base modificato:** raggio breve (5 U): 6 PV ai nemici, 4 PV di cura agli alleati; cadenza 0,6 s.
- **Abilità 1 — Raggio Solare (CD 8 s):** linea di 8 U (preavviso 0,4 s): **16 PV ai nemici, 12 PV di cura agli alleati**.
- **Abilità 2 — Cupola di Luce (CD 11 s):** cupola r 2,5 U per 2,5 s: **blocca i proiettili**; gli alleati dentro rigenerano 3 PV/s.
- **Abilità 3 — Alba (CD 12 s):** rimuove i debuff degli alleati r 4 U e dà +15% velocità per 2 s.
- **Punti di forza:** anti-ranged, purificazione.
- **Debolezze:** la cupola non ferma la mischia.
- **Counterplay:** usare mischia; aspettare la fine della cupola.
- **Complessità di implementazione Unity:** **Media**.

#### C.20.3 Stendardo Sacro 🆕
- **Aspetto e descrizione:** alto stendardo bianco con sole ricamato.
- **Identità tattica:** **aure e marcia** — la squadra si muove protetta.
- **Attacco base modificato:** colpo di asta 8 PV, portata 3 U, cadenza 0,7 s.
- **Abilità 1 — Piantare lo Stendardo (CD 11 s):** struttura (50 PV, 6 s): **alleati r 4 U subiscono −10% danni**.
- **Abilità 2 — Carica Sacra (CD 10 s):** scatto di 4 U spingendo i nemici (14 PV); gli alleati nel percorso ricevono **scudo 12 PV**.
- **Abilità 3 — Manto Celeste (CD 12 s):** scudo 15 PV per 3 s a tutti gli alleati r 3 U.
- **Punti di forza:** supporto di gruppo e avanzata coordinata.
- **Debolezze:** inutile in solitaria; stendardo distruggibile.
- **Counterplay:** abbattere lo stendardo; isolarlo dagli alleati.
- **Complessità di implementazione Unity:** **Media**.

---

## Parte D — Bilanciamento

> Tutti i numeri sono **valori guida 🆕** da tarare in playtest. Il documento fissa le *regole*; la taratura fine è lavoro successivo.

### D.1 Danni
- **Punti vita di riferimento (PV):** Tank 140 · Fighter 100 · Support 90 · Assassin 80.
- **Attacco base:** 5–12 PV per colpo. DPS di riferimento col solo attacco base (bersaglio fermo): Tank 11–14, Support 9–13, Fighter 15–19, Assassin 17–21.
- **Abilità a bersaglio singolo o in linea:** ≤ 30 PV. **Aree pesanti con preavviso ≥ 1,2 s:** ≤ 32 PV. **Aree con preavviso < 0,8 s:** ≤ 20 PV per colpo.
- **Danno nel tempo:** totale ≤ 30 PV sull'intera durata. **Canalizzazioni:** totale ≤ 40 PV, durata ≤ 2 s, movimento ≤ 60%.
- **Nessun danno cresce con i colpi consecutivi.** Un moltiplicatore è ammesso solo come *regola di bersaglio* (es. ×2 contro scudi, ×3 contro strutture), mai come progressione di combo.
- **Tempo minimo per sconfiggere un Fighter a piena vita:** ≥ 3,5 s usando base e tre abilità (obiettivo di bilanciamento, non vincolo tecnico).

### D.2 Ricariche
- **Fasce:** rapida 5–7 s · standard 8–10 s · pesante 11–14 s. **Massimo assoluto 16 s** (il design ne usa al massimo 14).
- Fascia più alta = effetto più locale, più leggibile o più rischioso, **non più forte in assoluto**.
- La schivata ha ricarica 6–10 s ed è indipendente dalle abilità.

### D.3 Portata e durata
- **Portata:** mischia 1–4 U · media 4–9 U · lunga 8–14 U. Gli scatti non superano 7 U; i teletrasporti 6 U.
- **Durata massima:** potenziamenti 4 s · zone e nubi 4,5 s · evocazioni e strutture 8 s · canalizzazioni 2 s.
- **Preavviso:** ≥ 0,4 s per ogni effetto con danno ≥ 14 PV; ≥ 0,7 s per aree grandi e per qualunque controllo.

### D.4 Controllo
- **Controlli duri** (stordimento, radice, incanto, sollevamento, abbattimento, congelamento): **massimo 1,0 s** per stordimento/incanto/congelamento/sollevamento/abbattimento e **1,2 s** per la radice. Nessuna abilità li somma.
- **Respiro 🆕:** dopo la fine di un controllo duro il bersaglio è **immune a nuovi controlli duri per 2,5 s**. Evita le catene di controlli fra Lince, Riccio, Orso Polare ecc.
- **Controlli leggeri:** Rallentamento ≤ 40% (zone ≤ 35%), Silenzio ≤ 1,2 s, Disarmo ≤ 1,2 s, Accecamento ≤ 1,5 s. Non attivano il Respiro.
- **Bersagli di aree** non vengono mai controllati più di una volta per la stessa abilità.

### D.5 Differenziazione fra personaggi (coppie richieste)
| Coppia | Cosa li distingue | Rischio residuo | Mitigazione |
|---|---|---|---|
| **Tasso / Mangusta** | Tasso è un Tank che **costruisce e lega** (incudini, catene, scavi); Mangusta è un Fighter che **duella** su un bersaglio (parata, finta, scambio di posizione). Vita 140 vs 100, strutture vs nessuna struttura. | Entrambi mischia e con una presa/trascinamento. | La presa è solo di Tasso; Mangusta non ha trascinamenti né strutture. |
| **Camaleonte / Donnola** | Camaleonte ha **mimetismo e illusioni** (informazione); Donnola è **veloce e interrompe** senza mimetismo (movimento). | Entrambe cercano il bersaglio isolato. | Il "Legame" di Donnola nega gli scatti ma non trascina; la Lingua Rapace del Camaleonte trascina e basta. |
| **Pipistrello / Elefante** | Pipistrello è Support **offensivo** (silenzio, rivelazione, drenaggio); Elefante è Support **difensivo** (cure, scudi, purificazioni). | Entrambi ruolo Support, entrambi curano in parte. | Le cure del Pipistrello nascono dal danno inflitto (condizionate); quelle dell'Elefante sono dirette. Il Trillo Acuto dissolve gli scudi dell'Elefante. |
| **Riccio / Scarabeo Cervo** | Riccio usa **meccanica** (torrette, trappole, molle); Scarabeo usa **materia viva** (piante, spore, sciami). | Entrambi posano oggetti a terra e zone con cura/scudo. | Gli oggetti del Riccio hanno innesco e vita; quelli dello Scarabeo sono nubi, germogli e sciami che non bloccano il passaggio. |
| **Cinghiale / Tartaruga** | Cinghiale è **offensivo ad area** (esplosivi, rinculo); Tartaruga è **difensiva e territoriale** (muri, guscio, campana). | Mine/barili contro muri producono scontri a oggetti. | Le esplosioni danneggiano le strutture con danno normale; gli esplosivi sono distruggibili. |
| **Corvo / Salamandra** | Corvo è **precisione su un bersaglio**, lunga distanza, informazione; Salamandra è **area e persistenza**, media distanza, fuoco. | Entrambi a distanza; fumo (Corvo) e vapore (Salamandra) bloccano la vista. | Il fumo del Corvo protegge dalla mira assistita; il vapore della Salamandra infligge danno: scopi diversi. |

### D.6 Mobilità
- Scatti ≤ 7 U, teletrasporti ≤ 6 U (con preavviso ≥ 0,3 s tranne la schivata). Nessuna abilità dà più di una "fuga" contemporanea.
- Il personaggio con più teletrasporti è la **Capra Nera** (schivata + tre armi): compensato da portata bassa del danno e da anelli visibili ("segni") a terra.

### D.7 Difesa, scudi e cure
- **Riduzione danni massima 70%**, solo per finestre ≤ 1,5 s. **Invulnerabilità** solo nelle schivate (0,2–0,5 s) e in due abilità: Volo Mistico del Gufo (0,8 s, ✅ originale) e Tana/Ritrazione della Tartaruga (che però la immobilizza).
- **Scudi:** massimo 45 PV, non si sommano (vale il più alto). **Cure:** massimo 20 PV per abilità; le cure da fonti diverse **non si cumulano oltre il 150%** della più alta 🆕.
- Le cure sulle zone (Incenso, Fiala Curativa, Spore, Fioritura) contano come una sola fonte per bersaglio.

### D.8 Strutture, trappole ed evocazioni 🆕
- **Massimo 2 per giocatore, 6 per squadra** (torrette, mine, totem, muri, evocazioni). Eccedenza = la più vecchia scompare.
- Tutte hanno **vita ≤ 60 PV**, sono visibili (colore squadra), si possono distruggere e non bloccano interamente un corridoio (larghezza massima 3 U).

### D.9 Counterplay standard
| Meccanica | Risposte previste |
|---|---|
| Aree con preavviso | Leggere l'indicatore, uscire, interrompere il lanciatore. |
| Trappole e mine | Visibili a 2 U, distruggibili, Piccone/Ariete le rompono. |
| Evocazioni | Poca vita, durata ≤ 8 s, si ignorano per colpire l'evocatore. |
| Zone persistenti | Si lasciano; ≤ 4,5 s; Eclissi della Capra e Vento della Puzzola le dissolvono. |
| Teletrasporti | Preavviso 0,3 s o segno visibile; punizione nel recupero. |
| Immobilizzazioni | Respiro 2,5 s; pulizia (Elefante, Alba, Battito sul Petto). |
| Mimetismo | Rivelazioni di Corvo, Lince, Pipistrello; si rivela attaccando. |
| Parate e riflessi | Finestre brevi con recupero a vuoto (0,6–1,0 s); si battono con aree e finte. |
| Scudi e cure | Non si cumulano; Artigli (Lacerazione), Trillo Acuto, Ascia li neutralizzano. |

### D.10 Problemi e rischi di bilanciamento individuati ⚠️
1. **Sovrabbondanza di trascinamenti:** Ascia (Orso), Lingua Rapace (Camaleonte), Bolas (Lince), Catene (Tasso), Strattone (Donnola). Il Respiro li limita, ma la sensazione di "essere tirati" può stancare: valutare di rimuoverne uno o due.
2. **Strutture e muri in eccesso** (Tartaruga ×3, Tasso, Riccio, Cervo/Gorilla in parte): rischio di arene ingombre; regole D.8 mitigano, da verificare con le dimensioni delle mappe.
3. **Cure e scudi accumulabili in squadra** (Elefante, Scarabeo, Puzzola, Grimorio, Campana, Pipistrello): senza la regola D.7 la squadra diventerebbe immortale. Regola 🆕 da approvare.
4. **Mimetismo diffuso** (Volpe, Camaleonte, Capra Nera, Dissolvenza): i contro-pick (Lince, Corvo, Pipistrello) esistono solo se scelti; dipende da cosa si vede prima del match (vedi Appendice).
5. **Armi che contrastano direttamente altre armi** (Piccone/Ariete d'Assedio contro strutture, Ascia contro scudi, Trillo contro scudi, Artigli contro cure): voluto, ma crea contro-scelte se gli avversari sono visibili prima della scelta.
6. **Archibugio Nero e Trombone** introducono armi da fuoco: potrebbero non essere coerenti con il tono "dark medieval fantasy": decisione di tono.
7. **Corvo ·** Tiro Mirato (28 PV) più Segno e Rivelazione è molto forte contro Support (90 PV): limitato da carica 1,2 s, laser visibile e immobilità.
8. **Capra Nera:** quattro fonti di teletrasporto/riposizionamento: rischio "non si prende mai".
9. **Schivate senza movimento** (Tartaruga, Ghiottone, Elefante, Riccio, Scarabeo): rischio di sensazione "bloccata" per personaggi che non possono fuggire; accettato perché sono Tank/Support, da verificare.
10. **Distribuzione dei ruoli sbilanciata:** 11 Fighter su 25 (vedi Parte E): troppi ruoli "centrali", pochi Assassin (4).
11. **Le cinque armi originali (le abilità originali)** restano base, ma Volo Mistico (0,8 s di invulnerabilità) è la singola abilità più "difensiva" del gioco: va confermata o ridotta.
12. **Due parate simili:** *Parata Perfetta* (Cervo, Spada e Scudo) e *Parata e Risposta* (Mangusta, Sciabola) condividono la fantasia della parata. Le distingue il risultato (il Cervo **stordisce l'attaccante** restando fermo; la Mangusta **si riposiziona alle sue spalle** infliggendo danno) e lo strumento (scudo frontale contro schivata e scatto), ma restano le due armi più vicine del documento (somiglianza lessicale 0,30, la massima): da rivalutare in playtest o da differenziare di più.

---

## Parte E — Matrice riepilogativa

### E.1 I 25 personaggi

| # | Personaggio | Categoria | Ruolo | Distanza | Schivata (indipendente dall'arma) | Arma 1 | Arma 2 | Arma 3 | Identità tattica |
|---|---|---|---|---|---|---|---|---|---|
| 1 | **Orso** — Guardia del Re | Melee | Tank | corta (1–4 U) | Spallata Corazzata | Martello Doppio da Guerra | Ascia da Guerra | Maglio Corazzato | la linea del Re — regge lo spazio, respinge, resiste. |
| 2 | **Lupo** — Arciere | Ranged | Fighter | media-lunga (5–11 U) | Balzo Indietro | Arco di Legno | Arco Ricurvo | Balestra | cacciatore di campo aperto — occupa lo spazio con frecce, sceglie quando ingaggiare. |
| 3 | **Cervo** — Paladino | Melee | Fighter (ibrido con Tank) | corta-media (2–5 U) | Passo del Cavaliere | Lancia e Scudo a Goccia | Spada e Scudo | Spadone | cavaliere nobile: reach, guardia e cariche precise. |
| 4 | **Volpe** — Ladra | Melee | Assassin | corta (1–4 U), con scatti | Ombra Furtiva | Katana e Spada Corta | Doppio Pugnale | Artigli | colpire dove l'avversario non guarda; entrare, colpire, uscire. |
| 5 | **Gufo** — Mago | Mage | Fighter (danno a distanza) | media-lunga (5–10 U) | Planata | Bastone di Cristallo | Scettro | Grimorio | padrone del campo con magie arcane; si muove con il volo. |
| 6 | **Corvo** — Cecchino Nero | Ranged | Assassin | lunga (8–14 U) | Dissolvenza di Piume | Arco da Cecchino "Becco Nero" | Archibugio Nero | Cerbottana Avvelenata | sceglie un bersaglio e lo elimina da lontano; vive di precisione, informazione (Segno) e… |
| 7 | **Camaleonte** — Predatore Invisibile | Melee con elementi Mage (illusioni) | Assassin | corta (1–5 U) | Cambio di Tinta | Pugnale Mimetico | Frusta di Lingua | Bastone Prismatico | mimetismo e agguato — fermo diventa quasi invisibile (distorsione nell'aria entro 4 U),… |
| 8 | **Cinghiale** — Bombardiere | Ranged/Melee ibrido | Fighter | media (3–8 U, tiri ad… | Rotolo a Palla | Barili Esplosivi | Trombone | Mazza Chiodata e Mine | esplosivi — fa saltare tutto, si propelle con le proprie esplosioni, vive di aree. |
| 9 | **Riccio** — Ingegnere | Ranged ibrido (strumenti) | Support | media (3–7 U) | Palla di Aculei | Chiave Inglese e Torretta | Kit Trappole | Molle e Ingranaggi | ingegneria meccanica — torrette, trappole, molle e funi. |
| 10 | **Lince** — Cacciatore | Ranged | Fighter | media (4–9 U) | Balzo Felino | Giavellotti | Reti e Bolas | Archetto da Tracciatore | inseguitore — traccia, intrappola, smaschera. |
| 11 | **Tartaruga** — Bastione | Melee | Tank | corta (1–3 U) | Ritrazione | Scudo-Guscio | Lancia-Torre | Campana da Guerra | fortezza che cammina — decide dove passa e dove no. |
| 12 | **Pipistrello** — Cantore Oscuro | Mage | Support (offensivo) | media (4–9 U) | Volo Radente | Liuto Funebre | Flauto Ipnotico | Violino Spettrale | disturbo, informazione e rubare vita — rende la vita impossibile ai nemici invece di… |
| 13 | **Tasso** — Martello di Ferro | Melee | Tank | corta (1–4 U) | Scavata | Martello da Forgia e Incudine | Tenaglie e Catene | Piccone Minatore | fabbro da guerra — erige strutture di ferro e lega i nemici. |
| 14 | **Ghiottone** — Berserker | Melee | Fighter | corta (1–3 U) | Ringhio | Mannaia Spezzaossa | Pugni di Ferro | Falce da Mietitura | brawler implacabile — vive del combattimento ravvicinato, recupera vita colpendo, non si… |
| 15 | **Donnola** — Lama Silenziosa | Melee | Assassin | corta (1–4 U) | Guizzo | Stiletto Silenzioso | Falcetto e Catena | Lame da Tana | velocità e interruzione — rapida, sfuggente, senza mimetismo. |
| 16 | **Gorilla** — Colosso | Melee | Tank | corta (1–3 U) | Salto Pesante | Guanti Colossali | Tronco da Guerra | Macigno e Catena | forza bruta — afferra, scaglia, sposta. |
| 17 | **Mangusta** — Duellante | Melee | Fighter | corta (1–3 U) | Controguizzo | Sciabola da Duello | Fioretto Lungo | Mantello e Daga | duello uno contro uno — tempo, posizione e risposte precise. |
| 18 | **Puzzola** — Dispensatore | Ranged ibrido (Mage/alchimia) | Support | media (3–7 U) | Nube di Fuga | Fiale Maleodoranti | Alambicco Portatile | Soffietto Velenoso | alchimista — dispensa pozioni agli amici e gas ai nemici. |
| 19 | **Ariete** — Sfondatore | Melee | Tank | corta con cariche (2–7 U) | Slancio Frenato | Corna Ferrate | Ariete d'Assedio Portatile | Scudo da Sfondamento | sfondare — apre varchi, rompe barriere, spinge contro i muri. |
| 20 | **Serpente** — Negromante | Mage | Fighter (evocatore) | media (4–9 U) | Strisciata Silenziosa | Falce d'Ossa | Bastone Ofidico | Teschio Rituale | attrito e servitori — consuma l'avversario con evocazioni, veleni e maledizioni. |
| 21 | **Orso Polare** — Signore del Gelo | Melee con elementi Mage | Fighter (controllo) | corta-media (2–6 U) | Scivolata sul Ghiaccio | Alabarda di Ghiaccio | Artigli di Brina | Totem Glaciale | gelo progressivo — la Brina (Rallentamento 20% per 3 s) prepara il Congelamento (radice… |
| 22 | **Salamandra** — Piromante | Mage/Ranged | Fighter | media (3–8 U) | Scivolata di Cenere | Bastone di Brace | Spada Incandescente | Calderone Ardente | fuoco ad area — zone di fuoco e danno nel tempo. |
| 23 | **Scarabeo Cervo** — Druido | Mage con elementi Melee (evocazione) | Support | media (3–7 U) | Corazza di Chitina | Bastone di Radici | Sacca di Spore | Corno da Evocazione | natura organica — piante, spore e sciami. |
| 24 | **Capra Nera** — Mago delle Ombre | Mage | Fighter | media (4–9 U) | Doppio Passo | Bastone Corneo | Pugnale Rituale | Lanterna d'Ombra | ombre e posizione — teletrasporti, zone di buio, maledizioni di vista. |
| 25 | **Elefante** — Sacerdote Celeste | Mage ibrido (sacro) con mischia leggera | Support (difensivo) | corta-media (2–6 U) | Barrito | Turibolo Celeste | Scettro Solare | Stendardo Sacro | protezione e guarigione — scudi, cure, purificazioni. |

### E.2 Le 75 armi

| # | Arma | Personaggio | Stato | Cosa cambia (identità tattica) | Unity |
|---|---|---|---|---|---|
| 1 | Martello Doppio da Guerra | Orso | ✅ originale | schiacciare e respingere. Chi lo affronta deve valutare il tempo dei suoi colpi lenti. | Bassa |
| 2 | Ascia da Guerra | Orso | 🆕 | spezzare le difese e trascinare i nemici dentro la mischia. | Media |
| 3 | Maglio Corazzato | Orso | 🆕 | controllo del terreno — l'Orso non insegue, decide dove si combatte. | Media |
| 4 | Arco di Legno | Lupo | ✅ originale | tiratore versatile: zona, perforazione e velocità. | Bassa |
| 5 | Arco Ricurvo | Lupo | 🆕 | schermagliatore mobile — spara muovendosi, non sta mai ferma. | Media |
| 6 | Balestra | Lupo | 🆕 | cecchino di posizione — pochi colpi forti, trappole, piazzamento. | Media |
| 7 | Lancia e Scudo a Goccia | Cervo | ✅ originale | controllo della distanza e guardia. | Media |
| 8 | Spada e Scudo | Cervo | 🆕 | parata e contrattacco — vince chi legge l'avversario. | Media |
| 9 | Spadone | Cervo | 🆕 | commitment e copertura per gli alleati — colpi grandi e un'aura di protezione. | Bassa-Media |
| 10 | Katana e Spada Corta | Volpe | ✅ originale | duellante agile con due lunghezze di lama. | Media |
| 11 | Doppio Pugnale | Volpe | 🆕 | colpire alle spalle — gioco di posizione e sanguinamento. | Media |
| 12 | Artigli | Volpe | 🆕 | inseguimento e frenesia — pressione costante e anti-cura. | Media |
| 13 | Bastone di Cristallo | Gufo | ✅ originale | raggi precisi, volo e grandi esplosioni ad area. | Bassa |
| 14 | Scettro | Gufo | 🆕 | catene e barriere — danno che salta tra i bersagli e protezione a tempo. | Media |
| 15 | Grimorio | Gufo | 🆕 | magia lenta e cura di squadra — ibrido mago/supporto. | Media |
| 16 | Arco da Cecchino "Becco Nero" | Corvo | 🆕 | cecchino classico: segna, carica, colpisce. | Media |
| 17 | Archibugio Nero | Corvo | 🆕 | colpo unico, rumoroso e di rottura — potente ma rivela la posizione. | Media |
| 18 | Cerbottana Avvelenata | Corvo | 🆕 | cecchino mobile con veleno e ritardo — pressione continua, danno nel tempo. | Media |
| 19 | Pugnale Mimetico | Camaleonte | 🆕 | assassino da imboscata — colpisce una volta e sparisce. | Media |
| 20 | Frusta di Lingua | Camaleonte | 🆕 | controllo a media distanza — prende, trascina, disarma. | Media |
| 21 | Bastone Prismatico | Camaleonte | 🆕 | inganno e illusioni — il nemico non sa quale sia la vera Camaleonte. | Alta |
| 22 | Barili Esplosivi | Cinghiale | 🆕 | bombe a tempo e trappole esplosive. | Media |
| 23 | Trombone | Cinghiale | 🆕 | spazzata corta e violenta con rinculo che muove il Cinghiale. | Bassa-Media |
| 24 | Mazza Chiodata e Mine | Cinghiale | 🆕 | trappole e mischia — controlla il terreno con le mine, carica e detona. | Media |
| 25 | Chiave Inglese e Torretta | Riccio | 🆕 | torretta e riparazioni — presidia un punto. | Alta |
| 26 | Kit Trappole | Riccio | 🆕 | trappole a innesco — prepara, aspetta, punisce. | Media |
| 27 | Molle e Ingranaggi | Riccio | 🆕 | mobilità di squadra e controllo dello spazio — porta gli alleati dove servono. | Media-Alta |
| 28 | Giavellotti | Lince | 🆕 | lanci richiamabili — gioca con i giavellotti conficcati a terra. | Media |
| 29 | Reti e Bolas | Lince | 🆕 | cattura e controllo a media distanza. | Media |
| 30 | Archetto da Tracciatore | Lince | 🆕 | tracciamento — la squadra vede dove vanno i nemici. | Bassa-Media |
| 31 | Scudo-Guscio | Tartaruga | 🆕 | muro personale — blocca e protegge. | Media |
| 32 | Lancia-Torre | Tartaruga | 🆕 | negazione dello spazio con portata enorme. | Media |
| 33 | Campana da Guerra | Tartaruga | 🆕 | tank di supporto — interrompe, rinfranca, protegge. | Media |
| 34 | Liuto Funebre | Pipistrello | 🆕 | zone sonore — silenzia, rivela, rallenta. | Media |
| 35 | Flauto Ipnotico | Pipistrello | 🆕 | controllo di singolo bersaglio — incanta, dissolve, fugge. | Media-Alta |
| 36 | Violino Spettrale | Pipistrello | 🆕 | drenaggio e sostegno — ruba vita e la passa. | Media |
| 37 | Martello da Forgia e Incudine | Tasso | 🆕 | strutture utili — copertura, danno nel tempo, protezione. | Media |
| 38 | Tenaglie e Catene | Tasso | 🆕 | cattura e controllo del posizionamento. | Media |
| 39 | Piccone Minatore | Tasso | 🆕 | scavo e terreno — anti-trappole e creazione di crateri. | Media |
| 40 | Mannaia Spezzaossa | Ghiottone | 🆕 | colpo singolo che fa sanguinare e premia chi insegue il ferito. | Bassa-Media |
| 41 | Pugni di Ferro | Ghiottone | 🆕 | boxe da risse — colpi rapidi che tengono il nemico "alla giusta distanza". | Media |
| 42 | Falce da Mietitura | Ghiottone | 🆕 | spazzata e riscossione — colpisce molti, recupera vita sui folti. | Media |
| 43 | Stiletto Silenzioso | Donnola | 🆕 | interrompere i lanciatori. | Media |
| 44 | Falcetto e Catena | Donnola | 🆕 | legare i bersagli mobili — nega scatti e salti. | Media |
| 45 | Lame da Tana | Donnola | 🆕 | colpisci e torna a casa — segna un punto e ci ritorna. | Media |
| 46 | Guanti Colossali | Gorilla | 🆕 | prese e lanci. | Media-Alta |
| 47 | Tronco da Guerra | Gorilla | 🆕 | bulldozer — spazza e spinge. | Media |
| 48 | Macigno e Catena | Gorilla | 🆕 | pressione da media distanza e provocazione. | Media |
| 49 | Sciabola da Duello | Mangusta | 🆕 | parata e risposta su un bersaglio solo. | Media |
| 50 | Fioretto Lungo | Mangusta | 🆕 | distanza e colpo e fuga. | Media |
| 51 | Mantello e Daga | Mangusta | 🆕 | inganno e deviazione. | Media |
| 52 | Fiale Maleodoranti | Puzzola | 🆕 | zone chimiche (danno nel tempo, malus, cura). | Media |
| 53 | Alambicco Portatile | Puzzola | 🆕 | pozioni mirate agli alleati. | Media |
| 54 | Soffietto Velenoso | Puzzola | 🆕 | nuvole di gas e pulizia del campo. | Media |
| 55 | Corna Ferrate | Ariete | 🆕 | testate e cariche. | Bassa-Media |
| 56 | Ariete d'Assedio Portatile | Ariete | 🆕 | demolizione — rompe strutture e barriere. | Media |
| 57 | Scudo da Sfondamento | Ariete | 🆕 | cariche protette e sostegno agli alleati dietro. | Media |
| 58 | Falce d'Ossa | Serpente | 🆕 | scheletri da guerra — evoca, comanda, sacrifica. | Alta |
| 59 | Bastone Ofidico | Serpente | 🆕 | veleno e vipere. | Media-Alta |
| 60 | Teschio Rituale | Serpente | 🆕 | maledizioni — indebolisce invece di colpire. | Media |
| 61 | Alabarda di Ghiaccio | Orso Polare | 🆕 | portata e gelo. | Media |
| 62 | Artigli di Brina | Orso Polare | 🆕 | aggressività fredda in mischia. | Media |
| 63 | Totem Glaciale | Orso Polare | 🆕 | zona fredda difendibile. | Media-Alta |
| 64 | Bastone di Brace | Salamandra | 🆕 | sfere e zone di fuoco. | Bassa-Media |
| 65 | Spada Incandescente | Salamandra | 🆕 | piromante di mischia — scatti infuocati e getti di fiamma. | Media |
| 66 | Calderone Ardente | Salamandra | 🆕 | zona di fuoco e vapore. | Media-Alta |
| 67 | Bastone di Radici | Scarabeo Cervo | 🆕 | radici e germogli. | Media-Alta |
| 68 | Sacca di Spore | Scarabeo Cervo | 🆕 | nuvole di spore (cura e sonno). | Media |
| 69 | Corno da Evocazione | Scarabeo Cervo | 🆕 | insetti evocati — sciami e guardiani. | Alta |
| 70 | Bastone Corneo | Capra Nera | 🆕 | portali e raggi d'ombra. | Media |
| 71 | Pugnale Rituale | Capra Nera | 🆕 | teletrasporto d'assalto. | Media |
| 72 | Lanterna d'Ombra | Capra Nera | 🆕 | controllo della visuale — rende gli alleati difficili da vedere. | Media-Alta |
| 73 | Turibolo Celeste | Elefante | 🆕 | cure ad area. | Media |
| 74 | Scettro Solare | Elefante | 🆕 | raggio e cupola. | Media |
| 75 | Stendardo Sacro | Elefante | 🆕 | aure e marcia — la squadra si muove protetta. | Media |

### E.3 Distribuzione

- **Ruoli:** Tank 5 · Fighter 11 · Assassin 4 · Support 5 (totale 25).
- **Categorie principali (prima parola):** Melee 12 · Mage 6 · Ranged 5 · Ranged/Melee 1 · Mage/Ranged 1 (alcune ibride).
- **Complessità Unity delle 75 armi:** Media 54 · Media-Alta 8 · Bassa-Media 6 · Alta 4 · Bassa 3.

---

## Parte F — Controllo qualità

> Verifiche eseguite **automaticamente sul testo di questo documento** (conteggi, campi obbligatori, valori numerici, termini vietati, duplicati) e verifiche di **lettura**. Il controllo automatico garantisce coerenza *formale*: **non sostituisce il playtest** e non prova che il gameplay sia bilanciato.

| # | Controllo | Esito | Come verificato |
|---|---|---|---|
| 1 | Esattamente **25 personaggi** | ✅ 25 (5 originali + 20 nuovi) | automatico |
| 2 | Esattamente **75 armi**, 3 per personaggio | ✅ 75 armi, 3 per ogni personaggio | automatico |
| 3 | Ogni arma ha tutti i campi del modello (10 voci) | ✅ 75/75, 0 campi mancanti | automatico |
| 4 | Ogni arma **modifica l'attacco base** | ✅ 75 attacchi base, tutti con testo diverso | automatico (campo presente e non duplicato) + lettura |
| 5 | Ogni arma **modifica tutte e tre le abilità** | ✅ 225 abilità (75×3); nomi distinti: 225; duplicati: 0 | automatico |
| 6 | Nessuna arma è una copia di un'altra | ✅ similarità lessicale massima fra due armi qualsiasi 0.30 (stesso personaggio: 0.24); nessuna coppia identica | automatico (indice di Jaccard sulle parole di attacco base e abilità) + lettura |
| 7 | Nessuna **abilità suprema** | ✅ massimo 3 abilità per arma; nessun "Abilità 4"; ricariche tra 5 e 14 s (limite 16 s); nessun effetto globale; nessun termine "suprema/ultima" nelle armi | automatico + lettura |
| 8 | **Schivate indipendenti dalle armi** | ✅ 25 schivate, una per personaggio, definite nel personaggio e non nelle armi; nessuna arma modifica la schivata | automatico (etichetta "Schivata" assente nelle schede arma) + lettura |
| 9 | **Combo a danno crescente non reintrodotta** | ✅ nessun termine di progressione ("cresc", "accumul", "colpo speciale", "ogni colpo successivo") nelle armi; le combo sono solo animazione (A.4) | automatico + lettura |
| 10 | Le **abilità originali** dei 5 originali sono presenti nell'arma originale | ✅ 15/15 nomi presenti nelle 5 armi originali | automatico |
| 11 | Controlli duri entro i limiti (≤ 1,2 s) | ✅ massimo 1.2 s per un effetto di controllo. Le durate di 1,5 s riguardano il *sollevarsi volontariamente* del Gufo (Lettura in Volo), non un controllo subito | automatico + lettura |
| 12 | Volpe: **Ombra Furtiva** distinta da **Scatto Invisibile** | ✅ difensiva con esca e 0,2 s di invulnerabilità, contro offensiva con mimetismo e nessuna invulnerabilità (A.5 e B.4) | lettura |
| 13 | Sovrapposizioni segnalate dal brief (6 coppie) | ✅ analizzate in D.5 | lettura |
| 14 | Nessun codice, v31, `main` o release toccati | ✅ solo un file in `Documentation/` su un branch separato | verifica repository |

**Difetti trovati e corretti durante il controllo:** due nomi di abilità duplicati (*Tagliola* Lupo/Riccio → Riccio ora *Morsa a Scatto*; *Sbarramento* Cinghiale/Tartaruga → Cinghiale ora *Pioggia di Piombo*) e una quasi-copia di meccanica (*Spinaio* dello Scarabeo Cervo, quasi identico al *Filo Spinato* del Riccio → ora *Fioritura Esplosiva*, bocciolo con cura e danno).

**Limiti del controllo (da non confondere con un collaudo):** la similarità lessicale non prova la diversità di gioco; il bilanciamento numerico non è stato simulato; i tempi di preavviso non sono stati provati su schermo; la fattibilità in Unity è una stima. Parti con meno certezza: strutture/evocazioni (Riccio, Serpente, Scarabeo, Tartaruga), illusioni (Camaleonte), incanto (Pipistrello), riflesso di proiettili (Mangusta).

---

## Appendice — Decisioni da approvare, lacune e stato

### Già confermato dal brief ✅
25 personaggi · 3 armi ciascuno (75) · 4 modifiche per arma (base + 3 abilità) · armi bloccate a inizio match · schivata personalizzata e indipendente · nessuna abilità suprema · combo solo animata (niente danno crescente) · nomi, identità e abilità originali dei cinque eroi · concept dei venti nuovi · distinzione Ombra Furtiva / Scatto Invisibile.

### Decisioni che richiedono la tua approvazione 🆕
1. **Armi originali di Cervo e Volpe.** Il brief parla di *lancia e scudo a goccia* (Cervo) e *katana e spada corta* (Volpe); il codice v31 ha *Spada e Scudo* e *Doppio Pugnale* come armi di partenza. Il documento usa le armi del brief come prima arma. Tengo *Spada e Scudo* e *Spadone* per il Cervo (scartata la *Lancia* isolata, ora fusa nell'originale) e *Doppio Pugnale* e *Artigli* per la Volpe (scartata la *Lama Ricurva*, troppo simile alla katana). Confermi?
2. **Rinomine rispetto al codice:** *Arco Lungo* → *Arco di Legno*; *Bastone Arcano* → *Bastone di Cristallo*; *Martello del Guardiano* → *Martello Doppio da Guerra*; *Lupo* conserva *Arco Ricurvo* e *Balestra*.
3. **Schivate:** le 25 proposte (Parte E). Cinque non spostano il personaggio (Tartaruga, Ghiottone, Riccio, Scarabeo Cervo, Elefante): accettabile per Tank e Support?
4. **Armi da fuoco** (*Archibugio Nero* del Corvo, *Trombone* del Cinghiale): coerenti col tono dark medieval fantasy, o le sostituisco con balestre/armi alchemiche?
5. **Classificazione dei ruoli:** Gufo, Serpente, Salamandra, Capra Nera e Orso Polare sono *Fighter* (danno o controllo); i *Support* sono solo Riccio, Pipistrello, Puzzola, Scarabeo Cervo, Elefante. Confermi?
6. **Regole nuove** di D: Respiro (2,5 s di immunità a controlli duri), limite di entità (2 per giocatore, 6 per squadra), non cumulabilità di scudi e cure, tetti di danno.
7. **Effetti di controllo "nuovi":** incanto (Pipistrello), provocazione leggera (Gorilla), Legame (Donnola), disarmo, accecamento: tutti accettabili?
8. **Visibilità delle scelte prima del match:** gli avversari vedono quale arma hai scelto? Due giocatori possono avere la stessa arma? (Influenza i contro-pick.)
9. **Volo Mistico (Gufo, 0,8 s di invulnerabilità)** resta com'è (✅ originale) o si riduce?
10. **Combo nel codice:** il codice v31 ha ancora ComboMult 1/1,25/1,75 e colpo finale. Quando si implementerà, va **rimosso**: lo confermi come lavoro della prossima fase?

### Lacune del repository ⚠️ (non inventate)
- Nessun dato dei 20 nuovi personaggi (statistiche, velocità, vita, aspetto).
- Dimensioni delle mappe, numero di giocatori per squadra e modalità di riferimento per il bilanciamento: non specificati (sono stati usati valori generici).
- Nessuna indicazione sull'aspetto delle armi dei 20 nuovi.
- Nessuna decisione già presa su respawn, vista della squadra o minimappa (influisce su rivelazione e mimetismo).

### Prossimi passi (non eseguiti in questa fase)
Approvazione delle decisioni sopra → taratura numerica → piano tecnico per i sistemi di A.9 → implementazione per gruppi di personaggi (a partire dai 5 originali).
