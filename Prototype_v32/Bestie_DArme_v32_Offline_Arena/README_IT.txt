BESTIE D'ARME - PROTOTIPO v27 OFFLINE ARENA
==========================================

CONTENUTO
- Progetto sorgente Unity 2022.3 LTS.
- Arena 3D generata automaticamente all'avvio: cortile di fortezza, mura, coperture e bracieri.
- Orso Guardia del Re controllabile.
- 5 bot che inseguono e attaccano il giocatore.
- Attacco base, tre abilità, schivata e invulnerabilità temporanea.
- HUD con vita, bot rimasti, pulsanti e schermata vittoria/sconfitta.
- Nessuna connessione Internet richiesta durante il gioco.

IMPORTANTE: QUESTO PACCHETTO NON È ANCORA UN APK
In questo ambiente non è installato Unity Editor né Android Build Support. Perciò ho preparato il progetto sorgente e gli strumenti di setup, ma non posso compilare o verificare onestamente un APK installabile da qui. Non rinominare lo ZIP in APK: non funzionerebbe.

COME APRIRE
1. Installa Unity Hub e Unity 2022.3 LTS (versione indicata in ProjectSettings/ProjectVersion.txt).
2. Durante l'installazione aggiungi Android Build Support, Android SDK & NDK Tools e OpenJDK.
3. Estrai la cartella Bestie_DArme_v27_Offline_Arena.
4. In Unity Hub scegli Add > Add project from disk e seleziona la cartella estratta.
5. Attendi l'importazione. Dal menu in alto scegli Bestie D'Arme > v27 - Crea scena Arena Offline.
6. Premi Play nell'Editor per provare il prototipo.

COME CREARE L'APK
1. File > Build Settings (o Build Profiles nelle versioni più recenti).
2. Seleziona Android > Switch Platform.
3. Verifica che la scena Assets/BestieV27_OfflineArena.unity sia nelle Scenes In Build.
4. Player Settings: Package Name com.bestiedarme.offlinearena; Orientation Landscape.
5. Build > scegli un percorso .apk. Per installarlo, abilita l'installazione da questa fonte sul telefono e apri l'APK.

CONTROLLI
Android: trascina il dito nella metà sinistra dello schermo per muoverti; usa i pulsanti a destra per attacco, schivata e abilità.
PC nell'Editor: WASD/frecce per muoversi, click sinistro per attacco, Spazio per schivata, tasti 1-3 per abilità.

STATO E LIMITI DEL PROTOTIPO
- È un prototipo iniziale con geometrie primitive low-poly, non i modelli finali dei personaggi.
- L'arena è una prima blockout giocabile, non la mappa artistica definitiva.
- I bot hanno IA semplice di inseguimento e attacco ravvicinato.
- Le abilità sono implementate come effetti di movimento/danno/cura semplificati.
- Input touch e build Android richiedono test su Unity Editor e dispositivo reale.
- Nessun multiplayer, account, matchmaking o salvataggio progressi.

Se Unity segnala errori di compilazione, conserva il messaggio completo della Console: servirà per correggere la versione successiva.
