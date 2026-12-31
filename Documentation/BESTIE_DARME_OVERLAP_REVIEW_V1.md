# BESTIE D'ARME — Revisione completa delle sovrapposizioni (V1)

**Aggiornamento 30/12/2026:** **tutte le correzioni R1–R17 sono state approvate** (R17: la Planata del Gufo resta) e **applicate nella V3** del design (`BESTIE_DARME_WEAPON_DESIGN_V3.md`). Terzo colpo della combo: solo estetica. Ruoli: 4, con sottocategoria Ranged/Melee/Mage.

**Stato originale (29/12):** revisione prima di qualunque implementazione; nessun codice, v30, v31, `main` o release toccati.

Riferimento: `BESTIE_DARME_WEAPON_DESIGN_V2.md` (stesso branch `docs/weapon-design-v2`), con le tue decisioni del 29/12/2026 già applicate.

## 0. Sintesi

- Analizzate **25 personaggi, 75 armi, 225 abilità, 75 attacchi base, 25 schivate**.
- **Nessuna arma è una copia di un'altra** e le sei coppie richieste restano distinte, ma ho trovato **6 sovrapposizioni forti (P1)**, **9 parziali (P2)** e **2 di nome/minori (P3)**: in tutto **17 correzioni proposte**.
- Le sovrapposizioni più importanti: due abilità di **presa e lancio** quasi identiche (Tasso/Gorilla), **quattro cure di zona** praticamente uguali (Elefante/Scarabeo/Puzzola), **tre cariche in linea con spinta** (Orso/Cervo/Ariete), **tre scudi con ritorsione** elementale e due **schivate che duplicano un'abilità dello stesso personaggio** (Camaleonte, Tartaruga).
- I **controlli nuovi** (incanto, provocazione leggera, legame, accecamento) sono già ben distinti: ognuno compare in 1–2 abilità.
- Le tue **decisioni 1–8** sono rispettate (verifica nel capitolo 10). **Ruoli:** i tre riassegnati restano provvisori perché **non esistono statistiche** dei nuovi personaggi.

## 1. Metodo e limiti

1. Ho classificato ogni abilità, attacco base e schivata in **famiglie di meccaniche** (scatto, presa, zona, cura, scudo, struttura, rivelazione, ecc.) con regole sul testo, poi ho **riletto a mano** ogni gruppo sospetto: i conteggi automatici contengono falsi positivi (per esempio "struttura" scatta anche su abilità che citano un muro come bersaglio) e sono indicati come *stime*; i gruppi dei capitoli 6–7 sono invece **verificati a mano**.
2. La similarità fra personaggi è il **coseno** delle famiglie usate nelle 9 abilità e nella schivata: indica quanto due kit si assomigliano come *tipi* di meccanica, non come gioco reale.
3. **Limiti:** nessuna simulazione, nessuna statistica reale (non esistono per i nuovi personaggi), nessuna prova su schermo. È un'analisi di design, non un collaudo.

## 2. Famiglie di meccaniche (stima automatica)

| Famiglia | Abilità | Personaggi | Lettura |
|---|---|---|---|
| scatto | 35 | 19 | normale: lo scatto è lo strumento base di apertura |
| proiettile | 33 | 16 | normale |
| spinta | 24 | 13 | normale |
| cono | 24 | 16 | normale |
| zona | 23 | 14 | normale |
| struttura | 23 | 11 | **affollata** (falsi positivi inclusi; verificata a mano nel cap. 6) |
| rallentamento | 21 | 14 | spesso effetto secondario: ok |
| linea/raggio | 18 | 14 |  |
| cura | 18 | 10 | **concentrata** su pochi personaggi ma con duplicati (cap. 6) |
| riduzione danni/invulnerabilità | 15 | 14 |  |
| rivelazione/marchio | 12 | 7 | **diffusa** (cap. 6) |
| stordimento | 11 | 7 |  |
| pulizia | 10 | 8 |  |
| evocazione/illusione | 10 | 4 | concentrata su 4 personaggi: ok |
| mimetismo | 9 | 7 | 4 personaggi: ok |
| teletrasporto | 9 | 7 | concentrata su Capra Nera (cap. 6–7) |
| trascinamento/presa | 8 | 7 | **diffusa** (cap. 6) |
| sollevamento/abbattimento | 7 | 6 |  |
| scudo | 7 | 6 | con duplicati (cap. 6) |
| trappola/mina | 7 | 3 |  |
| parata/riflesso | 7 | 4 |  |
| radice | 6 | 5 |  |
| blocco della vista | 6 | 6 | **diffuso** (cap. 6) |
| silenzio/disarmo | 5 | 4 |  |
| incanto/provocazione/legame/accecamento | 4 | 4 | ✅ ben distinti |

