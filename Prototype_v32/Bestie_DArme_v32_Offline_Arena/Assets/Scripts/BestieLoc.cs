using System.Collections.Generic;
using UnityEngine;

public enum BestieLang { It = 0, En = 1, De = 2, Es = 3 }

// Localizzazione: tabella "chiave|it|en|de|es" (una riga per testo). T(chiave) restituisce il testo nella lingua scelta
// nelle Opzioni; se la traduzione manca si usa l'inglese. Tf formatta i segnaposto {0}, {1}...
public static class BestieLoc
{
    public static BestieLang Current = BestieLang.It;
    public static readonly string[] LanguageNames = { "Italiano", "English", "Deutsch", "Español" };

    private static Dictionary<string, string[]> table;

    public static string T(string key)
    {
        if (table == null) Build();
        string[] row;
        if (!table.TryGetValue(key, out row)) return "[" + key + "]";
        string s = row[(int)Current];
        return string.IsNullOrEmpty(s) ? row[1] : s;
    }

    public static string Tf(string key, params object[] args)
    {
        return string.Format(T(key), args);
    }

    private static void Build()
    {
        table = new Dictionary<string, string[]>();
        string[] lines = Data.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string l = lines[i].Trim();
            if (l.Length == 0 || l[0] == '#') continue;
            string[] p = l.Split('|');
            if (p.Length < 5) continue;
            table[p[0]] = new[] { p[1], p[2], p[3], p[4] };
        }
    }

    private const string Data = @"
