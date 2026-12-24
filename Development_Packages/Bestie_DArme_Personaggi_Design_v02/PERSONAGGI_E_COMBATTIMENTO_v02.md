# Personaggi, armi e combattimento — specifica v02

## 1. Eroi
- **Orso Guardia del Re:** tank pesante; resistenza e controllo dello spazio.
- **Lupo Arciere:** tiratore a distanza; precisione e pressione, senza kiting infinito.
- **Cervo Paladino:** difensore/supporto; protezione e recupero limitato.
- **Volpe Ladra:** assassino/skirmisher; mobilità, attacchi rapidi, ingaggio/disimpegno.
- **Gufo Mago:** mago/controllo; proiettili magici, aree ed effetti di controllo.

Statistiche placeholder: Orso 1200 HP/45 danno/3.2 velocità; Lupo 800/65/4.5; Cervo 1000/50/3.8; Volpe 750/75/5.0; Gufo 850/60/3.6. Da testare.

## 2. Armi iniziali — tutte accessibili subito
### Orso
- Martello del Guardiano: arco orizzontale pesante. Varianti: Martellata Devastante, Fortezza Vivente, Onda d'Urto.
- Ascia da Guerra: fendente frontale penetrante. Varianti: Taglio Perforante, Guardia Aggressiva, Turbine Devastante.
- Maglio Corazzato: colpo verticale lento e potente. Varianti: Schianto Stordente, Corazza Rinforzata, Terremoto.
### Lupo
- Arco Lungo: freccia lenta e potente. Varianti: Freccia Perforante, Pioggia di Frecce, Passo del Cacciatore.
- Arco Ricurvo: frecce rapide. Varianti: Raffica Rapida, Frecce Incrociate, Passo del Cacciatore.
- Balestra: dardo lento e penetrante. Varianti: Dardo Perforante, Ricarica Tattica, Tiro Devastante.
### Cervo
- Spada e Scudo: colpo equilibrato. Varianti: Colpo Sacro, Scudo della Foresta, Benedizione Ancestrale.
- Spadone: ampio arco pesante. Varianti: Fendente Sacro, Guardia Potenziata, Onda Benedetta.
- Lancia: affondo lungo. Varianti: Affondo Sacro, Muro di Lance, Carica del Paladino.
### Volpe
- Doppio Pugnale: combo rapida. Varianti: Doppio Fendente, Ombra Furtiva, Colpo alle Spalle.
- Artigli: colpi ravvicinati molto rapidi. Varianti: Raffica di Artigli, Balzo Predatore, Squarcio.
- Lama Ricurva: fendente lento e penetrante. Varianti: Taglio Profondo, Passo d'Ombra, Danza delle Lame.
### Gufo
- Bastone Arcano: proiettile arcano medio. Varianti: Dardo Arcano, Catena di Ghiaccio, Tempesta Arcana.
- Scettro: dardo rapido e preciso. Varianti: Lama di Luce, Sigillo Vincolante, Raggio Arcano.
- Grimorio: incantesimo lento ad area. Varianti: Runa Esplosiva, Maledizione Gelida, Portale Arcano.

## 3. Attacco e input
Attacco base skillshot: premere, trascinare, rilasciare. Melee: drag determina direzione/arco; ranged: traiettoria. Niente joystick destro; joystick sinistro solo movimento. Multitouch con finger ID distinti. Drag annullato = nessun attacco e nessun cooldown. Aim assist opzionale. PC mouse/tastiera; gamepad futuro.

## 4. Cast e canalizzazione
Attacchi base con preparazione/cast; durante il movimento la velocità può ridursi. Ogni abilità definisce se si lancia in movimento, da fermi o in canalizzazione. Configurare cast time, movimento e moltiplicatore, durata/tick, mira durante channel, cancellazione, interruptibilità, protezione, recovery ed effetto finale. Cancellazione volontaria channel: cooldown default 40% del normale, configurabile; non deve attivare l'effetto finale.

## 5. Combo temporizzate
Ogni attacco ha preparazione, impatto e finestra combo. Input troppo presto/tardi interrompe la sequenza. Feedback solo visivo: bagliore arma, pulsante illuminato nella finestra, flash oro per perfect, indicatore normale per timing valido, scomparsa se mancato.
Perfect bonus: Orso potenzia il prossimo colpo; Lupo il prossimo tiro; Cervo cura subito una piccola quantità; Volpe ottiene velocità per breve tempo; Gufo potenzia il prossimo incantesimo. Un bonus attivo alla volta; niente stacking di potenza. Bonus per colpo/incantesimo da consumare entro 6s (proposta); velocità Volpe 3s (proposta). Percentuali da bilanciare.

