# Bestie D'Arme v32 — Fase 1: combo a danno piatto

Ramo: `feature/v32-weapon-redesign` — progetto: `Prototype_v32/Bestie_DArme_v32_Offline_Arena/`, copia autonoma di `Prototype_v31`.
**v30 e v31 non sono state modificate** e restano come riferimento. Design di riferimento: `docs/weapon-design-v3` (`BESTIE_DARME_WEAPON_DESIGN_V3.md`).

## Cosa contiene questa fase
Decisione dell'utente (29–30/12/2026): **niente danno crescente nella combo; il terzo colpo è solo estetico.**
- **Rimossi i moltiplicatori 1 / 1,25 / 1,75.** `BestieCharacter.ComboDamage(step)` restituisce sempre il danno base: i tre colpi infliggono lo stesso danno. Il campo `ComboMult` non esiste più.
- **Tre colpi identici nel comportamento:** portata, angolo di colpo e tempo di recupero sono uguali per tutti e tre (valori del primo colpo). Il terzo colpo **non spinge più** e, per i personaggi con attacco in linea, **non perfora più**: colpisce il nemico più vicino come gli altri.
- **Mantenuti** la combo a tre attacchi, le animazioni e gli effetti visivi del terzo colpo (lampo più grande, onda, scritta "FINALE!"), il conteggio dei "colpi finali" per statistiche e missione giornaliera.
- **Testo dei suggerimenti** aggiornato nelle 4 lingue (il terzo colpo ha un effetto speciale ma lo stesso danno).
- **Nessun sistema** in cui gli attacchi normali accumulano potenza.

## Verifiche
- Build su GitHub Actions: **riuscita**, 0 errori e 0 avvisi C#, APK integro.
- **75 controlli automatici su 75 superati**, fra cui 4 nuovi sulla combo: danno identico per tutti i personaggi, stessa portata/angolo/recupero nei tre colpi, nessun campo `ComboMult`, nessun riferimento a `ComboMult` nel codice di gioco.
- Aggiornati i due controlli che prima verificavano 20/25/35 e "portata maggiore del terzo colpo".

## Non verificato (serve una prova su telefono)
- La **sensazione** della combo senza il colpo finale più pesante e senza la sua spinta.
- Il bilanciamento: il ritmo dei tre colpi ora è uniforme, ma nessun valore è stato ritarato.
- Tutto il resto del gioco (menu, partita, abilità con puntamento) non è stato riprovato su dispositivo.

## Non ancora fatto (fasi successive, secondo la V3 del design)
2. Schivata personalizzata per personaggio (oggi è una sola per tutti), armi originali di Cervo e Volpe, ruoli e sottocategorie nel modello dati.
3. Nuovi sistemi: stati e Respiro, entità persistenti con limiti, evocazioni, mimetismo, parate, spostamenti forzati.
4. I 25 personaggi e le 75 armi, a gruppi, a partire dai cinque originali.
Statistiche, aspetto e dimensioni delle mappe dei nuovi personaggi non sono definiti e non sono stati inventati.
