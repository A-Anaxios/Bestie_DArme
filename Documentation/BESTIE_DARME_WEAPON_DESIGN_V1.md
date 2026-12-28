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