## 6. Schivate
Orso rotolata corta/pesante e protettiva; Volpe scatto rapido e lungo; Lupo scivolata da cacciatore; Cervo schivata difensiva; Gufo blink breve. Otto direzioni. Invulnerabilità breve; cancella cast/channel; niente attacchi durante dodge; cooldown individuale per eroe, modificabile da arma entro min/max, mai zero. Separare distanza, durata, invulnerabilità, recovery e cooldown. Non attraversare muri; recovery vulnerabile. Prevedere counterplay contro kiting.

## 7. Status effect
Slow riduce velocità ma permette azioni; Root blocca movimento ma può permettere azioni compatibili; Stun blocca movimento/attacchi/abilità/dodge ed è raro; Knockback spinge rispettando ostacoli; Freeze è raro e non concatenabile liberamente con stun. Resistenze individuali + protezione temporanea contro controlli ripetuti. Stesso effetto refresh o prevalenza del più forte secondo regole; niente catene infinite. Dodge evita l'effetto se temporizzato prima dell'impatto, non rimuove automaticamente un effetto già applicato.

## 8. Interruzioni
Sistema ibrido: abilità leggere più facilmente interrotte; abilità potenti con protezione limitata. Super Armor protegge da alcune interruzioni ma non dai danni/invulnerabilità. Parametri: Cast Time, Interruptible, Interrupt Threshold, Super Armor, Channel Protection, Cancel Window, Recovery.

## 9. Colpi simultanei e morte
Colpi validi nello stesso tick possono applicare entrambi danno/effetti; risolvere in batch prima delle eliminazioni. Se l'attaccante muore prima che l'attacco parta, non parte; proiettile già lanciato persiste dopo morte del proprietario. Rispettare dodge/invulnerabilità e impedire doppie hit.

## 10. Equipaggiamento e progressione
Erano stati proposti slot arma/armatura/reliquia/amuleto e tre loadout per eroe. Tuttavia la decisione successiva è progressione solo cosmetica: non implementare statistiche competitive da equipaggiamento senza nuova approvazione. Tutte le armi e varianti sono disponibili subito. Missioni/obiettivi danno solo skin, outfit, accessori, cosmetici arma, VFX e animazioni estetiche. I VFX alternativi sono intercambiabili per abilità senza cambiare meccanica o bilanciamento. Nessun cosmetico modifica danno, HP, velocità, portata, cooldown o controllo.

## 11. Modalità, team e AI
Fino a 3 giocatori reali cooperano contro nemici AI; squadre flessibili 1–3, difficoltà adattata, senza riempire obbligatoriamente con bot alleati. Difendi il Re: ondate e boss AI, respawn dopo intervallo da testare, area spawn sicura, sconfitta se muore il Re. Arena 3v3: niente respawn nel round, spettatore dopo eliminazione, pareggio possibile se entrambe squadre eliminate nello stesso aggiornamento. AI adattiva e coordinata, senza wallhack o statistiche artificiali. Disconnessione: bot temporaneo controlla il personaggio; al rientro restituisce controllo e conserva stato.

## 12. Mappe ed eventi
Mappe con barriere distruttibili, cancelli/porte, barili esplosivi, trappole visibili/annunciate, passaggi alternativi e ostacoli che influenzano proiettili. Danno ambientale può colpire entrambe le squadre; niente choke point permanenti. Ogni partita genera casualmente 1 evento principale e 1–2 secondari, in momenti distinti. Eventi possibili: tempesta magica/fulmini, nebbia, incendio, cancelli mobili, gelo. Preavviso, contromisure, compatibilità con mappa e nessuna combinazione inevitabile. Interazioni speciali eroe-ambiente: ancora da decidere, non implementare come definitive.

## 13. Multiplayer
Cross-platform Android/iOS/Windows. Matchmaking pubblico/privato e inviti amici; clan rimandati. Ricerca per vicinanza e ping reale; mostrare ping e segnalare perdita pacchetti/jitter.

## 14. Architettura suggerita
HeroDefinition, WeaponDefinition, AbilityDefinition, AbilityVariantDefinition, ComboDefinition, DodgeDefinition, StatusEffectDefinition, CosmeticDefinition, EnvironmentalEventDefinition. Sistemi separati per input, skillshot, cast/channel, combo, dodge, danno, status, proiettili, hitbox, cosmetici ed eventi ambientali. ID stabili, dati separati da UI/VFX/simulazione, salvataggi cosmetici e predisposizione multiplayer.

## 15. Da non considerare definitivo
Numeri di bilanciamento, cooldown, durate e percentuali; regole esatte di resistenza; dettagli server authoritative; interazioni eroe-ambiente; bonus statistici equipaggiamento. Richiedono ulteriori decisioni e playtest.