## 3. Ruoli: evidenza dal kit

> ⚠️ **Non esiste alcuna statistica** (vita, velocità, danno) dei 20 nuovi personaggi nel repository: i ruoli si basano sul **concept** e sul **kit proposto**. Il conteggio mostra, su 9 abilità, quante contengono danno diretto, controllo, mobilità, difesa/cura, utilità. È indicativo: Brina/Congelamento, per esempio, non sono rilevati come controllo.

| Personaggio | Ruolo | Danno | Controllo | Mobilità | Difesa/cura | Utilità | Nota |
|---|---|---|---|---|---|---|---|
| Orso | Tank | 5 | 8 | 3 | 3 | 0 |  |
| Lupo | Fighter | 5 | 1 | 2 | 2 | 3 |  |
| Cervo | Fighter | 5 | 5 | 5 | 2 | 0 | Ibrido Tank/Fighter: resta Fighter |
| Volpe | Assassin | 6 | 1 | 3 | 1 | 3 |  |
| Gufo | Fighter | 6 | 3 | 2 | 3 | 0 | Categoria Mage ✅ confermata, ruolo Fighter |
| Corvo | Assassin | 4 | 3 | 0 | 2 | 4 |  |
| Camaleonte | Assassin | 3 | 5 | 3 | 1 | 5 |  |
| Cinghiale | Fighter | 7 | 3 | 2 | 0 | 4 |  |
| Riccio | Support | 3 | 4 | 1 | 1 | 5 |  |
| Lince | Fighter | 5 | 3 | 0 | 0 | 2 |  |
| Tartaruga | Tank | 4 | 3 | 1 | 3 | 4 |  |
| Pipistrello | Support | 4 | 5 | 1 | 2 | 1 |  |
| Tasso | Tank | 7 | 3 | 1 | 1 | 2 |  |
| Ghiottone | Fighter | 8 | 3 | 1 | 4 | 0 | Il danno non emerge dal conteggio (sostentamento e mischia): Fighter coerente |
| Donnola | Assassin | 6 | 5 | 4 | 1 | 1 |  |
| Gorilla | Tank | 7 | 5 | 1 | 1 | 1 |  |
| Mangusta | Assassin | 6 | 0 | 4 | 4 | 0 | Burst basso (14–16 PV a colpo), mobilità e finestre reattive alte → Assassin (duellante) provvisorio, dubbio con Fighter |
| Puzzola | Support | 3 | 1 | 0 | 4 | 1 |  |
| Ariete | Tank | 5 | 6 | 3 | 1 | 1 |  |
| Serpente | Fighter | 4 | 3 | 0 | 1 | 6 | Evocazioni e maledizioni: resta Fighter (evocatore); possibile Support offensivo |
| Orso Polare | Tank | 5 | 1 | 1 | 1 | 3 | Brina e Congelamento non sono rilevati dal conteggio; kit difensivo (Pelle di Ghiaccio, Letargo, Totem) → Tank provvisorio, dubbio con Fighter di controllo |
| Salamandra | Fighter | 8 | 0 | 1 | 1 | 2 |  |
| Scarabeo Cervo | Support | 6 | 3 | 0 | 4 | 4 |  |
| Capra Nera | Assassin | 4 | 0 | 2 | 3 | 6 | Utilità e mobilità alte, base debole → Assassin (Mage) provvisorio, dubbio con Fighter |
| Elefante | Support | 2 | 2 | 1 | 6 | 2 |  |

**Distribuzione dopo la riassegnazione:** Tank 6 · Fighter 8 · Assassin 6 · Support 5 (prima 5/11/4/5). **Conclusione:** l'evidenza sostiene Tank/Support/Assassin dove il kit è netto; per **Orso Polare, Mangusta e Capra Nera** l'assegnazione è **provvisoria** e va riconfermata quando esisteranno le statistiche.

## 4. Le sei coppie richieste

