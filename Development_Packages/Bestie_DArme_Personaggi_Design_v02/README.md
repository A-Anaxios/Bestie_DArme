# Bestie D'Arme — Personaggi e sistemi collegati v02
Stato: specifica di progettazione, non codice Unity e non ancora integrata.
Destinazione GitHub suggerita: `Development_Packages/Bestie_DArme_Personaggi_Design_v02/`

## Decisioni confermate
- Cinque eroi: Orso Guardia del Re, Lupo Arciere, Cervo Paladino, Volpe Ladra, Gufo Mago.
- Tutte le 15 armi iniziali e tutte le varianti abilità sono disponibili subito.
- Progressione esclusivamente cosmetica: skin, outfit, accessori, cosmetici armi, VFX alternativi delle abilità. Nessun cosmetico modifica statistiche.
- Attacco base con mira manuale: pressione, trascinamento, rilascio. Niente joystick destro; joystick sinistro per movimento.
- Multitouch con finger ID separati; movimento e mira simultanei. PC: mouse/tastiera; gamepad predisposto.
- Abilità mirate con pressione e trascinamento; self-cast possibile senza trascinamento.
- Abilità configurabili come movimento consentito, lancio da fermi o canalizzazione. Annullamento volontario della canalizzazione: cooldown predefinito 40% del normale, configurabile.
- Combo a finestre temporali precise. Tempismo perfetto dà un piccolo bonus specifico per eroe, senza accumulo di potenza.
- Schivata in 8 direzioni, stile diverso per eroe, cooldown individuale modificabile dall'arma entro limiti; invulnerabilità breve, recupero vulnerabile, niente attraversamento muri.
- Status effect: slow, root, stun, knockback, freeze; resistenze individuali più protezione temporanea contro controlli ripetuti. Evitare catene e stacking infiniti.
- Interruzione ibrida: abilità leggere più interrompibili; abilità potenti con protezione limitata. Super Armor non significa invulnerabilità.
- Colpi simultanei validi risolti nello stesso intervallo; proiettili già lanciati persistono dopo la morte del proprietario.
- Arena 3v3: niente respawn durante il round. Difendi il Re: respawn previsto dopo intervallo da testare.
- Multiplayer cooperativo: fino a 3 giocatori reali contro nemici AI; squadre flessibili da 1 a 3. Bot temporaneo in caso di disconnessione.
- Mappe interattive: barriere distruttibili, cancelli, barili esplosivi, trappole leggibili, passaggi alternativi e ostacoli che influenzano i proiettili.
- Ogni partita: 1 evento ambientale principale e 1–2 secondari, scelti casualmente, distribuiti nel tempo e annunciati in anticipo.
- La decisione sulle interazioni speciali tra singoli eroi e ambiente è ancora aperta: non implementarla come definitiva.

## Eroi e valori placeholder
| Eroe | Ruolo | HP | Danno base | Velocità |
|---|---|---:|---:|---:|
| Orso | Tank / pesante | 1200 | 45 | 3.2 |
| Lupo | Tiratore / controllo | 800 | 65 | 4.5 |
| Cervo | Difesa / supporto | 1000 | 50 | 3.8 |
| Volpe | Assassino / skirmisher | 750 | 75 | 5.0 |
| Gufo | Mago / controllo | 850 | 60 | 3.6 |
Questi valori sono provvisori, non bilanciamento definitivo.

## Architettura suggerita
Definizioni dati con ID stabili: HeroDefinition, WeaponDefinition, AbilityDefinition, AbilityVariantDefinition, ComboDefinition, DodgeDefinition, StatusEffectDefinition, CosmeticDefinition, EnvironmentalEventDefinition. Separare dati, input, simulazione, UI e VFX. Salvare loadout e cosmetici; predisporre sincronizzazione multiplayer.

## Attenzione
Lo slot equipaggiamento statistico (armatura/reliquia/amuleto) era stato ipotizzato, ma la successiva decisione di progressione cosmetica-only prevale: non implementare bonus competitivi o potenziamenti permanenti senza nuova approvazione. Numeri e durate richiedono playtest.
