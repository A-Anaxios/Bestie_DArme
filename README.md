# Bestie D’Arme

Gioco arena fantasy medievale con eroi animali e combattimenti isometrici.

## Direzione
- Visuale 3D isometrica, stile low-poly fantasy medievale.
- Piattaforme previste: Android, iOS e Windows.
- Tecnologia prevista: Unity + C#.
- Prima arena: Fortezza del Re, pietra scura, torce calde, nebbia e atmosfera fantasy cupa ma leggibile.

## Eroi e abilità
| Eroe | Arma | Abilità |
|---|---|---|
| Orso Guardia del Re | Martello da guerra | Carica devastante; Martellata ad area; Fortezza del Re |
| Lupo Arciere | Arco | Pioggia di frecce; Freccia perforante; Passo del predatore |
| Cervo Paladino | Lancia e scudo | Affondo della lancia; Scudo protettivo; Carica del paladino |
| Volpe Ladra | Katana e spada corta | Doppio fendente; Scatto invisibile; Danza delle lame |
| Gufo Mago | Bastone cristallino | Dardo arcano; Volo mistico; Esplosione arcana |

## Modalità previste
- Arena 3v3 online.
- Difendi il Re cooperativa contro IA.
- Arena libera offline contro bot.

## Primo traguardo
Prototipo offline Android: Fortezza del Re, Orso giocabile, joystick touch, attacco base, tre abilità, schivata con breve invulnerabilità, bot e vittoria eliminando i nemici.

## Struttura importata
- `Prototype_v27/`: sorgenti del prototipo offline v27.
- `Prototype_v28/`: v28 = v27 + feedback di combattimento (barre della vita e flash al colpo).
- `Prototype_v29/`: v29 = v28 + combo a 3 colpi, IA dei bot con segnale d'attacco e controlli multitocco.
- `Development_Packages/`: pacchetti ZIP delle tappe v01-v27, conservati separatamente per evitare conflitti tra versioni.
- `Documentation/`: roadmap, architettura e roster.

## Stato e limiti verificati
Il pacchetto v27 contiene sorgenti C# e impostazioni iniziali Unity, ma non è un APK. Non è stato compilato né testato in Unity o su dispositivo Android. I pacchetti precedenti sono tappe incrementali e non vanno sovrapposti indiscriminatamente: alcuni script hanno dipendenze e API che richiedono integrazione.
