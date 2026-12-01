using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Livello4Manager : MonoBehaviour
{
    public enum StatoTask { Facile, Media, Difficile }

    [Header("Stato Livello")]
    public StatoTask taskCorrente = StatoTask.Facile;
    private bool inTransizione = false;
    private bool giocoFinito = false;

    [Header("Interfaccia Chat IA")]
    public TMP_InputField campoPrompt;
    public TextMeshProUGUI testoChat;
    public ScrollRect scrollChat;
    public GameObject coperturaLogoIA;

    [Header("Terminale di Esecuzione")]
    public TextMeshProUGUI testoCodiceGenerato;
    public TextMeshProUGUI testoTerminale;

    [Header("Meta-Gioco (UI)")]
    public Image pannelloTransizione;
    public Sprite fotoPeriodo;
    [TextArea] public string fonteFotoPeriodo = "messaanuovo.it";
    public Image barraTemporaleFill;
    public string nomeScenaSuccessiva = "Fine";

    [Header("Interfaccia Obiettivi")]
    public TextMeshProUGUI testoObiettivo;

    [Header("Sistema Help")]
    public GameObject pannelloHelp;
    public TextMeshProUGUI testoHelp;
    public GameObject pannelloAchievement;
    public TextMeshProUGUI testoAchievement;

    [Header("Effetto Shake")]
    public RectTransform pannelloDaScuotere;

    [Header("Debriefing")]
    public TextMeshProUGUI testoDebriefing;
    [TextArea] public string fraseDebriefing = "Era finale: la sintassi e' scomparsa. La precisione ora vive nelle domande.";

    [Header("Tasto SUBMIT (Fine Gioco)")]
    public Button bottoneSubmit;
    public Image immagineBottoneSubmit;
    private Color coloreOriginaleSubmit;
    private Coroutine lampeggioVerdeCoroutine;
    private Coroutine animazioneHelp;

    private bool attesaIA = false;
    private bool primoMessaggioInviato = false;
    private int erroriPromptConsecutivi = 0;
    private StatoTask faseUltimoErrore;

    void Start()
    {
        if (pannelloAchievement == null) pannelloAchievement = pannelloHelp;
        if (testoAchievement == null) testoAchievement = testoHelp;
        AchievementNotification notificaAchievement = gameObject.AddComponent<AchievementNotification>();
        notificaAchievement.Configura(pannelloAchievement, testoAchievement);
        GameAnalytics.IniziaLivello(4);
        if (pannelloHelp != null) pannelloHelp.SetActive(false);
        if (coperturaLogoIA != null) coperturaLogoIA.SetActive(false);
        if (barraTemporaleFill != null) barraTemporaleFill.fillAmount = 0f;

        if (immagineBottoneSubmit != null) coloreOriginaleSubmit = immagineBottoneSubmit.color;

        testoChat.text = "";
        testoCodiceGenerato.text = "<color=#555555>// In attesa del prompt per la generazione...</color>";
        testoTerminale.text = "> STANDBY";

        if (pannelloTransizione != null) StartCoroutine(EffettoFadeIn());
        MenuManager.ApplicaFontAccessibilita();

        AggiornaInterfacciaMetaGioco();
    }

    IEnumerator EffettoFadeIn()
    {
        inTransizione = true;
        yield return Livello2Manager.AnimazioneIngressoLivello.Esegui(
            pannelloTransizione,
            fotoPeriodo,
            "Presente — Il viaggio raggiunge il nostro tempo: la tecnologia è ovunque e il linguaggio naturale diventa la nuova interfaccia tra mente e macchina.",
            false,
            fonteFotoPeriodo);
        inTransizione = false;
    }

    void AggiornaInterfacciaMetaGioco()
    {
        if (testoObiettivo == null) return;

        if (taskCorrente == StatoTask.Facile)
        {
            testoObiettivo.text = "OBIETTIVO 1: LA SINTASSI SCOMPARE\nUsa il linguaggio naturale per chiedere all'IA di fare la SOMMA di DUE numeri.";
        }
        else if (taskCorrente == StatoTask.Media)
        {
            testoObiettivo.text = "OBIETTIVO 2: GLI EDGE CASES\nChiedi una DIVISIONE. Attenzione: se non specifichi di gestire l'ERRORE (zero), l'IA crasherà.";
        }
        else if (taskCorrente == StatoTask.Difficile)
        {
            testoObiettivo.text = "OBIETTIVO 3: L'AMBIGUITÀ\nChiedi un CICLO FOR. Specifica un limite quantitativo (es. 10) o finirai in un loop infinito.";
        }
    }

    public enum EsitoPromptLivello4
    {
        NonRiconosciuto,
        RichiestaAmbigua,
        GestioneErroreMancante,
        LimiteQuantitativoMancante,
        Valido
    }

    public static class PromptClassifierLivello4
    {
        public static EsitoPromptLivello4 Valuta(Livello4Manager.StatoTask task, string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt)) return EsitoPromptLivello4.NonRiconosciuto;

            switch (task)
            {
                case Livello4Manager.StatoTask.Facile:
                    if (!ContieneUnaParola(prompt, "somma", "sommare", "addizione", "addiziona", "aggiungi", "aggiungere"))
                        return EsitoPromptLivello4.NonRiconosciuto;
                    return ContieneUnaParola(prompt, "due", "2")
                        ? EsitoPromptLivello4.Valido
                        : EsitoPromptLivello4.RichiestaAmbigua;

                case Livello4Manager.StatoTask.Media:
                    if (!ContieneUnaParola(prompt, "dividi", "dividimi", "dividere", "divisione", "diviso"))
                        return EsitoPromptLivello4.NonRiconosciuto;
                    return ContieneUnaParola(prompt, "zero", "errore", "errori", "eccezione", "eccezioni", "0")
                        ? EsitoPromptLivello4.Valido
                        : EsitoPromptLivello4.GestioneErroreMancante;

                case Livello4Manager.StatoTask.Difficile:
                    if (!ContieneUnaParola(prompt, "ciclo", "cicli", "loop", "loops", "for", "while"))
                        return EsitoPromptLivello4.NonRiconosciuto;
                    return ContieneQuantita(prompt)
                        ? EsitoPromptLivello4.Valido
                        : EsitoPromptLivello4.LimiteQuantitativoMancante;

                default:
                    return EsitoPromptLivello4.NonRiconosciuto;
            }
        }

        static bool ContieneParola(string testo, string parola)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(
                testo,
                $@"\b{System.Text.RegularExpressions.Regex.Escape(parola)}\b",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        }

        static bool ContieneUnaParola(string testo, params string[] parole)
        {
            foreach (string parola in parole)
            {
                if (ContieneParola(testo, parola)) return true;
            }

            return false;
        }

        static bool ContieneQuantita(string testo)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(
                testo,
                @"(?<!\w)\d+(?!\w)",
                System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        }
    }

    // ==========================================
    // LOGICA FINTA CHAT IA
    // ==========================================

    public void InviaPrompt()
    {
        if (attesaIA || inTransizione || giocoFinito) return;
        if (campoPrompt == null || string.IsNullOrWhiteSpace(campoPrompt.text)) return;

        string promptUtente = campoPrompt.text;
        campoPrompt.text = "";

        if (!primoMessaggioInviato)
        {
            primoMessaggioInviato = true;
            if (coperturaLogoIA != null) coperturaLogoIA.SetActive(true);
        }

        AggiungiMessaggioChat("Utente", promptUtente, "#FFFFFF");
        StartCoroutine(ElaboraRispostaIA(promptUtente));
    }

    void AggiungiMessaggioChat(string mittente, string messaggio, string coloreHex)
    {
        string allineamento = mittente == "Utente" ? "right" : "left";
        string coloreBolla = mittente == "Utente" ? "#183C36FF" : "#1C2D49FF";
        testoChat.text += $"\n<align={allineamento}><mark={coloreBolla}> <color={coloreHex}><b>{mittente}:</b></color>\n{messaggio} </mark></align>\n";
        StartCoroutine(ScrollaInBasso());
    }

    IEnumerator AggiungiMessaggioChatTypewriter(string mittente, string messaggio, string coloreHex)
    {
        testoChat.text += $"\n<align=left><mark=#1C2D49FF> <color={coloreHex}><b>{mittente}:</b></color>\n";
        bool isTag = false;
        foreach (char carattere in messaggio)
        {
            if (carattere == '<') isTag = true;
            testoChat.text += carattere;
            if (carattere == '>') isTag = false;
            if (!isTag)
            {
                StartCoroutine(ScrollaInBasso());
                yield return new WaitForSeconds(0.015f);
            }
        }
        testoChat.text += " </mark></align>\n";
        StartCoroutine(ScrollaInBasso());
    }

    // Il fix del "doppio frame" per far funzionare lo scroll
    IEnumerator ScrollaInBasso()
    {
        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();
        yield return new WaitForEndOfFrame();

        if (scrollChat != null)
        {
            scrollChat.verticalNormalizedPosition = 0f;
            scrollChat.velocity = Vector2.zero;
        }
    }

    IEnumerator ElaboraRispostaIA(string prompt)
    {
        attesaIA = true;
        string tempMsg = "";
        float tempoElaborazione = 0f;
        while (tempoElaborazione < 1.5f)
        {
            int puntini = 1 + Mathf.FloorToInt(tempoElaborazione / 0.3f) % 3;
            string indicatore = $"\n<align=left><mark=#1C2D49FF> <color=#55aaff><b>AI:</b></color>\n<i>AI sta elaborando{new string('.', puntini)}</i> </mark></align>\n";
            if (!string.IsNullOrEmpty(tempMsg))
                testoChat.text = testoChat.text.Replace(tempMsg, "");
            tempMsg = indicatore;
            testoChat.text += tempMsg;
            StartCoroutine(ScrollaInBasso());
            yield return new WaitForSeconds(0.3f);
            tempoElaborazione += 0.3f;
        }

        testoChat.text = testoChat.text.Replace(tempMsg, "");
        EsitoPromptLivello4 esitoPrompt = PromptClassifierLivello4.Valuta(taskCorrente, prompt);

        // --- FASE 1: FACILE ---
        if (taskCorrente == StatoTask.Facile)
        {
            if (esitoPrompt == EsitoPromptLivello4.Valido)
            {
                yield return StartCoroutine(AggiungiMessaggioChatTypewriter("AI", "Certamente, ecco il codice Python per eseguire un'addizione di due variabili:", "#55aaff"));
                yield return StartCoroutine(GeneraCodiceAnimato("def somma(a, b):\n    return a + b\n\nprint(somma(5, 3))"));
                yield return StartCoroutine(EseguiTerminale("> RUN: script.py\n> OUTPUT: 8\n> TEST COMPLETATO CON SUCCESSO.", true));
            }
            else if (esitoPrompt == EsitoPromptLivello4.RichiestaAmbigua)
            {
                SegnalaPromptNonValido("due numeri");
                yield return StartCoroutine(AggiungiMessaggioChatTypewriter("AI", "Hai chiesto una somma, ma il tuo prompt è ambiguo. Quanti numeri devo sommare? Specifica 'due numeri'.", "#55aaff"));
            }
            else
            {
                SegnalaPromptNonValido("somma di due numeri");
                yield return StartCoroutine(AggiungiMessaggioChatTypewriter("AI", "Non posso aiutarti su questo ora. Il tuo obiettivo attuale è generare una funzione di **somma**.", "#55aaff"));
            }
        }
        // --- FASE 2: MEDIA ---
        else if (taskCorrente == StatoTask.Media)
        {
            if (esitoPrompt != EsitoPromptLivello4.NonRiconosciuto)
            {
                if (esitoPrompt == EsitoPromptLivello4.Valido)
                {
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("AI", "Ottima richiesta. Ho generato il codice includendo il blocco Try/Except per gestire la divisione per zero in sicurezza.", "#55aaff"));
                    yield return StartCoroutine(GeneraCodiceAnimato("def dividi(a, b):\n    try:\n        return a / b\n    except ZeroDivisionError:\n        return 'Errore: div per zero'\n\nprint(dividi(10, 0))"));
                    yield return StartCoroutine(EseguiTerminale("> RUN: script.py\n> OUTPUT: Errore: div per zero\n> ECCEZIONE GESTITA. TEST SUPERATO.", true));
                }
                else
                {
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("AI", "Ecco una funzione base per la divisione:", "#55aaff"));
                    SegnalaPromptNonValido("gestire l'errore zero");
                    yield return StartCoroutine(GeneraCodiceAnimato("def dividi(a, b):\n    return a / b\n\nprint(dividi(10, 0))", true));
                    yield return StartCoroutine(EseguiTerminale("> RUN: script.py\n> <color=#FF3333>ZeroDivisionError: division by zero</color>\n> CRASH DI SISTEMA. Hai omesso le istruzioni sull'errore nel prompt.", false));
                }
            }
            else
            {
                SegnalaPromptNonValido("divisione con gestione dello zero");
                yield return StartCoroutine(AggiungiMessaggioChatTypewriter("AI", "Restiamo concentrati. Per favore, chiedimi di eseguire una **divisione**.", "#55aaff"));
            }
        }
        // --- FASE 3: DIFFICILE ---
        else if (taskCorrente == StatoTask.Difficile)
        {
            if (esitoPrompt != EsitoPromptLivello4.NonRiconosciuto)
            {
                if (esitoPrompt == EsitoPromptLivello4.Valido)
                {
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("AI", "Perfetto. Ho creato un ciclo con un limite quantitativo preciso, in modo da evitare sovraccarichi.", "#55aaff"));
                    yield return StartCoroutine(GeneraCodiceAnimato("for i in range(10):\n    print('Elaborazione:', i)\n\nprint('Ciclo terminato correttamente.')"));
                    yield return StartCoroutine(EseguiTerminale("> RUN: script.py\n> OUTPUT: Ciclo 0... 9\n> TEST SUPERATO IN SICUREZZA.", true));
                }
                else
                {
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("AI", "Nessun limite specificato. Eseguo un ciclo indefinito come da tue istruzioni:", "#55aaff"));
                    SegnalaPromptNonValido("ciclo for con limite 10");
                    yield return StartCoroutine(GeneraCodiceAnimato("while True:\n    print('Ciclo in esecuzione...')\n", true));
                    yield return StartCoroutine(EseguiTerminale("> RUN: script.py\n> <color=#FF3333>FATAL ERROR: OUT OF MEMORY (Infinite Loop Detected)</color>\n> L'IA richiede parametri quantitativi esatti.", false));
                }
            }
            else
            {
                SegnalaPromptNonValido("ciclo for con un limite");
                yield return StartCoroutine(AggiungiMessaggioChatTypewriter("AI", "Ho bisogno che tu specifichi chiaramente la generazione di un **ciclo** o un loop.", "#55aaff"));
            }
        }

        attesaIA = false;
    }

    IEnumerator GeneraCodiceAnimato(string codice, bool contieneBug = false)
    {
        if (testoCodiceGenerato == null) yield break;
        testoCodiceGenerato.text = "";
        foreach (string riga in codice.Split('\n'))
        {
            testoCodiceGenerato.text += $"<color=#00FF66>{riga}</color>\n";
            yield return new WaitForSeconds(0.15f);
        }
        if (contieneBug)
        {
            yield return new WaitForSeconds(1.2f);
            testoCodiceGenerato.text = $"<color=#FF3333>{codice}\n\n# &lt;-- BUG CRITICO GENERATO DALL'IA!</color>";
        }
    }

    void SegnalaPromptNonValido(string suggerimento)
    {
        if (faseUltimoErrore != taskCorrente)
        {
            faseUltimoErrore = taskCorrente;
            erroriPromptConsecutivi = 0;
        }
        erroriPromptConsecutivi++;
        if (erroriPromptConsecutivi >= 2)
            AggiornaSuggerimentoInput(suggerimento);
    }

    void AggiornaSuggerimentoInput(string suggerimento)
    {
        if (campoPrompt == null || campoPrompt.placeholder == null) return;
        TextMeshProUGUI testoPlaceholder = campoPrompt.placeholder.GetComponent<TextMeshProUGUI>();
        if (testoPlaceholder != null)
            testoPlaceholder.text = $"<i>Suggerimento Chronos: prova a scrivere '{suggerimento}'...</i>";
    }

    IEnumerator EseguiTerminale(string output, bool successo)
    {
        testoTerminale.text = "> Compilazione JIT in corso...\n";
        yield return new WaitForSeconds(1.0f);
        testoTerminale.text += output;

        if (successo)
        {
            erroriPromptConsecutivi = 0;
            yield return new WaitForSeconds(3.5f);

            if (taskCorrente == StatoTask.Facile)
            {
                GameAnalytics.SbloccaAchievement(4, 1);
                yield return StartCoroutine(AvanzaBarra(0.33f));
                taskCorrente = StatoTask.Media;
            }
            else if (taskCorrente == StatoTask.Media)
            {
                GameAnalytics.SbloccaAchievement(4, 2);
                yield return StartCoroutine(AvanzaBarra(0.66f));
                taskCorrente = StatoTask.Difficile;
            }
            else if (taskCorrente == StatoTask.Difficile)
            {
                GameAnalytics.CompletaLivello(4);
                GameAnalytics.SbloccaAchievement(4, 3);
                yield return StartCoroutine(AvanzaBarra(1.0f));
                giocoFinito = true;
                testoChat.text += "\n<color=#00FF66><b>SISTEMA:</b>\nSimulazione completata. La programmazione è passata dalla scrittura del codice al Prompt Engineering.\nPremi SUBMIT per terminare.</color>\n";
                StartCoroutine(ScrollaInBasso());
                lampeggioVerdeCoroutine = StartCoroutine(RespiroVerdeSubmit());
            }

            AggiornaInterfacciaMetaGioco();

            if (!giocoFinito)
            {
                testoCodiceGenerato.text = "<color=#555555>// Pronti per la prossima richiesta...</color>";
                testoTerminale.text = "> STANDBY";
            }
        }
        else
        {
            GameAnalytics.RegistraErrore();
            StartCoroutine(EffettoScreenShake());
            yield return new WaitForSeconds(2.0f);
        }
    }

    IEnumerator AvanzaBarra(float targetValue)
    {
        if (barraTemporaleFill == null) yield break;
        float inizio = Time.time, valIniziale = barraTemporaleFill.fillAmount;
        float durataAnimazione = 1.5f;

        while (Time.time < inizio + durataAnimazione)
        {
            float t = (Time.time - inizio) / durataAnimazione;
            t = t * t * (3f - 2f * t);
            barraTemporaleFill.fillAmount = Mathf.Lerp(valIniziale, targetValue, t);
            yield return null;
        }
        barraTemporaleFill.fillAmount = targetValue;
    }

    public void CliccatoSubmit()
    {
        if (inTransizione || attesaIA) return;

        if (giocoFinito)
        {
            if (lampeggioVerdeCoroutine != null) StopCoroutine(lampeggioVerdeCoroutine);
            if (immagineBottoneSubmit != null) immagineBottoneSubmit.color = Color.green;
            StartCoroutine(EffettoViaggioNelTempoUscita());
        }
        else
        {
            StartCoroutine(FlashRosso(immagineBottoneSubmit, coloreOriginaleSubmit));
            testoTerminale.text = "> <color=#FF3333>ACCESSO NEGATO. Completa tutti i prompt prima di procedere.</color>";
        }
    }

    IEnumerator EffettoViaggioNelTempoUscita()
    {
        inTransizione = true;
        if (testoDebriefing != null) testoDebriefing.text = "";
        testoTerminale.text = "> SALVATAGGIO PROGRESSI...\n> USCITA DALLA SIMULAZIONE IN CORSO.";

        if (pannelloTransizione != null)
        {
            pannelloTransizione.gameObject.SetActive(true);
            pannelloTransizione.raycastTarget = true;

            // 1. Inizia NERO TRASPARENTE (alpha = 0)
            pannelloTransizione.color = new Color(0f, 0f, 0f, 0f);

            float durataFade = 2.5f;
            float tempoInizio = Time.time;

            while (Time.time < tempoInizio + durataFade)
            {
                float t = (Time.time - tempoInizio) / durataFade;
                // 2. L'alpha sale gradualmente con 't', diventando sempre più opaco
                pannelloTransizione.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t));
                yield return null;
            }

            // 3. Finisce NERO OPACO al 100% (alpha = 1)
            pannelloTransizione.color = new Color(0f, 0f, 0f, 1f);
        }

        yield return StartCoroutine(MostraDebriefing());

        if (!string.IsNullOrEmpty(nomeScenaSuccessiva))
        {
            SceneManager.LoadScene(nomeScenaSuccessiva);
        }

    }

    IEnumerator EffettoScreenShake(float durata = 0.25f, float intensita = 12f)
    {
        if (pannelloDaScuotere == null) yield break;
        Vector2 posOriginale = pannelloDaScuotere.anchoredPosition;
        float tempoTrascorso = 0f;
        while (tempoTrascorso < durata)
        {
            pannelloDaScuotere.anchoredPosition = posOriginale +
                new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * intensita;
            tempoTrascorso += Time.deltaTime;
            yield return null;
        }
        pannelloDaScuotere.anchoredPosition = posOriginale;
    }

    IEnumerator MostraDebriefing()
    {
        if (testoDebriefing == null)
        {
            yield return new WaitForSeconds(1f);
            yield break;
        }
        foreach (char carattere in fraseDebriefing)
        {
            testoDebriefing.text += carattere;
            yield return new WaitForSeconds(0.04f);
        }
        yield return Livello2Manager.AnimazioneIngressoLivello.AttendiContinuazione(testoDebriefing);
    }

    IEnumerator FlashRosso(Image bottoneImg, Color coloreOriginale)
    {
        if (bottoneImg == null) yield break;
        bottoneImg.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        bottoneImg.color = coloreOriginale;
        yield return new WaitForSeconds(0.15f);
        bottoneImg.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        bottoneImg.color = coloreOriginale;
    }

    IEnumerator RespiroVerdeSubmit()
    {
        if (immagineBottoneSubmit == null) yield break;
        while (giocoFinito)
        {
            float t = (Mathf.Sin(Time.time * 4f) + 1f) / 2f;
            immagineBottoneSubmit.color = Color.Lerp(coloreOriginaleSubmit, Color.green, t);
            yield return null;
        }
    }

    public void ApriHelp()
    {
        GameAnalytics.RegistraAiuto();
        if (inTransizione) return;
        if (pannelloHelp == null || testoHelp == null) return;

        switch (taskCorrente)
        {
            case StatoTask.Facile:
                testoHelp.text = "MANUALE 2020+ - FASE 1 (La fine della sintassi)\n\nGUIDA:\nUsa il linguaggio naturale per chiedere la risoluzione del problema. Non preoccuparti del codice.\n\nANALISI COGNITIVA:\nIn questa era, i Large Language Models (LLM) hanno azzerato il 'Carico Cognitivo Estraneo' (ricordarsi punti e virgola o parole chiave di sistema). L'attenzione si sposta interamente sul problema logico.";
                break;
            case StatoTask.Media:
                testoHelp.text = "MANUALE 2020+ - FASE 2 (L'invisibilità dell'Edge Case)\n\nGUIDA:\nChiedi all'IA di dividere, ma ricordale espressamente cosa fare in caso di errore.\n\nANALISI COGNITIVA:\nL'IA è condiscendente. Se le chiedi una funzione base, te la dà, omettendo la sicurezza del codice. Il 'Carico Cognitivo Intrinseco' (la difficoltà reale del problema) ora consiste nel prevedere gli errori e comunicarli alla macchina in anticipo.";
                break;
            case StatoTask.Difficile:
                testoHelp.text = "MANUALE 2020+ - FASE 3 (Il Prompt Engineering)\n\nGUIDA:\nDefinisci vincoli esatti per il ciclo iterativo, inserendo numeri o limiti.\n\nANALISI COGNITIVA:\nIl linguaggio naturale è ambiguo, mentre il codice era deterministico. La sfida suprema del programmatore moderno (Prompt Engineer) è usare l'italiano o l'inglese con la stessa precisione chirurgica che si usava per il C++ o il Java, per non far deragliare l'AI.";
                break;
        }
        if (animazioneHelp != null) StopCoroutine(animazioneHelp);
        MenuManager.ConfiguraTestoAccessibilitaCompatto(testoHelp);
        MenuManager.ConfiguraPannelloHelpResponsive(pannelloHelp, testoHelp);
        animazioneHelp = StartCoroutine(MenuManager.AnimaPannelloHelp(pannelloHelp, true));
    }

    // ==========================================
    // RITORNO AL MENU PRINCIPALE CON ANIMAZIONE
    // ==========================================
    public void TornaAlMenu()
    {
        // Se c'è già un'animazione in corso o il gioco è finito, ignora il clic
        if (inTransizione) return;

        StartCoroutine(EffettoFadeMenu());
    }

    IEnumerator EffettoFadeMenu()
    {
        inTransizione = true;

        if (pannelloTransizione != null)
        {
            pannelloTransizione.gameObject.SetActive(true);
            pannelloTransizione.raycastTarget = true; // Blocca i clic sullo schermo

            // 1. Inizia NERO TRASPARENTE (alpha = 0)
            pannelloTransizione.color = new Color(0f, 0f, 0f, 0f);

            float durataFade = 1.0f; // Durata del caricamento (1 secondo)
            float tempoInizio = Time.time;

            while (Time.time < tempoInizio + durataFade)
            {
                float t = (Time.time - tempoInizio) / durataFade;
                // 2. L'alpha sale gradualmente con 't'
                pannelloTransizione.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t));
                yield return null;
            }

            // 3. Finisce NERO OPACO (alpha = 1)
            pannelloTransizione.color = new Color(0f, 0f, 0f, 1f);
        }

        yield return new WaitForSeconds(0.2f); // Piccola pausa scenica prima di caricare
        SceneManager.LoadScene("Menu");
    }

    public void ChiudiHelp()
    {
        if (pannelloHelp == null) return;
        if (animazioneHelp != null) StopCoroutine(animazioneHelp);
        animazioneHelp = StartCoroutine(MenuManager.AnimaPannelloHelp(pannelloHelp, false));
    }
}