| Coppia | Somiglianza dei kit | Verdetto | Punti di contatto residui |
|---|---|---|---|
| Tasso / Mangusta | 0.20 | ✅ Distinti | Nessun contatto di meccanica: strutture/catene contro parate/scambi. Solo la presa di Tasso è vicina a quella del Gorilla (R1), non alla Mangusta. |
| Camaleonte / Donnola | 0.57 | ⚠️ Da correggere (P1–P2) | Entrambi assassini con controllo e mobilità: *Sparizione* duplica la schivata del Camaleonte (R5); *Lingua Rapace* (Camaleonte) e *Strattone* (Donnola) sono due modi di "essere tirati". |
| Pipistrello / Elefante | 0.41 | ✅ Distinti | Offensivo contro difensivo. Attenzione solo alle cure (R2) e alla schivata del Pipistrello che rivela come il suo Eco (R9). |
| Riccio / Scarabeo Cervo | 0.34 | ✅ Distinti (con riserva) | Meccanica contro natura; riserva: strutture con scudo/cura da entrambe le parti (R2, R15). |
| Cinghiale / Tartaruga | 0.32 | ✅ Distinti | Offensivo esplosivo contro difensivo territoriale; nessun contatto. |
| Corvo / Salamandra | 0.44 | ✅ Distinti (con riserva) | Precisione contro area; riserva: entrambi bloccano la vista (R11, R14). |

## 5. Altre coppie con kit simili

| Coppia | Somiglianza | Cosa condividono davvero | Verdetto |
|---|---|---|---|
| Orso / Ariete | 0.79 | Cariche in linea con spinta laterale e impatto | **P1** → R3 |
| Orso Polare / Salamandra | 0.76 | Specchio ghiaccio/fuoco: scia, scudo elementale, zona, aura | **P1–P2** → R4, R7 |
| Tartaruga / Orso Polare | 0.74 | Scudi/rifugi difensivi con ritorsione e rallentamenti | **P1** → R4, R6 |
| Gufo / Gorilla | 0.72 | Nessun contatto reale | ✅ nessuna azione |
| Lupo / Gufo | 0.71 | Solo l'essere tiratori a distanza con zone e linee | ✅ nessuna azione |
| Lupo / Orso Polare | 0.71 | Famiglie generiche in comune | ✅ nessuna azione |
| Cervo / Mangusta | 0.71 | Parate con finestra reattiva | P2 → R10 |
| Cervo / Ariete | 0.71 | Cariche con scudo che spingono | **P1** → R3 |
| Tartaruga / Tasso | 0.71 | Strutture e ritorsione | P2 → R4, R15 |
| Gorilla / Ariete | 0.70 | Famiglie generiche in comune | ✅ nessuna azione |
| Corvo / Lince | 0.70 | Rivelazione e marchio a distanza | P2 → R13 |
| Riccio / Tartaruga | 0.69 | Strutture bloccanti e protezioni | P2 → R15 |

## 6. Gruppi di abilità sovrapposte (verificati a mano)

