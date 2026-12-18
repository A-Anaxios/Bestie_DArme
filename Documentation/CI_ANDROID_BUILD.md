# Build Android automatica (GitHub Actions + GameCI)

Ogni push su `main` che non riguarda solo documentazione o ZIP storici compila un APK Android e lo
carica come Artifact. La build si puo' avviare anche a mano da **Actions > Android APK > Run workflow**.

## Segreti richiesti
Da impostare in **Settings > Secrets and variables > Actions > New repository secret**:

| Segreto | Contenuto |
|---|---|
| `UNITY_EMAIL` (accettato anche `UNITY_MAIL`) | Email dell'account Unity Personal dedicato al CI |
| `UNITY_PASSWORD` | Password di quell'account (senza 2FA) |

I valori non vengono mai stampati: GitHub li maschera come `***` e il workflow controlla solo che esistano.
Se cambi la password su id.unity.com, aggiorna anche il segreto.

## Come funziona
1. La CLI GameCI (versione fissata nel workflow) attiva la licenza Unity Personal con email e password.
2. Unity 2022.3.62f1 (immagine Docker GameCI) esegue `BestieBuild.BuildAndroid`.
3. `BestieBuild.cs` crea la scena se manca, include lo shader Standard, imposta IL2CPP, ARM64, OpenGL ES 3 e genera `build/Android/Bestie_DArme.apk`.
4. Il workflow verifica che l'APK contenga il manifest e le librerie ARM64 e lo carica come Artifact `Bestie-DArme-Android-APK`.

## Scaricare l'APK dal telefono
1. Da Chrome (con "Sito desktop") apri la scheda **Actions** del repository e scegli l'ultima esecuzione verde.
2. In fondo, sotto **Artifacts**, tocca `Bestie-DArme-Android-APK`: e' uno ZIP con l'APK dentro.
3. Estrai lo ZIP e apri l'APK; Android chiedera' di consentire l'installazione da questa fonte.
Gli Artifact restano disponibili 14 giorni.

## Tempi e limiti
- Il job ha un timeout di 120 minuti, il passo di compilazione di 100.
- La prima build su un ramo non ha la cache di `Library` ed e' la piu' lenta; le successive riusano la cache.
- Se una build fallisce, l'Artifact `build-log` contiene il log completo e la scheda di riepilogo mostra le righe principali.

## Problemi noti
- Unity puo' chiedere verifiche aggiuntive (email o CAPTCHA) al primo accesso da un nuovo IP: in quel caso l'attivazione fallisce con un errore di login.
- Uno shader "Standard" incluso tra gli "Always Included Shaders" fa compilare ~20.000 varianti (oltre 50 minuti): non farlo.