# ---- comuni
back|INDIETRO|BACK|ZURÜCK|ATRÁS
select|SELEZIONA|SELECT|WÄHLEN|SELECCIONAR
selected|SELEZIONATO|SELECTED|GEWÄHLT|SELECCIONADO
play|GIOCA|PLAY|SPIELEN|JUGAR
loading|Caricamento...|Loading...|Wird geladen...|Cargando...
on|SÌ|ON|AN|SÍ
off|NO|OFF|AUS|NO
profile_default_name|Guerriero|Warrior|Krieger|Guerrero
# ---- suggerimenti nel caricamento e in partita
tip_1|Trascina a sinistra per muoverti; i pulsanti a destra attaccano e usano le abilità.|Drag on the left to move; the buttons on the right attack and cast abilities.|Links ziehen zum Bewegen; die Tasten rechts greifen an und wirken Fähigkeiten.|Arrastra a la izquierda para moverte; los botones de la derecha atacan y lanzan habilidades.
tip_2|Tocca ATTACCO tre volte di seguito: il terzo colpo ha un effetto speciale, ma lo stesso danno degli altri.|Tap ATTACK three times in a row: the third hit has a special effect, but the same damage as the others.|Tippe dreimal hintereinander auf ANGRIFF: der dritte Schlag hat einen Spezialeffekt, aber denselben Schaden wie die anderen.|Toca ATAQUE tres veces seguidas: el tercer golpe tiene un efecto especial, pero el mismo daño que los demás.
tip_3|Quando un nemico mostra il cerchio rosso, schiva: sei invulnerabile per un attimo.|When an enemy shows the red circle, dodge: you are invulnerable for a moment.|Zeigt ein Gegner den roten Kreis, weiche aus: Du bist kurz unverwundbar.|Cuando un enemigo muestra el círculo rojo, esquiva: eres invulnerable un instante.
tip_4|Colpire un nemico mentre prepara l'attacco lo interrompe.|Hitting an enemy while it prepares an attack interrupts it.|Triffst Du einen Gegner bei der Vorbereitung, wird sein Angriff unterbrochen.|Golpear a un enemigo mientras prepara el ataque lo interrumpe.
tip_5|Le abilità hanno una ricarica: guarda i secondi sul pulsante.|Abilities have a cooldown: watch the seconds on the button.|Fähigkeiten haben eine Abklingzeit: achte auf die Sekunden auf der Taste.|Las habilidades tienen enfriamiento: mira los segundos en el botón.
tut_0|Trascina il dito a sinistra per muoverti.|Drag your finger on the left to move.|Ziehe links mit dem Finger, um Dich zu bewegen.|Arrastra el dedo a la izquierda para moverte.
tut_1|Vai vicino a un manichino e tocca ATTACCO.|Go near a dummy and tap ATTACK.|Geh zu einer Puppe und tippe auf ANGRIFF.|Acércate a un muñeco y toca ATAQUE.
tut_2|Concatena tre colpi: il terzo è il finale!|Chain three hits: the third is the finisher!|Verkette drei Schläge: der dritte ist der Finisher!|Encadena tres golpes: ¡el tercero es el remate!
tut_3|Tocca SCHIVATA per scattare ed essere invulnerabile.|Tap DODGE to dash and be invulnerable.|Tippe auf AUSWEICHEN, um zu sprinten und unverwundbar zu sein.|Toca ESQUIVA para dar un salto y ser invulnerable.
tut_4|Usa una delle tre abilità.|Use one of the three abilities.|Benutze eine der drei Fähigkeiten.|Usa una de las tres habilidades.
tut_5|Tutorial completato! Continua ad allenarti o torna al menu dalla pausa.|Tutorial complete! Keep training or return to the menu from the pause screen.|Tutorial abgeschlossen! Trainiere weiter oder kehre über die Pause ins Menü zurück.|¡Tutorial completado! Sigue entrenando o vuelve al menú desde la pausa.
# ---- partita (HUD, pausa, risultati)
btn_attack|ATTACCO|ATTACK|ANGRIFF|ATAQUE
btn_dodge|SCHIVATA|DODGE|AUSWEICHEN|ESQUIVA
hud_combo|COMBO|COMBO|KOMBO|COMBO
hud_finale|FINALE!|FINISHER!|FINALE!|¡REMATE!
hud_king|RE|KING|KÖNIG|REY
hud_teams|Alleati {0}   Nemici {1}|Allies {0}   Enemies {1}|Verbündete {0}   Feinde {1}|Aliados {0}   Enemigos {1}
hud_enemies|Nemici: {0}|Enemies: {0}|Feinde: {0}|Enemigos: {0}
hud_wave_status|Ondata {0}/{1}   Nemici {2}|Wave {0}/{1}   Enemies {2}|Welle {0}/{1}   Feinde {2}|Oleada {0}/{1}   Enemigos {2}
hud_wave_banner|ONDATA {0} / {1}|WAVE {0} / {1}|WELLE {0} / {1}|OLEADA {0} / {1}
hud_next_wave|Ondata {0} tra {1}|Wave {0} in {1}|Welle {0} in {1}|Oleada {0} en {1}
hud_training|ADDESTRAMENTO|TRAINING|TRAINING|ENTRENAMIENTO
pause_title|PAUSA|PAUSED|PAUSE|PAUSA
pause_resume|RIPRENDI|RESUME|FORTSETZEN|CONTINUAR
pause_restart|RICOMINCIA|RESTART|NEU STARTEN|REINICIAR
pause_menu|MENU PRINCIPALE|MAIN MENU|HAUPTMENÜ|MENÚ PRINCIPAL
res_victory|VITTORIA!|VICTORY!|SIEG!|¡VICTORIA!
res_defeat|SCONFITTA|DEFEAT|NIEDERLAGE|DERROTA
res_retry|RIPROVA|RETRY|NOCHMAL|REINTENTAR
res_menu|MENU PRINCIPALE|MAIN MENU|HAUPTMENÜ|MENÚ PRINCIPAL
res_time|Tempo|Time|Zeit|Tiempo
res_kills|Nemici sconfitti|Enemies defeated|Besiegte Feinde|Enemigos derrotados
res_xp|Esperienza|Experience|Erfahrung|Experiencia
res_mission|Missione giornaliera completata!|Daily mission completed!|Tägliche Mission abgeschlossen!|¡Misión diaria completada!
res_levelup|Nuovo livello raggiunto!|New level reached!|Neue Stufe erreicht!|¡Nuevo nivel alcanzado!
# ---- personaggi
ch_re_n|Re|King|König|Rey
ch_dummy_n|Manichino|Training dummy|Trainingspuppe|Muñeco de práctica
ch_orso_n|Orso – Guardia del Re|Bear – King's Guard|Bär – Wache des Königs|Oso – Guardia del Rey
ch_orso_d|Un colosso corazzato che regge la linea con il suo martello da guerra.|An armored colossus that holds the line with his war hammer.|Ein gepanzerter Koloss, der mit seinem Kriegshammer die Linie hält.|Un coloso acorazado que mantiene la línea con su martillo de guerra.
ch_orso_r|Tank da mischia|Melee tank|Nahkampf-Tank|Tanque cuerpo a cuerpo
ch_orso_s|Molta vita, colpi ad area, cura e invulnerabilità.|High health, area hits, healing and invulnerability.|Viel Leben, Flächentreffer, Heilung und Unverwundbarkeit.|Mucha vida, golpes de área, curación e invulnerabilidad.
ch_orso_w|Lento, bersaglio facile per gli arcieri.|Slow, an easy target for archers.|Langsam, leichtes Ziel für Bogenschützen.|Lento, objetivo fácil para los arqueros.
ch_lupo_n|Lupo – Arciere|Wolf – Archer|Wolf – Bogenschütze|Lobo – Arquero
ch_lupo_d|Un cacciatore agile che colpisce da lontano con frecce precise.|An agile hunter who strikes from afar with precise arrows.|Ein flinker Jäger, der aus der Ferne mit präzisen Pfeilen trifft.|Un cazador ágil que golpea de lejos con flechas precisas.
ch_lupo_r|Tiratore a distanza|Ranged shooter|Fernkämpfer|Tirador a distancia
ch_lupo_s|Attacchi a distanza, frecce perforanti, velocità.|Ranged attacks, piercing arrows, speed.|Fernangriffe, durchschlagende Pfeile, Tempo.|Ataques a distancia, flechas perforantes, velocidad.
ch_lupo_w|Poca vita, debole se raggiunto.|Low health, weak when caught.|Wenig Leben, schwach im Nahkampf.|Poca vida, débil si lo alcanzan.
ch_cervo_n|Cervo – Paladino|Deer – Paladin|Hirsch – Paladin|Ciervo – Paladín
ch_cervo_d|Un nobile cavaliere con lancia e scudo, equilibrato in attacco e difesa.|A noble knight with spear and shield, balanced in offense and defense.|Ein edler Ritter mit Speer und Schild, ausgewogen in Angriff und Verteidigung.|Un noble caballero con lanza y escudo, equilibrado en ataque y defensa.
ch_cervo_r|Guerriero equilibrato|Balanced warrior|Ausgewogener Krieger|Guerrero equilibrado
ch_cervo_s|Lunga portata in mischia, scudo protettivo, carica.|Long melee reach, protective shield, charge.|Große Nahkampfreichweite, Schutzschild, Ansturm.|Largo alcance cuerpo a cuerpo, escudo protector, carga.
ch_cervo_w|Nessuna abilità ad area vasta.|No wide area ability.|Keine Fähigkeit mit großer Fläche.|Sin habilidad de gran área.
ch_volpe_n|Volpe – Ladra|Fox – Thief|Fuchs – Diebin|Zorro – Ladrona
ch_volpe_d|Una schermitrice velocissima con katana e spada corta: colpisce e scompare.|A lightning-fast fencer with katana and short sword: strikes and vanishes.|Eine blitzschnelle Fechterin mit Katana und Kurzschwert: trifft und verschwindet.|Una esgrimista velocísima con katana y espada corta: golpea y desaparece.
ch_volpe_r|Assassina veloce|Fast assassin|Schneller Assassine|Asesina veloz
ch_volpe_s|Velocità, combo rapide, scatto invisibile.|Speed, fast combos, vanishing dash.|Tempo, schnelle Kombos, unsichtbarer Sprung.|Velocidad, combos rápidos, ráfaga invisible.
ch_volpe_w|Pochissima vita, danni singoli bassi.|Very low health, low single hits.|Sehr wenig Leben, geringer Einzelschaden.|Muy poca vida, poco daño por golpe.
ch_gufo_n|Gufo – Mago|Owl – Mage|Eule – Magier|Búho – Mago
ch_gufo_d|Un saggio mago che domina il campo con magie arcane a distanza.|A wise mage who rules the field with ranged arcane magic.|Ein weiser Magier, der das Feld mit arkaner Fernmagie beherrscht.|Un sabio mago que domina el campo con magia arcana a distancia.
ch_gufo_r|Mago a distanza|Ranged mage|Fernmagier|Mago a distancia
ch_gufo_s|Danni alti a distanza, esplosione arcana, volo mistico.|High ranged damage, arcane explosion, mystic flight.|Hoher Fernschaden, arkane Explosion, mystischer Flug.|Gran daño a distancia, explosión arcana, vuelo místico.
ch_gufo_w|Pochissima vita, abilità con lunga attesa.|Very low health, long ability cooldowns.|Sehr wenig Leben, lange Abklingzeiten.|Muy poca vida, habilidades con larga espera.
ab_orso1_n|Carica devastante|Crushing Charge|Verheerender Ansturm|Carga devastadora
ab_orso1_i|Scatta in avanti e colpisce chi incontra.|Dashes forward and hits whoever is there.|Stürmt vor und trifft alles im Weg.|Se lanza adelante y golpea a quien encuentra.
ab_orso2_n|Martellata ad area|Area Slam|Flächenschlag|Martillazo de área
ab_orso2_i|Colpo circolare attorno a te, respinge i nemici.|Circular blow around you, knocks enemies back.|Rundumschlag um Dich, stößt Gegner zurück.|Golpe circular a tu alrededor que empuja a los enemigos.
ab_orso3_n|Fortezza del Re|King's Fortress|Festung des Königs|Fortaleza del Rey
ab_orso3_i|Ti cura e ti rende invulnerabile per un attimo.|Heals you and makes you invulnerable for a moment.|Heilt Dich und macht Dich kurz unverwundbar.|Te cura y te hace invulnerable un instante.
ab_lupo1_n|Pioggia di frecce|Arrow Rain|Pfeilregen|Lluvia de flechas
ab_lupo1_i|Una zona viene colpita da frecce per 4 volte.|An area is hit by arrows 4 times.|Ein Bereich wird 4 Mal von Pfeilen getroffen.|Una zona recibe flechas 4 veces.
ab_lupo2_n|Freccia perforante|Piercing Arrow|Durchschlagender Pfeil|Flecha perforante
ab_lupo2_i|Colpisce tutti i nemici in linea.|Hits every enemy in a line.|Trifft jeden Gegner in einer Linie.|Golpea a todos los enemigos en línea.
ab_lupo3_n|Passo del predatore|Predator Stride|Raubtierschritt|Paso del depredador
ab_lupo3_i|Corri molto più veloce per qualche secondo.|Run much faster for a few seconds.|Lauf einige Sekunden viel schneller.|Corres mucho más rápido unos segundos.
ab_cervo1_n|Affondo della lancia|Spear Thrust|Speerstoß|Estocada de lanza
ab_cervo1_i|Un lungo affondo che trafigge in linea.|A long thrust that pierces in a line.|Ein langer Stoß, der in einer Linie durchbohrt.|Una larga estocada que atraviesa en línea.
ab_cervo2_n|Scudo protettivo|Protective Shield|Schutzschild|Escudo protector
ab_cervo2_i|Invulnerabile per 1,5 secondi e un po' di cura.|Invulnerable for 1.5 seconds and some healing.|1,5 Sekunden unverwundbar und etwas Heilung.|Invulnerable 1,5 segundos y algo de curación.
ab_cervo3_n|Carica del paladino|Paladin Charge|Ansturm des Paladins|Carga del paladín
ab_cervo3_i|Scatto con impatto che respinge i nemici.|A dash with an impact that pushes enemies back.|Ein Sprint mit Aufprall, der Gegner zurückstößt.|Una carrera con impacto que empuja a los enemigos.
ab_volpe1_n|Doppio fendente|Double Slash|Doppelhieb|Doble tajo
ab_volpe1_i|Due tagli rapidi attorno a te.|Two quick cuts around you.|Zwei schnelle Hiebe um Dich herum.|Dos cortes rápidos a tu alrededor.
ab_volpe2_n|Scatto invisibile|Vanishing Dash|Unsichtbarer Sprung|Ráfaga invisible
ab_volpe2_i|Scatto con breve invulnerabilità e danno.|A dash with brief invulnerability and damage.|Ein Sprint mit kurzer Unverwundbarkeit und Schaden.|Una carrera con breve invulnerabilidad y daño.
ab_volpe3_n|Danza delle lame|Blade Dance|Klingentanz|Danza de espadas
ab_volpe3_i|Un vortice di lame: 6 colpi attorno a te.|A whirl of blades: 6 hits around you.|Ein Klingenwirbel: 6 Treffer um Dich herum.|Un torbellino de espadas: 6 golpes a tu alrededor.
ab_gufo1_n|Dardo arcano|Arcane Bolt|Arkaner Pfeil|Dardo arcano
ab_gufo1_i|Un raggio che attraversa i nemici in linea.|A beam that passes through enemies in a line.|Ein Strahl, der Gegner in einer Linie durchdringt.|Un rayo que atraviesa a los enemigos en línea.
ab_gufo2_n|Volo mistico|Mystic Flight|Mystischer Flug|Vuelo místico
ab_gufo2_i|Voli via, invulnerabile per 0,8 secondi.|Fly away, invulnerable for 0.8 seconds.|Flieg davon, 0,8 Sekunden unverwundbar.|Vuelas lejos, invulnerable 0,8 segundos.
ab_gufo3_n|Esplosione arcana|Arcane Explosion|Arkane Explosion|Explosión arcana
ab_gufo3_i|Una grande esplosione dove stanno i nemici.|A big explosion where the enemies are.|Eine große Explosion dort, wo die Gegner stehen.|Una gran explosión donde están los enemigos.
# ---- modalità e mappe
mode_3v3_n|3 CONTRO 3|3 VS 3|3 GEGEN 3|3 CONTRA 3
mode_3v3_d|Due squadre da tre combattenti: tu e due compagni contro tre bot. Vince chi elimina l'altra squadra.|Two teams of three fighters: you and two allies against three bots. Eliminate the other team to win.|Zwei Teams zu drei Kämpfern: Du und zwei Verbündete gegen drei Bots. Wer das andere Team ausschaltet, gewinnt.|Dos equipos de tres: tú y dos aliados contra tres bots. Gana quien elimine al otro equipo.
mode_3v3_m|Solo offline contro bot: manca il multiplayer online e il matchmaking.|Offline against bots only: online multiplayer and matchmaking are missing.|Nur offline gegen Bots: Online-Mehrspieler und Matchmaking fehlen.|Solo sin conexión contra bots: faltan el multijugador en línea y el emparejamiento.
mode_king_n|DIFENDI IL RE|DEFEND THE KING|VERTEIDIGE DEN KÖNIG|DEFIENDE AL REY
mode_king_d|Tu e due alleati difendete il Re da 5 ondate di nemici sempre più forti. Se il Re cade, la partita è persa.|You and two allies defend the King from 5 waves of ever stronger enemies. If the King falls, the match is lost.|Du und zwei Verbündete verteidigt den König gegen 5 immer stärkere Gegnerwellen. Fällt der König, ist das Spiel verloren.|Tú y dos aliados defendéis al Rey de 5 oleadas de enemigos cada vez más fuertes. Si el Rey cae, pierdes.
mode_king_m|Mancano: ondate infinite, scelta della difficoltà e tipi di nemici speciali.|Missing: endless waves, difficulty choice and special enemy types.|Es fehlen: endlose Wellen, Schwierigkeitswahl und besondere Gegnertypen.|Faltan: oleadas infinitas, elección de dificultad y enemigos especiales.
mode_free_n|ARENA LIBERA|FREE ARENA|FREIE ARENA|ARENA LIBRE
mode_free_d|Il combattimento della v29: sei da solo contro 5 bot nell'arena.|The v29 combat: you alone against 5 bots in the arena.|Der Kampf aus v29: Du allein gegen 5 Bots in der Arena.|El combate de la v29: tú solo contra 5 bots en la arena.
mode_free_m|Nessuna lacuna nota: è la modalità offline originale.|No known gaps: it is the original offline mode.|Keine bekannten Lücken: Es ist der ursprüngliche Offline-Modus.|Sin carencias conocidas: es el modo sin conexión original.
mode_train_n|ADDESTRAMENTO|TRAINING|TRAINING|ENTRENAMIENTO
mode_train_d|Tre manichini che non attaccano e rinascono, con il tutorial passo passo.|Three dummies that do not attack and respawn, with a step-by-step tutorial.|Drei Puppen, die nicht angreifen und wiederkehren, mit Schritt-für-Schritt-Tutorial.|Tres muñecos que no atacan y reaparecen, con tutorial paso a paso.
mode_train_m|Nessuna partita da vincere: non assegna esperienza né classifica.|No match to win: it gives no experience or leaderboard score.|Kein Spiel zu gewinnen: keine Erfahrung und keine Rangliste.|Sin partida que ganar: no da experiencia ni puntuación.
map_cortile_n|Cortile della Fortezza|Fortress Courtyard|Festungshof|Patio de la Fortaleza
map_cortile_d|Il cortile di pietra scura illuminato da torce, con tre ripari al centro.|The dark stone courtyard lit by torches, with three covers in the middle.|Der dunkle Steinhof im Fackellicht, mit drei Deckungen in der Mitte.|El patio de piedra oscura iluminado por antorchas, con tres refugios en el centro.
map_cortile_h|Nessuno.|None.|Keine.|Ninguno.
map_foresta_n|Foresta Maledetta|Cursed Forest|Verfluchter Wald|Bosque Maldito
map_foresta_d|Un bosco nebbioso e vasto, con alberi che bloccano il passaggio.|A vast, foggy forest with trees that block the way.|Ein weiter, nebliger Wald mit Bäumen, die den Weg versperren.|Un bosque amplio y brumoso con árboles que bloquean el paso.
map_foresta_h|Nessuno ancora (previsti: radici e paludi).|None yet (planned: roots and swamps).|Noch keine (geplant: Wurzeln und Sümpfe).|Ninguno aún (previstos: raíces y pantanos).
map_sotterranei_n|Sotterranei del Castello|Castle Dungeons|Burgverliese|Mazmorras del Castillo
map_sotterranei_d|Sale strette e buie con pilastri e torce tremolanti.|Narrow, dark halls with pillars and flickering torches.|Enge, dunkle Hallen mit Säulen und flackernden Fackeln.|Salas estrechas y oscuras con pilares y antorchas vacilantes.
map_sotterranei_h|Nessuno ancora (previste: trappole a pressione).|None yet (planned: pressure traps).|Noch keine (geplant: Druckfallen).|Ninguno aún (previstas: trampas de presión).
map_ghiaccio_n|Fortezza Ghiacciata|Frozen Fortress|Gefrorene Festung|Fortaleza Helada
map_ghiaccio_d|Una fortezza di ghiaccio con cristalli azzurri che bloccano il passaggio.|An ice fortress with blue crystals that block the way.|Eine Eisfestung mit blauen Kristallen, die den Weg versperren.|Una fortaleza de hielo con cristales azules que bloquean el paso.
map_ghiaccio_h|Nessuno ancora (previsto: ghiaccio scivoloso).|None yet (planned: slippery ice).|Noch keine (geplant: rutschiges Eis).|Ninguno aún (previsto: hielo resbaladizo).
skin_classic|Classica|Classic|Klassisch|Clásica
skin_night|Notte|Night|Nacht|Noche
skin_royal|Reale|Royal|Königlich|Real
menu_chars|PERSONAGGI|CHARACTERS|CHARAKTERE|PERSONAJES
menu_modes|MODALITÀ|MODES|MODI|MODOS
menu_maps|MAPPE|MAPS|KARTEN|MAPAS
menu_train|ADDESTRAMENTO|TRAINING|TRAINING|ENTRENAMIENTO
menu_coll|COLLEZIONE|COLLECTION|SAMMLUNG|COLECCIÓN
menu_prof|PROFILO|PROFILE|PROFIL|PERFIL
menu_lead|CLASSIFICHE|LEADERBOARDS|RANGLISTEN|CLASIFICACIONES
menu_opt|OPZIONI|OPTIONS|OPTIONEN|OPCIONES
menu_cred|CREDITI|CREDITS|CREDITS|CRÉDITOS
main_sub|Fortezza del Re|The King's Fortress|Die Festung des Königs|La Fortaleza del Rey
main_char|Personaggio|Character|Charakter|Personaje
main_mode|Modalità|Mode|Modus|Modo
main_map|Mappa|Map|Karte|Mapa
main_level|Livello {0}|Level {0}|Stufe {0}|Nivel {0}
tut_ask_title|Vuoi fare il tutorial?|Do you want the tutorial?|Möchtest Du das Tutorial?|¿Quieres hacer el tutorial?
tut_ask_text|Ti guido passo passo in addestramento: movimento, combo, schivata e abilità. Puoi rifarlo quando vuoi da ADDESTRAMENTO.|I will guide you step by step in training: movement, combos, dodge and abilities. You can redo it anytime from TRAINING.|Ich führe Dich Schritt für Schritt durchs Training: Bewegung, Kombos, Ausweichen und Fähigkeiten. Du kannst es jederzeit unter TRAINING wiederholen.|Te guío paso a paso en el entrenamiento: movimiento, combos, esquiva y habilidades. Puedes repetirlo cuando quieras desde ENTRENAMIENTO.
tut_ask_yes|INIZIA IL TUTORIAL|START THE TUTORIAL|TUTORIAL STARTEN|EMPEZAR EL TUTORIAL
tut_ask_no|SALTA|SKIP|ÜBERSPRINGEN|OMITIR
lbl_role|Ruolo|Role|Rolle|Rol
lbl_hp|Vita|Health|Leben|Vida
lbl_speed|Velocità|Speed|Tempo|Velocidad
lbl_damage|Danno|Damage|Schaden|Daño
lbl_abilities|Abilità|Abilities|Fähigkeiten|Habilidades
lbl_duration|Durata|Duration|Dauer|Duración
lbl_cooldown|Ricarica|Cooldown|Abklingzeit|Enfriamiento
lbl_heal|Cura|Heal|Heilung|Curación
lbl_strengths|Punti di forza|Strengths|Stärken|Fortalezas
lbl_weak|Debolezze|Weaknesses|Schwächen|Debilidades
lbl_secs|s|s|s|s
hint_rotate|Trascina per ruotare il modello a 360°|Drag to rotate the model 360°|Ziehen, um das Modell um 360° zu drehen|Arrastra para girar el modelo 360°
lbl_status|Stato|Status|Status|Estado
lbl_missing|Cosa manca|What is missing|Was fehlt|Qué falta
status_complete|COMPLETA|COMPLETE|VOLLSTÄNDIG|COMPLETO
status_beta|PRELIMINARE|PRELIMINARY|VORLÄUFIG|PRELIMINAR
lbl_size|Dimensioni (unità)|Size (units)|Größe (Einheiten)|Tamaño (unidades)
lbl_obstacles|Ostacoli|Obstacles|Hindernisse|Obstáculos
lbl_hazards|Pericoli|Hazards|Gefahren|Peligros
lbl_preview|Anteprima della pianta|Layout preview|Vorschau des Grundrisses|Vista previa del plano
obs_cover|ripari|covers|Deckungen|refugios
obs_tree|alberi|trees|Bäume|árboles
obs_pillar|pilastri|pillars|Säulen|pilares
obs_crystal|cristalli|crystals|Kristalle|cristales
map_note_complete|Mappa completa: è quella del gioco base, con tutte le modalità.|Complete map: the base game map, playable in every mode.|Vollständige Karte: die Karte des Basisspiels, in allen Modi spielbar.|Mapa completo: el del juego base, jugable en todos los modos.
map_note_beta|Versione preliminare: stessa meccanica di gioco, ostacoli e atmosfera propri, pericoli ambientali ancora da sviluppare.|Preliminary version: same gameplay, its own obstacles and atmosphere, environmental hazards still to be developed.|Vorläufige Version: gleiche Spielmechanik, eigene Hindernisse und Stimmung, Umweltgefahren noch in Entwicklung.|Versión preliminar: misma jugabilidad, obstáculos y ambiente propios, peligros del entorno aún por desarrollar.
train_text|Tre manichini ti aspettano: non attaccano e rinascono dopo la sconfitta. Il tutorial ti guida a muoverti, concatenare la combo, schivare e usare le abilità.|Three dummies wait for you: they do not attack and respawn after being defeated. The tutorial guides you to move, chain the combo, dodge and use abilities.|Drei Puppen warten auf Dich: Sie greifen nicht an und kehren nach der Niederlage zurück. Das Tutorial zeigt Dir Bewegen, Kombo, Ausweichen und Fähigkeiten.|Tres muñecos te esperan: no atacan y reaparecen al ser derrotados. El tutorial te guía para moverte, encadenar el combo, esquivar y usar habilidades.
train_info|Si usa il personaggio e la mappa scelti. L'addestramento non assegna esperienza né punteggi.|It uses your chosen character and map. Training gives no experience or scores.|Es werden Dein gewählter Charakter und Deine Karte verwendet. Das Training gibt keine Erfahrung oder Punkte.|Se usan el personaje y el mapa elegidos. El entrenamiento no da experiencia ni puntuaciones.
train_start|INIZIA L'ADDESTRAMENTO|START TRAINING|TRAINING STARTEN|EMPEZAR EL ENTRENAMIENTO
lbl_unlocked|SBLOCCATA|UNLOCKED|FREIGESCHALTET|DESBLOQUEADA
lbl_unlock_level|Si sblocca al livello {0}|Unlocks at level {0}|Wird auf Stufe {0} freigeschaltet|Se desbloquea en el nivel {0}
coll_note|Le skin cambiano solo i colori e si sbloccano salendo di livello. Nessun acquisto.|Skins only change colors and unlock as you level up. No purchases.|Skins ändern nur Farben und werden mit steigender Stufe freigeschaltet. Keine Käufe.|Las skins solo cambian los colores y se desbloquean al subir de nivel. Sin compras.
tab_profile|PROFILO|PROFILE|PROFIL|PERFIL
tab_stats|STATISTICHE|STATISTICS|STATISTIKEN|ESTADÍSTICAS
tab_missions|MISSIONI|MISSIONS|MISSIONEN|MISIONES
lbl_name|Nome|Name|Name|Nombre
lbl_level|Livello|Level|Stufe|Nivel
lbl_xp|Esperienza|Experience|Erfahrung|Experiencia
prof_note|Profilo salvato su questo dispositivo. Account online, livelli condivisi e matchmaking sono previsti ma non ancora disponibili.|Profile saved on this device. Online accounts, shared levels and matchmaking are planned but not yet available.|Profil auf diesem Gerät gespeichert. Online-Konten, geteilte Stufen und Matchmaking sind geplant, aber noch nicht verfügbar.|Perfil guardado en este dispositivo. Cuentas en línea, niveles compartidos y emparejamiento están previstos pero aún no disponibles.
stat_matches|Partite giocate|Matches played|Gespielte Partien|Partidas jugadas
stat_wins|Vittorie|Wins|Siege|Victorias
stat_losses|Sconfitte|Losses|Niederlagen|Derrotas
stat_kills|Nemici sconfitti|Enemies defeated|Besiegte Feinde|Enemigos derrotados
stat_finishers|Colpi finali a segno|Finishers landed|Gelandete Finisher|Remates acertados
stat_deaths|Eliminazioni subite|Times defeated|Niederlagen im Kampf|Veces derrotado
stat_time|Tempo di gioco|Play time|Spielzeit|Tiempo de juego
stat_mode_wins|Vittorie|Wins|Siege|Victorias
mis_win|Vinci 1 partita|Win 1 match|Gewinne 1 Partie|Gana 1 partida
mis_kills|Sconfiggi 10 nemici|Defeat 10 enemies|Besiege 10 Feinde|Derrota a 10 enemigos
mis_finish|Colpisci con 3 colpi finali|Land 3 finishers|Lande 3 Finisher|Acierta 3 remates
mis_done|FATTA|DONE|ERLEDIGT|HECHA
mis_note|Missioni giornaliere: si azzerano ogni giorno. Ogni missione completata dà 50 XP. Nessun acquisto o valuta.|Daily missions: they reset every day. Each completed mission gives 50 XP. No purchases or currency.|Tägliche Missionen: Sie werden täglich zurückgesetzt. Jede abgeschlossene Mission gibt 50 XP. Keine Käufe oder Währung.|Misiones diarias: se reinician cada día. Cada misión completada da 50 XP. Sin compras ni moneda.
lead_empty|Nessun risultato ancora: gioca una partita per comparire in classifica.|No results yet: play a match to appear on the leaderboard.|Noch keine Ergebnisse: Spiele eine Partie, um in der Rangliste zu erscheinen.|Aún no hay resultados: juega una partida para aparecer en la clasificación.
lead_online_note|Classifica locale su questo dispositivo. La classifica online non è ancora disponibile.|Local leaderboard on this device. The online leaderboard is not yet available.|Lokale Rangliste auf diesem Gerät. Die Online-Rangliste ist noch nicht verfügbar.|Clasificación local en este dispositivo. La clasificación en línea aún no está disponible.
cred_text|BESTIE D'ARME - versione 30 (Menu principale e struttura di gioco)\n\nIdea e direzione: Alessandro.\nCodice, sistema di gioco e interfaccia: sviluppati con Claude (Anthropic).\nMotore: Unity 2022.3 LTS. Compilazione automatica: GitHub Actions con GameCI.\nI modelli sono provvisori; grafica e musica definitive verranno dopo.\nSuoni e musica di questa versione sono sintetizzati dal codice.|BESTIE D'ARME - version 30 (Main menu and game structure)\n\nIdea and direction: Alessandro.\nCode, game systems and interface: built with Claude (Anthropic).\nEngine: Unity 2022.3 LTS. Automatic builds: GitHub Actions with GameCI.\nModels are placeholders; final art and music will come later.\nSounds and music in this version are synthesized by code.|BESTIE D'ARME - Version 30 (Hauptmenü und Spielstruktur)\n\nIdee und Leitung: Alessandro.\nCode, Spielsysteme und Oberfläche: mit Claude (Anthropic) entwickelt.\nEngine: Unity 2022.3 LTS. Automatische Builds: GitHub Actions mit GameCI.\nDie Modelle sind Platzhalter; endgültige Grafik und Musik folgen später.\nSounds und Musik dieser Version werden per Code erzeugt.|BESTIE D'ARME - versión 30 (Menú principal y estructura del juego)\n\nIdea y dirección: Alessandro.\nCódigo, sistemas de juego e interfaz: desarrollados con Claude (Anthropic).\nMotor: Unity 2022.3 LTS. Compilación automática: GitHub Actions con GameCI.\nLos modelos son provisionales; el arte y la música definitivos llegarán después.\nLos sonidos y la música de esta versión se generan por código.
tab_audio|AUDIO|AUDIO|AUDIO|AUDIO
tab_graphics|GRAFICA|GRAPHICS|GRAFIK|GRÁFICOS
tab_perf|PRESTAZIONI|PERFORMANCE|LEISTUNG|RENDIMIENTO
tab_controls|CONTROLLI|CONTROLS|STEUERUNG|CONTROLES
tab_gameplay|GAMEPLAY|GAMEPLAY|SPIELABLAUF|JUGABILIDAD
tab_access|ACCESSIBILITÀ|ACCESSIBILITY|BARRIEREFREIHEIT|ACCESIBILIDAD
tab_lang|LINGUA|LANGUAGE|SPRACHE|IDIOMA
set_master|Volume generale|Master volume|Gesamtlautstärke|Volumen general
set_music|Musica|Music|Musik|Música
set_sfx|Effetti sonori|Sound effects|Soundeffekte|Efectos de sonido
set_voice|Volume voce|Voice volume|Sprachlautstärke|Volumen de voz
set_voice_note|Non ci sono ancora voci registrate: il canale voce controlla gli annunci di vittoria e sconfitta (toni sintetici).|There are no recorded voices yet: the voice channel controls the victory and defeat announcements (synthetic tones).|Es gibt noch keine aufgenommenen Stimmen: Der Sprachkanal steuert die Sieg- und Niederlage-Ansagen (synthetische Töne).|Aún no hay voces grabadas: el canal de voz controla los anuncios de victoria y derrota (tonos sintéticos).
set_quality|Qualità|Quality|Qualität|Calidad
q_low|BASSA|LOW|NIEDRIG|BAJA
q_mid|MEDIA|MEDIUM|MITTEL|MEDIA
q_high|ALTA|HIGH|HOCH|ALTA
set_shadows|Ombre|Shadows|Schatten|Sombras
set_particles|Effetti particellari|Particle effects|Partikeleffekte|Efectos de partículas
set_view|Distanza visiva|View distance|Sichtweite|Distancia de visión
set_resolution|Risoluzione|Resolution|Auflösung|Resolución
set_res_note|La risoluzione si applica sui telefoni e tablet (scala dello schermo nativo); sul PC non ha effetto.|Resolution applies on phones and tablets (native screen scale); it has no effect on PC.|Die Auflösung wirkt auf Handys und Tablets (native Bildschirmskalierung); am PC hat sie keine Wirkung.|La resolución se aplica en móviles y tabletas (escala de la pantalla nativa); en PC no tiene efecto.
set_fps|Fotogrammi al secondo|Frames per second|Bilder pro Sekunde|Fotogramas por segundo
set_powersaver|Risparmio energetico|Power saving|Energiesparmodus|Ahorro de energía
set_powersaver_note|Limita a 30 FPS, riduce la risoluzione e spegne ombre ed effetti particellari.|Caps at 30 FPS, lowers resolution and turns off shadows and particle effects.|Begrenzt auf 30 FPS, senkt die Auflösung und schaltet Schatten und Partikeleffekte aus.|Limita a 30 FPS, reduce la resolución y apaga sombras y efectos de partículas.
set_fps_current|Attuali: {0} FPS - schermo a {1} Hz|Current: {0} FPS - screen at {1} Hz|Aktuell: {0} FPS - Bildschirm mit {1} Hz|Actual: {0} FPS - pantalla a {1} Hz
set_fps_unsupported|Questo valore non è supportato dallo schermo del dispositivo.|This value is not supported by the device screen.|Dieser Wert wird vom Bildschirm des Geräts nicht unterstützt.|Este valor no lo admite la pantalla del dispositivo.
sub_touch|TOCCO|TOUCH|TOUCH|TÁCTIL
sub_keys|TASTIERA|KEYBOARD|TASTATUR|TECLADO
set_btn_size|Dimensione pulsanti|Button size|Tastengröße|Tamaño de botones
set_offx|Posizione orizzontale|Horizontal position|Horizontale Position|Posición horizontal
set_offy|Posizione verticale|Vertical position|Vertikale Position|Posición vertical
set_stick|Sensibilità joystick|Joystick sensitivity|Joystick-Empfindlichkeit|Sensibilidad del joystick
set_lefthand|Modalità mancini|Left-handed mode|Linkshändermodus|Modo zurdo
key_attack|Attacco|Attack|Angriff|Ataque
key_dodge|Schivata|Dodge|Ausweichen|Esquiva
key_a1|Abilità 1|Ability 1|Fähigkeit 1|Habilidad 1
key_a2|Abilità 2|Ability 2|Fähigkeit 2|Habilidad 2
key_a3|Abilità 3|Ability 3|Fähigkeit 3|Habilidad 3
key_pause|Pausa|Pause|Pause|Pausa
key_press|Premi un tasto...|Press a key...|Taste drücken...|Pulsa una tecla...
key_reset|RIPRISTINA COMANDI|RESET KEYS|TASTEN ZURÜCKSETZEN|RESTABLECER TECLAS
key_note|Movimento: WASD o frecce (fisso). Su telefono i comandi a tasti non servono.|Movement: WASD or arrows (fixed). Key bindings are not needed on phones.|Bewegung: WASD oder Pfeile (fest). Auf dem Handy werden Tastenbelegungen nicht gebraucht.|Movimiento: WASD o flechas (fijo). En el móvil no hacen falta las teclas.
set_vibration|Vibrazione|Vibration|Vibration|Vibración
set_aim|Mira assistita|Aim assist|Zielhilfe|Asistencia de puntería
set_dmgnum|Numeri dei danni|Damage numbers|Schadenszahlen|Números de daño
set_bars|Barra vita nemici|Enemy health bars|Lebensbalken der Feinde|Barras de vida enemigas
set_cooldowns|Cooldown visibili|Show cooldowns|Abklingzeiten anzeigen|Mostrar enfriamientos
set_hints|Tutorial e suggerimenti|Tutorial and hints|Tutorial und Hinweise|Tutorial y consejos
set_gameplay_note|Le modifiche valgono dalla prossima partita o subito in partita (barre, numeri, suggerimenti).|Changes apply from the next match or immediately in a match (bars, numbers, hints).|Änderungen gelten ab der nächsten Partie oder sofort im Spiel (Balken, Zahlen, Hinweise).|Los cambios se aplican en la próxima partida o al instante en partida (barras, números, consejos).
set_textsize|Dimensione testi|Text size|Textgröße|Tamaño del texto
ts_small|PICCOLO|SMALL|KLEIN|PEQUEÑO
ts_normal|NORMALE|NORMAL|NORMAL|NORMAL
ts_large|GRANDE|LARGE|GROSS|GRANDE
ts_xl|MOLTO GRANDE|EXTRA LARGE|SEHR GROSS|MUY GRANDE
set_contrast|Contrasto elevato|High contrast|Hoher Kontrast|Contraste alto
set_colorblind|Daltonismo|Color blindness|Farbenblindheit|Daltonismo
cb_off|NESSUNO|NONE|KEINE|NINGUNO
cb_prot|PROTANOPIA|PROTANOPIA|PROTANOPIE|PROTANOPIA
cb_deut|DEUTERANOPIA|DEUTERANOPIA|DEUTERANOPIE|DEUTERANOPIA
cb_trit|TRITANOPIA|TRITANOPIA|TRITANOPIE|TRITANOPIA
cb_sample|Squadra alleata / nemica|Ally / enemy team|Verbündete / Feinde|Equipo aliado / enemigo
wp_orso_hammer_n|Martello del Guardiano|Guardian's Hammer|Hammer des Wächters|Martillo del Guardián
wp_orso_hammer_d|Il martello della Guardia del Re: equilibrato, con colpi ad area e cura.|The King's Guard hammer: balanced, with area hits and healing.|Der Hammer der Königswache: ausgewogen, mit Flächentreffern und Heilung.|El martillo de la Guardia del Rey: equilibrado, con golpes de área y curación.
wp_orso_axe_n|Ascia da Guerra|War Axe|Kriegsaxt|Hacha de guerra
wp_orso_axe_d|Più veloce e ampia: fendenti ad arco e turbini.|Faster and wider: arc cleaves and whirlwinds.|Schneller und breiter: Bogenhiebe und Wirbel.|Más rápida y amplia: tajos en arco y torbellinos.
wp_orso_maul_n|Maglio Corazzato|Armored Maul|Gepanzerter Schlägel|Mazo acorazado
wp_orso_maul_d|Lento ma devastante: terremoti e difese di pietra.|Slow but devastating: earthquakes and stone defenses.|Langsam, aber verheerend: Erdbeben und Steinverteidigung.|Lento pero devastador: terremotos y defensas de piedra.
wp_lupo_longbow_n|Arco Lungo|Longbow|Langbogen|Arco largo
wp_lupo_longbow_d|Massima portata: frecce perforanti e piogge di frecce.|Maximum range: piercing arrows and arrow rain.|Maximale Reichweite: durchschlagende Pfeile und Pfeilregen.|Máximo alcance: flechas perforantes y lluvias de flechas.
wp_lupo_recurve_n|Arco Ricurvo|Recurve Bow|Reflexbogen|Arco recurvo
wp_lupo_recurve_d|Veloce e mobile: raffiche e schivate.|Fast and mobile: volleys and tumbles.|Schnell und beweglich: Salven und Rollen.|Rápido y móvil: ráfagas y volteretas.
wp_lupo_crossbow_n|Balestra|Crossbow|Armbrust|Ballesta
wp_lupo_crossbow_d|Colpi lenti ma potentissimi, con trappole.|Slow but very powerful shots, with traps.|Langsame, aber sehr starke Schüsse, mit Fallen.|Disparos lentos pero potentísimos, con trampas.
wp_cervo_sword_n|Spada e Scudo|Sword and Shield|Schwert und Schild|Espada y escudo
wp_cervo_sword_d|Equilibrio fra attacco e difesa.|Balance between attack and defense.|Gleichgewicht zwischen Angriff und Verteidigung.|Equilibrio entre ataque y defensa.
wp_cervo_greatsword_n|Spadone|Greatsword|Zweihänder|Mandoble
wp_cervo_greatsword_d|Colpi pesanti ad ampio raggio.|Heavy blows with a wide reach.|Schwere Schläge mit großer Reichweite.|Golpes pesados de gran alcance.
wp_cervo_spear_n|Lancia|Spear|Speer|Lanza
wp_cervo_spear_d|Grande portata e scatti precisi.|Long reach and precise dashes.|Große Reichweite und präzise Sprünge.|Gran alcance y arremetidas precisas.
wp_volpe_daggers_n|Doppio Pugnale|Twin Daggers|Doppeldolche|Dagas gemelas
wp_volpe_daggers_d|Rapidità e colpi multipli.|Speed and multiple hits.|Tempo und Mehrfachtreffer.|Rapidez y golpes múltiples.
wp_volpe_claws_n|Artigli|Claws|Klauen|Garras
wp_volpe_claws_d|Attacchi velocissimi a breve distanza.|Very fast attacks at close range.|Blitzschnelle Angriffe aus nächster Nähe.|Ataques velocísimos a corta distancia.
wp_volpe_scimitar_n|Lama Ricurva|Curved Blade|Krummklinge|Hoja curva
wp_volpe_scimitar_d|Tagli ampi e un'esecuzione devastante.|Wide cuts and a devastating execution.|Weite Hiebe und eine verheerende Hinrichtung.|Cortes amplios y una ejecución devastadora.
wp_gufo_staff_n|Bastone Arcano|Arcane Staff|Arkaner Stab|Bastón arcano
wp_gufo_staff_d|Raggi ed esplosioni arcane.|Arcane beams and explosions.|Arkane Strahlen und Explosionen.|Rayos y explosiones arcanas.
wp_gufo_scepter_n|Scettro|Scepter|Zepter|Cetro
wp_gufo_scepter_d|Fulmini rapidi e barriere.|Quick lightning and barriers.|Schnelle Blitze und Barrieren.|Rayos rápidos y barreras.
wp_gufo_tome_n|Grimorio|Grimoire|Grimoire|Grimorio
wp_gufo_tome_d|Magie lente ma potenti, con cura.|Slow but powerful spells, with healing.|Langsame, aber starke Zauber, mit Heilung.|Hechizos lentos pero poderosos, con curación.
wa_orso_hammer_1_n|Carica devastante|Crushing Charge|Verheerender Ansturm|Carga devastadora
wa_orso_hammer_2_n|Martellata ad area|Area Slam|Flächenschlag|Martillazo de área
wa_orso_hammer_3_n|Fortezza del Re|King's Fortress|Festung des Königs|Fortaleza del Rey
wa_orso_axe_1_n|Fendente ad arco|Arc Cleave|Bogenhieb|Tajo en arco
wa_orso_axe_2_n|Turbine d'acciaio|Steel Whirlwind|Stahlwirbel|Torbellino de acero
wa_orso_axe_3_n|Grido di battaglia|Battle Cry|Schlachtruf|Grito de batalla
wa_orso_maul_1_n|Terremoto|Earthquake|Erdbeben|Terremoto
wa_orso_maul_2_n|Frantumascudi|Shieldbreaker|Schildbrecher|Rompescudos
wa_orso_maul_3_n|Armatura di pietra|Stone Armor|Steinrüstung|Armadura de piedra
wa_lupo_longbow_1_n|Pioggia di frecce|Arrow Rain|Pfeilregen|Lluvia de flechas
wa_lupo_longbow_2_n|Freccia perforante|Piercing Arrow|Durchschlagender Pfeil|Flecha perforante
wa_lupo_longbow_3_n|Passo del predatore|Predator Stride|Raubtierschritt|Paso del depredador
wa_lupo_recurve_1_n|Raffica|Volley|Salve|Ráfaga
wa_lupo_recurve_2_n|Capriola|Tumble|Rolle|Voltereta
wa_lupo_recurve_3_n|Freccia incendiaria|Fire Arrow|Brandpfeil|Flecha incendiaria
wa_lupo_crossbow_1_n|Dardo pesante|Heavy Bolt|Schwerer Bolzen|Virote pesado
wa_lupo_crossbow_2_n|Trappola esplosiva|Explosive Trap|Sprengfalle|Trampa explosiva
wa_lupo_crossbow_3_n|Concentrazione|Focus|Konzentration|Concentración
wa_cervo_sword_1_n|Affondo di spada|Sword Thrust|Schwertstoß|Estocada de espada
wa_cervo_sword_2_n|Scudo protettivo|Protective Shield|Schutzschild|Escudo protector
wa_cervo_sword_3_n|Carica del paladino|Paladin Charge|Ansturm des Paladins|Carga del paladín
wa_cervo_greatsword_1_n|Fendente pesante|Heavy Slash|Schwerer Hieb|Tajo pesado
wa_cervo_greatsword_2_n|Giro mortale|Deadly Spin|Tödliche Drehung|Giro mortal
wa_cervo_greatsword_3_n|Postura difensiva|Defensive Stance|Verteidigungshaltung|Postura defensiva
wa_cervo_spear_1_n|Affondo lungo|Long Thrust|Langer Stoß|Estocada larga
wa_cervo_spear_2_n|Salto del cervo|Stag Leap|Hirschsprung|Salto del ciervo
wa_cervo_spear_3_n|Ventaglio di lancia|Spear Fan|Speerfächer|Abanico de lanza
wa_volpe_daggers_1_n|Doppio fendente|Double Slash|Doppelhieb|Doble tajo
wa_volpe_daggers_2_n|Scatto invisibile|Vanishing Dash|Unsichtbarer Sprung|Ráfaga invisible
wa_volpe_daggers_3_n|Danza delle lame|Blade Dance|Klingentanz|Danza de espadas
wa_volpe_claws_1_n|Graffio rapido|Quick Scratch|Schneller Kratzer|Arañazo rápido
wa_volpe_claws_2_n|Balzo predatore|Predator Pounce|Raubtiersprung|Salto depredador
wa_volpe_claws_3_n|Frenesia|Frenzy|Raserei|Frenesí
wa_volpe_scimitar_1_n|Taglio a mezzaluna|Crescent Cut|Halbmondschnitt|Corte de media luna
wa_volpe_scimitar_2_n|Passo d'ombra|Shadow Step|Schattenschritt|Paso de sombra
wa_volpe_scimitar_3_n|Esecuzione|Execution|Hinrichtung|Ejecución
wa_gufo_staff_1_n|Dardo arcano|Arcane Bolt|Arkaner Pfeil|Dardo arcano
wa_gufo_staff_2_n|Volo mistico|Mystic Flight|Mystischer Flug|Vuelo místico
wa_gufo_staff_3_n|Esplosione arcana|Arcane Explosion|Arkane Explosion|Explosión arcana
wa_gufo_scepter_1_n|Catena di fulmini|Chain Lightning|Kettenblitz|Cadena de rayos
wa_gufo_scepter_2_n|Barriera lunare|Moon Barrier|Mondbarriere|Barrera lunar
wa_gufo_scepter_3_n|Tempesta arcana|Arcane Storm|Arkaner Sturm|Tormenta arcana
wa_gufo_tome_1_n|Sfera oscura|Dark Orb|Dunkle Kugel|Esfera oscura
wa_gufo_tome_2_n|Pagina di cura|Healing Page|Heilseite|Página de curación
wa_gufo_tome_3_n|Onda del sapere|Wave of Knowledge|Welle des Wissens|Ola del saber
lbl_weapons|ARMI|WEAPONS|WAFFEN|ARMAS
lbl_range|Dist.|Range|Dist.|Dist.
lbl_area|Area|Area|Fläche|Área
lbl_angle|Ampiezza|Angle|Winkel|Ángulo
lbl_cast|Prep.|Cast|Vorb.|Prep.
lbl_channel|Canale|Channel|Kanal|Canal
lbl_instant|subito|instant|sofort|ya
type_dash|Scatto|Dash|Sprint|Carrera
type_area|Area|Area|Fläche|Área
type_line|Raggio|Beam|Strahl|Rayo
type_zone|Zona|Zone|Zone|Zona
type_cone|Cono|Cone|Kegel|Cono
type_buff|Potenziamento|Buff|Verstärkung|Mejora
desc_dash|Scatto in avanti: colpisce chi incontra.|Dash forward: hits whoever is in the way.|Sprint nach vorn: trifft alles im Weg.|Carrera adelante: golpea a quien encuentra.
desc_area|Colpo circolare attorno a te.|A circular blow around you.|Ein Rundumschlag um Dich herum.|Golpe circular a tu alrededor.
desc_line|Colpisce tutti i nemici in linea.|Hits every enemy in a line.|Trifft jeden Gegner in einer Linie.|Golpea a todos los enemigos en línea.
desc_zone|Colpisce l'area scelta sul terreno.|Hits the chosen area on the ground.|Trifft den gewählten Bereich am Boden.|Golpea la zona elegida del suelo.
desc_cone|Colpisce davanti a te in un cono.|Hits in a cone in front of you.|Trifft in einem Kegel vor Dir.|Golpea en un cono frente a ti.
desc_buff|Potenzia te stesso.|Empowers yourself.|Verstärkt Dich selbst.|Te potencia a ti mismo.
desc_hits|{0} colpi in {1} s.|{0} hits in {1} s.|{0} Treffer in {1} s.|{0} golpes en {1} s.
desc_heal|Cura {0}.|Heals {0}.|Heilt {0}.|Cura {0}.
desc_inv|Invulnerabile {0} s.|Invulnerable {0} s.|{0} s unverwundbar.|Invulnerable {0} s.
desc_speed|Velocità x{0}.|Speed x{0}.|Tempo x{0}.|Velocidad x{0}.
wp_stats|Danno x{0}  Velocità x{1}  Portata {2}|Damage x{0}  Speed x{1}  Range {2}|Schaden x{0}  Tempo x{1}  Reichweite {2}|Daño x{0}  Velocidad x{1}  Alcance {2}
cast_release|RILASCIA|RELEASE|LOSLASSEN|SUELTA
cast_out_of_range|FUORI PORTATA|OUT OF RANGE|AUSSER REICHWEITE|FUERA DE ALCANCE
cast_cancelled|ANNULLATA|CANCELLED|ABGEBROCHEN|CANCELADA
cast_interrupted|INTERROTTA|INTERRUPTED|UNTERBROCHEN|INTERRUMPIDA
cast_cooldown|IN RICARICA|ON COOLDOWN|ABKLINGZEIT|EN ENFRIAMIENTO
set_language|Lingua dell'interfaccia|Interface language|Sprache der Oberfläche|Idioma de la interfaz
";
}