| # | Gruppo | Abilità coinvolte | Valutazione |
|---|---|---|---|
| 1 | Presa e lancio | Tasso *Presa di Tenaglia* · Gorilla *Afferra e Scaglia* | **Quasi identiche** (presa a 2,5 U con preavviso 0,4–0,5 s, lancio dietro/avanti) → R1 |
| 2 | Altri trascinamenti | Orso *Carica Squarciante* · Camaleonte *Lingua Rapace* · Lince *Bolas Rotanti* · Tasso *Catena d'Ancoraggio* · (verso sé) Camaleonte *Aggancio*, Donnola *Strattone* · (alleato) Riccio *Cavo d'Acciaio* | Nove effetti di "tirare": geometrie diverse ma troppo frequenti; **ridurre di uno o due** (R1 ne elimina uno) |
| 3 | Cure di zona | Elefante *Incenso Curativo* · Scarabeo Cervo *Spore Rigeneranti* e *Fioritura* · Puzzola *Fiala Curativa* (+ *Germoglio Curativo*) | **Stessa abilità travestita** (zona r 2,5–4 U, 3–3,5 s, 3–5 PV/s) → R2 |
| 4 | Cariche con spinta | Orso *Carica Devastante* (✅ originale) · Cervo *Carica del Paladino* (✅ originale) · Ariete *Carica d'Ariete* e *Carica di Scudo* · Cinghiale *Carica a Testa Bassa* | Tre cariche in linea che spingono di lato → R3 (Cinghiale ok: termina con colpo, non spinge) |
| 5 | Scudi con ritorsione | Tasso *Armatura Forgiata* · Orso Polare *Pelle di Ghiaccio* · Salamandra *Scudo di Fiamma* (+ Tartaruga *Tana*, Ghiottone *Mantello Lacero*, schivata Riccio) | Stessa struttura "scudo + danno/effetto a chi colpisce" per tre personaggi → R4; gli altri sono identitari |
| 6 | Strutture che bloccano | Tartaruga *Muro di Guscio* e *Palizzata* · Tasso *Puntello* · Riccio *Scudo a Molla* · Lupo *Postazione* · Gorilla *Tronco Rotolante* · Elefante *Cupola di Luce* | Otto abilità: rischio ingombro; regole D.8 già limitano → R15 su Tasso |
| 7 | Rivelazione/marchio | Corvo *Occhio del Corvo*, *Dardo Rivelatore* · Lince *Occhio Felino*, *Freccia Tracciante* · Pipistrello *Eco Rivelatore* · (basi) Corvo *Segno*, Lince *Traccia* | Sei abilità: svalutano il mimetismo (Volpe, Camaleonte) → R13 |
| 8 | Blocco/riduzione della vista | Corvo *Sfera Fumogena* (+ schivata) · Puzzola *Nuvola Tossica* · Salamandra *Vapore* · Orso Polare *Tempesta Bianca* · Capra Nera *Zona d'Oscurità* · Camaleonte *Lampo Cromatico* (accecamento) | Sei–sette: troppe; tenerle a Corvo, Puzzola, Capra, Camaleonte → R11, R14 |
| 9 | Teletrasporti e ritorni | Volpe *Passo alle Spalle* · Gufo *Passo Lunare* · Camaleonte *Scambio di Colori* · Donnola *Ritorno alla Tana* · Mangusta *Parata e Risposta* (scatta dietro) · Capra Nera *Portale d'Ombra*, *Segno d'Ombra* (+ schivate Mangusta e Capra) | Otto abilità e due schivate; la Capra ne ha **tre con riattivazione** → R8, R10 |
| 10 | Parate e finestre reattive | Cervo *Scudo Protettivo*, *Parata Perfetta* · Mangusta *Parata e Risposta*, *Contratempo*, *Mantello Deflettore* · Ghiottone *Guardia Pugilistica* | Distinte per bersaglio (mischia/proiettili/scatto), ma Mangusta le usa in **tutte e tre** le armi: coerente con il duellante, da tenere d'occhio (R10) |
| 11 | Evocazioni | Serpente (4 + serpe) · Scarabeo Cervo (2) · Camaleonte (illusioni) · Riccio (torretta) | ✅ funzioni diverse; carico tecnico alto, non sovrapposizione |
| 12 | Controlli nuovi | Incanto (Pipistrello) · Provocazione (Gorilla) · Legame (Donnola) · Accecamento (Camaleonte) | ✅ ognuno in 1–2 abilità; effetti distinti (D.4) |

## 7. Sovrapposizioni dentro lo stesso personaggio

Controllato schivata contro tre armi (la schivata non cambia con l'arma, quindi se coincide con un'abilità di una sola arma quella arma ne è penalizzata):

