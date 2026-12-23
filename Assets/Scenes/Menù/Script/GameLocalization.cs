using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class GameLocalization : MonoBehaviour
{
    const string ChiaveLingua = "game_language_english";
    static GameLocalization istanza;

    readonly Dictionary<TMP_Text, string> testiOriginali = new Dictionary<TMP_Text, string>();
    readonly Dictionary<TMP_Text, string> testiApplicati = new Dictionary<TMP_Text, string>();
    readonly Dictionary<Text, string> testiLegacyOriginali = new Dictionary<Text, string>();
    readonly Dictionary<Text, string> testiLegacyApplicati = new Dictionary<Text, string>();
    Button bottoneLingua;
    TMP_Text[] testiTmp = System.Array.Empty<TMP_Text>();
    Text[] testiLegacy = System.Array.Empty<Text>();
    float prossimaScansione;
    float prossimaPulizia;
    bool linguaApplicata;
    bool ultimaLinguaInglese;

    static readonly Dictionary<string, string> Traduzioni = new Dictionary<string, string>
    {
        { "Fase 1: somma A=123456 e B=78901", "Phase 1: add A=123456 and B=78901" },
        { "FASE 1 - ENIAC\n\nCOSA FARE:\nApri SCHEDA, scegli Scheda 1 e premi INSERIRE. Accendi POWER, attiva INPUT A e INPUT B, poi PROCESS e OUTPUT. La scheda di output mostra 123456 + 78901 = 202357.\n\nSCHEDA SBAGLIATA?\nViene espulsa automaticamente: scegli e inserisci quella richiesta.\n\nCONTESTO:\nL'ENIAC veniva configurato con cavi e interruttori. Non aveva un monitor interattivo: i risultati si controllavano con indicatori luminosi e stampe, quindi non era possibile leggere e correggere il flusso in tempo reale come oggi. Nel gioco i comandi e il lettore sono ausili didattici; le schede rappresentano i dati e l'output, non la programmazione fisica dell'ENIAC.", "PHASE 1 - ENIAC\n\nWHAT TO DO:\nOpen CARD, select Card 1 and press INSERT. Turn on POWER, activate INPUT A and INPUT B, then PROCESS and OUTPUT. The output card shows 123456 + 78901 = 202357.\n\nWRONG CARD?\nIt is ejected automatically: choose and insert the requested card.\n\nCONTEXT:\nENIAC was configured with cables and switches. It had no interactive monitor: results were checked with indicator lights and printouts, so the flow could not be reviewed and corrected in real time as it can today. The controls and reader in this game are teaching aids; the cards represent data and output, not how ENIAC was programmed." },
        { "FASE 3 - RIPETIZIONE MANUALE\n\nCOSA FARE:\nApri SCHEDA, scegli Scheda 3 e premi INSERIRE. Assicurati che POWER sia acceso. Ripeti tre volte INPUT A, INPUT B, PROCESS e OUTPUT: aggiungi 25000 ogni volta, ottenendo 25000, 50000 e 75000. Poi premi SUBMIT.\n\nSCHEDA SBAGLIATA?\nViene espulsa automaticamente: scegli e inserisci quella richiesta.\n\nCONTESTO:\nLe istruzioni di salto permettevano ai programmi memorizzati di ripetere sequenze. Qui ripeti i comandi manualmente: la scheda è un ausilio didattico, non un programma eseguito automaticamente.", "PHASE 3 - MANUAL REPETITION\n\nWHAT TO DO:\nOpen CARD, select Card 3 and press INSERT. Make sure POWER is on. Repeat INPUT A, INPUT B, PROCESS and OUTPUT three times: add 25000 each time to get 25000, 50000 and 75000. Then press SUBMIT.\n\nWRONG CARD?\nIt is ejected automatically: choose and insert the requested card.\n\nCONTEXT:\nJump instructions allowed stored programs to repeat sequences. Here you repeat the commands manually: the card is a teaching aid, not an automatically executed program." },
        { "Salvare il programma in memoria eliminò il ricablaggio manuale, ma restavano limiti importanti: memoria ridotta, costi elevati e grande difficoltà nello scrivere istruzioni numeriche a basso livello. Per diffondere davvero i computer servivano linguaggi più vicini al modo di ragionare umano e un accesso più pratico alla macchina. Il problema fu affrontato con i terminali e il time-sharing, che permettevano a più utenti di collegarsi contemporaneamente allo stesso computer centrale, condividendone il tempo di elaborazione.", "Storing the program in memory removed the need for manual rewiring, but major limits remained: little memory, high costs and the difficulty of writing low-level numeric instructions. To make computers more widely available, people needed languages closer to human thinking and a more practical way to access the machine. Terminals and time-sharing helped address this problem, allowing several users to connect to the same central computer at once and share its processing time." },
        { "Sostituire molti GOTO con cicli FOR/NEXT e blocchi IF/ELSE rese il flusso dei programmi più semplice da leggere e correggere. La programmazione strutturata non eliminò GOTO, ma offrì modi più chiari per esprimere iterazioni e condizioni. Restava però un ostacolo rilevante: il software era spesso legato alla specifica piattaforma per cui era stato creato — cioè alla combinazione di architettura hardware (processore) e sistema operativo — e andava quindi adattato o ricompilato per funzionare su macchine diverse.", "Replacing many GOTOs with FOR/NEXT loops and IF/ELSE blocks made program flow easier to read and correct. Structured programming did not remove GOTO, but offered clearer ways to express loops and conditions. One major obstacle remained: software was often tied to the platform it was built for, meaning its hardware architecture (processor) and operating system, and had to be adapted or recompiled to run on different machines." },
        { "Java affrontò la frammentazione delle piattaforme: il bytecode ridusse la necessità di riadattare il codice a ogni singolo sistema, ma per eseguirlo restava comunque indispensabile una JVM compatibile. Anche con linguaggi strutturati e portabili, tuttavia, scrivere programmi rimaneva un’attività manuale, soggetta a regole sintattiche precise.", "Java addressed platform fragmentation: bytecode reduced the need to adapt code for each system, but a compatible JVM was still required to run it. Even with structured, portable languages, writing programs remained manual work with precise syntax rules." },
        { "Dagli interruttori degli anni ’40 agli assistenti odierni, ogni salto tecnologico ha rimosso un ostacolo introducendo nuovi vincoli: dal ricablaggio alla memoria limitata, dai salti confusi alla dipendenza dai runtime, fino al controllo dell’output dell’IA. Gli strumenti evolvono, ma fissare requisiti chiari, comprendere la logica del codice, collaudarlo e assumersi la responsabilità del risultato finale restano compiti umani.", "From the switches of the 1940s to today's assistants, each technological leap removed an obstacle but introduced new limits: rewiring, limited memory, confusing jumps, dependence on runtimes and now checking AI output. Tools evolve, but setting clear requirements, understanding the logic of the code, testing it and taking responsibility for the final result remain human tasks." },
        { "CONTROLLA E MODIFICA IL CODICE, POI PREMI VERIFICA. SCORRI PER LEGGERE TUTTO.", "REVIEW AND EDIT THE CODE, THEN PRESS CHECK. SCROLL TO READ IT ALL." },
        { "Il codice non supera la verifica. Controllalo e riprova.", "The code did not pass the check. Review it and try again." },
        { "Suggerimento: rimuovi + 1 dal limite di range.", "Hint: remove + 1 from the range limit." },
        { "Correzione applicata.", "Correction applied." },
        { "> CODICE INCOLLATO.\n> CONTROLLA IL CODICE E PREMI VERIFICA.", "> CODE PASTED.\n> REVIEW THE CODE AND PRESS CHECK." },
        { "Suggerimento: sostituisci while True con for i in range(n), scegliendo n tra 0 e 100.", "Hint: replace while True with for i in range(n), choosing n between 0 and 100." },
        { "Suggerimento: usa return a / b if b != 0 else \"Errore: divisione per zero\".", "Hint: use return a / b if b != 0 else \"Errore: divisione per zero\"." },
        { "Suggerimento: prova for i in range(10): per eseguire dieci iterazioni.", "Hint: try for i in range(10): to run ten iterations." },
        { "Corretto: il ciclo ora ha un limite.", "Correct: the loop now has a limit." },
        { "Corretto: la divisione per zero viene gestita.", "Correct: division by zero is handled." },
        { "Torna al Menù", "Back to Menu" },
        { "ESCI DAL GIOCO", "QUIT GAME" },
        { "Presente", "Present" },
        { "Anni 40", "1940s" },
        { "Anni 60", "1960s" },
        { "FORM", "FORM" },
        { "LIVELLI", "LEVELS" },
        { "ACHIEVEMENT", "ACHIEVEMENTS" },
        { "Anni 90", "1990s" },
        { "Anni 60-70", "1960s-70s" },
        { "Anni 40-50", "1940s-50s" },
        { "Anni ’40 — Completato nel 1945 e presentato al pubblico nel 1946, l’ENIAC velocizzava drasticamente i calcoli, ma era privo di monitor: per cambiare programma bisognava riconfigurare manualmente cavi e interruttori. Senza uno schermo interattivo, risultati e anomalie si controllavano tramite spie luminose e output su schede perforate. Nel 1948 il Manchester Baby segnò un passo decisivo diventando il primo computer elettronico a eseguire un programma conservato nella propria memoria: un’innovazione enorme, pur con appena 32 parole di capacità.", "1940s — Completed in 1945 and presented to the public in 1946, ENIAC greatly sped up calculations but had no monitor. Changing its program meant manually reconfiguring cables and switches. Without an interactive screen, results and faults were checked using indicator lights and punched-card output. In 1948, the Manchester Baby marked a major step as the first electronic computer to run a program stored in its own memory, a huge innovation despite having only 32 words of capacity." },
        { "Anni ’60 — Grazie ai terminali, si lasciarono alle spalle cavi e interruttori del livello precedente. In questo contesto il BASIC (1964) offriva parole chiave simili all’inglese, pensate per avvicinare anche i principianti alla programmazione. L’istruzione GOTO dava grande flessibilità, ma molti salti rendevano difficile seguire il flusso di esecuzione; FOR/NEXT e, nei dialetti successivi, IF/ELSE permisero invece di organizzare in modo più ordinato ripetizioni e scelte, migliorando la leggibilità del codice senza garantire di per sé maggiore velocità.", "1960s — Terminals made it possible to leave behind the cables and switches of the previous level. In this context, BASIC (1964) offered English-like keywords designed to make programming accessible to beginners. GOTO was flexible, but many jumps made the flow of execution hard to follow. FOR/NEXT and, in later dialects, IF/ELSE provided clearer ways to organize loops and choices, improving code readability without necessarily making it faster." },
        { "Anni ’90 — Un programma compilato per una determinata combinazione di hardware e sistema operativo doveva spesso essere adattato o ricompilato per girare su un’altra. Nel Green Project di Sun Microsystems, James Gosling e il suo team avviarono nel 1991 il progetto Oak per dispositivi differenti; rinominato Java, fu presentato nel 1995. Il compilatore produce bytecode, un formato intermedio che una Java Virtual Machine (JVM) compatibile può eseguire su sistemi diversi: un grande vantaggio per la portabilità, senza però garantire il funzionamento automatico su qualunque dispositivo.", "1990s — A program compiled for one combination of hardware and operating system often had to be adapted or recompiled to run on another. As part of Sun Microsystems' Green Project, James Gosling and his team started the Oak project in 1991 for different devices. Renamed Java, it was introduced in 1995. The compiler produces bytecode, an intermediate format that a compatible Java Virtual Machine (JVM) can run on different systems. This greatly improves portability, but does not guarantee that a program will run automatically on every device." },
        { "Presente — A differenza dei linguaggi tradizionali, l’IA generativa permette di descrivere un obiettivo in linguaggio naturale e ottenere subito una bozza di codice. Questo velocizza il lavoro e abbassa la barriera d’ingresso, ma i modelli non sono infallibili e possono inventare dettagli inesistenti. Attenzione soprattutto all’abuso: delegare tutto ciecamente, copiando risposte senza comprenderle, espone al rischio di deskilling, cioè la perdita progressiva delle proprie capacità di analisi e ragionamento autonomo.", "Present — Unlike traditional programming languages, generative AI lets people describe a goal in natural language and quickly get a draft of code. This speeds up work and lowers the barrier to entry, but models are not infallible and can invent details. Overusing AI is also a risk: blindly delegating everything and copying answers without understanding them can lead to deskilling, the gradual loss of analytical skills and independent thinking." },
        { "INIZIA PARTITA", "START GAME" },
        { "FONT DSA", "DYSLEXIA FONT" },
        { "VAI AL FORM", "OPEN THE FORM" },
        { "TORNA AL MENU", "BACK TO MENU" },
        { "Invia", "Send" },
        { "Utente", "User" },
        { "IA locale", "Local AI" },
        { "SISTEMA", "SYSTEM" },
        { "Copia", "Copy" },
        { "Incolla", "Paste" },
        { "Enter text...", "Enter a prompt..." },
        { "Es. Somma due numeri: 5 e 3", "e.g. Add two numbers: 5 and 3" },
        { "Es. Dividi 10 per 0 e gestisci l'errore", "e.g. Divide 10 by 0 and handle the error" },
        { "Es. Stampa i numeri con un ciclo fino a 10", "e.g. Print numbers in a loop up to 10" },
        { "CLICCA PER CONTINUARE", "CLICK TO CONTINUE" },
        { "CLICCA PER SALTO TEMPORALE", "CLICK TO START THE TIME JUMP" },
        { "LETTORE DI SCHEDE PERFORATE", "PUNCHED CARD READER" },
        { "Usa le frecce per sfogliare, poi premi INSERIRE per caricare la scheda mostrata.", "Use the arrows to browse, then press INSERT to load the displayed card." },
        { "Scheda di output perforata e letta dalla tabulatrice", "Output card punched and read by the tabulator" },
        { "inserita. Premi RIMUOVI SCHEDA per rimuoverla.", "inserted. Press REMOVE CARD to remove it." },
        { "Scheda 1 di 3: premi INSERIRE per caricarla.", "Card 1 of 3: press INSERT to load it." },
        { "Scheda 2 di 3: premi INSERIRE per caricarla.", "Card 2 of 3: press INSERT to load it." },
        { "Scheda 3 di 3: premi INSERIRE per caricarla.", "Card 3 of 3: press INSERT to load it." },
        { "CHIUDI", "CLOSE" },
        { "LETTORE DI SCHEDE: VUOTO", "CARD READER: EMPTY" },
        { "DISPLAY: ONLINE", "DISPLAY: ONLINE" },
        { "SELEZIONA UNA SCHEDA", "SELECT A CARD" },
        { "Nessuna scheda selezionata.", "No card selected." },
        { "Nessuna scheda inserita.", "No card inserted." },
        { "Premi la scheda per selezionarla.", "Click a card to select it." },
        { "selezionata.", "selected." },
        { "Premi INSERIRE per caricarla.", "Press INSERT to load it." },
        { "Premi RIMUOVI SCHEDA per rimuoverla.", "Press REMOVE CARD to remove it." },
        { "inserita correttamente.", "inserted successfully." },
        { "non è la scheda richiesta.", "is not the required card." },
        { "La scheda inserita non corrisponde alla fase corrente.", "The inserted card does not match the current phase." },
        { "Apri SCHEDA e inserisci quella corretta.", "Open CARD and insert the correct one." },
        { "Apri SCHEDA per selezionare la scheda richiesta.", "Open CARD to select the required card." },
        { "Tocca la scheda per selezionarla.", "Click the card to select it." },
        { "Scheda 1 di 3: tocca l'immagine per selezionarla.", "Card 1 of 3: click the image to select it." },
        { "Scheda 2 di 3: tocca l'immagine per selezionarla.", "Card 2 of 3: click the image to select it." },
        { "Scheda 3 di 3: tocca l'immagine per selezionarla.", "Card 3 of 3: click the image to select it." },
        { "Inserisci una scheda per continuare.", "Insert a card to continue." },
        { "Premi INSERIRE per continuare.", "Press INSERT to continue." },
        { "La scheda è stata inserita.", "The card has been inserted." },
        { "Attendi il completamento della transizione.", "Wait for the transition to complete." },
        { "ARCHIVIO CRONOLOGICO // COORDINATA TEMPORALE", "CHRONOLOGICAL ARCHIVE // TIME COORDINATE" },
        { "PERIODO INDIVIDUATO", "PERIOD IDENTIFIED" },
        { "AVVISO: font dislessia attivato.", "NOTICE: dyslexia font enabled." },
        { "AVVISO: font dislessia disattivato.", "NOTICE: dyslexia font disabled." },
        { "Font dislessia attivato", "Dyslexia font enabled" },
        { "Font dislessia disattivato", "Dyslexia font disabled" },

        { "OBIETTIVO 1: ENIAC - CALCOLO ELETTRONICO\nScopo: osservare il percorso dai numeri in ingresso alla somma stampata su scheda, in una macchina configurata con cavi e interruttori.", "OBJECTIVE 1: ENIAC - ELECTRONIC COMPUTING\nGoal: follow the path from input numbers to a sum printed on a card, in a machine configured with cables and switches." },
        { "OBIETTIVO 2: PROGRAMMA IN MEMORIA\nScopo: capire la novità del Manchester Baby (1948): istruzioni e dati restano in memoria, così il programma si cambia senza ricablare la macchina.", "OBJECTIVE 2: STORED PROGRAM\nGoal: understand the Manchester Baby (1948) breakthrough: instructions and data stayed in memory, so programs could be changed without rewiring the machine." },
        { "OBIETTIVO 3: RIPETIZIONE MANUALE\nScopo: provare il costo di ripetere a mano una sequenza e capire perché automatizzare i cicli fa risparmiare passaggi.", "OBJECTIVE 3: MANUAL REPETITION\nGoal: experience the cost of repeating a sequence by hand and see how automating loops saves steps." },
        { "FASE 1 - ENIAC\n\nCOME COMPLETARE L'ATTIVITA':\nApri SCHEDA, seleziona la scheda dati dell'esercizio (Scheda 1) e premi INSERIRE. Accendi POWER, carica INPUT A e INPUT B, aziona PROCESS e poi OUTPUT. Il risultato è 17, stampato su una scheda perforata.\n\nCONTESTO STORICO E SEMPLIFICAZIONE:\nL'ENIAC veniva configurato collegando cavi e impostando interruttori; le schede perforate potevano essere usate per dati e risultati. Nel gioco i comandi rappresentano l'operazione, ma i collegamenti fisici non sono simulati. L'ENIAC non aveva alcuno schermo: i messaggi sul blocco appunti sono un ausilio didattico per seguire le operazioni e comprendere i risultati. Il lettore e la scheda scelta sono ausili didattici.", "PHASE 1 - ENIAC\n\nHOW TO COMPLETE THE TASK:\nOpen CARD, select the exercise data card (Card 1), and press INSERT. Turn on POWER, load INPUT A and INPUT B, activate PROCESS, then OUTPUT. The result is 17, printed on a punched card.\n\nHISTORICAL CONTEXT AND SIMPLIFICATION:\nThe ENIAC was configured by connecting cables and setting switches; punched cards could be used for data and results. In this game, the controls represent the operation, but the physical wiring is not simulated. ENIAC had no screen: the messages on the clipboard are an educational aid to help you follow the operations and understand the results. The reader and selected card are educational aids." },
        { "FASE 2 - PROGRAMMA IN MEMORIA\n\nCOME COMPLETARE L'ATTIVITA':\nApri SCHEDA, seleziona la scheda-guida dell'esercizio (Scheda 2) e premi INSERIRE. Carica i dati con INPUT A e INPUT B, poi attiva PROCESS. Il programma mostrato è un modello didattico.\n\nCONTESTO STORICO E SEMPLIFICAZIONE:\nIl Manchester Baby dimostrò che istruzioni e dati potevano risiedere nella stessa memoria. Qui la scheda è un ausilio del gioco, non il supporto del Baby; LOAD, ADD, STORE e STOP sono pseudocodice didattico, non le istruzioni reali della macchina.", "PHASE 2 - STORED PROGRAM\n\nHOW TO COMPLETE THE TASK:\nOpen CARD, select the exercise guide card (Card 2), and press INSERT. Load the data with INPUT A and INPUT B, then activate PROCESS. The program shown is a teaching model.\n\nHISTORICAL CONTEXT AND SIMPLIFICATION:\nThe Manchester Baby showed that instructions and data could share memory. Here, the card is a game aid, not the Baby's storage medium; LOAD, ADD, STORE and STOP are teaching pseudocode, not the machine's actual instructions." },
        { "FASE 3 - RIPETIZIONE MANUALE\n\nCOME COMPLETARE L'ATTIVITA':\nInserisci Scheda 3 e accendi POWER. Per ciascuna delle tre ripetizioni, attiva INPUT A e INPUT B, poi PROCESS e OUTPUT.\n\nCONTESTO STORICO E SEMPLIFICAZIONE:\nLe istruzioni di salto permettevano ai programmi memorizzati di ripetere sequenze. In questo gioco la ripetizione è attivata manualmente: la scheda è un supporto didattico, non un nastro perforato storico né un programma eseguito automaticamente.", "PHASE 3 - MANUAL REPETITION\n\nHOW TO COMPLETE THE TASK:\nInsert Card 3 and turn on POWER. For each of the three iterations, activate INPUT A and INPUT B, then PROCESS and OUTPUT.\n\nHISTORICAL CONTEXT AND SIMPLIFICATION:\nJump instructions allowed stored programs to repeat sequences. In this game, repetition is triggered manually: the card is an educational aid, not a historical punched tape or an automatically executed program." },
        { "FASE 1 - ENIAC\n\nCOSA FARE:\nApri SCHEDA, scegli Scheda 1 e premi INSERIRE. Accendi POWER, attiva INPUT A e INPUT B, poi PROCESS e OUTPUT. La scheda di output mostra 12 + 5 = 17.\n\nSCHEDA SBAGLIATA?\nViene espulsa automaticamente: scegli e inserisci quella richiesta.\n\nCONTESTO:\nL'ENIAC veniva configurato con cavi e interruttori. Non aveva un monitor interattivo: i risultati si controllavano con indicatori luminosi e stampe, quindi non era possibile leggere e correggere il flusso in tempo reale come oggi. Nel gioco i comandi e il lettore sono ausili didattici; le schede rappresentano i dati e l'output, non la programmazione fisica dell'ENIAC.", "PHASE 1 - ENIAC\n\nWHAT TO DO:\nOpen CARD, select Card 1 and press INSERT. Turn on POWER, activate INPUT A and INPUT B, then PROCESS and OUTPUT. The output card shows 12 + 5 = 17.\n\nWRONG CARD?\nIt is ejected automatically: choose and insert the requested card.\n\nCONTEXT:\nENIAC was configured with cables and switches. It had no interactive monitor: results were checked with indicator lights and printouts, so the flow could not be reviewed and corrected in real time as it can today. The controls and reader in this game are teaching aids; the cards represent data and output, not how ENIAC was programmed." },
        { "FASE 2 - PROGRAMMA IN MEMORIA\n\nCOSA FARE:\nApri SCHEDA, scegli Scheda 2 e premi INSERIRE. Assicurati che POWER sia acceso, poi attiva INPUT A e INPUT B e infine PROCESS. Non usare OUTPUT: PROCESS esegue il programma e mostra la scheda del risultato.\n\nSCHEDA SBAGLIATA?\nViene espulsa automaticamente: scegli e inserisci quella richiesta.\n\nCONTESTO:\nIl Manchester Baby dimostrò che istruzioni e dati potevano risiedere nella stessa memoria. La scheda è un ausilio del gioco, non il supporto del Baby. LOAD, ADD, STORE e STOP sono pseudocodice didattico, non le istruzioni reali del Baby.", "PHASE 2 - STORED PROGRAM\n\nWHAT TO DO:\nOpen CARD, select Card 2 and press INSERT. Make sure POWER is on, then activate INPUT A and INPUT B, followed by PROCESS. Do not use OUTPUT: PROCESS runs the program and shows the result card.\n\nWRONG CARD?\nIt is ejected automatically: choose and insert the requested card.\n\nCONTEXT:\nThe Manchester Baby showed that instructions and data could share memory. The card is a game aid, not the Baby's storage medium. LOAD, ADD, STORE and STOP are teaching pseudocode, not the Baby's actual instruction set." },
        { "FASE 3 - RIPETIZIONE MANUALE\n\nCOSA FARE:\nApri SCHEDA, scegli Scheda 3 e premi INSERIRE. Assicurati che POWER sia acceso. Ripeti tre volte INPUT A, INPUT B, PROCESS e OUTPUT: i risultati parziali sono 5, 10 e 15. Poi premi SUBMIT.\n\nSCHEDA SBAGLIATA?\nViene espulsa automaticamente: scegli e inserisci quella richiesta.\n\nCONTESTO:\nLe istruzioni di salto permettevano ai programmi memorizzati di ripetere sequenze. Qui ripeti i comandi manualmente: la scheda è un ausilio didattico, non un programma eseguito automaticamente.", "PHASE 3 - MANUAL REPETITION\n\nWHAT TO DO:\nOpen CARD, select Card 3 and press INSERT. Make sure POWER is on. Repeat INPUT A, INPUT B, PROCESS and OUTPUT three times: the running totals are 5, 10 and 15. Then press SUBMIT.\n\nWRONG CARD?\nIt is ejected automatically: choose and insert the requested card.\n\nCONTEXT:\nJump instructions allowed stored programs to repeat sequences. Here you repeat the commands manually: the card is a teaching aid, not an automatically executed program." },
        { "FASE 1 - BASIC A RIGHE NUMERATE\n\nCOSA FARE:\nClicca GOTO 60 per eliminarlo. La riga 60 END è subito dopo: il programma ci arriva anche senza saltare. Il risultato resta 17 e le altre righe restano numerate.\n\nCONTESTO:\nBASIC fu creato al Dartmouth College nel 1964. Negli esempi, LET assegna un valore, PRINT lo stampa e GOTO salta a una riga. Le regole cambiano tra le versioni del linguaggio.", "PHASE 1 - NUMBERED-LINE BASIC\n\nWHAT TO DO:\nClick GOTO 60 to remove it. Line 60 END comes immediately afterward: the program reaches it even without the jump. The result remains 17 and the other lines remain numbered.\n\nCONTEXT:\nBASIC was created at Dartmouth College in 1964. In these examples, LET assigns a value, PRINT displays it and GOTO jumps to a line. Rules vary between versions of the language." },
        { "FASE 2 - SPAGHETTI CODE\n\nCOSA FARE:\nClicca il codice e segui le righe evidenziate. Con RES = -5 il percorso è 10 → 20 → 60 → 30 → 40 → 90 e stampa NEGATIVO. Il gioco lo riscrive poi con IF/ELSE.\n\nPERCHÉ SPAGHETTI?\nMolti salti possono intrecciare il percorso come spaghetti: seguire il flusso e trovare errori diventa difficile. Non ogni GOTO causa questo problema.\n\nDOPO:\nIF/ELSE raccoglie i due casi e dà lo stesso risultato, con un flusso più facile da leggere e modificare. I blocchi IF/ELSE comparvero in BASIC successivi, come QuickBASIC.", "PHASE 2 - SPAGHETTI CODE\n\nWHAT TO DO:\nClick the code and follow the highlighted lines. With RES = -5 the path is 10 → 20 → 60 → 30 → 40 → 90 and prints NEGATIVE. The game then rewrites it using IF/ELSE.\n\nWHY SPAGHETTI?\nMany jumps can tangle the path like spaghetti, making the flow hard to follow and errors hard to find. Not every GOTO causes this problem.\n\nAFTERWARD:\nIF/ELSE groups both cases and gives the same result, with a flow that is easier to read and change. Block IF/ELSE appeared in later BASIC dialects such as QuickBASIC." },
        { "FASE 3 - CICLO FOR/NEXT\n\nCOSA FARE:\nClicca il blocco di codice e segui le righe evidenziate: GOTO riporta più volte alla condizione. Il gioco sostituisce poi i salti con FOR I = 0 TO 2 e NEXT I. Premi SUBMIT quando richiesto.\n\nPERCHÉ CAMBIARE?\nFOR/NEXT riunisce contatore e ripetizione in un unico blocco. Come prima, stampa 0, 1 e 2, ma il ciclo è più facile da seguire. Non è automaticamente più veloce.\n\nCONTESTO:\nFOR/NEXT è presente in molte versioni BASIC; i dettagli della sintassi possono variare.", "PHASE 3 - FOR/NEXT LOOP\n\nWHAT TO DO:\nClick the code block and follow the highlighted lines: GOTO repeatedly returns to the condition. The game then replaces the jumps with FOR I = 0 TO 2 and NEXT I. Press SUBMIT when prompted.\n\nWHY CHANGE IT?\nFOR/NEXT brings the counter and repetition together in one block. As before, it prints 0, 1 and 2, but the loop is easier to follow. It is not automatically faster.\n\nCONTEXT:\nFOR/NEXT is present in many versions of BASIC; syntax details may vary." },

        { "CLICCA PER ELIMINARE", "CLICK TO REMOVE" },
        { "REFACTOR IN IF/ELSE", "REFACTOR AS IF/ELSE" },
        { "REFACTOR IN FOR LOOP", "REFACTOR AS FOR LOOP" },
        { "> ANALISI: Questo salto porta alla riga immediatamente successiva e non serve.\n> AZIONE RICHIESTA: Rimuovere il GOTO superfluo.", "> ANALYSIS: This jump goes to the very next line and is unnecessary.\n> REQUIRED ACTION: Remove the redundant GOTO." },
        { "> ANALISI: Seguire la logica richiede salti mentali su e giu' per il file.\n> AZIONE RICHIESTA: Imporre blocco logico IF/ELSE.", "> ANALYSIS: Following the logic requires mentally jumping up and down the file.\n> REQUIRED ACTION: Use an IF/ELSE logic block." },
        { "> SPAGHETTI CODE: tanti salti intrecciano il flusso come spaghetti.\n> Clicca il codice e segui le righe evidenziate.", "> SPAGHETTI CODE: many jumps tangle the flow like spaghetti.\n> Click the code and follow the highlighted lines." },
        { "> ELIMINAZIONE IN CORSO...\n> Senza GOTO si passa comunque alla riga 60.", "> REMOVING JUMP...\n> Without GOTO, execution still continues to line 60." },
        { "> GOTO 60 rimosso: si arriva comunque a END.", "> GOTO 60 removed: execution still reaches END." },
        { "> IF/ELSE: stessi risultati, casi vicini.\n> Piu' facile leggere e correggere.", "> IF/ELSE: same results, cases together.\n> Easier to read and fix." },
        { "> IF/ELSE: stessi risultati.\n> LEGGI IL CONFRONTO SULLA CLIPBOARD.", "> IF/ELSE: same results.\n> READ THE COMPARISON ON THE CLIPBOARD." },
        { "> FOR/NEXT: stessi valori, senza salti da seguire.\n> <color=#00FF66>PREMI SUBMIT PER AVVIARE IL SALTO TEMPORALE.</color>", "> FOR/NEXT: same values, without jumps to follow.\n> <color=#00FF66>PRESS SUBMIT TO START THE TIME JUMP.</color>" },
        { "> ANALISI: Inizializzazione, condizione e incremento sono sparsi ovunque.\n> AZIONE RICHIESTA: Compattare nel costrutto moderno FOR.", "> ANALYSIS: Initialization, condition, and increment are scattered throughout the code.\n> REQUIRED ACTION: Condense them into a modern FOR construct." },
        { "> ELIMINAZIONE IN CORSO...\n> La macchina ora sa scorrere il codice verso il basso naturalmente.", "> REMOVAL IN PROGRESS...\n> The machine can now read the code naturally from top to bottom." },
        { "> SUCCESSO: Flusso lineare ripristinato. Numeri di riga obsoleti rimossi.", "> SUCCESS: Linear flow restored. Obsolete line numbers removed." },
        { "> RIFERIMENTO STORICO: nel 1968 Edsger Dijkstra criticò l'uso indiscriminato del GOTO.", "> HISTORICAL NOTE: in 1968, Edsger Dijkstra criticized the indiscriminate use of GOTO." },
        { "> SUCCESSO: Logica organizzata nei rami IF/ELSE. Il codice ora e' leggibile.", "> SUCCESS: Logic organized into IF/ELSE branches. The code is now readable." },
        { "> RACCOLTA VARIABILI: Incapsulamento di Inizializzazione, Condizione e Incremento...", "> GATHERING VARIABLES: Encapsulating initialization, condition, and increment..." },
        { "> RIVOLUZIONE COMPLETATA: 6 righe di Spaghetti Code ridotte a 3 righe eleganti.\n> L'era del GOTO e' finita.", "> REVOLUTION COMPLETE: six lines of spaghetti code reduced to three clean lines.\n> The GOTO era is over." },
        { "> STRUTTURA DEL PROGRAMMA COMPLETATA. SISTEMA STABILE.\n> <color=#00FF66>PREMI SUBMIT PER AVVIARE IL SALTO TEMPORALE.</color>", "> PROGRAM STRUCTURE COMPLETE. SYSTEM STABLE.\n> <color=#00FF66>PRESS SUBMIT TO START THE TIME JUMP.</color>" },

        { "OBIETTIVO 1: WORA\nIncastra i blocchi (A, B, Calcolo, Stampa). Controlla il codice Java autogenerato e premi INVIO per il test OS.", "OBJECTIVE 1: WORA\nArrange the blocks (A, B, Calculate, Print). Check the generated Java code and press ENTER to run the OS test." },
        { "OBIETTIVO 2: BIVIO LOGICO\nScegli il blocco a Y per indicare visivamente la ramificazione del programma. Premi INVIO.", "OBJECTIVE 2: LOGIC BRANCH\nChoose the Y-shaped block to show the program branching. Press ENTER." },
        { "OBIETTIVO 3: LOOP & SCOPE\nUtilizza il blocco LOOP per racchiudere le operazioni iterative al suo interno. Premi INVIO.", "OBJECTIVE 3: LOOP & SCOPE\nUse the LOOP block to enclose the iterative operations. Press ENTER." },
        { "> JVM READY.\n> Assembla la sequenza base. Usa il tasto INVIO per compilare e testare.", "> JVM READY.\n> Assemble the basic sequence. Press ENTER to compile and test." },
        { "> JVM READY.\n> Calcola, scegli con BIVIO Y e stampa. Premi INVIO per il test.", "> JVM READY.\n> Calculate, choose with Y BRANCH, and print. Press ENTER to test." },
        { "> BUILD SIMULATA: javac Calcoli.java\n> Compilazione del sorgente Java in bytecode...", "> SIMULATED BUILD: javac Calcoli.java\n> Compiling Java source into bytecode..." },
        { "<color=#82AAFF>BUILD SIMULATA RIUSCITA</color>\n\nCalcoli.java → javac → Calcoli.class\nLo stesso bytecode passa a tre JVM compatibili.", "<color=#82AAFF>SIMULATED BUILD SUCCEEDED</color>\n\nCalcoli.java → javac → Calcoli.class\nThe same bytecode goes to three compatible JVMs." },
        { "> BUILD SIMULATA RIUSCITA: Calcoli.class\n> Compilato una volta. Ora eseguiamo lo stesso bytecode su tre JVM.", "> SIMULATED BUILD SUCCEEDED: Calcoli.class\n> Compiled once. Now we run the same bytecode on three JVMs." },
        { "> STESSO BYTECODE, STESSO OUTPUT.\n> Ogni sistema usa una JVM compatibile. Esecuzioni simulate.", "> SAME BYTECODE, SAME OUTPUT.\n> Each system uses a compatible JVM. Runs are simulated." },
        { "> UNA BUILD, TRE JVM.\n> Stesso file e risultato, senza ricompilare.\n> Esecuzioni simulate.", "> ONE BUILD, THREE JVMS.\n> Same file and result, without recompiling.\n> Simulated runs." },
        { "1 BUILD → Calcoli.class\n3 JVM, lo stesso file.\n\nStesso risultato su sistemi diversi, senza ricompilare.", "1 BUILD → Calcoli.class\n3 JVMs, the same file.\n\nSame result on different systems, without recompiling." },
        { "Esecuzione simulata", "Simulated run" },
        { "> ERRORE: finestre JVM non configurate.", "> ERROR: JVM windows are not configured." },
        { "JVM: esecuzione simulata", "JVM: simulated run" },
        { "OUTPUT (simulato):", "OUTPUT (simulated):" },
        { "> CONFIGURAZIONE INCOMPLETA.", "> CONFIGURATION INCOMPLETE." },
        { "> ERRORE DI FLUSSO.\n> Prima inserisci INPUT A e INPUT B.", "> FLOW ERROR.\n> First insert INPUT A and INPUT B." },
        { "> ERRORE DI FLUSSO.\n> Calcola i dati (ADD), scegli il ramo (BIVIO Y), poi stampa (OUTPUT).", "> FLOW ERROR.\n> Calculate (ADD), choose the branch (Y BRANCH), then print (OUTPUT)." },
        { "FASE 1 - JAVA E JVM\n\nCOSA FARE:\nScegli INPUT A, INPUT B, ADD e OUTPUT negli slot, poi premi INVIO. I blocchi dichiarano i valori, calcolano e stampano la somma.\n\nBUILD E JVM:\nLa dimostrazione simula javac: il sorgente Java diventa bytecode in un file .class. Lo stesso file può essere eseguito senza ricompilarlo su sistemi diversi con una JVM compatibile. I blocchi visivi e le finestre sono una simulazione didattica: Windows 95 (1995), Mac OS 9 (1999) e Linux rappresentano piattaforme diverse, non installazioni coeve dello stesso anno.\n\nCONTESTO:\nNel 1991 il Green Project di Sun, guidato da James Gosling, avviò Oak, un linguaggio per dispositivi diversi. Rinominato Java, fu presentato nel 1995. «Write once, run anywhere» esprimeva l'obiettivo della portabilità, non una garanzia: occorreva una JVM compatibile con il sistema.", "PHASE 1 - JAVA AND THE JVM\n\nWHAT TO DO:\nChoose INPUT A, INPUT B, ADD and OUTPUT in the slots, then press ENTER. The blocks declare the values, calculate and print their sum.\n\nBUILD AND JVM:\nThe demonstration simulates javac: Java source becomes bytecode in a .class file. The same file can run without recompiling on different systems with a compatible JVM. The visual blocks and windows are a teaching simulation: Windows 95 (1995), Mac OS 9 (1999) and Linux represent different platforms, not installations from the same year.\n\nCONTEXT:\nIn 1991, Sun's Green Project, led by James Gosling, began Oak, a language for different devices. Renamed Java, it was introduced in 1995. \"Write once, run anywhere\" described the portability goal, not a guarantee: a compatible JVM was required for each system." },
        { "FASE 3 - CICLO E AMBITO\n\nCOSA FARE:\nInserisci LOOP e poi INCREMENTO, quindi premi INVIO. A ogni iterazione il programma aggiunge 5 al totale e aumenta il contatore, fino a stampare 5, 10 e 15.\n\nAMBITO:\nLe parentesi graffe delimitano il corpo del ciclo. Una variabile dichiarata dentro un blocco è visibile nel suo ambito; qui i e total sono dichiarate prima del ciclo e rimangono accessibili anche dopo. La dimostrazione è simulata.", "PHASE 3 - LOOP AND SCOPE\n\nWHAT TO DO:\nInsert LOOP and then INCREMENT, then press ENTER. On each iteration the program adds 5 to the total and increases the counter, printing 5, 10 and 15.\n\nSCOPE:\nCurly braces delimit the loop body. A variable declared inside a block is visible within its scope; here i and total are declared before the loop and remain accessible afterward. The demonstration is simulated." },
        { "OBIETTIVO 3: CICLO\nInserisci LOOP e INCREMENTO: ripeti il calcolo tre volte. Premi INVIO.", "OBJECTIVE 3: LOOP\nInsert LOOP and INCREMENT: repeat the calculation three times. Press ENTER." },
        { "> JVM READY.\n> Inserisci LOOP e INCREMENTO. Premi INVIO per il test finale.", "> JVM READY.\n> Insert LOOP and INCREMENT. Press ENTER for the final test." },
        { "> ERRORE DI FLUSSO.\n> Inserisci LOOP prima dell'INCREMENTO, per ripeterlo a ogni iterazione.", "> FLOW ERROR.\n> Insert LOOP before INCREMENT, so it repeats on each iteration." },
        { "FASE 2 - BIVIO LOGICO\n\nCOSA FARE:\nInserisci ADD, BIVIO Y e OUTPUT, poi premi INVIO. ADD somma A e B; il bivio stampa POSITIVO o NEGATIVO; OUTPUT stampa il risultato.\n\nPERCHÉ?\nLa condizione IF/ELSE sceglie un ramo in base al valore. Qui non stai gestendo un'eccezione: la dimostrazione mostra come lo stesso bytecode può funzionare su JVM compatibili diverse.", "PHASE 2 - LOGICAL BRANCH\n\nWHAT TO DO:\nInsert ADD, Y BRANCH and OUTPUT, then press ENTER. ADD sums A and B; the branch prints POSITIVE or NEGATIVE; OUTPUT prints the result.\n\nWHY?\nThe IF/ELSE condition selects a branch based on the value. This does not handle an exception: the demonstration shows how the same bytecode can work on different compatible JVMs." },
        { "> JVM READY.\n> Gestisci l'eccezione con il BIVIO Y. Premi INVIO per il test multi-piattaforma.", "> JVM READY.\n> Handle the exception with the Y BRANCH. Press ENTER for the cross-platform test." },
        { "> JVM READY.\n> Chiudi la logica nello SCOPE del LOOP. Premi INVIO per il test finale.", "> JVM READY.\n> Keep the logic inside the LOOP SCOPE. Press ENTER for the final test." },
        { "CARICAMENTO VM...", "LOADING VM..." },
        { "AMBIENTE PRONTO", "ENVIRONMENT READY" },
        { "COMPILAZIONE\nRIUSCITA", "BUILD\nSUCCEEDED" },
        { "> ESECUZIONE COMPLETATA.\n> Output pronto; avvio della dimostrazione JVM (simulata) tra pochi secondi.", "> EXECUTION COMPLETE.\n> Output ready; starting the simulated JVM demonstration in a few seconds." },
        { "> DIMOSTRAZIONE JVM (SIMULATA)\n> [1/3] Ambiente Windows 95.", "> SIMULATED JVM DEMONSTRATION\n> [1/3] Windows 95 environment." },
        { "> Ambiente Windows 95: OK.\n> [2/3] Ambiente Mac OS 9.", "> Windows 95 environment: OK.\n> [2/3] Mac OS 9 environment." },
        { "> Ambiente Mac OS 9: OK.\n> [3/3] Ambiente Linux.", "> Mac OS 9 environment: OK.\n> [3/3] Linux environment." },
        { "> DIMOSTRAZIONE MULTIPIATTAFORMA COMPLETATA.\n> Le finestre dei sistemi operativi sono una rappresentazione didattica.", "> CROSS-PLATFORM DEMONSTRATION COMPLETE.\n> The operating system windows are an educational visualization." },
        { "> MODULO ANNI '90 COMPLETATO CON SUCCESSO.\n> <color=#00FF66>PREMI SUBMIT PER CONCLUDERE LA SIMULAZIONE.</color>", "> 1990s MODULE COMPLETED SUCCESSFULLY.\n> <color=#00FF66>PRESS SUBMIT TO END THE SIMULATION.</color>" },
        { "> ACCESSO NEGATO.\n> Devi completare e verificare (INVIO) tutte le fasi prima di procedere al salto temporale.", "> ACCESS DENIED.\n> Complete and verify (ENTER) every phase before proceeding with the time jump." },
        { "> INIZIALIZZAZIONE SALTO TEMPORALE...\n> RITORNO AL PRESENTE IN CORSO.", "> INITIALIZING TIME JUMP...\n> RETURNING TO THE PRESENT." },

        { "MANUALE ANNI '90 - FASE 1 (La Java Virtual Machine)\n\nGUIDA:\nClicca sugli slot vuoti e componi visivamente la sequenza. Il codice Java si aggiornerà in automatico.\n\nCENNI STORICI:\nI blocchi visivi sono un ausilio didattico del gioco, non l'interfaccia di sviluppo tipica dell'epoca. Sun presentò Java nel 1995, dopo l'avvio del progetto Oak nel 1991. Il compilatore produceva bytecode, un formato intermedio eseguibile da una JVM compatibile, invece di codice macchina specifico per un solo sistema. Per riutilizzare lo stesso programma su piattaforme diverse servivano una JVM e librerie compatibili.", "1990s MANUAL - PHASE 1 (The Java Virtual Machine)\n\nGUIDE:\nClick empty slots to assemble the sequence visually. The Java code updates automatically.\n\nHISTORICAL NOTE:\nThe visual blocks are a teaching aid in the game, not a typical development interface of the period. Sun introduced Java in 1995, after the Oak project began in 1991. The compiler produced bytecode, an intermediate format executable by a compatible JVM, rather than machine code for one specific system. Reusing the same program across platforms still required compatible JVMs and libraries." },
        { "MANUALE ANNI '90 - FASE 2 (Bivio logico e ramificazioni)\n\nGUIDA:\nScegli il blocco 'BIVIO Y' per far ramificare il codice in due percorsi.\n\nCENNI STORICI:\nCon la diffusione delle interfacce grafiche e dei programmi interattivi, il software iniziò a reagire agli input e agli eventi dell'utente. Il branching sceglie un percorso in base a una condizione; non gestisce da solo le eccezioni. In Java, try/catch serve a gestire le eccezioni, un meccanismo distinto dai normali rami IF/ELSE.", "1990s MANUAL - PHASE 2 (Logical Branching)\n\nGUIDE:\nChoose the 'Y BRANCH' block to split the code into two paths.\n\nHISTORICAL NOTE:\nAs graphical interfaces and interactive applications spread, software increasingly responded to user input and events. Branching selects a path based on a condition; it does not handle exceptions by itself. In Java, try/catch handles exceptions, a mechanism distinct from ordinary IF/ELSE branches." },
        { "MANUALE ANNI '90 - FASE 3 (Visual Loop e Scope)\n\nGUIDA:\nScegli il blocco 'LOOP'. Assicurati di inserire l'operazione e l'incremento del contatore al suo interno.\n\nCENNI STORICI:\nL'interfaccia a blocchi del gioco è un supporto didattico moderno, non un ambiente di programmazione Java tipico degli anni 90. In Java le parentesi graffe delimitano blocchi di codice; l'ambito determina dove una variabile è visibile. Il blocco visivo è un'analogia per illustrare queste regole.", "1990s MANUAL - PHASE 3 (Visual Loops and Scope)\n\nGUIDE:\nChoose the 'LOOP' block. Make sure the operation and counter increment are inside it.\n\nHISTORICAL NOTE:\nThe game's block interface is a modern teaching aid, not a typical Java development environment of the 1990s. In Java, curly braces delimit code blocks; scope determines where a variable is visible. The visual block is an analogy for these rules." },

        { "OBIETTIVO 1: SOMMA\nChiedi la somma di due numeri.\n\nL'IA può sbagliare, quindi dopo CTRL+C e CTRL+V controlla e correggi il codice.", "OBJECTIVE 1: ADDITION\nAsk for the sum of two numbers.\n\nAI can make mistakes, so check and correct the code after pressing CTRL+C and CTRL+V." },
        { "OBIETTIVO 2: CASI PARTICOLARI\nChiedi una divisione che gestisca lo zero.\n\nL'IA può sbagliare, quindi dopo CTRL+C e CTRL+V controlla e correggi il codice.", "OBJECTIVE 2: EDGE CASES\nAsk for a division that handles zero.\n\nAI can make mistakes, so check and correct the code after pressing CTRL+C and CTRL+V." },
        { "OBIETTIVO 3: IL CICLO\nChiedi un ciclo FOR da 0 a 100 iterazioni.\n\nL'IA può sbagliare, quindi dopo CTRL+C e CTRL+V controlla e correggi il codice.", "OBJECTIVE 3: THE LOOP\nAsk for a FOR loop with 0 to 100 iterations.\n\nAI can make mistakes, so check and correct the code after pressing CTRL+C and CTRL+V." },
        { "CONTROLLA IL CODICE", "CHECK THE CODE" },
        { "CLICCA LA RIGA EVIDENZIATA PER RICEVERE UN SUGGERIMENTO E MODIFICARLA", "CLICK THE HIGHLIGHTED LINE FOR A HINT AND TO EDIT IT" },
        { "Suggerimento: tra +, - e *, quale operatore somma i due valori?", "Hint: among +, - and *, which operator adds the two values?" },
        { "Suggerimento: la divisione per zero genera un'eccezione con ZeroDivision nel nome.", "Hint: division by zero raises an exception with ZeroDivision in its name." },
        { "Suggerimento: range(n) esegue n iterazioni. L'espressione aggiunge un'altra iterazione?", "Hint: range(n) runs n iterations. Does the expression add another iteration?" },
        { "Suggerimento: per sommare i due valori, usa l'operatore + invece di -.", "Hint: to add the two values, use the + operator instead of -." },
        { "Suggerimento: per gestire la divisione per zero, usa ZeroDivisionError invece di ValueError.", "Hint: to handle division by zero, use ZeroDivisionError instead of ValueError." },
        { "Suggerimento: range(3) genera 0, 1 e 2, quindi rimuovi il + 1 dal limite.", "Hint: range(3) produces 0, 1 and 2, so remove + 1 from the limit." },
        { "> CODICE INCOLLATO. CONTROLLA LA RIGA EVIDENZIATA.", "> CODE PASTED. CHECK THE HIGHLIGHTED LINE." },
        { "> CORREZIONE NON RICONOSCIUTA. CONTROLLA LA RIGA E RIPROVA.", "> CORRECTION NOT RECOGNIZED. CHECK THE LINE AND TRY AGAIN." },
        { "Correzione non riconosciuta. Controlla la riga e riprova.", "Correction not recognized. Check the line and try again." },
        { "> CORREZIONE APPLICATA. PREMI CONTINUA PER IL TEST.", "> CORRECTION APPLIED. PRESS CONTINUE TO TEST." },
        { "> CODICE PRONTO.\n> PREMI CTRL+C, POI CTRL+V PER TRASFERIRLO.", "> CODE READY.\n> PRESS CTRL+C, THEN CTRL+V TO TRANSFER IT." },
        { "> CODICE PRONTO.\n> SULLA TASTIERA PREMI CTRL+C, POI CTRL+V.", "> CODE READY.\n> ON THE KEYBOARD PRESS CTRL+C, THEN CTRL+V." },
        { "> SULLA TASTIERA PREMI CTRL+C, POI CTRL+V.", "> ON THE KEYBOARD PRESS CTRL+C, THEN CTRL+V." },
        { "> CODICE COPIATO.\n> PREMI CTRL+V PER TRASFERIRLO.", "> CODE COPIED.\n> PRESS CTRL+V TO TRANSFER IT." },
        { "> PREMI CTRL+C E POI CTRL+V PER TRASFERIRE IL CODICE.", "> PRESS CTRL+C, THEN CTRL+V TO TRANSFER THE CODE." },
        { "CLICCA LA RIGA EVIDENZIATA PER MODIFICARLA", "CLICK THE HIGHLIGHTED LINE TO EDIT IT" },
        { "VERIFICA", "CHECK" },
        { "Il test riconosce solo la forma prevista. Controlla la riga e riprova.", "The test only recognizes the expected form. Check the line and try again." },
        { "La funzione deve sommare. Quale riga scegli?", "The function must add. Which line do you choose?" },
        { "Quale eccezione intercetta una divisione per zero?", "Which exception catches a division by zero?" },
        { "Il ciclo deve eseguire il numero di iterazioni richiesto. Quale riga scegli?", "The loop must run the requested number of iterations. Which line do you choose?" },
        { "Non è la correzione giusta. Rileggi l'obiettivo e riprova.", "That is not the right correction. Read the objective again and retry." },
        { "Corretto: + somma i valori; - li sottrae.", "Correct: + adds the values; - subtracts them." },
        { "Corretto: ZeroDivisionError intercetta la divisione per zero.", "Correct: ZeroDivisionError catches division by zero." },
        { "Corretto: range(n) esegue n iterazioni, da 0 a n-1.", "Correct: range(n) runs n iterations, from 0 to n-1." },
        { "CONTINUA", "CONTINUE" },
        { "Correzione applicata: ", "Correction applied: " },
        { "> CONTROLLA IL CODICE PRIMA DI COPIARLO.", "> CHECK THE CODE BEFORE COPYING IT." },
        { "> ERRORE: impossibile preparare la correzione guidata.", "> ERROR: unable to prepare the guided correction." },
        { "> CODICE PRONTO.\n> PREMI CTRL+C, POI CTRL+V PER AVVIARE IL TEST.", "> CODE READY.\n> PRESS CTRL+C, THEN CTRL+V TO START THE TEST." },
        { "> CODICE COPIATO.\n> PREMI CTRL+V PER TRASFERIRLO E AVVIARE IL TEST.", "> CODE COPIED.\n> PRESS CTRL+V TO TRANSFER IT AND START THE TEST." },
        { "> PREMI CTRL+C E POI CTRL+V PER AVVIARE IL TEST.", "> PRESS CTRL+C, THEN CTRL+V TO START THE TEST." },
        { "Simulazione completata. Un prompt preciso aiuta, ma il codice va sempre controllato e verificato.\nPremi SUBMIT per terminare.", "Simulation complete. A precise prompt helps, but code must always be checked and tested.\nPress SUBMIT to finish." },
        { "MANUALE 2020+ - FASE 1\n\nChiedi la somma di due numeri, premi CTRL+C e CTRL+V, poi controlla e modifica il codice prima di premere VERIFICA. Dopo tre verifiche errate riceverai un suggerimento.\n\nL'IA può sbagliare anche con richieste chiare, quindi una persona deve controllare, correggere e testare il codice. Qui la risposta è simulata e l'errore è intenzionale.", "2020s MANUAL - PHASE 1\n\nAsk for the sum of two numbers, press CTRL+C and CTRL+V, then review and edit the code before pressing CHECK. After three failed checks you will receive a hint.\n\nAI can make mistakes even with clear requests, so a person should review, correct and test the code. The response here is simulated and the error is intentional." },
        { "MANUALE 2020+ - FASE 2\n\nChiedi una divisione con gestione della divisione per zero, premi CTRL+C e CTRL+V, poi controlla e modifica il codice prima di premere VERIFICA. Dopo tre verifiche errate riceverai un suggerimento.\n\nL'IA può sbagliare anche con richieste chiare, quindi una persona deve controllare, correggere e testare il codice. Qui la risposta è simulata e l'errore è intenzionale.", "2020s MANUAL - PHASE 2\n\nAsk for division that handles division by zero, press CTRL+C and CTRL+V, then review and edit the code before pressing CHECK. After three failed checks you will receive a hint.\n\nAI can make mistakes even with clear requests, so a person should review, correct and test the code. The response here is simulated and the error is intentional." },
        { "MANUALE 2020+ - FASE 3\n\nChiedi un ciclo da 0 a 100 iterazioni, premi CTRL+C e CTRL+V, poi controlla e modifica il codice prima di premere VERIFICA. Ricorda che range(n) esegue n iterazioni, da 0 a n-1. Dopo tre verifiche errate riceverai un suggerimento.\n\nL'IA può sbagliare, quindi spetta a una persona controllare e correggere il risultato. Qui la risposta è simulata e l'errore è intenzionale.", "2020s MANUAL - PHASE 3\n\nAsk for a loop with 0 to 100 iterations, press CTRL+C and CTRL+V, then review and edit the code before pressing CHECK. Remember that range(n) runs n iterations, from 0 to n-1. After three failed checks you will receive a hint.\n\nAI can make mistakes, so a person should review and correct the result. The response here is simulated and the error is intentional." },
        { "MANUALE 2020+ - FASE 1\n\nChiedi la somma di due numeri, premi CTRL+C e CTRL+V, poi clicca la riga evidenziata per ottenere un suggerimento. Correggi l'operatore e premi VERIFICA, quindi CONTINUA. Dopo tre verifiche errate riceverai un suggerimento più preciso.\n\nL'IA può sbagliare anche con richieste chiare, quindi una persona deve controllare, correggere e testare il codice. Qui la risposta è simulata e l'errore è intenzionale.", "2020s MANUAL - PHASE 1\n\nAsk for the sum of two numbers, press CTRL+C and CTRL+V, then click the highlighted line for a hint. Correct the operator and press CHECK, then CONTINUE. After three incorrect checks, you will receive a more specific hint.\n\nAI can make mistakes even with clear requests, so a person should review, correct, and test the code. Here the response is simulated and the error is intentional." },
        { "MANUALE 2020+ - FASE 2\n\nChiedi una divisione con gestione della divisione per zero, premi CTRL+C e CTRL+V, poi clicca la riga evidenziata per ottenere un suggerimento. Correggi l'eccezione e premi VERIFICA, quindi CONTINUA. Dopo tre verifiche errate riceverai un suggerimento più preciso.\n\nL'IA può sbagliare anche con richieste chiare, quindi una persona deve controllare, correggere e testare il codice. Qui la risposta è simulata e l'errore è intenzionale.", "2020s MANUAL - PHASE 2\n\nAsk for division with handling for division by zero, press CTRL+C and CTRL+V, then click the highlighted line for a hint. Correct the exception and press CHECK, then CONTINUE. After three incorrect checks, you will receive a more specific hint.\n\nAI can make mistakes even with clear requests, so a person should review, correct, and test the code. Here the response is simulated and the error is intentional." },
        { "MANUALE 2020+ - FASE 3\n\nChiedi un ciclo da 0 a 100 iterazioni, premi CTRL+C e CTRL+V, poi clicca la riga evidenziata. Ricorda che range(n) esegue n iterazioni, da 0 a n-1. Correggi il limite e premi VERIFICA, quindi CONTINUA. Dopo tre verifiche errate riceverai un suggerimento più preciso. Dopo tre secondi l'output sostituisce il codice, quindi scorri se necessario.\n\nL'IA può sbagliare, quindi spetta a una persona controllare e correggere il risultato. Qui la risposta è simulata e l'errore è intenzionale.", "2020s MANUAL - PHASE 3\n\nAsk for a loop with 0 to 100 iterations, press CTRL+C and CTRL+V, then click the highlighted line. Remember that range(n) runs n iterations, from 0 to n-1. Correct the limit and press CHECK, then CONTINUE. After three incorrect checks, you will receive a more specific hint. After three seconds, the output replaces the code, so scroll if needed.\n\nAI can make mistakes, so a person should review and correct the result. Here the response is simulated and the error is intentional." },
        { "MANUALE 2020+ - FASE 1\n\nChiedi la somma di due numeri. Clicca la riga evidenziata, modifica l'operatore e premi VERIFICA.\n\nUn prompt chiaro non garantisce codice corretto. Dopo la correzione premi CTRL+C e CTRL+V per avviare il test didattico.", "2020s MANUAL - PHASE 1\n\nAsk for the sum of two numbers. Click the highlighted line, edit the operator and press CHECK.\n\nA clear prompt does not guarantee correct code. After correcting it, press CTRL+C and CTRL+V to start the educational test." },
        { "MANUALE 2020+ - FASE 2\n\nChiedi una divisione con gestione della divisione per zero. Clicca la riga evidenziata, modifica il nome dell'eccezione e premi VERIFICA.\n\nDopo la correzione premi CTRL+C e CTRL+V per avviare il test didattico. Anche con una richiesta precisa occorre controllare il codice.", "2020s MANUAL - PHASE 2\n\nAsk for a division that handles division by zero. Click the highlighted line, edit the exception name and press CHECK.\n\nAfter correcting it, press CTRL+C and CTRL+V to start the educational test. Even a precise request requires checking the code." },
        { "MANUALE 2020+ - FASE 3\n\nChiedi un ciclo con un numero di iterazioni tra 0 e 100. Clicca la riga evidenziata e modifica il limite: range(n) esegue n iterazioni, da 0 a n-1.\n\nPremi VERIFICA, poi CTRL+C e CTRL+V per avviare il test didattico.", "2020s MANUAL - PHASE 3\n\nAsk for a loop with 0 to 100 iterations. Click the highlighted line and edit the limit: range(n) runs n iterations, from 0 to n-1.\n\nPress CHECK, then CTRL+C and CTRL+V to start the educational test." },
        { "MANUALE 2020+ - FASE 1\n\nChiedi la somma di due numeri. La risposta simulata contiene un errore: leggi la riga proposta e scegli l'operatore che somma.\n\nUn prompt chiaro non garantisce codice corretto: controlla sempre la risposta. Dopo la correzione premi CTRL+C e CTRL+V per avviare il test didattico.", "2020s MANUAL - PHASE 1\n\nAsk for the sum of two numbers. The simulated response contains an error: read the line and choose the operator that adds.\n\nA clear prompt does not guarantee correct code: always check the response. After correcting it, press CTRL+C and CTRL+V to start the educational test." },
        { "MANUALE 2020+ - FASE 2\n\nChiedi una divisione specificando di gestire la divisione per zero. La risposta simulata contiene un errore: scegli l'eccezione che intercetta proprio questo caso.\n\nDopo la correzione premi CTRL+C e CTRL+V per avviare il test didattico. Anche con una richiesta precisa occorre verificare il codice.", "2020s MANUAL - PHASE 2\n\nAsk for division and specify how to handle division by zero. The simulated response contains an error: choose the exception that catches this case.\n\nAfter correcting it, press CTRL+C and CTRL+V to start the educational test. Even a precise request requires checking the code." },
        { "MANUALE 2020+ - FASE 3\n\nChiedi un ciclo indicando il numero di iterazioni, tra 0 e 100. La risposta simulata contiene un errore: range(n) esegue n iterazioni, da 0 a n-1.\n\nScegli la correzione, poi premi CTRL+C e CTRL+V per avviare il test didattico. Controlla sempre che il risultato rispetti la richiesta.", "2020s MANUAL - PHASE 3\n\nAsk for a loop and specify the number of iterations, between 0 and 100. The simulated response contains an error: range(n) runs n iterations, from 0 to n-1.\n\nChoose the correction, then press CTRL+C and CTRL+V to start the educational test. Always check that the result meets the request." },
        { "OBIETTIVO 2: GLI EDGE CASES\nChiedi una DIVISIONE. Attenzione: se non specifichi di gestire l'ERRORE (zero), l'IA crasherà.", "OBJECTIVE 2: EDGE CASES\nAsk for a DIVISION. If you don't specify how to handle the ZERO error, the program will crash." },
        { "OBIETTIVO 3: L'AMBIGUITÀ\nChiedi un CICLO FOR. Specifica un limite quantitativo (es. 10) o finirai in un loop infinito.", "OBJECTIVE 3: AMBIGUITY\nAsk for a FOR LOOP. Specify a numeric limit (e.g. 10), or the loop may run forever." },
        { "Certamente, ecco il codice Python per eseguire un'addizione di due variabili:", "Sure, here's a complete Python program that adds two values:" },
        { "Hai chiesto una somma, ma il tuo prompt è ambiguo. Quanti numeri devo sommare? Specifica 'due numeri'.", "You asked for a sum, but the prompt is ambiguous. How many numbers should I add? Specify 'two numbers'." },
        { "Non posso aiutarti su questo ora. Il tuo obiettivo attuale è generare una funzione di **somma**.", "I can't help with that yet. Your current objective is to generate an addition program." },
        { "Ottima richiesta. Ho generato il codice includendo il blocco Try/Except per gestire la divisione per zero in sicurezza.", "Good request. The generated program includes a try/except block to safely handle division by zero." },
        { "Ecco una funzione base per la divisione:", "Here is a basic division program:" },
        { "Ecco un esempio Python che somma due valori:", "Here is a Python example that adds two values:" },
        { "La richiesta non è chiara. Quanti valori devo sommare? Specifica due valori.", "Your request is unclear. How many values should I add? Please specify two." },
        { "Va bene. Questo programma gestisce la divisione per zero in modo sicuro.", "Good prompt. This program handles division by zero safely." },
        { "Fatto. Ho creato un ciclo con un limite chiaro, così non verrà eseguito all'infinito.", "Done. I created a loop with a clear limit so it will not run indefinitely." },
        { "Non è stato indicato alcun limite numerico. Mostrerò il codice, ma non verrà eseguito perché il ciclo non ha un limite.", "No numeric limit was provided. I will show the code, but it will not run because the loop has no bound." },
        { "Chiedimi chiaramente di creare un ciclo.", "Please ask me clearly to create a loop." },
        { "Restiamo concentrati. Per favore, chiedimi di eseguire una **divisione**.", "Let's stay focused. Ask me to perform a division." },
        { "Perfetto. Ho creato un ciclo con un limite quantitativo preciso, in modo da evitare sovraccarichi.", "Done. I created a loop with a precise numeric limit to avoid runaway execution." },
        { "Non hai specificato un limite numerico. Mostro il codice generato, ma l'interprete bloccherà il ciclo infinito senza eseguirlo.", "You didn't specify a numeric limit. I'll show the generated code, but the interpreter will block the infinite loop before running it." },
        { "Ho bisogno che tu specifichi chiaramente la generazione di un **ciclo** o un loop.", "Please clearly ask me to generate a loop." },
        { "> ERRORE: assegna i pulsanti Copia e Incolla nel manager Livello 4.", "> ERROR: assign the Copy and Paste buttons in the Level 4 manager." },
        { "> CODICE AGGIUNTO ALLA CRONOLOGIA.\n> PREMI COPIA, POI INCOLLA PER ESEGUIRLO.", "> CODE ADDED TO THE CHAT HISTORY.\n> PRESS COPY, THEN PASTE TO RUN IT." },
        { "> CODICE COPIATO DALLA CRONOLOGIA.\n> PREMI INCOLLA PER TRASFERIRLO E AVVIARE IL TEST.", "> CODE COPIED FROM CHAT HISTORY.\n> PRESS PASTE TO TRANSFER IT AND START THE TEST." },
        { "> INCOLLO DEL CODICE NEL PANNELLO COMPILAZIONE...", "> PASTING CODE INTO THE BUILD PANEL..." },
        { "> CODICE INCOLLATO.\n> CONTROLLO IN CORSO...", "> CODE PASTED.\n> CHECKING..." },
        { "> INCOLLA NEL CAMPO CODICE:", "> PASTING INTO CODE FIELD:" },
        { "> PREMI COPIA E POI INCOLLA PER AVVIARE IL TEST.", "> PRESS COPY, THEN PASTE TO START THE TEST." },
        { "> PANNELLO COMPILAZIONE\n> Validazione Python didattica in corso...", "> BUILD PANEL\n> Validating the educational Python program..." },
        { "> python programma.py\n> OUTPUT:", "> python program.py\n> OUTPUT:" },
        { "> python programma.py\n> OUTPUT (SCORRI):", "> python program.py\n> OUTPUT (SCROLL):" },
        { "\n> OBIETTIVO NON SUPERATO: specifica tutti i vincoli richiesti.", "\n> OBJECTIVE NOT MET: specify all required constraints." },
        { "\n> ESECUZIONE COMPLETATA CON SUCCESSO.", "\n> EXECUTION COMPLETED SUCCESSFULLY." },
        { "> COMPILAZIONE/ESECUZIONE: ERRORE\n>", "> BUILD/RUN ERROR\n>" },
        { "Simulazione completata. La programmazione è passata dalla scrittura del codice al Prompt Engineering.\nPremi SUBMIT per terminare.", "Simulation complete. Programming has moved from writing code to prompt engineering.\nPress SUBMIT to finish." },
        { "> ACCESSO NEGATO. Completa tutti i prompt prima di procedere.", "> ACCESS DENIED. Complete all prompts before continuing." },
        { "> <color=#FF3333>ACCESSO NEGATO. Completa tutti i prompt prima di procedere.</color>", "> <color=#FF3333>ACCESS DENIED. Complete all prompts before continuing.</color>" },
        { "> SALVATAGGIO PROGRESSI...\n> USCITA DALLA SIMULAZIONE IN CORSO.", "> SAVING PROGRESS...\n> EXITING THE SIMULATION." },
        { "MANUALE 2020+ - FASE 1 (La fine della sintassi)\n\nGUIDA:\nUsa il linguaggio naturale per chiedere la risoluzione del problema. Non preoccuparti del codice.\n\nANALISI COGNITIVA:\nIn questa era, i Large Language Models (LLM) come ChatGPT o Gemini hanno azzerato il 'Carico Cognitivo Estraneo' (ricordarsi punti e virgola o parole chiave di sistema). L'attenzione si sposta interamente sul problema logico.", "2020s MANUAL - PHASE 1 (The End of Syntax)\n\nGUIDE:\nUse natural language to ask for a solution. Don't worry about the code.\n\nCOGNITIVE ANALYSIS:\nIn this era, large language models (LLMs) such as ChatGPT and Gemini reduce the extraneous cognitive load of remembering semicolons and keywords. Attention shifts to the logic of the problem." },
        { "MANUALE 2020+ - FASE 2 (L'invisibilità dell'Edge Case)\n\nGUIDA:\nChiedi all'IA di dividere, ma ricordale espressamente cosa fare in caso di errore.\n\nANALISI COGNITIVA:\nL'IA è condiscendente. Se le chiedi una funzione base, te la dà, omettendo la sicurezza del codice. Il 'Carico Cognitivo Intrinseco' (la difficoltà reale del problema) ora consiste nel prevedere gli errori e comunicarli alla macchina in anticipo.", "2020s MANUAL - PHASE 2 (The Invisible Edge Case)\n\nGUIDE:\nAsk the AI to divide, and explicitly tell it what to do if an error occurs.\n\nCOGNITIVE ANALYSIS:\nA basic request may produce basic code that omits safeguards. The intrinsic cognitive load—the actual difficulty of the problem—now includes anticipating errors and communicating them to the machine in advance." },
        { "MANUALE 2020+ - FASE 3 (Il Prompt Engineering)\n\nGUIDA:\nDefinisci vincoli esatti per il ciclo iterativo, inserendo numeri o limiti.\n\nANALISI COGNITIVA:\nIl linguaggio naturale è ambiguo, mentre il codice era deterministico. La sfida suprema del programmatore moderno (Prompt Engineer) è usare l'italiano o l'inglese con la stessa precisione chirurgica che si usava per il C++ o il Java, per non far deragliare l'AI.", "2020s MANUAL - PHASE 3 (Prompt Engineering)\n\nGUIDE:\nSet exact constraints for the loop, including numbers or limits.\n\nCOGNITIVE ANALYSIS:\nNatural language is ambiguous, while code is deterministic. The modern programmer's challenge is to use natural language with the precision once required for C++ or Java, so the AI stays on track." },

        { "GOTO eliminato", "GOTO removed" },
        { "Codice strutturato", "Structured code" },
        { "Ciclo FOR", "FOR loop" },
        { "Pipeline compilata", "Pipeline compiled" },
        { "Bivio multi-piattaforma", "Cross-platform branch" },
        { "Loop nello scope", "Loop in scope" },
        { "Somma richiesta", "Addition requested" },
        { "Errore gestito", "Error handled" },
        { "Loop specificato", "Loop specified" },
        { "Il fulmine ha paura", "The lightning is afraid" },
        { "GOTO supersonico", "Supersonic GOTO" },
        { "Compilatore indemoniato", "Demon compiler" },
        { "Prompt telepatico", "Telepathic prompt" },
        { "Panico da interruttore", "Switch panic" },
        { "GOTO? Mai visto", "GOTO? Never heard of it" },
        { "Loop mentale", "Mind loop" },
        { "Zero assoluto", "Absolute zero" },
        { "Errore 404: pazienza non trovata", "Error 404: patience not found" },
        { "Bug magnete", "Bug magnet" },
        { "Manuale? Mai aperto", "Manual? Never opened" },
        { "Compilatore zen", "Zen compiler" },
        { "Occhio critico", "Critical eye" },
        { "Nel livello 4, correggi un codice e supera la verifica al primo tentativo.", "In level 4, correct a program and pass the check on your first attempt." },
        { "Attiva correttamente status, power, input, processo e output.", "Correctly activate status, power, input, process, and output." },
        { "Imposta le leve nell'ordine corretto per eseguire il salto condizionato.", "Set the levers in the correct order to execute the conditional jump." },
        { "Completa tutte le fasi hardware del livello 1.", "Complete all hardware phases in Level 1." },
        { "Riscrivi il programma senza usare istruzioni GOTO.", "Rewrite the program without using GOTO instructions." },
        { "Completa il programma con una struttura chiara e leggibile.", "Complete the program with a clear, readable structure." },
        { "Usa un ciclo FOR funzionante per risolvere la fase.", "Use a working FOR loop to complete the phase." },
        { "Completa la fase della pipeline senza lasciare istruzioni incomplete.", "Complete the pipeline phase without leaving incomplete instructions." },
        { "Scegli il percorso compatibile con la piattaforma richiesta.", "Choose the path compatible with the required platform." },
        { "Risolvi il loop mantenendo tutte le istruzioni nel loro scope.", "Solve the loop while keeping all instructions within their scope." },
        { "Inserisci il valore richiesto e completa la fase di somma.", "Enter the required value and complete the addition phase." },
        { "Gestisci correttamente l'errore di divisione per zero.", "Handle the division-by-zero error correctly." },
        { "Specifica e completa il loop richiesto dal prompt.", "Specify and complete the loop requested by the prompt." },
        { "Completa il livello senza usare il manuale: il GOTO non sapra' mai che esisti.", "Complete the level without using the manual: GOTO will never know you were here." },
        { "Completa il livello dopo aver commesso almeno un errore con le leve.", "Complete the level after making at least one lever error." },
        { "Completa il livello dopo aver commesso almeno 3 errori: il loop e' nella tua testa.", "Complete the level after making at least three errors: the loop is in your head." },
        { "Completa il livello dopo aver provocato almeno un errore di divisione per zero.", "Complete the level after triggering at least one division-by-zero error." },
        { "Commetti il tuo primo errore: anche il computer ha bisogno di presentazioni.", "Make your first mistake: even the computer needs an introduction." },
        { "Accumula 5 errori tipici tra leve, codice e prompt. Il bug ormai ti riconosce.", "Accumulate five typical errors across levers, code, and prompts. The bug knows you by now." },
        { "Completa tutti i livelli senza aprire neanche una volta il manuale Help.", "Complete every level without opening the Help manual." },
        { "Completa tutti i livelli senza commettere errori. La calma e' una feature.", "Complete every level without making a mistake. Calm is a feature." },
        { "ottenuti", "unlocked" },
        { "mancante", "locked" },
        { "ACHIEVEMENT SBLOCCATO", "ACHIEVEMENT UNLOCKED" },
        { "Achievement speciali", "Special achievements" },
        { "Speciali e un po' assurdi", "Special and slightly ridiculous" },
        { "COME OTTENERLI", "HOW TO UNLOCK THEM" },
        { "La tua prossima sfida ti aspetta: torna al menù e scopri come sbloccare nuovi achievement!", "Your next challenge awaits: return to the menu to discover how to unlock more achievements!" },
        { "Completa il livello in massimo 90 secondi.", "Complete the level in 90 seconds or less." },
        { "Completa il livello: questo achievement e' sempre ottenibile.", "Complete the level: this achievement is always available." },
        { "REPORT TEMPORALE DI MISSIONE:", "MISSION TIME REPORT:" },
        { "Tempo totale:", "Total time:" },
        { "Anomalie/Errori generati:", "Anomalies/Errors generated:" },
        { "Consultazioni Manuale (Help):", "Manual consultations (Help):" },
        { "Livello ", "Level " },
        { "MISSIONE COMPLETATA", "MISSION COMPLETE" },
        { "Riferimento visivo:", "Visual reference:" },
        { "Interfaccia Windows 95 (1995)", "Windows 95 interface (1995)" },
        { "Clicca per continuare", "Click to continue" },
        { "NESSUNA SCHEDA", "NO CARD" },
        { "Scheda 1", "Card 1" },
        { "Scheda 2", "Card 2" },
        { "Scheda 3", "Card 3" },
        { "selezionata. Premi INSERIRE per caricarla.", "selected. Press INSERT to load it." },
        { "inserita. La macchina può leggere i dati.", "inserted. The machine can read its data." },
        { "inserita, ma non è quella richiesta in questa fase.", "inserted, but it is not the card required for this phase." },
        { "Prima seleziona una scheda toccando la sua immagine.", "Select a card first by clicking its image." },
        { "RIMUOVI SCHEDA", "REMOVE CARD" },
        { "Nessuna scheda", "No card" },
        { "ERRORE LETTORE SCHEDE:", "CARD READER ERROR:" },
        { "Rimuovila e inserisci ", "Remove it and insert " },
        { "non è valida per questa fase.", "is not valid for this phase." },
        { "scegli ", "select " },
        { "Totale parziale:", "Running total:" },
        { "Totale parziale: ", "Running total: " },
        { "Ripeti INPUT A, INPUT B, PROCESS e OUTPUT.", "Repeat INPUT A, INPUT B, PROCESS, and OUTPUT." },
        { "In attesa della scheda dati completa:", "Waiting for a complete data card:" },
        { "sono necessari A e B.", "both A and B are required." },
        { "> COMANDO ACCETTATO.\n> INIZIALIZZAZIONE SALTO TEMPORALE IN CORSO...", "> COMMAND ACCEPTED.\n> INITIALIZING TIME JUMP..." },
        { "> ERRORE DI SINTASSI [Javac].\n> Trovati ", "> JAVAC SYNTAX ERROR.\n> Found " },
        { " blocchi non definiti.", " undefined blocks." },
        { "> EXCEPTION.\n> Nessun dato caricato (Richiesto: INPUT).", "> EXCEPTION.\n> No data loaded (INPUT required)." },
        { "> ERRORE DI SINTASSI.\n> Hai lasciato ", "> SYNTAX ERROR.\n> You left " },
        { " slot vuoti.", " empty slots." },
        { "ENTER", "ENTER" },
        { "ERRORI GENERATI:", "ERRORS GENERATED:" },
        { "INSERIRE", "INSERT" },
        { "SCHEDA", "CARD" },
        { "STATUS", "STATUS" },
        { "POWER", "POWER" },
        { "PROCESS", "PROCESS" },
        { "OUTPUT", "OUTPUT" },
        { "RISERVATO", "RESERVED" },
        { "NON USATO", "UNUSED" },
        { "SCHEDE USCITA", "OUTPUT CARDS" },
        { "BIVIO Y", "Y BRANCH" },
        { "Bivio Y", "Y branch" },
        { "Input A", "Input A" },
        { "Input B", "Input B" },
        { "Increment", "Increment" },
        { "Loop", "Loop" },
        { "Add", "Add" },
        { "Output", "Output" },
        { "Invio", "Enter" },
        { "OBIETTIVO", "OBJECTIVE" },
        { "FASE", "PHASE" },
        { "LIVELLO", "LEVEL" },
        { "ERRORE", "ERROR" },
        { "SUCCESSO", "SUCCESS" },
        { "SUCCESS!", "SUCCESS!" },
        { "ATTENZIONE", "WARNING" },
        { "AZIONE", "ACTION" },
        { "Clicca", "Click" },
        { "Premi", "Press" },
        { "premi", "press" },
        { "Inserisci", "Insert" },
        { "Accendi", "Turn on" },
        { "Carica", "Load" },
        { "Totali parziali", "Running totals" },
        { "Risultato finale", "Final result" },
        { "Scheda dati letta", "Data card read" },
        { "Configurazione rappresentata dai comandi", "Configuration represented by controls" },
        { "Comando rappresentato", "Command represented" },
        { "Nota: i collegamenti fisici non sono simulati.", "Note: physical wiring is not simulated." },
        { "Output: risultato su scheda perforata", "Output: result on punched card" },
        { "Il computer non riconosce i dati.", "The computer cannot recognize the data." },
        { "Il computer non può elaborare i dati senza una scheda.", "The computer cannot process data without a card." },
        { "La macchina può leggere i dati.", "The machine can read the data." },
        { "Macchina spenta.", "Machine is off." },
        { "In attesa della scheda dati completa: sono necessari A e B.", "Waiting for a complete data card: both A and B are required." },
        { "Dati incompleti. Servono entrambi gli operandi, A=12 e B=5.", "Incomplete data. Both operands are required: A=12 and B=5." },
        { "Circuiti non alimentati. Accendi il POWER.", "Circuits are not powered. Turn on POWER." },
        { "[DATI LETTI]", "[DATA READ]" },
        { "[DISPLAY: ONLINE]", "[DISPLAY: ONLINE]" },
        { "Programma in memoria eseguito", "Stored program executed" },
        { "Fase 1 completata!\nLa scheda perforata contiene il risultato.\nPasso alla fase 2...", "Phase 1 complete!\nThe punched card holds the result.\nMoving to phase 2..." },
        { "Fase 2 completata!\nIl programma ha eseguito LOAD A, ADD B, STORE R, STOP.\nPasso alla fase 3...", "Phase 2 complete!\nThe program ran LOAD A, ADD B, STORE R, STOP.\nMoving to phase 3..." },
        { "Ripetizione 1 di 3 completata.", "Repetition 1 of 3 complete." },
        { "Ripetizione 2 di 3 completata.", "Repetition 2 of 3 complete." },
        { "Ripeti la sequenza: INPUT A e B, PROCESS, OUTPUT.", "Repeat the sequence: INPUT A and B, PROCESS, OUTPUT." },
        { "Livello completato!\nHai ripetuto la sequenza 3 volte.\nPremi SUBMIT per continuare.", "Level complete!\nYou repeated the sequence 3 times.\nPress SUBMIT to continue." },
        { "Errore: OUTPUT usato troppo presto.\nPrima la macchina deve calcolare: aziona PROCESS, poi OUTPUT.", "Error: OUTPUT used too early.\nThe machine must calculate first: activate PROCESS, then OUTPUT." },
        { "Errore: mancano dei dati.\nPer calcolare servono sia INPUT A sia INPUT B.", "Error: data is missing.\nCalculating needs both INPUT A and INPUT B." },
        { "Errore: macchina spenta.\nAccendi POWER prima di caricare i dati.", "Error: the machine is off.\nTurn on POWER before loading the data." },
        { "Errore: in questa fase non serve OUTPUT.\nIl programma è già in memoria: carica INPUT A e B e aziona PROCESS.", "Error: OUTPUT is not needed in this phase.\nThe program is already in memory: load INPUT A and B, then activate PROCESS." },
        { "Errore: mancano dei dati.\nCarica INPUT A e INPUT B prima di PROCESS.", "Error: data is missing.\nLoad INPUT A and INPUT B before PROCESS." },
        { "Errore: scheda sbagliata.\nNessuna scheda nel lettore. Premi SCHEDA e inserisci quella richiesta.", "Error: wrong card.\nNo card in the reader. Press CARD and insert the required one." },
        { "Errore: scheda sbagliata.\nQuesta scheda non va bene per la fase. Premi SCHEDA e inserisci quella richiesta.", "Error: wrong card.\nThis card does not fit this phase. Press CARD and insert the required one." },
        { "Errore: EXECUTE non fa parte di questa fase.", "Error: EXECUTE is not part of this phase." },
        { "Fase 1: somma A=12 e B=5", "Phase 1: add A=12 and B=5" },
        { "Fase 2: esegui il programma in memoria", "Phase 2: run the stored program" },
        { "Fase 3: ripetizione 1 di 3", "Phase 3: repetition 1 of 3" },
        { "Fase 3: ripetizione 2 di 3", "Phase 3: repetition 2 of 3" },
        { "Fase 3: ripetizione 3 di 3", "Phase 3: repetition 3 of 3" },
        { "1. Scheda 1 nel lettore", "1. Card 1 in the reader" },
        { "1. Scheda 2 nel lettore", "1. Card 2 in the reader" },
        { "1. Scheda 3 nel lettore", "1. Card 3 in the reader" },
        { "2. POWER acceso", "2. POWER on" },
        { "3. INPUT A e B caricati", "3. INPUT A and B loaded" },
        { "3. INPUT A e B in memoria", "3. INPUT A and B in memory" },
        { "4. PROCESS: la macchina calcola", "4. PROCESS: the machine calculates" },
        { "4. PROCESS: esegue il programma", "4. PROCESS: runs the program" },
        { "5. OUTPUT: scheda perforata", "5. OUTPUT: punched card" },
        { "Ora: premi SCHEDA e inserisci Scheda 1.", "Next: press CARD and insert Card 1." },
        { "Ora: premi SCHEDA e inserisci Scheda 2.", "Next: press CARD and insert Card 2." },
        { "Ora: premi SCHEDA e inserisci Scheda 3.", "Next: press CARD and insert Card 3." },
        { "Ora: aziona POWER.", "Next: activate POWER." },
        { "Ora: aziona INPUT A e INPUT B.", "Next: activate INPUT A and INPUT B." },
        { "Ora: aziona PROCESS.", "Next: activate PROCESS." },
        { "Ora: aziona PROCESS (esegue LOAD A, ADD B, STORE R, STOP).", "Next: activate PROCESS (runs LOAD A, ADD B, STORE R, STOP)." },
        { "Ora: aziona OUTPUT, il risultato esce sulla scheda.", "Next: activate OUTPUT, the result comes out on the card." },
        { "LIVELLO COMPLETATO!\nPremi SUBMIT per continuare.", "LEVEL COMPLETE!\nPress SUBMIT to continue." },
        { "Scheda risultato prodotta!\nPasso alla fase successiva...", "Result card produced!\nMoving to the next phase..." },

        { "[ENIAC — RICOSTRUZIONE DIDATTICA]", "[ENIAC — EDUCATIONAL RECONSTRUCTION]" },
        { "[PROGRAMMA IN MEMORIA — MODELLO DIDATTICO]", "[STORED PROGRAM — EDUCATIONAL MODEL]" },
        { "[FASE 2: PROGRAMMA MEMORIZZATO]", "[PHASE 2: STORED PROGRAM]" },
        { "[FASE 3: RIPETIZIONE MANUALE]", "[PHASE 3: MANUAL REPETITION]" },
        { "[ESERCIZIO SULLA RIPETIZIONE — MODELLO DIDATTICO]", "[MANUAL REPETITION EXERCISE — EDUCATIONAL MODEL]" },
        { "[CONFIGURAZIONE INCOMPLETA]", "[INCOMPLETE CONFIGURATION]" },
        { "[RIPETIZIONE MANUALE: ITERAZIONE", "[MANUAL REPETITION: ITERATION" },
        { "[ESERCIZIO DI RIPETIZIONE COMPLETATO]", "[REPETITION EXERCISE COMPLETE]" },
        { "[LETTORE SCHEDE: VUOTO]", "[CARD READER: EMPTY]" },
        { "[SCHEDA NON RICONOSCIUTA]", "[UNRECOGNIZED CARD]" },
        { "[RESETTING CIRCUITI]", "[RESETTING CIRCUITS]" },
        { "[DATI LETTI]\nA=12, B=5\n\n> AZIONE: Aziona PROCESS per elaborare i dati.", "[DATA READ]\nA=12, B=5\n\n> ACTION: Activate PROCESS to calculate the result." },
        { "[DISPLAY: ONLINE]\nATTENZIONE: Macchina spenta.\n\n> AZIONE: Alimenta il calcolatore azionando POWER.", "[DISPLAY: ONLINE]\nWARNING: Machine is off.\n\n> ACTION: Power on the computer by activating POWER." },
        { "[DISPLAY: ONLINE]\nAttiva il POWER per accedere alla memoria digitale semplificata.", "[DISPLAY: ONLINE]\nTurn on POWER to access the simplified digital memory." },
        { "[ESERCIZIO SULLA RIPETIZIONE — MODELLO DIDATTICO]\nAttiva POWER, poi inserisci i dati e ripeti manualmente i comandi.", "[MANUAL REPETITION EXERCISE — EDUCATIONAL MODEL]\nTurn on POWER, then enter the data and repeat the commands manually." },
        { "[TIME JUMP SEQUENCE INITIATED]\nTRASFERIMENTO DATI NELLA MEMORIA MAGNETICA...", "[TIME JUMP SEQUENCE INITIATED]\nTRANSFERRING DATA TO MAGNETIC MEMORY..." },
        { "[ENIAC — RICOSTRUZIONE DIDATTICA]\nScheda dati letta: A=12, B=5\nConfigurazione rappresentata dai comandi: ADD\nOutput: il risultato esce sulla scheda perforata\nNota: i collegamenti fisici non sono simulati.\n\nSUCCESS! PASSAGGIO ALLA FASE DI PROGRAMMA MEMORIZZATO...", "[ENIAC — EDUCATIONAL RECONSTRUCTION]\nData card read: A=12, B=5\nConfiguration represented by the controls: ADD\nOutput: the result comes out on the punched card\nNote: physical wiring is not simulated.\n\nSUCCESS! MOVING TO THE STORED-PROGRAM PHASE..." },
        { "[ENIAC — RICOSTRUZIONE DIDATTICA]\nScheda dati letta: A=12, B=5\nComando rappresentato: ADD\nNota: i collegamenti fisici non sono simulati.\n\n> AZIONE: Aziona OUTPUT per produrre una scheda perforata con il risultato.", "[ENIAC — EDUCATIONAL RECONSTRUCTION]\nData card read: A=12, B=5\nRepresented instruction: ADD\nNote: physical wiring is not simulated.\n\n> ACTION: Activate OUTPUT to print a punched card with the result." },
        { "[PROGRAMMA IN MEMORIA — MODELLO DIDATTICO]\n0: LOAD A\n1: ADD B\n2: STORE R\n3: STOP\nLa scheda selezionata è un ausilio del gioco;\nle istruzioni sono mostrate in forma mnemonica.\n\nSUCCESS! PASSAGGIO ALL'ESERCIZIO SULLA RIPETIZIONE...", "[STORED PROGRAM — EDUCATIONAL MODEL]\n0: LOAD A\n1: ADD B\n2: STORE R\n3: STOP\nThe selected card is a game aid;\ninstructions are shown as mnemonics.\n\nSUCCESS! MOVING TO THE REPETITION EXERCISE..." },
        { "[CONFIGURAZIONE INCOMPLETA]\nIn attesa della scheda dati completa: sono necessari A e B.", "[INCOMPLETE CONFIGURATION]\nWaiting for the complete data card: both A and B are required." },
        { "Scheda dati dell'esercizio riconosciuta. POWER attivo.", "Exercise data card recognized. POWER is on." },
        { "POWER: ATTIVO", "POWER: ON" },
        { "Inserisci la scheda perforata corretta per questa fase.", "Insert the correct punched card for this phase." },
        { "> AZIONE: Premi SCHEDA, scegli ", "> ACTION: Press CARD, select " },
        { " e premi INSERIRE.", " and press INSERT." },
        { " non è valida per questa fase.", " is not valid for this phase." },
        { "> AZIONE: Rimuovila e inserisci ", "> ACTION: Remove it and insert " },
        { "ERRORE DI SISTEMA:\nCircuiti non alimentati. Accendi il POWER.", "SYSTEM ERROR:\nCircuits have no power. Turn on POWER." },
        { "[CHRONOS]: La scheda dati non puo' essere stampata prima dell'elaborazione. Aziona PROCESS.", "[CHRONOS]: The data card cannot be printed before processing. Activate PROCESS." },
        { "[CHRONOS]: Dati incompleti. Servono entrambi gli operandi, A=12 e B=5.", "[CHRONOS]: Incomplete data. Both operands are required: A=12 and B=5." },
        { "ERRORE:\nEXECUTE non appartiene a questa configurazione cablata.", "ERROR:\nEXECUTE is not part of this wired configuration." },
        { "ERRORE:\nEXECUTE non appartiene a questa fase.", "ERROR:\nEXECUTE is not part of this phase." },
        { "ERRORE:\nQui il programma è già in memoria: il risultato si ottiene con PROCESS. Non usare OUTPUT.", "ERROR:\nHere the program is already in memory: PROCESS produces the result. Do not use OUTPUT." },
        { "ERRORE:\nLe celle di memoria devono contenere prima le parole del programma.", "ERROR:\nThe memory cells must first contain the program values." },
        { "ERRORE:\nManca l'energia principale (POWER).", "ERROR:\nThe main power supply (POWER) is off." },
        { "ERRORE:\nIl ciclo si completa manualmente. EXECUTE non avvia un'animazione automatica.", "ERROR:\nComplete the loop manually. EXECUTE does not start an automatic animation." },
        { "ERRORE: Dati di input mancanti.", "ERROR: Input data is missing." },
        { "ERRORE: Sistema non alimentato.", "ERROR: System has no power." },
        { "20 REM CONTROLLO SEGNO", "20 REM SIGN CHECK" },
        { "[FASE 3: RIPETIZIONE MANUALE]\nAttiva INPUT A e INPUT B, poi PROCESS e OUTPUT.", "[PHASE 3: MANUAL REPETITION]\nActivate INPUT A and INPUT B, then PROCESS and OUTPUT." },
        { "[ESERCIZIO SULLA RIPETIZIONE — MODELLO DIDATTICO]\nRipeti 3 volte:\naccumulatore = accumulatore + 5\nstampa il totale parziale\n\nIterazioni manuali nel gioco:\n5 -> 10 -> 15\n\n> AZIONE: Aziona OUTPUT per completare questa iterazione.", "[MANUAL REPETITION EXERCISE — EDUCATIONAL MODEL]\nRepeat three times:\naccumulator = accumulator + 5\nprint the running total\n\nManual iterations in the game:\n5 -> 10 -> 15\n\n> ACTION: Activate OUTPUT to complete this iteration." },
        { "[ESERCIZIO DI RIPETIZIONE COMPLETATO]\nOutput: emesso dopo la terza iterazione manuale\n\n>>> LIVELLO COMPLETATO.\n<color=#00FF66>PREMI SUBMIT PER CONTINUARE.</color>", "[REPETITION EXERCISE COMPLETE]\nOutput: produced after the third manual iteration\n\n>>> LEVEL COMPLETE.\n<color=#00FF66>PRESS SUBMIT TO CONTINUE.</color>" },
        { "La scheda selezionata è un ausilio del gioco, non il supporto storico usato dal Baby;", "The selected card is a game aid, not the historical medium used by the Baby;" },
        { "Le istruzioni di salto permettevano ai programmi memorizzati di ripetere sequenze.", "Jump instructions allowed stored programs to repeat sequences." },
        { "In questo gioco la ripetizione è attivata manualmente:", "In this game, repetition is triggered manually:" },
        { "la scheda è un supporto didattico, non un nastro perforato storico né un programma eseguito automaticamente.", "the card is an educational aid, not a historical punched tape or an automatically executed program." },
        { "La scheda è un ausilio didattico.", "The card is an educational aid." },
        { ">>> LIVELLO COMPLETATO.", ">>> LEVEL COMPLETE." },
        { "Seleziona una scheda prima di inserirla.", "Select a card before inserting it." },
        { "è stata inserita. La macchina può leggere i dati.", "was inserted. The machine can read its data." },
        { "è stata inserita, ma non è quella richiesta in questa fase.", "was inserted, but it is not the card required for this phase." },
        { "Scheda ", "Card " },
        { ": tocca l'immagine per selezionarla.", ": click its image to select it." },
        { "Inserisci la scheda dati ", "Insert the data card " },
        { "Inserisci la scheda-guida ", "Insert the guide card " },
        { "Incastra i blocchi", "Arrange the blocks" },
        { "Controlla il codice Java autogenerato e premi INVIO per il test OS.", "Check the generated Java code and press ENTER for the OS test." },
        { "Scegli il blocco a Y per indicare visivamente la ramificazione del programma.", "Choose the Y-shaped block to show the program branching." },
        { "Utilizza il blocco LOOP per racchiudere le operazioni iterative al suo interno.", "Use the LOOP block to enclose the iterative operations." },
        { "Output pronto; avvio della dimostrazione JVM (simulata) tra pochi secondi.", "Output ready; starting the simulated JVM demonstration in a few seconds." },
        { "Le finestre dei sistemi operativi sono una rappresentazione didattica.", "The operating system windows are an educational visualization." },
        { "Il risultato è 17, stampato su una scheda perforata.", "The result is 17, printed on a punched card." },
        { "Il lettore e la scheda scelta sono ausili didattici.", "The reader and selected card are educational aids." },
        { "Il Manchester Baby dimostrò il programma conservato in memoria insieme ai dati.", "The Manchester Baby demonstrated a program stored in memory alongside data." },
        { "La scheda è un supporto didattico, non un nastro perforato storico né un programma eseguito automaticamente.", "The card is an educational aid, not a historical punched tape or an automatically executed program." },
        { "La scheda selezionata è un ausilio del gioco, non il supporto storico usato dal Baby; le istruzioni sono mnemoniche semplificate.", "The selected card is a game aid, not the historical medium used by the Baby; the instructions are simplified mnemonics." },

        { "FASE 1: I NUMERI DI RIGA E IL GOTO\nNegli anni '60 l'esecuzione seguiva i numeri di riga. Clicca il GOTO ridondante alla fine per pulire il codice.", "PHASE 1: LINE NUMBERS AND GOTO\nIn the 1960s, execution followed line numbers. Click the redundant GOTO at the end to clean up the code." },
        { "FASE 2: SEGUI I SALTI\nClicca il codice per seguire il percorso del GOTO, poi osserva la stessa scelta con IF/ELSE.", "PHASE 2: FOLLOW THE JUMPS\nClick the code to follow the GOTO path, then see the same decision using IF/ELSE." },
        { "FASE 2: SPAGHETTI CODE\nI salti intrecciano il percorso. Clicca il codice per seguirli e confrontarli con IF/ELSE.", "PHASE 2: SPAGHETTI CODE\nJumps tangle the path. Click the code to follow them and compare them with IF/ELSE." },
        { "FASE 1: IL GOTO SUPERFLUO\nGOTO 60 salta alla riga subito successiva: il programma ci arriverebbe comunque. Cliccalo per rimuoverlo.", "PHASE 1: THE UNNECESSARY GOTO\nGOTO 60 jumps to the very next line: the program would reach it anyway. Click it to remove it." },
        { "PRIMA E DOPO\nPrima: 40 → 50 → 60, con GOTO 60.\nOra: 40 → 60 direttamente.\nEntrambi stampano 17: il salto non serviva.", "BEFORE AND AFTER\nBefore: 40 → 50 → 60, with GOTO 60.\nNow: directly from 40 → 60.\nBoth print 17: the jump was unnecessary." },
        { "PRIMA E DOPO\nPrima: salti tra righe da seguire.\nOra: IF/ELSE mostra insieme i casi. Il risultato non cambia: e' piu' facile leggere, modificare e correggere.", "BEFORE AND AFTER\nBefore: jumps between lines to follow.\nNow: IF/ELSE shows both cases together. The result is unchanged: it is easier to read, change and fix." },
        { "PRIMA E DOPO\nPrima: il GOTO riportava alla condizione.\nOra: FOR/NEXT riunisce contatore e ripetizione. Stessi valori, codice piu' facile da seguire.", "BEFORE AND AFTER\nBefore: GOTO jumped back to the condition.\nNow: FOR/NEXT brings the counter and repetition together. Same values, code that is easier to follow." },
        { "MANUALE - FASE 2: SPAGHETTI CODE\n\nPERCHE' QUESTO NOME?\nQuando molti salti portano avanti e indietro, il percorso si intreccia come un piatto di spaghetti. Per capire cosa succede bisogna seguire le destinazioni; cambiare il codice o trovare errori puo' diventare difficile. Non ogni GOTO crea spaghetti code.\n\nPROVA:\nClicca il codice: con RES = -5 il percorso e' 10 → 20 → 60 → 30 → 40 → 90 e stampa NEGATIVO.\n\nDOPO LA MODIFICA:\nIF/ELSE mette i due casi uno accanto all'altro: con lo stesso valore stampa ancora NEGATIVO. Il risultato non cambia, ma il flusso e' piu' facile da leggere e mantenere.\n\nCONTESTO:\nIF/ELSE a blocchi e' presente in BASIC successivi, come QuickBASIC, non nel Dartmouth BASIC originale.", "MANUAL - PHASE 2: SPAGHETTI CODE\n\nWHY THIS NAME?\nWhen many jumps go back and forth, the path becomes tangled like a plate of spaghetti. Understanding it means following each destination; changing the code or finding errors can become difficult. Not every GOTO creates spaghetti code.\n\nTRY IT:\nClick the code: with RES = -5 the path is 10 → 20 → 60 → 30 → 40 → 90 and prints NEGATIVE.\n\nAFTER THE CHANGE:\nIF/ELSE puts both cases together: with the same value it still prints NEGATIVE. The result is unchanged, but the flow is easier to read and maintain.\n\nCONTEXT:\nBlock IF/ELSE appears in later BASIC dialects such as QuickBASIC, not the original Dartmouth BASIC." },
        { "FASE 3: IL CICLO FOR\nClicca il codice e segui i salti ripetuti. Poi confrontali con un ciclo FOR/NEXT.", "PHASE 3: THE FOR LOOP\nClick the code and follow the repeated jumps. Then compare them with a FOR/NEXT loop." },
        { "CLICCA PER SEGUIRE I SALTI", "CLICK TO FOLLOW THE JUMPS" },
        { "> ESECUZIONE: segui la riga evidenziata.", "> EXECUTION: follow the highlighted line." },
        { "> PERCORSO: ", "> PATH: " },
        { "> SUCCESSO: il salto superfluo e' stato rimosso; le altre righe restano numerate.", "> SUCCESS: the unnecessary jump was removed; the other lines remain numbered." },
        { "> CICLO STRUTTURATO: FOR/NEXT riunisce contatore e ripetizione.\n> Il GOTO resta disponibile, ma qui non serve.", "> STRUCTURED LOOP: FOR/NEXT brings the counter and repetition together.\n> GOTO remains available, but is not needed here." },
        { "FASE 2: LO 'SPAGHETTI CODE'\nMolti salti GOTO possono rendere il flusso difficile da seguire e modificare. Clicca il codice per confrontarlo con la versione a blocchi IF/ELSE.", "PHASE 2: SPAGHETTI CODE\nMany GOTO jumps can make the flow hard to follow and change. Click the code to compare it with the block-based IF/ELSE version." },
        { "FASE 3: IL CICLO FOR\nLa ripetizione con salti richiede di gestire a mano il contatore e il ritorno alla condizione. Clicca il blocco finale per confrontarla con FOR/NEXT.", "PHASE 3: THE FOR LOOP\nRepeating with jumps requires handling the counter and returning to the condition manually. Click the final block to compare it with FOR/NEXT." },
        { "MANUALE - FASE 1: BASIC A RIGHE NUMERATE\n\nLINGUAGGIO:\nBASIC significa Beginner's All-purpose Symbolic Instruction Code. Fu creato al Dartmouth College nel 1964 per rendere la programmazione piu' accessibile. Gli esempi richiamano il BASIC classico: numeri di riga, LET per assegnare, PRINT per stampare e GOTO per saltare a una riga.\n\nCOME GIOCARE:\nRimuovi il GOTO 60 finale: in questo programma il salto non serve, perche' l'esecuzione arriva comunque alla riga END. Le altre righe restano numerate.\n\nCONTESTO:\nBASIC ebbe molte versioni e la sintassi cambio' nel tempo; LET, PRINT e GOTO sono comuni nelle prime versioni, ma non ogni dialetto richiede LET o usa le stesse regole.", "MANUAL - PHASE 1: NUMBERED-LINE BASIC\n\nLANGUAGE:\nBASIC stands for Beginner's All-purpose Symbolic Instruction Code. It was created at Dartmouth College in 1964 to make programming more accessible. The examples evoke classic BASIC: line numbers, LET for assignment, PRINT for output, and GOTO to jump to a line.\n\nHOW TO PLAY:\nRemove the final GOTO 60: the jump is unnecessary because execution reaches the END line anyway. The other lines remain numbered.\n\nCONTEXT:\nBASIC had many versions and its syntax changed over time. LET, PRINT, and GOTO are common in early versions, but not every dialect requires LET or follows the same rules." },
        { "MANUALE - FASE 2: IF/ELSE STRUTTURATO\n\nLINGUAGGIO:\nIl codice di partenza usa BASIC classico a righe numerate: IF ... THEN GOTO trasferisce il controllo a un'altra riga. La versione riorganizzata mostra IF/ELSE a blocchi, una forma disponibile in dialetti BASIC successivi come QuickBASIC; non e' la sintassi del Dartmouth BASIC originale.\n\nCOME GIOCARE:\nSostituisci i salti tra righe con due rami espliciti: uno stampa POSITIVO, l'altro NEGATIVO.\n\nCONTESTO:\nLa programmazione strutturata promuove sequenza, selezione e iterazione, rendendo piu' chiaro il flusso. Il GOTO resta una caratteristica del linguaggio: il livello mostra perche' limitarne l'uso puo' facilitare la lettura.", "MANUAL - PHASE 2: STRUCTURED IF/ELSE\n\nLANGUAGE:\nThe original code uses classic numbered-line BASIC: IF ... THEN GOTO transfers control to another line. The reorganized version shows block-based IF/ELSE, a form available in later BASIC dialects such as QuickBASIC; it is not the syntax of original Dartmouth BASIC.\n\nHOW TO PLAY:\nReplace jumps between lines with two explicit branches: one prints POSITIVE, the other NEGATIVE.\n\nCONTEXT:\nStructured programming promotes sequence, selection, and iteration, making the flow clearer. GOTO remains a language feature; the level demonstrates why limiting its use can make code easier to read." },
        { "MANUALE - FASE 3: CICLO FOR/NEXT\n\nLINGUAGGIO:\nFOR ... TO ... NEXT e' un costrutto di ciclo presente in molte versioni BASIC. La forma mostrata segue la sintassi BASIC strutturata; i dettagli, come gli indici iniziali, possono variare tra le versioni.\n\nCOME GIOCARE:\nSostituisci il controllo e il salto all'indietro con FOR I = 0 TO 2 e NEXT I. Il ciclo stampa tre valori: 0, 1 e 2.\n\nCONTESTO:\nFOR/NEXT esprime un'iterazione con contatore, mentre il codice iniziale realizza la ripetizione con IF e GOTO. Sono due modi di descrivere il flusso; il costrutto non rende automaticamente ogni programma piu' veloce.", "MANUAL - PHASE 3: FOR/NEXT LOOP\n\nLANGUAGE:\nFOR ... TO ... NEXT is a loop construct found in many BASIC versions. The example follows structured BASIC syntax; details such as starting indices can vary between versions.\n\nHOW TO PLAY:\nReplace the condition and backward jump with FOR I = 0 TO 2 and NEXT I. The loop prints three values: 0, 1, and 2.\n\nCONTEXT:\nFOR/NEXT expresses a counted iteration, while the original code implements repetition with IF and GOTO. These are two ways to describe program flow; the construct does not automatically make every program faster." },
        { "La Java Virtual Machine (JVM) esegue il bytecode se è disponibile una versione compatibile con il sistema.", "The Java Virtual Machine (JVM) executes bytecode when a compatible version is available for the system." },
        { "Il Prompt Engineering richiede istruzioni precise per ottenere risultati affidabili.", "Prompt engineering requires precise instructions to produce reliable results." },
        { "> ERRORE LOGICO.\n> Il programma deve restituire un OUTPUT.", "> LOGIC ERROR.\n> The program must return an OUTPUT." },
        { "> ERRORE DI FLUSSO.\n> L'ordine corretto è: Input, Input, Calcolo, Stampa.", "> FLOW ERROR.\n> The correct order is: Input, Input, Calculate, Print." },
        { "> ERRORE LOGICO.\n> Per iterare devi inserire il blocco LOOP seguito dall'INCREMENTO.", "> LOGIC ERROR.\n> To iterate, add the LOOP block followed by INCREMENT." },
        { "Limite di esecuzione superato: massimo 100 iterazioni.", "Execution limit exceeded: maximum 100 iterations." },
        { "Esecuzione bloccata: ciclo senza limite rilevato prima dell'avvio.", "Execution blocked: an unbounded loop was detected before startup." },
        { "Errore di sintassi: codice non supportato dall'interprete Python didattico.", "Syntax error: code is not supported by the educational Python interpreter." },
        { "Il codice copiato non è arrivato al pannello Compilazione.", "The copied code did not reach the Build panel." },
        { "Risultato divisione:", "Division result:" },
        { "Elaborazione: ", "Processing: " },
        { "Ciclo terminato correttamente.", "Loop completed successfully." },
        { "SISTEMA:", "SYSTEM:" },
        { "> ERRORE:", "> ERROR:" },
        { "> SUCCESSO:", "> SUCCESS:" },
        { "> AZIONE:", "> ACTION:" },
        { "Codice aggiunto", "Code added" },
        { "codice non supportato", "unsupported code" },
        { "Tutti i livelli", "All levels" },
        { "Font dislessia", "Dyslexia font" },
        { "Nuova richiesta", "New request" },
        { "> ERRORE DI SINTASSI.\n> Mancano dei blocchi nel costrutto iterativo.", "> SYNTAX ERROR.\n> Some blocks are missing from the loop construct." },
        { "> NULL POINTER EXCEPTION.\n> Calcola i dati (ADD), verificali (BIVIO Y), poi invia l'OUTPUT.", "> NULL POINTER EXCEPTION.\n> Calculate the data (ADD), check it (Y BRANCH), then send the OUTPUT." },
        { "> [CHRONOS]: Suggerimento didattico: dichiara le variabili prima del ciclo se servono anche dopo. È una regola di ambito del codice Java dell'esercizio, non un requisito della JVM del 1995.", "> [CHRONOS]: Teaching hint: declare variables before the loop if you need them afterward. This is a scope rule in the Java exercise, not a requirement of the 1995 JVM." },
        { "> CODICE AGGIUNTO ALLA CRONOLOGIA.", "> CODE ADDED TO CHAT HISTORY." },
        { "> ESECUZIONE COMPLETATA.", "> EXECUTION COMPLETE." },
        { "Il codice generato", "The generated code" },
        { "Il codice copiato", "The copied code" },
        { "Il codice non è valido", "The code is invalid" },
        { "La divisione per zero", "Division by zero" },
        { "di divisione per zero", "for division by zero" },
        { "Errori tipici", "Typical errors" },
        { "LV1 - Ciclo di Von Neumann", "Level 1 - Von Neumann Cycle" },
        { "LV1 - Salto condizionato", "Level 1 - Conditional Jump" },
        { "LV1 - Hardware completato", "Level 1 - Hardware Complete" },
        { "LV2 - GOTO eliminato", "Level 2 - GOTO Removed" },
        { "LV2 - Codice strutturato", "Level 2 - Structured Code" },
        { "LV2 - Ciclo FOR", "Level 2 - FOR Loop" },
        { "LV3 - Pipeline compilata", "Level 3 - Pipeline Compiled" },
        { "LV3 - Bivio multi-piattaforma", "Level 3 - Cross-Platform Branch" },
        { "LV3 - Loop nello scope", "Level 3 - Loop in Scope" },
        { "LV4 - Somma richiesta", "Level 4 - Addition Requested" },
        { "LV4 - Errore gestito", "Level 4 - Error Handled" },
        { "LV4 - Loop specificato", "Level 4 - Loop Specified" },
        { "LV1 - Il fulmine ha paura", "Level 1 - The Lightning Is Afraid" },
        { "LV2 - GOTO supersonico", "Level 2 - Supersonic GOTO" },
        { "LV3 - Compilatore indemoniato", "Level 3 - Possessed Compiler" },
        { "LV4 - Prompt telepatico", "Level 4 - Telepathic Prompt" },
        { "LV1 - Panico da interruttore", "Level 1 - Switch Panic" },
        { "LV2 - GOTO? Mai visto", "Level 2 - GOTO? Never Heard of It" },
        { "LV3 - Loop mentale", "Level 3 - Mind Loop" },
        { "LV4 - Zero assoluto", "Level 4 - Absolute Zero" },
        { "ACHIEVEMENT CHRONO::COMPILE :", "CHRONO::COMPILE — UNLOCKED ITEMS:" },
        { "> LINGUAGGIO: BASIC", "> LANGUAGE: BASIC" },
        { "La schermata", "The screen" },
        { "Clicca per aprire il manuale", "Click to open the manual" },
        { "AI", "AI" },
        { "Invia il prompt", "Send the prompt" },
        { "FONTE:", "SOURCE:" },
        { "SUCCESS! PASSAGGIO ALLA FASE DI PROGRAMMA MEMORIZZATO...", "SUCCESS! MOVING TO THE STORED PROGRAM PHASE..." },
        { "SUCCESS! PASSAGGIO ALL'ESERCIZIO SULLA RIPETIZIONE...", "SUCCESS! MOVING TO THE REPETITION EXERCISE..." },
        { "TRASFERIMENTO DATI NELLA MEMORIA MAGNETICA...", "TRANSFERRING DATA TO MAGNETIC MEMORY..." },
        { "ATTENZIONE: Macchina spenta.", "WARNING: Machine is off." },
        { "Attiva il POWER per accedere alla memoria digitale semplificata.", "Turn on POWER to access the simplified digital memory." },
        { "Attiva POWER, poi inserisci i dati e ripeti manualmente i comandi.", "Turn on POWER, then enter the data and repeat the commands manually." },
        { "Attiva INPUT A e INPUT B, poi PROCESS e OUTPUT.", "Activate INPUT A and INPUT B, then PROCESS and OUTPUT." },
        { "Ripeti 3 volte:", "Repeat three times:" },
        { "accumulatore = accumulatore + 5", "accumulator = accumulator + 5" },
        { "stampa il totale parziale", "print the running total" },
        { "Iterazioni manuali nel gioco:", "Manual iterations in the game:" },
        { "Output: emesso dopo la terza iterazione manuale", "Output: produced after the third manual iteration" },
        { "Totali parziali: 5 -> 10 -> 15", "Running totals: 5 -> 10 -> 15" },
        { "Risultato: 17", "Result: 17" },
        { "Risultato finale: 15", "Final result: 15" },
        { "Risultato: 15", "Result: 15" },
        { "La scheda selezionata è un ausilio del gioco;", "The selected card is a game aid;" },
        { "le istruzioni sono mostrate in forma mnemonica.", "the instructions are shown as mnemonics." },
        { "Scheda selezionata: ausilio del gioco.", "Selected card: game aid." },
        { "Istruzioni in forma mnemonica.", "Instructions shown as mnemonics." },
        { "Carica INPUT A e INPUT B.", "Load INPUT A and INPUT B." },
        { "Carica i dati con INPUT A e INPUT B, poi attiva PROCESS.", "Load the data with INPUT A and INPUT B, then activate PROCESS." },
        { "LOAD A / ADD B / STORE R / STOP", "LOAD A / ADD B / STORE R / STOP" },
        { "Il modello esegue LOAD A, ADD B, STORE R e STOP.", "The model runs LOAD A, ADD B, STORE R, and STOP." },
        { "L'era del GOTO e' finita.", "The GOTO era is over." },
        { "Rimuovi il GOTO 60 finale:", "Remove the final GOTO 60:" },
        { "Rimuovi", "Remove" },
        { "Sostituisci i salti tra righe con due rami espliciti:", "Replace the jumps between lines with two explicit branches:" },
        { "Sostituisci il controllo e il salto all'indietro con FOR I = 0 TO 2 e NEXT I.", "Replace the condition and backward jump with FOR I = 0 TO 2 and NEXT I." },
        { "uno stampa POSITIVO, l'altro NEGATIVO.", "one prints POSITIVE, the other NEGATIVE." },
        { "Il salto non serve", "The jump is unnecessary" },
        { "Il salto non serve, perche' l'esecuzione arriva comunque alla riga END.", "The jump is unnecessary because execution reaches the END line anyway." },
        { "[ELIMINAZIONE...]", "[REMOVING...]" },
        { "I numeri di riga", "Line numbers" },
        { "I numeri di riga e il GOTO", "Line numbers and GOTO" },
        { "Lo 'Spaghetti Code'", "Spaghetti Code" },
        { "Il ciclo FOR", "The FOR loop" },
        { "Negli anni '60 l'esecuzione seguiva i numeri di riga.", "In the 1960s, execution followed line numbers." },
        { "Clicca il GOTO ridondante alla fine per pulire il codice.", "Click the redundant GOTO at the end to clean up the code." },
        { "Molti salti GOTO possono rendere il flusso difficile da seguire e modificare.", "Many GOTO jumps can make the flow hard to follow and change." },
        { "Cliccalo per modernizzarlo.", "Click it to modernize the code." },
        { "La ripetizione con salti richiede di gestire a mano il contatore e il ritorno alla condizione.", "Repeating with jumps requires handling the counter and returning to the condition manually." },
        { "Clicca il blocco finale per compattare tutto nell'elegante ciclo FOR.", "Click the final block to condense everything into a neat FOR loop." },
        { "BASIC significa Beginner's All-purpose Symbolic Instruction Code.", "BASIC stands for Beginner's All-purpose Symbolic Instruction Code." },
        { "Fu creato al Dartmouth College nel 1964 per rendere la programmazione piu' accessibile.", "It was created at Dartmouth College in 1964 to make programming more accessible." },
        { "Gli esempi richiamano il BASIC classico:", "The examples evoke classic BASIC:" },
        { "Rimuovi il GOTO 60 finale: in questo programma il salto non serve, perche' l'esecuzione arriva comunque alla riga END.", "Remove the final GOTO 60: the jump is unnecessary because execution reaches the END line anyway." },
        { "Le altre righe restano numerate.", "The other lines remain numbered." },
        { "BASIC ebbe molte versioni e la sintassi cambio' nel tempo;", "BASIC had many versions and its syntax changed over time;" },
        { "ma non ogni dialetto richiede LET o usa le stesse regole.", "but not every dialect requires LET or uses the same rules." },
        { "Il codice di partenza usa BASIC classico a righe numerate:", "The original code uses classic numbered-line BASIC:" },
        { "trasferisce il controllo a un'altra riga.", "transfers control to another line." },
        { "La versione riorganizzata mostra IF/ELSE a blocchi,", "The reorganized version shows block-based IF/ELSE," },
        { "una forma disponibile in dialetti BASIC successivi come QuickBASIC;", "a form available in later BASIC dialects such as QuickBASIC;" },
        { "non e' la sintassi del Dartmouth BASIC originale.", "it is not the syntax of original Dartmouth BASIC." },
        { "La programmazione strutturata promuove sequenza, selezione e iterazione,", "Structured programming promotes sequence, selection, and iteration," },
        { "rendendo piu' chiaro il flusso.", "making the flow clearer." },
        { "Il GOTO resta una caratteristica del linguaggio:", "GOTO remains a language feature:" },
        { "il livello mostra perche' limitarne l'uso puo' facilitare la lettura.", "the level demonstrates why limiting its use can make code easier to read." },
        { "FOR ... TO ... NEXT e' un costrutto di ciclo presente in molte versioni BASIC.", "FOR ... TO ... NEXT is a loop construct found in many BASIC versions." },
        { "La forma mostrata segue la sintassi BASIC strutturata;", "The example follows structured BASIC syntax;" },
        { "i dettagli, come gli indici iniziali, possono variare tra le versioni.", "details, such as starting indices, can vary between versions." },
        { "Il ciclo stampa tre valori: 0, 1 e 2.", "The loop prints three values: 0, 1, and 2." },
        { "FOR/NEXT esprime un'iterazione con contatore,", "FOR/NEXT expresses a counted iteration," },
        { "mentre il codice iniziale realizza la ripetizione con IF e GOTO.", "while the original code implements repetition with IF and GOTO." },
        { "Sono due modi di descrivere il flusso;", "These are two ways to describe program flow;" },
        { "il costrutto non rende automaticamente ogni programma piu' veloce.", "the construct does not automatically make every program faster." },
        { "Fase 1:", "Phase 1:" },
        { "Fase 2:", "Phase 2:" },
        { "Fase 3:", "Phase 3:" },
        { "RISULTATO:", "RESULT:" },
        { "Risultato:", "Result:" },
        { "POSITIVO", "POSITIVE" },
        { "NEGATIVO", "NEGATIVE" },
        { "Totale:", "Total:" },
        { "OUTPUT DEL PROGRAMMA", "PROGRAM OUTPUT" },
        { "STANDBY", "STANDBY" },
        { "OPEN DYSLEXIC ATTIVATO", "OPEN DYSLEXIC ENABLED" },
        { "Tutti i testi del viaggio sono stati aggiornati.", "All journey text has been updated." },
        { "OPEN DYSLEXIC DISATTIVATO", "OPEN DYSLEXIC DISABLED" },
        { "È stato ripristinato il carattere standard.", "The default font has been restored." },
        { "New Text", "New Text" },
        { "non appartiene a questa configurazione cablata.", "does not belong to this wired configuration." },
        { "per elaborare i dati.", "to process the data." },
        { "per produrre una scheda perforata con il risultato.", "to print a punched card with the result." },
        { "Passaggio alla fase", "Moving to phase" },
        { "PREMI SUBMIT PER CONTINUARE.", "PRESS SUBMIT TO CONTINUE." },
        { "PREMI SUBMIT PER CONCLUDERE LA SIMULAZIONE.", "PRESS SUBMIT TO END THE SIMULATION." },
        { "PREMI SUBMIT PER AVVIARE IL SALTO TEMPORALE.", "PRESS SUBMIT TO START THE TIME JUMP." },
        { "FASE 1: BASIC A RIGHE NUMERATE", "PHASE 1: NUMBERED-LINE BASIC" },
        { "FASE 2: IF/ELSE STRUTTURATO", "PHASE 2: STRUCTURED IF/ELSE" },
        { "FASE 3: CICLO FOR/NEXT", "PHASE 3: FOR/NEXT LOOP" },
        { "LINGUAGGIO:", "LANGUAGE:" },
        { "COME GIOCARE:", "HOW TO PLAY:" },
        { "CONTESTO:", "CONTEXT:" },
        { "MANUALE - ", "MANUAL - " },
        { "Salvare il programma in memoria eliminò il ricablaggio manuale, ma restavano la memoria ridotta, i costi elevati e la difficoltà di scrivere istruzioni numeriche a basso livello. Per diffondere davvero i computer servivano linguaggi più vicini al linguaggio umano e un accesso condiviso tramite terminali.", "Storing programs in memory eliminated manual rewiring, but memory remained limited, computers expensive, and writing low-level numeric instructions difficult. To make computers truly widespread, higher-level languages and shared access through terminals were needed." },
        { "Sostituire molti GOTO con FOR/NEXT e blocchi IF/ELSE rese il flusso dei programmi più facile da seguire e correggere. La programmazione strutturata non eliminò GOTO, ma offrì modi più chiari di esprimere cicli e scelte. Restava un ostacolo: il software spesso doveva essere adattato alle diverse piattaforme.", "Replacing many GOTOs with FOR/NEXT and IF/ELSE blocks made program flow easier to follow and correct. Structured programming did not eliminate GOTO, but offered clearer ways to express loops and choices. A challenge remained: software often had to be adapted to different platforms." },
        { "Java affrontò la frammentazione delle piattaforme grazie alla portabilità del bytecode: ridusse la necessità di adattare il programma a ogni sistema, ma richiedeva una JVM compatibile. Anche con linguaggi portabili e strutturati, scrivere codice restava un'attività manuale, soggetta a regole sintattiche precise.", "Java addressed platform fragmentation through bytecode portability: it reduced the need to adapt programs for each system, but required a compatible JVM. Even with portable, structured languages, writing code remained manual work subject to precise syntax rules." },
        { "Dagli interruttori degli anni 40 al linguaggio naturale di oggi, ogni salto tecnologico ha eliminato un ostacolo introducendo nuovi vincoli: dal ricablaggio alla memoria limitata, dai salti confusi alla dipendenza dai runtime, fino all'affidabilità dell'IA. Gli strumenti cambiano, ma definire requisiti chiari, comprendere la logica e verificare il risultato restano responsabilità umane.", "From the switches of the 1940s to today's natural language, every technological leap removed an obstacle while introducing new constraints: rewiring, limited memory, confusing jumps, dependence on runtimes, and now AI reliability. Tools change, but defining clear requirements, understanding logic, and verifying results remain human responsibilities." },
    };
    static readonly HashSet<string> TraduzioniSoloTestoCompleto = new HashSet<string>
    {
        "Risultato divisione:",
        "Elaborazione: ",
        "Ciclo terminato correttamente."
    };
    static readonly KeyValuePair<string, string>[] TraduzioniOrdinate = OrdinaTraduzioni();
    static readonly Dictionary<string, string> TraduzioniIngleseItaliano = new Dictionary<string, string>
    {
        { "No numeric limit was provided. Review and correct the loop before running it.", "Non è stato indicato un limite numerico. Controlla e correggi il ciclo prima di eseguirlo." },
        { "User", "Utente" },
        { "Local AI", "IA locale" },
        { "Here is a Python example that adds two values:", "Ecco un esempio Python che somma due valori:" },
        { "Your request is unclear. How many values should I add? Please specify two.", "La richiesta non è chiara. Quanti valori devo sommare? Specifica due valori." },
        { "Good prompt. This program handles division by zero safely.", "Va bene. Questo programma gestisce la divisione per zero in modo sicuro." },
        { "Done. I created a loop with a clear limit so it will not run indefinitely.", "Fatto. Ho creato un ciclo con un limite chiaro, così non verrà eseguito all'infinito." },
        { "No numeric limit was provided. I will show the code, but it will not run because the loop has no bound.", "Non è stato indicato alcun limite numerico. Mostrerò il codice, ma non verrà eseguito perché il ciclo non ha un limite." },
        { "Please ask me clearly to create a loop.", "Chiedimi chiaramente di creare un ciclo." },
        { "Here is the requested division program:", "Ecco il programma di divisione richiesto:" },
        { "Here is the requested loop:", "Ecco il ciclo richiesto:" },
        { "Please specify a number of iterations between 0 and 100.", "Specifica un numero di iterazioni tra 0 e 100." },
        { "Sure, here's a complete Python program that adds two numbers:", "Certamente, ecco il codice Python per eseguire un'addizione di due variabili:" },
        { "Your request is ambiguous. How many numbers should I add? Please specify two numbers.", "Hai chiesto una somma, ma il tuo prompt è ambiguo. Quanti numeri devo sommare? Specifica 'due numeri'." },
        { "I can't help with that yet. Your current objective is to generate an addition program.", "Non posso aiutarti su questo ora. Il tuo obiettivo attuale è generare una funzione di **somma**." },
        { "Good request. The generated program uses try/except to handle division by zero safely.", "Ottima richiesta. Ho generato il codice includendo il blocco Try/Except per gestire la divisione per zero in sicurezza." },
        { "Here is a basic division program:", "Ecco una funzione base per la divisione:" },
        { "Let's stay focused. Please ask me to perform a division.", "Restiamo concentrati. Per favore, chiedimi di eseguire una **divisione**." },
        { "Done. I created a loop with a precise limit to prevent runaway execution.", "Perfetto. Ho creato un ciclo con un limite quantitativo preciso, in modo da evitare sovraccarichi." },
        { "You didn't specify a numeric limit. I'll show the code, but the interpreter will block the unbounded loop before running it.", "Non hai specificato un limite numerico. Mostro il codice generato, ma l'interprete bloccherà il ciclo infinito senza eseguirlo." },
        { "Please clearly ask me to generate a loop.", "Ho bisogno che tu specifichi chiaramente la generazione di un **ciclo** o un loop." },
        { "The generated code is ready for your next request.", "Il codice generato è pronto per la prossima richiesta." },
        { "Simulation complete. Programming has moved from writing code to prompt engineering.\nPress SUBMIT to finish.", "Simulazione completata. La programmazione è passata dalla scrittura del codice al Prompt Engineering.\nPremi SUBMIT per terminare." }
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CreaServizio()
    {
        PlayerPrefs.SetInt(ChiaveLingua, 0);
        PlayerPrefs.Save();

        if (istanza != null)
            return;

        GameObject oggetto = new GameObject(nameof(GameLocalization));
        istanza = oggetto.AddComponent<GameLocalization>();
        DontDestroyOnLoad(oggetto);
    }

    public static bool IngleseAttivo => PlayerPrefs.GetInt(ChiaveLingua, 0) == 1;

    public static string TraduciSeNecessario(string testo)
    {
        if (IngleseAttivo)
            return Traduci(testo);

        if (Traduzioni.ContainsKey(testo))
            return testo;

        if (TraduzioniIngleseItaliano.TryGetValue(testo, out string traduzioneEsatta))
            return traduzioneEsatta;

        string risultato = testo;
        foreach (KeyValuePair<string, string> voce in TraduzioniIngleseItaliano)
        {
            if (risultato.Contains(voce.Key))
                risultato = risultato.Replace(voce.Key, voce.Value);
        }

        return risultato;
    }

    void Awake()
    {
        if (istanza != null && istanza != this)
        {
            Destroy(gameObject);
            return;
        }

        istanza = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (istanza == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            istanza = null;
        }
    }

    void OnSceneLoaded(Scene scena, LoadSceneMode modalita)
    {
        bottoneLingua = null;
        AggiornaCacheTesti();
        CollegaBottoneLingua();
        ApplicaTraduzioni();
    }

    void LateUpdate()
    {
        if (Time.unscaledTime >= prossimaScansione)
        {
            prossimaScansione = Time.unscaledTime + 0.5f;
            AggiornaCacheTesti();
        }

        CollegaBottoneLingua();
        ApplicaTraduzioni();
    }

    void AggiornaCacheTesti()
    {
        testiTmp = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        testiLegacy = FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (Time.unscaledTime >= prossimaPulizia)
        {
            prossimaPulizia = Time.unscaledTime + 5f;
            RimuoviTestiDistrutti(testiTmp, testiLegacy);
        }
    }

    void CollegaBottoneLingua()
    {
        if (bottoneLingua != null || SceneManager.GetActiveScene().name != "Menu")
            return;

        Button[] bottoni = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button bottone in bottoni)
        {
            if (bottone.gameObject.scene != SceneManager.GetActiveScene())
                continue;

            if (!bottone.gameObject.name.Equals("Lingua", System.StringComparison.OrdinalIgnoreCase))
                continue;

            bottoneLingua = bottone;
            bottoneLingua.onClick.RemoveListener(InvertiLingua);
            bottoneLingua.onClick.AddListener(InvertiLingua);
            AggiornaEtichettaLingua();
            break;
        }
    }

    void InvertiLingua()
    {
        PlayerPrefs.SetInt(ChiaveLingua, IngleseAttivo ? 0 : 1);
        PlayerPrefs.Save();
        ApplicaTraduzioni();
        AggiornaEtichettaLingua();
        MenuManager menuManager = FindFirstObjectByType<MenuManager>();
        if (menuManager != null)
        {
            menuManager.ChiudiAvvisoFontDislessia();
            menuManager.AggiornaSfondoLingua();
        }
    }

    void AggiornaEtichettaLingua()
    {
        if (bottoneLingua == null)
            return;

        string etichetta = IngleseAttivo ? "EN" : "IT";
        foreach (TMP_Text testo in bottoneLingua.GetComponentsInChildren<TMP_Text>(true))
            testo.text = etichetta;
        foreach (Text testo in bottoneLingua.GetComponentsInChildren<Text>(true))
            testo.text = etichetta;
    }

    void ApplicaTraduzioni()
    {
        bool inglese = IngleseAttivo;
        bool linguaCambiata = !linguaApplicata || ultimaLinguaInglese != inglese;
        foreach (TMP_Text testo in testiTmp)
        {
            if (testo == null || testo.name == "TestoRigaEditabileLivello4" ||
                (bottoneLingua != null && testo.transform.IsChildOf(bottoneLingua.transform)))
                continue;

            bool testoCambiato = !testiOriginali.TryGetValue(testo, out string originale) ||
                                 !testiApplicati.TryGetValue(testo, out string applicato) ||
                                 testo.text != applicato;
            if (!testoCambiato && !linguaCambiata)
                continue;

            if (testoCambiato)
            {
                originale = testo.text;
                testiOriginali[testo] = originale;
            }

            string tradotto = inglese ? Traduci(originale) : originale;
            if (testo.text != tradotto)
                testo.text = tradotto;
            testiApplicati[testo] = tradotto;
        }

        foreach (Text testo in testiLegacy)
        {
            if (testo == null)
                continue;

            bool testoCambiato = !testiLegacyOriginali.TryGetValue(testo, out string originale) ||
                                 !testiLegacyApplicati.TryGetValue(testo, out string applicato) ||
                                 testo.text != applicato;
            if (!testoCambiato && !linguaCambiata)
                continue;

            if (testoCambiato)
            {
                originale = testo.text;
                testiLegacyOriginali[testo] = originale;
            }

            string tradotto = inglese ? Traduci(originale) : originale;
            if (testo.text != tradotto)
                testo.text = tradotto;
            testiLegacyApplicati[testo] = tradotto;
        }

        linguaApplicata = true;
        ultimaLinguaInglese = inglese;
    }

    static string Traduci(string originale)
    {
        if (string.IsNullOrEmpty(originale))
            return originale;

        if (IniziaConCodiceSorgente(originale))
            return originale;

        if (Traduzioni.TryGetValue(originale, out string traduzioneEsatta))
            return traduzioneEsatta;

        bool contieneCodice = ContieneCodiceSorgente(originale);
        string risultato = originale;
        if (risultato.StartsWith("Scheda ", System.StringComparison.Ordinal))
            risultato = risultato.Replace(" di ", " of ");

        foreach (KeyValuePair<string, string> voce in TraduzioniOrdinate)
        {
            if (contieneCodice && TraduzioniSoloTestoCompleto.Contains(voce.Key))
                continue;

            if (voce.Key.Length > 2 && risultato.Contains(voce.Key))
                risultato = risultato.Replace(voce.Key, voce.Value);
        }

        return risultato;
    }

    static KeyValuePair<string, string>[] OrdinaTraduzioni()
    {
        List<KeyValuePair<string, string>> traduzioni = new List<KeyValuePair<string, string>>(Traduzioni);
        traduzioni.Sort((prima, seconda) => seconda.Key.Length.CompareTo(prima.Key.Length));
        return traduzioni.ToArray();
    }

    static bool ContieneCodiceSorgente(string testo)
    {
        return testo.Contains("def ") ||
               testo.Contains("if __name__ ==") ||
               testo.Contains("System.out.") ||
               testo.Contains("public class ") ||
               testo.Contains("public static void main") ||
               testo.Contains("#include ");
    }

    static bool IniziaConCodiceSorgente(string testo)
    {
        string testoVisibile = System.Text.RegularExpressions.Regex.Replace(testo, "<[^>]*>", "").TrimStart();
        return testoVisibile.StartsWith("def ", System.StringComparison.Ordinal) ||
               testoVisibile.StartsWith("if __name__ ==", System.StringComparison.Ordinal) ||
               testoVisibile.StartsWith("public class ", System.StringComparison.Ordinal) ||
               testoVisibile.StartsWith("public static void main", System.StringComparison.Ordinal) ||
               testoVisibile.StartsWith("#include ", System.StringComparison.Ordinal);
    }

    void RimuoviTestiDistrutti(TMP_Text[] testiTmp, Text[] testiLegacy)
    {
        HashSet<TMP_Text> testiTmpAttivi = new HashSet<TMP_Text>(testiTmp);
        List<TMP_Text> tmpDaRimuovere = new List<TMP_Text>();
        foreach (TMP_Text testo in testiOriginali.Keys)
        {
            if (testo == null || !testiTmpAttivi.Contains(testo))
                tmpDaRimuovere.Add(testo);
        }
        foreach (TMP_Text testo in tmpDaRimuovere)
        {
            testiOriginali.Remove(testo);
            testiApplicati.Remove(testo);
        }

        HashSet<Text> testiLegacyAttivi = new HashSet<Text>(testiLegacy);
        List<Text> legacyDaRimuovere = new List<Text>();
        foreach (Text testo in testiLegacyOriginali.Keys)
        {
            if (testo == null || !testiLegacyAttivi.Contains(testo))
                legacyDaRimuovere.Add(testo);
        }
        foreach (Text testo in legacyDaRimuovere)
        {
            testiLegacyOriginali.Remove(testo);
            testiLegacyApplicati.Remove(testo);
        }
    }
}