| Personaggio | Schivata | Abilità che la duplica | Gravità |
|---|---|---|---|
| Camaleonte | Cambio di Tinta (invisibile 0,8 s) | Pugnale Mimetico: *Sparizione* (invisibile 2,5 s) | **P1** → R5 |
| Tartaruga | Ritrazione (0,5 s invulnerabile e immobile) | Scudo-Guscio: *Tana* (1,5 s, −70%, immobile) | **P1** → R6 |
| Salamandra | Scivolata di Cenere (partenza in fiamme) | Spada Incandescente: *Scatto Infuocato* (scia di fuoco) | P2 → R7 |
| Capra Nera | Doppio Passo (blink + ritorno) | Bastone Corneo *Portale d'Ombra* e Pugnale Rituale *Segno d'Ombra* (riattivazione) | P2 → R8 |
| Pipistrello | Volo Radente (eco che rivela) | Liuto Funebre: *Eco Rivelatore* | P2 → R9 |
| Mangusta | Controguizzo (passa dietro il nemico) | Sciabola: *Parata e Risposta* (scatta dietro l'attaccante) | P2 → R10 |
| Corvo | Dissolvenza di Piume (nube che oscura la vista) | Archibugio Nero: *Sfera Fumogena* | P2 → R11 |
| Lupo | Balzo Indietro | Arco Ricurvo: *Capriola del Predatore* | P2 → R12 |
| Gufo | Planata (volo radente) | *Volo Mistico* (✅ originale), *Lettura in Volo* | P3 → R17 (da decidere) |
| Elefante | Barrito (pulisce gli alleati) | Turibolo *Soffio Purificante*; Scettro *Alba* | P3: coerente con l'identità, nota |

Per ogni personaggio i tre slot di abilità usano **famiglie diverse nelle tre armi** (nessuno slot ha tre armi con la stessa funzione): la diversità fra armi è confermata.

## 8. Funzione delle 25 schivate

| Funzione | Personaggi |
|---|---|
| Ritirata / riposizionamento difensivo | Lupo (indietro), Cervo (laterale + guardia), Volpe (laterale + esca), Corvo, Lince (balzo), Gorilla (salto + onda) |
| Scatto offensivo o con contatto | Cinghiale (rotolo), Salamandra (partenza in fiamme), Serpente (ignora zone lente), Orso Polare (scivolata lunga con scia) |
| Mimetismo / non bersagliabile | Camaleonte, Tasso (scavata), Pipistrello (volo + eco) |
| Riduzione danni o immunità breve | Orso, Riccio (riflette), Tartaruga (invulnerabile), Scarabeo Cervo (annulla un colpo), Ghiottone (pulisce + riduce) |
| Volo | Gufo, Pipistrello |
| Scambio / blink / cariche | Mangusta (scambio), Capra Nera (blink + ritorno), Donnola (2 cariche), Ariete (frena la carica) |
| Utilità di gruppo | Elefante (pulisce gli alleati), Puzzola (nube di fuga) |

Nessuna coppia di schivate è identica. **Volpe: Ombra Furtiva ≠ Scatto Invisibile** ✅ (passo laterale difensivo con esca, contro scatto offensivo con mimetismo). Cinque schivate non spostano il personaggio (Tartaruga, Ghiottone, Riccio, Scarabeo, Elefante): coerente con Tank/Support, da verificare in gioco.

## 9. Nomi

- Parole iniziali molto ripetute: **Carica ×9**, Passo ×5, Dardo ×4, Freccia ×3, Pioggia ×3, Scatto ×3, Balzo ×3, Danza ×3, Catena ×3, Pelle ×3. Accettabile (famiglie di nome), con due eccezioni (R16).
- **Collisione con uno stato:** *Legame di Sangue* (Serpente) ha lo stesso nome dello stato **Legame** (Donnola) ma è un'altra cosa → rinominare *Patto di Sangue*.
- *Carica Sacra* (Elefante) non è una carica offensiva: rinominare *Avanzata Sacra*.

## 10. Coerenza con le decisioni del 29/12/2026

| # | Decisione | Stato nella V2 |
|---|---|---|
| 1 | Cervo: Lancia e Scudo; Volpe: Katana e Spada Corta; Lama Ricurva eliminata; tre armi, nove abilità diverse | ✅ rispettata |
| 2 | Archibugio Nero e Trombone, estetica medievale | ✅ rispettata (vocabolario moderno sostituito, nessun termine residuo) |
| 3 | Ranged/Melee/Mage + Tank/Fighter/Assassin + Support; Gufo Mage; riequilibrio | ✅ 6/8/6/5; ⚠️ 3 ruoli provvisori |
| 4 | Respiro 2,5 s, 2/6 strutture, cure/scudi non cumulabili, strutture non ingombranti | ✅ in D.4, D.7, D.8; rischio ingombro in R15 |
| 5 | Incanto, provocazione, legame, accecamento distinti | ✅ tabella D.4 |
| 6 | Arma visibile in partita, abilità non rivelate, stessa arma ammessa | ✅ A.2 |
| 7 | Volo Mistico 0,8 s invariato | ✅ D.7 |
| 8 | Combo a 3 colpi senza moltiplicatori, effetti del terzo colpo mantenuti | ✅ in design; ⚠️ da fare nel codice (nuovo branch); domanda aperta n. 1 |

## 11. Correzioni proposte (nessuna applicata)

| ID | Pri. | Problema | Oggi | Proposta | Impatto |
|---|---|---|---|---|---|
| R1 | P1 | Due prese con lancio quasi uguali | Tasso *Presa di Tenaglia* (afferra e lancia 3 U dietro) · Gorilla *Afferra e Scaglia* | Tasso → **Tenaglia di Fabbro**: afferra il bersaglio davanti (cast 0,4 s) e lo **immobilizza in Radice 1,0 s**, senza lanciarlo; il lancio resta solo del Gorilla | Solo Tasso W2 A2 |
| R2 | P1 | Quattro cure di zona identiche | Elefante *Incenso Curativo* · Scarabeo *Spore Rigeneranti*, *Fioritura* · Puzzola *Fiala Curativa* | Elefante → **Preghiera**: cura diretta (bersaglio entro 6 U, cast 0,6 s) + purifica; Scarabeo: *Spore* resta zona, *Fioritura* → **Linfa Vitale** (rigenerazione che **segue un alleato**, non zona); Puzzola → **Fiala di Prontezza** (zona che toglie i Rallentamenti, senza cura) | Elefante W1 A1, Scarabeo W2 A3, Puzzola W1 A3 |
| R3 | P1 | Tre cariche in linea con spinta laterale | Orso/Cervo (originali ✅ invariate) · Ariete *Carica d'Ariete*, *Carica di Scudo* | Ariete *Carica d'Ariete* → **trasporta** il primo bersaglio fino al muro/ostacolo (max 7 U) e lo stordisce 0,6 s all'impatto, **senza spingere di lato**; *Carica di Scudo* → **Urto di Scudo** (3 U, **abbattimento 0,6 s**, niente spinta laterale) | Ariete W1 A1, W3 A1 |
| R4 | P1 | Scudo + ritorsione ripetuto | Tasso *Armatura Forgiata* · Orso Polare *Pelle di Ghiaccio* · Salamandra *Scudo di Fiamma* | Tasso → scudo 35 PV con **immunità alle spinte** (no ritorsione); Orso Polare → scudo che, **se spezzato, applica Brina r 2 U**; Salamandra → **Mantello di Brace**: aura r 1,5 U, 3 PV/s per 3 s, **senza scudo** | 3 abilità |
| R5 | P1 | Schivata duplicata da un'abilità | Camaleonte dodge *Cambio di Tinta* ≈ W1 *Sparizione* | *Sparizione* → **Immobilità Mimetica**: invisibile **solo da fermo** per 3 s (il movimento la spezza); la schivata resta invisibile **in movimento** 0,8 s | Camaleonte W1 A2 |
| R6 | P1 | Schivata duplicata da un'abilità | Tartaruga dodge *Ritrazione* ≈ W1 *Tana* | *Tana* → **Spalle Larghe**: per 2 s gli alleati r 3 U dietro di lei subiscono −30% danni, lei è ferma | Tartaruga W1 A2 |
| R7 | P2 | Due scie di fuoco nello stesso kit | Salamandra dodge *Scivolata di Cenere* ≈ W2 *Scatto Infuocato* | Schivata → **solo scatto di 3 U con 0,2 s di invulnerabilità e rimozione delle Bruciature subite**, niente fiamme | Salamandra dodge |
| R8 | P2 | Tre teletrasporti con riattivazione | Capra Nera dodge, *Portale d'Ombra*, *Segno d'Ombra* | *Segno d'Ombra* → **teletrasporto automatico** dopo 1,0 s (niente riattivazione); dodge e Portale restano | Capra W2 A1 |
| R9 | P2 | Rivelazione in schivata e in abilità | Pipistrello dodge *Volo Radente* (eco) ≈ *Eco Rivelatore* | Schivata → volo di 4 U con 0,2 s di invulnerabilità, **senza eco** | Pipistrello dodge |
| R10 | P2 | Posizionamento alle spalle duplicato | Mangusta dodge *Controguizzo* ≈ *Parata e Risposta* | Schivata → **Schivata Rasoterra**: scatto laterale di 3 U con 0,25 s di invulnerabilità, che termina **rivolto verso il nemico più vicino** | Mangusta dodge |
| R11 | P2 | Vista oscurata in schivata e in abilità | Corvo dodge ≈ *Sfera Fumogena* | Schivata → blink di 3 U con **piume solo visive**, senza oscurare la vista | Corvo dodge |
| R12 | P2 | Riposizionamento ripetuto | Lupo dodge *Balzo Indietro* ≈ *Capriola del Predatore* | *Capriola* → **Tiro Acrobatico**: salto laterale di 2 U che spara 3 frecce a ventaglio (cono 40°, 6 PV ciascuna) | Lupo W2 A3 |
| R13 | P2 | Rivelazione troppo diffusa | Corvo *Occhio del Corvo* e *Dardo Rivelatore* | Cerbottana A2 → **Dardo Adesivo**: resina che dà Rallentamento 30% per 2 s e Marchio 2 s (al posto della rivelazione lunga) | Corvo W3 A2 |
| R14 | P2 | Vista bloccata ovunque | Salamandra *Vapore* · Orso Polare *Tempesta Bianca* | Togliere il blocco/riduzione della vista: *Vapore* solo danno e Bruciatura; *Tempesta Bianca* solo Brina. La vista resta a Corvo, Puzzola, Capra, Camaleonte | 2 abilità |
| R15 | P2 | Troppe strutture bloccanti | Tasso *Puntello* (muro) e altre | *Puntello* → **Cumulo di Macerie**: ostacolo basso (1,2 U) che **ripara dai proiettili ma non blocca il movimento** | Tasso W3 A3 |
| R16 | P3 | Nomi ambigui | Serpente *Legame di Sangue* · Elefante *Carica Sacra* | → *Patto di Sangue* · *Avanzata Sacra* | 2 nomi |
| R17 | P3 | Gufo: tre fonti di volo | Planata + *Volo Mistico* (✅ originale) + *Lettura in Volo* | Opzione: lasciare così (il volo è l'identità del Gufo) oppure cambiare la sola schivata in **Scarto Arcano** (blink laterale di 3 U). **Non tocco *Volo Mistico*** | Gufo dodge (opz.) |

## 12. Già distinto: non va toccato

Tasso e Mangusta · Pipistrello ed Elefante · Cinghiale e Tartaruga · Riccio e Scarabeo (salvo R2/R15) · le armi dello stesso personaggio (famiglie diverse in ogni slot) · i quattro nuovi controlli · le cinque armi originali con le abilità originali.

## 13. Piano di implementazione (NON eseguito)

1. **Prima:** tue risposte alle correzioni R1–R17 e alle domande del capitolo 14; V3 del documento con le correzioni approvate.
2. **Nuovo branch `feature/v32-weapon-redesign` creato da v31.** v30 e v31 restano intatte come riferimento.
3. **Combo:** rimuovere i moltiplicatori 1/1,25/1,75, mantenere i tre colpi, le animazioni e gli effetti del terzo colpo; aggiornare test automatici (oggi verificano 20/25/35), testi dei suggerimenti in 4 lingue e documentazione.
4. **Modello dati:** schivata per personaggio (oggi unica e uguale per tutti), armi originali di Cervo e Volpe, nuove categorie/ruoli.
5. **Sistemi nuovi** (A.9 della V2), a gruppi, con test automatici per ognuno: stati e Respiro, entità persistenti con limiti, evocazioni, mimetismo, parate, spostamenti forzati.
6. **Personaggi in gruppi**, a partire dai 5 originali, ciascun gruppo con build, test automatici e verifica del log.
7. **Ad ogni passo:** build su GitHub Actions, risultato letto nel log; l'APK solo dopo un riscontro reale.

## 14. Domande per te e cose non ancora definite

**Domande:** (1) approvi R1–R17 (tutte, alcune, con modifiche)? (2) il terzo colpo della combo conserva anche la portata e la spinta maggiori del codice? (3) i tre ruoli provvisori vanno bene finché mancano le statistiche? (4) per R17 lascio la Planata del Gufo?

**Non ancora definito (non inventato):** statistiche, vita, velocità e aspetto dei 20 nuovi personaggi · aspetto delle loro armi · dimensioni delle mappe · numero di giocatori per squadra · respawn, minimappa e vista di squadra · taratura numerica di tutti i valori (sono valori guida).
