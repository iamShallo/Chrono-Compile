using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Livello1Manager : MonoBehaviour
{
    public enum StatoTask { Facile, Media, Difficile }

    [Header("Impostazioni Livello")]
    public StatoTask taskCorrente = StatoTask.Facile;
    public TextMeshProUGUI schermoTerminale;
    public TextMeshProUGUI testoObiettivo;

    [Header("Barra e Transizione")]
    public Image barraTemporaleFill;
    public GameObject contenitoreBarraTemporale;
    public GameObject contenitoreObiettivo;
    public Image pannelloTransizione;
    public Sprite fotoPeriodo;
    [TextArea] public string fonteFotoPeriodo = "toscodata";

    [Header("Pulsante SUBMIT")]
    public Button bottoneSubmit;
    public Image immagineBottoneSubmit;
    private Color coloreOriginaleSubmit;
    private Coroutine lampeggioVerdeCoroutine;
    private bool livelloCompletato = false;
    private int iterazioniCicloCompletate = 0;
    private int indiceSchedaMostrata = 0;
    private int indiceSchedaSelezionata = -1;
    private int indiceSchedaInserita = -1;
    private GameObject pannelloSelezioneScheda;
    private Image anteprimaScheda;
    private Outline contornoAnteprimaScheda;
    private TextMeshProUGUI testoDettaglioScheda;
    private Button bottoneInserisciScheda;
    private TextMeshProUGUI testoBottoneInserisciScheda;

    [Header("Leve di Comando")]
    public Toggle levaStatus;
    public Toggle levaPower;
    public Toggle levaInputA;
    public Toggle levaInputB;
    public Toggle levaProcess;
    public Toggle levaOutput;
    public Toggle levaLoopExecute;
    [Header("Scheda Perforata")]
    public Image immagineSfondoScheda;
    public Sprite sfondoNoScheda;
    public Sprite sfondoSchedaInserita;
    public Sprite[] schedePerforate;
    public Button bottoneScheda;

    [Header("Sistema Help")]
    public GameObject pannelloHelp;
    public TextMeshProUGUI testoHelp;
    public GameObject pannelloAchievement;
    public TextMeshProUGUI testoAchievement;

    [Header("Effetto Shake")]
    public RectTransform pannelloDaScuotere;

    [Header("Debriefing")]
    public TextMeshProUGUI testoDebriefing;
    [TextArea] public string fraseDebriefing = "Il calore delle valvole termoioniche si dissolve nel buio. L'umanità smette di piegare il metallo e inizia a forgiare il pensiero. Tra cavi, interruttori e schede perforate, la logica si prepara a farsi parola scritta.";

    private bool inTransizione = false;
    private bool powerEraAttivo = false;
    private Coroutine animazioneHelp;

    void Start()
    {
        if (pannelloAchievement == null) pannelloAchievement = pannelloHelp;
        if (testoAchievement == null) testoAchievement = testoHelp;
        AchievementNotification notificaAchievement = gameObject.AddComponent<AchievementNotification>();
        notificaAchievement.Configura(pannelloAchievement, testoAchievement);
        GameAnalytics.IniziaLivello(1);
        if (pannelloHelp != null)
            pannelloHelp.SetActive(false);

        if (barraTemporaleFill != null)
            barraTemporaleFill.fillAmount = 0f;

        if (immagineBottoneSubmit != null)
            coloreOriginaleSubmit = immagineBottoneSubmit.color;

        if (levaStatus != null)
        {
            levaStatus.interactable = false;
            levaStatus.SetIsOnWithoutNotify(false);
        }

        SpegniTutteLeLeveSenzaNotifica(false);
        if (levaPower != null)
            levaPower.onValueChanged.AddListener(OnPowerChanged);
        iterazioniCicloCompletate = 0;
        if (immagineSfondoScheda != null && sfondoNoScheda != null)
            immagineSfondoScheda.sprite = sfondoNoScheda;
        CreaInterfacciaScheda();
        AggiornaPopupObiettivo();
        AggiornaEtichetteLeve();

        if (schermoTerminale != null)
            schermoTerminale.text = "";

        // Avvia direttamente il Fade-In NERO all'inizio
        if (pannelloTransizione != null) StartCoroutine(EffettoFadeIn());
    }

    public void ValutaInterruttori()
    {
        if (schermoTerminale == null) return;

        if (inTransizione) return;

        if (levaPower == null || !levaPower.isOn)
        {
            schermoTerminale.text = "";
            powerEraAttivo = false;
            return;
        }

        if (!powerEraAttivo)
        {
            powerEraAttivo = true;
            StartCoroutine(EffettoSfarfallioValvole());
        }

        if (indiceSchedaInserita != IndiceSchedaRichiesta())
        {
            bool staUsandoLaMacchina =
                (levaInputA != null && levaInputA.isOn) ||
                (levaInputB != null && levaInputB.isOn) ||
                (levaProcess != null && levaProcess.isOn) ||
                (levaOutput != null && levaOutput.isOn);
            if (staUsandoLaMacchina)
            {
                string dettaglio = indiceSchedaInserita < 0
                    ? "Nessuna scheda inserita."
                    : "La scheda inserita non corrisponde alla fase corrente.";
                StartCoroutine(MostraErrore($"ERRORE LETTORE SCHEDE:\n{dettaglio} Il computer non riconosce i dati. Apri SCHEDA e inserisci quella corretta."));
            }
            else
            {
                MostraPromptSchedaRichiesta();
            }
            return;
        }

        switch (taskCorrente)
        {
            case StatoTask.Facile: GestisciTaskFacile(); break;
            case StatoTask.Media: GestisciTaskMedia(); break;
            case StatoTask.Difficile: GestisciTaskDifficile(); break;
        }
    }

    void OnPowerChanged(bool isOn)
    {
        ValutaInterruttori();
    }

    void OnDestroy()
    {
        if (levaPower != null)
            levaPower.onValueChanged.RemoveListener(OnPowerChanged);
    }

    void GestisciTaskFacile()
    {
        if (levaOutput.isOn && !levaProcess.isOn) { StartCoroutine(MostraErrore("[CHRONOS]: La scheda dati non puo' essere stampata prima dell'elaborazione. Aziona PROCESS.")); return; }
        if (levaProcess.isOn && (!levaInputA.isOn || !levaInputB.isOn)) { StartCoroutine(MostraErrore("[CHRONOS]: Dati incompleti. Servono entrambi gli operandi, A=12 e B=5.")); return; }
        if ((levaInputA.isOn || levaInputB.isOn) && !levaPower.isOn) { StartCoroutine(MostraErrore("ERRORE DI SISTEMA:\nCircuiti non alimentati. Accendi il POWER.")); return; }
        if (levaLoopExecute != null && levaLoopExecute.isOn) { StartCoroutine(MostraErrore("ERRORE:\nEXECUTE non appartiene a questa configurazione cablata.")); return; }

        if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn && levaOutput.isOn)
        {
            schermoTerminale.text = "[ENIAC — RICOSTRUZIONE DIDATTICA]\nScheda dati letta: A=12, B=5\nConfigurazione rappresentata dai comandi: ADD\nRisultato: 17\nOutput: risultato su scheda perforata\nNota: i collegamenti fisici non sono simulati.\n\nSUCCESS! PASSAGGIO ALLA FASE DI PROGRAMMA MEMORIZZATO...";
            StartCoroutine(FeedbackSuccessoVisivo());
            GameAnalytics.SbloccaAchievement(1, 1);
            StartCoroutine(AvanzaBarraTemporale(0.33f));
            StartCoroutine(PassaggioFase(StatoTask.Media, 9f));
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn)
        {
            schermoTerminale.text = "[ENIAC — RICOSTRUZIONE DIDATTICA]\nScheda dati letta: A=12, B=5\nComando rappresentato: ADD\nRisultato: 17\nNota: i collegamenti fisici non sono simulati.\n\n> AZIONE: Aziona OUTPUT per produrre una scheda perforata con il risultato.";
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn)
        {
            schermoTerminale.text = "[DATI LETTI]\nA=12, B=5\n\n> AZIONE: Aziona PROCESS per elaborare i dati.";
        }
        else if (levaPower.isOn && (levaInputA.isOn || levaInputB.isOn))
        {
            schermoTerminale.text = "[CONFIGURAZIONE INCOMPLETA]\nIn attesa della scheda dati completa: sono necessari A e B.";
        }
        else if (levaPower.isOn)
        {
            schermoTerminale.text = "[ENIAC — RICOSTRUZIONE DIDATTICA]\nScheda dati dell'esercizio riconosciuta. POWER attivo.\n\n> AZIONE: Carica INPUT A e INPUT B.";
        }
        else
        {
            schermoTerminale.text = "[DISPLAY: ONLINE]\nATTENZIONE: Macchina spenta.\n\n> AZIONE: Alimenta il calcolatore azionando POWER.";
        }
    }

    void GestisciTaskMedia()
    {
        if (levaLoopExecute != null && levaLoopExecute.isOn) { StartCoroutine(MostraErrore("ERRORE:\nEXECUTE non appartiene a questa fase.")); return; }
        if (levaOutput.isOn) { StartCoroutine(MostraErrore("ERRORE:\nLa seconda fase conserva il programma in memoria. Completa prima LOAD, ADD e STORE; non usare OUTPUT.")); return; }
        if (levaProcess.isOn && (!levaInputA.isOn || !levaInputB.isOn)) { StartCoroutine(MostraErrore("ERRORE:\nLe celle di memoria devono contenere prima le parole del programma.")); return; }
        if ((levaInputA.isOn || levaInputB.isOn) && !levaPower.isOn) { StartCoroutine(MostraErrore("ERRORE:\nManca l'energia principale (POWER).")); return; }

        if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn)
        {
            schermoTerminale.text = "[PROGRAMMA IN MEMORIA — MODELLO DIDATTICO]\n0: LOAD A\n1: ADD B\n2: STORE R\n3: STOP\nLa scheda selezionata è un ausilio del gioco;\nle istruzioni sono mostrate in forma mnemonica.\n\nSUCCESS! PASSAGGIO ALL'ESERCIZIO SULLA RIPETIZIONE...";
            StartCoroutine(FeedbackSuccessoVisivo());
            GameAnalytics.SbloccaAchievement(1, 2);
            StartCoroutine(AvanzaBarraTemporale(0.66f));
            StartCoroutine(PassaggioFase(StatoTask.Difficile, 9f));
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn)
        {
            schermoTerminale.text = "[PROGRAMMA IN MEMORIA — MODELLO DIDATTICO]\nLOAD A / ADD B / STORE R / STOP\nScheda selezionata: ausilio del gioco.\nIstruzioni in forma mnemonica.\n\n> AZIONE: Attiva PROCESS per eseguire il programma.";
        }
        else if (levaPower.isOn)
        {
            schermoTerminale.text = "[FASE 2: PROGRAMMA MEMORIZZATO]\nInserisci la scheda-guida, poi carica i dati e attiva PROCESS.";
        }
        else
        {
            schermoTerminale.text = "[DISPLAY: ONLINE]\nAttiva il POWER per accedere alla memoria digitale semplificata.";
        }
    }

    void GestisciTaskDifficile()
    {
        if (levaLoopExecute != null && levaLoopExecute.isOn)
        {
            StartCoroutine(MostraErrore("ERRORE:\nIl ciclo si completa manualmente. EXECUTE non avvia un'animazione automatica."));
            levaLoopExecute.SetIsOnWithoutNotify(false);
            return;
        }

        if (levaProcess.isOn && (!levaInputA.isOn || !levaInputB.isOn)) { StartCoroutine(MostraErrore("ERRORE: Dati di input mancanti.")); return; }
        if ((levaInputA.isOn || levaInputB.isOn) && !levaPower.isOn) { StartCoroutine(MostraErrore("ERRORE: Sistema non alimentato.")); return; }

        if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn &&
            levaProcess.isOn && levaOutput.isOn)
        {
            CompletaIterazioneManualmente();
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn)
        {
            schermoTerminale.text = "[ESERCIZIO SULLA RIPETIZIONE — MODELLO DIDATTICO]\nRipeti 3 volte:\nattiva INPUT A e INPUT B, poi PROCESS e OUTPUT.\n\n> AZIONE: Aziona OUTPUT per completare questa iterazione.";
        }
        else if (levaPower.isOn)
        {
            schermoTerminale.text = "[FASE 3: RIPETIZIONE MANUALE]\nAttiva INPUT A e INPUT B, poi PROCESS e OUTPUT.";
        }
        else
        {
            schermoTerminale.text = "[ESERCIZIO SULLA RIPETIZIONE — MODELLO DIDATTICO]\nAttiva POWER, poi inserisci i dati e ripeti manualmente i comandi.";
        }
    }

    void CompletaIterazioneManualmente()
    {
        iterazioniCicloCompletate++;
        levaInputA.SetIsOnWithoutNotify(false);
        levaInputB.SetIsOnWithoutNotify(false);
        levaProcess.SetIsOnWithoutNotify(false);
        levaOutput.SetIsOnWithoutNotify(false);
        int valoreContatore = iterazioniCicloCompletate * 5;

        if (iterazioniCicloCompletate < 3)
        {
            schermoTerminale.text = $"[RIPETIZIONE MANUALE: ITERAZIONE {iterazioniCicloCompletate} DI 3]\nTotale parziale: {valoreContatore}\n\n> AZIONE: Ripeti INPUT A, INPUT B, PROCESS e OUTPUT.";
            StartCoroutine(FeedbackSuccessoVisivo());
            StartCoroutine(AvanzaBarraTemporale(0.66f + (iterazioniCicloCompletate * 0.11f)));
            return;
        }

        StartCoroutine(AvanzaBarraTemporale(1f));
        livelloCompletato = true;
        GameAnalytics.CompletaLivello(1);
        GameAnalytics.SbloccaAchievement(1, 3);
        schermoTerminale.text = "[ESERCIZIO DI RIPETIZIONE COMPLETATO]\nTotali parziali: 5 -> 10 -> 15\nRisultato finale: 15\nOutput: emesso dopo la terza iterazione manuale\n\n>>> LIVELLO COMPLETATO.\n<color=#00FF66>PREMI SUBMIT PER CONTINUARE.</color>";
        StartCoroutine(FeedbackSuccessoVisivo());

        if (immagineBottoneSubmit != null)
            lampeggioVerdeCoroutine = StartCoroutine(RespiroVerdeContinuo());
    }

    public void CliccatoSubmit()
    {
        if (inTransizione && !livelloCompletato) return;

        if (!livelloCompletato)
        {
            StartCoroutine(FlashErroreRosso());
        }
        else
        {
            if (lampeggioVerdeCoroutine != null) StopCoroutine(lampeggioVerdeCoroutine);
            if (immagineBottoneSubmit != null) immagineBottoneSubmit.color = Color.green;

            StartCoroutine(EffettoViaggioNelTempo());
        }
    }

    IEnumerator FlashErroreRosso()
    {
        if (immagineBottoneSubmit == null) yield break;
        immagineBottoneSubmit.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        immagineBottoneSubmit.color = coloreOriginaleSubmit;
        yield return new WaitForSeconds(0.1f);
        immagineBottoneSubmit.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        immagineBottoneSubmit.color = coloreOriginaleSubmit;
    }

    IEnumerator RespiroVerdeContinuo()
    {
        if (immagineBottoneSubmit == null) yield break;
        while (livelloCompletato)
        {
            float t = (Mathf.Sin(Time.time * 4f) + 1f) / 2f;
            immagineBottoneSubmit.color = Color.Lerp(coloreOriginaleSubmit, Color.green, t);
            yield return null;
        }
    }

    // Animazione di Vittoria e cambio livello
    IEnumerator EffettoViaggioNelTempo()
    {
        inTransizione = true;
        if (testoDebriefing != null) testoDebriefing.text = "";
        schermoTerminale.text = "[TIME JUMP SEQUENCE INITIATED]\nTRASFERIMENTO DATI NELLA MEMORIA MAGNETICA...";

        if (bottoneSubmit != null) bottoneSubmit.gameObject.SetActive(false);
        if (contenitoreBarraTemporale != null) contenitoreBarraTemporale.SetActive(false);
        if (contenitoreObiettivo != null) contenitoreObiettivo.SetActive(false);

        if (pannelloTransizione != null)
        {
            pannelloTransizione.gameObject.SetActive(true);
            pannelloTransizione.raycastTarget = true;
            pannelloTransizione.color = new Color(0f, 0f, 0f, 0f);

            float durataFade = 2.5f;
            float tempoInizio = Time.time;

            while (Time.time < tempoInizio + durataFade)
            {
                float t = (Time.time - tempoInizio) / durataFade;
                pannelloTransizione.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t));
                yield return null;
            }
            pannelloTransizione.color = new Color(0f, 0f, 0f, 1f);
        }

        yield return StartCoroutine(MostraDebriefing());
        SceneManager.LoadScene("LV2");
    }

    // Fade-in nero iniziale
    IEnumerator EffettoFadeIn()
    {
        inTransizione = true;
        yield return Livello2Manager.AnimazioneIngressoLivello.Esegui(
            pannelloTransizione,
            fotoPeriodo,
            "Anni 40 — Nel silenzio delle sale di calcolo, i primi computer elettronici occupano intere stanze. È qui che il futuro inizia a prendere forma.",
            false,
            fonteFotoPeriodo);
        inTransizione = false;
        if (levaPower != null && levaPower.isOn)
            ValutaInterruttori();
    }

    IEnumerator AvanzaBarraTemporale(float targetValue)
    {
        if (barraTemporaleFill == null) yield break;
        float tempoInizio = Time.time;
        float valoreIniziale = barraTemporaleFill.fillAmount;
        float durataAnimazione = 1.5f;

        while (Time.time < tempoInizio + durataAnimazione)
        {
            float t = (Time.time - tempoInizio) / durataAnimazione;
            barraTemporaleFill.fillAmount = Mathf.Lerp(valoreIniziale, targetValue, t);
            yield return null;
        }
        barraTemporaleFill.fillAmount = targetValue;
    }

    IEnumerator MostraErrore(string messaggioErrore)
    {
        inTransizione = true;
        GameAnalytics.RegistraErrore();
        StartCoroutine(EffettoScreenShake());
        SpegniTutteLeLeveSenzaNotifica(true);
        schermoTerminale.text = messaggioErrore + "\n\n[RESETTING CIRCUITI]";
        Color coloreOriginale = schermoTerminale != null ? schermoTerminale.color : Color.white;
        if (schermoTerminale != null) schermoTerminale.color = new Color(1f, 0.1f, 0.1f, coloreOriginale.a);
        yield return new WaitForSeconds(0.35f);
        if (schermoTerminale != null) schermoTerminale.color = coloreOriginale;
        yield return new WaitForSeconds(3.65f);
        if (levaPower != null && levaPower.isOn)
            MostraPromptSchedaRichiesta();
        else
            schermoTerminale.text = "[DISPLAY: ONLINE]\nATTENZIONE: Macchina spenta.\n\nAZIONA POWER.";
        inTransizione = false;
    }

    IEnumerator FeedbackSuccessoVisivo()
    {
        if (schermoTerminale == null) yield break;

        Color coloreOriginale = schermoTerminale.color;
        RectTransform rettangolo = schermoTerminale.rectTransform;
        Vector3 scalaOriginale = rettangolo.localScale;
        float tempo = 0f;
        const float durata = 0.45f;

        while (tempo < durata)
        {
            tempo += Time.deltaTime;
            float t = Mathf.Clamp01(tempo / durata);
            float impulso = Mathf.Sin(t * Mathf.PI);
            schermoTerminale.color = Color.Lerp(coloreOriginale, new Color(0.35f, 1f, 0.55f, coloreOriginale.a), impulso);
            rettangolo.localScale = scalaOriginale * (1f + impulso * 0.035f);
            yield return null;
        }

        schermoTerminale.color = coloreOriginale;
        rettangolo.localScale = scalaOriginale;
    }

    IEnumerator EffettoSfarfallioValvole()
    {
        if (schermoTerminale == null) yield break;
        Color coloreOriginale = schermoTerminale.color;
        for (int i = 0; i < 4; i++)
        {
            schermoTerminale.color = new Color(coloreOriginale.r, coloreOriginale.g, coloreOriginale.b, Random.Range(0.1f, 0.4f));
            yield return new WaitForSeconds(0.05f);
            schermoTerminale.color = coloreOriginale;
            yield return new WaitForSeconds(0.05f);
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

        yield return Livello2Manager.AnimazioneIngressoLivello.ScriviTestoDebriefing(testoDebriefing, fraseDebriefing);
        yield return Livello2Manager.AnimazioneIngressoLivello.AttendiContinuazione(testoDebriefing);
    }

    IEnumerator PassaggioFase(StatoTask nuovaFase, float tempoAttesa)
    {
        inTransizione = true;
        yield return new WaitForSeconds(tempoAttesa);
        taskCorrente = nuovaFase;
        EspelliSchedaInserita();
        if (nuovaFase == StatoTask.Difficile)
            iterazioniCicloCompletate = 0;
        AggiornaPopupObiettivo();
        AggiornaEtichetteLeve();
        SpegniTutteLeLeveSenzaNotifica(true);
        schermoTerminale.text = (levaPower != null && levaPower.isOn)
            ? "[DISPLAY: ONLINE]\nPOWER: ATTIVO\n\nInserisci la scheda perforata corretta per questa fase."
            : "[DISPLAY: ONLINE]\nATTENZIONE: Macchina spenta.\n\nAZIONA POWER.";
        inTransizione = false;
    }

    void EspelliSchedaInserita()
    {
        indiceSchedaInserita = -1;
        indiceSchedaSelezionata = -1;
        indiceSchedaMostrata = Mathf.Clamp(IndiceSchedaRichiesta(), 0, 2);
        if (immagineSfondoScheda != null && sfondoNoScheda != null)
            immagineSfondoScheda.sprite = sfondoNoScheda;
        if (pannelloSelezioneScheda != null)
            pannelloSelezioneScheda.SetActive(false);
        AggiornaAnteprimaScheda();
    }

    void AggiornaEtichetteLeve()
    {
        ImpostaEtichettaLeva(levaInputA, taskCorrente == StatoTask.Facile ? "INPUT A" : taskCorrente == StatoTask.Media ? "LOAD A" : "INPUT A");
        ImpostaEtichettaLeva(levaInputB, taskCorrente == StatoTask.Facile ? "INPUT B" : taskCorrente == StatoTask.Media ? "ADD B" : "INPUT B");
        ImpostaEtichettaLeva(levaProcess, "PROCESS");
        ImpostaEtichettaLeva(levaOutput, taskCorrente == StatoTask.Facile ? "SCHEDE USCITA" : taskCorrente == StatoTask.Media ? "RISERVATO" : "OUTPUT");
        ImpostaEtichettaLeva(levaLoopExecute, "NON USATO");
    }

    void ImpostaEtichettaLeva(Toggle leva, string testo)
    {
        if (leva == null) return;
        TextMeshProUGUI etichetta = leva.GetComponentInChildren<TextMeshProUGUI>(true);
        if (etichetta != null) etichetta.text = testo;
    }

    int IndiceSchedaRichiesta()
    {
        switch (taskCorrente)
        {
            case StatoTask.Facile: return 0;
            case StatoTask.Media: return 1;
            case StatoTask.Difficile: return 2;
            default: return -1;
        }
    }

    string NomeScheda(int indice)
    {
        switch (indice)
        {
            case 0: return "Scheda 1";
            case 1: return "Scheda 2";
            case 2: return "Scheda 3";
            default: return "Nessuna scheda";
        }
    }

    void MostraPromptSchedaRichiesta()
    {
        if (schermoTerminale == null) return;

        string schedaRichiesta = NomeScheda(IndiceSchedaRichiesta());
        if (indiceSchedaInserita < 0)
            schermoTerminale.text = GameLocalization.TraduciSeNecessario(
                $"[LETTORE SCHEDE: VUOTO]\nIl computer non può elaborare i dati senza una scheda.\n\n> AZIONE: Premi SCHEDA, scegli {schedaRichiesta} e premi INSERIRE.");
        else
            schermoTerminale.text = GameLocalization.TraduciSeNecessario(
                $"[SCHEDA NON RICONOSCIUTA]\n{NomeScheda(indiceSchedaInserita)} non è valida per questa fase.\n\n> AZIONE: Rimuovila e inserisci {schedaRichiesta}.");
    }

    void CreaInterfacciaScheda()
    {
        if (schedePerforate == null || schedePerforate.Length != 3 ||
            schedePerforate[0] == null || schedePerforate[1] == null || schedePerforate[2] == null ||
            sfondoNoScheda == null || sfondoSchedaInserita == null || immagineSfondoScheda == null)
        {
            Debug.LogError("Lettore schede LV1 non configurato: assegna i tre sprite delle schede, entrambi gli sfondi e l'immagine di sfondo.", this);
        }

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Impossibile creare il lettore schede: Canvas non trovato.", this);
            return;
        }

        if (bottoneScheda == null)
        {
            foreach (Button bottone in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                TextMeshProUGUI etichetta = bottone.GetComponentInChildren<TextMeshProUGUI>(true);
                if (bottone.gameObject.name == "Scheda" ||
                    (etichetta != null && etichetta.text.Trim().Equals("Scheda", System.StringComparison.OrdinalIgnoreCase)))
                {
                    bottoneScheda = bottone;
                    break;
                }
            }
        }

        if (bottoneScheda != null)
        {
            bottoneScheda.onClick.RemoveListener(ApriSelettoreScheda);
            bottoneScheda.onClick.AddListener(ApriSelettoreScheda);
        }
        else
        {
            Debug.LogWarning("Pulsante Scheda non assegnato: creo un pulsante di riserva. Collega il pulsante Scheda del Canvas nel campo Bottone Scheda.", this);
            GameObject bottoneApri = CreaBottoneUI(canvas.transform, "Scheda", "SCHEDA", new Vector2(0.8f, 0.14f), new Vector2(210f, 64f));
            bottoneScheda = bottoneApri.GetComponent<Button>();
            bottoneScheda.onClick.AddListener(ApriSelettoreScheda);
        }

        pannelloSelezioneScheda = CreaElementoUI("PannelloSelezioneScheda", canvas.transform, typeof(Image));
        RectTransform pannelloRect = pannelloSelezioneScheda.GetComponent<RectTransform>();
        pannelloRect.anchorMin = Vector2.zero;
        pannelloRect.anchorMax = Vector2.one;
        pannelloRect.offsetMin = Vector2.zero;
        pannelloRect.offsetMax = Vector2.zero;
        pannelloSelezioneScheda.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.82f);

        GameObject finestra = CreaElementoUI("FinestraSelezioneScheda", pannelloSelezioneScheda.transform, typeof(Image));
        RectTransform finestraRect = finestra.GetComponent<RectTransform>();
        ImpostaRect(finestraRect, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1120f, 730f));
        finestra.GetComponent<Image>().color = new Color(0.31f, 0.20f, 0.13f, 0.98f);

        CreaTestoUI(finestra.transform, "TitoloSelezioneScheda", "LETTORE DI SCHEDE PERFORATE", new Vector2(0.5f, 0.91f), new Vector2(0f, 0f), new Vector2(900f, 56f), 32f);
        CreaTestoUI(finestra.transform, "IstruzioniSelezioneScheda", "Usa le frecce per sfogliare. Tocca la scheda per selezionarla, poi premi INSERIRE.", new Vector2(0.5f, 0.83f), new Vector2(0f, 0f), new Vector2(960f, 44f), 20f);

        anteprimaScheda = CreaImmagineUI("AnteprimaScheda", finestra.transform, Vector2.zero);
        ImpostaRect(anteprimaScheda.rectTransform, new Vector2(0.5f, 0.53f), Vector2.zero, new Vector2(820f, 410f));
        anteprimaScheda.preserveAspect = true;
        anteprimaScheda.raycastTarget = true;
        Button selezionaAnteprima = anteprimaScheda.gameObject.AddComponent<Button>();
        selezionaAnteprima.targetGraphic = anteprimaScheda;
        selezionaAnteprima.transition = Selectable.Transition.None;
        selezionaAnteprima.onClick.AddListener(SelezionaSchedaCorrente);
        contornoAnteprimaScheda = anteprimaScheda.gameObject.AddComponent<Outline>();
        contornoAnteprimaScheda.effectColor = new Color(1f, 0.8f, 0.2f, 1f);
        contornoAnteprimaScheda.effectDistance = new Vector2(5f, 5f);
        contornoAnteprimaScheda.enabled = false;

        GameObject precedente = CreaBottoneUI(finestra.transform, "SchedaPrecedente", "<", new Vector2(0.08f, 0.53f), new Vector2(82f, 82f));
        precedente.GetComponent<Button>().onClick.AddListener(() => CambiaScheda(-1));
        GameObject successiva = CreaBottoneUI(finestra.transform, "SchedaSuccessiva", ">", new Vector2(0.92f, 0.53f), new Vector2(82f, 82f));
        successiva.GetComponent<Button>().onClick.AddListener(() => CambiaScheda(1));

        testoDettaglioScheda = CreaTestoUI(finestra.transform, "DettaglioScheda", "", new Vector2(0.5f, 0.22f), Vector2.zero, new Vector2(850f, 54f), 24f);
        GameObject bottoneInserisci = CreaBottoneUI(finestra.transform, "BottoneInserisciScheda", "INSERIRE", new Vector2(0.5f, 0.105f), new Vector2(280f, 66f));
        bottoneInserisciScheda = bottoneInserisci.GetComponent<Button>();
        testoBottoneInserisciScheda = bottoneInserisci.GetComponentInChildren<TextMeshProUGUI>();
        bottoneInserisciScheda.onClick.AddListener(InserisciORimuoviScheda);

        GameObject chiudi = CreaBottoneUI(finestra.transform, "BottoneChiudiSchede", "CHIUDI", new Vector2(0.9f, 0.105f), new Vector2(180f, 60f));
        chiudi.GetComponent<Button>().onClick.AddListener(() => pannelloSelezioneScheda.SetActive(false));

        pannelloSelezioneScheda.SetActive(false);
        AggiornaAnteprimaScheda();
    }

    GameObject CreaElementoUI(string nome, Transform genitore, params System.Type[] componenti)
    {
        GameObject elemento = new GameObject(nome, componenti);
        elemento.layer = 5;
        elemento.transform.SetParent(genitore, false);
        elemento.transform.SetAsLastSibling();
        return elemento;
    }

    Image CreaImmagineUI(string nome, Transform genitore, Vector2 posizione)
    {
        GameObject elemento = CreaElementoUI(nome, genitore, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = elemento.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posizione;
        return elemento.GetComponent<Image>();
    }

    GameObject CreaBottoneUI(Transform genitore, string nome, string testo, Vector2 ancora, Vector2 dimensione)
    {
        GameObject elemento = CreaElementoUI(nome, genitore, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        RectTransform rect = elemento.GetComponent<RectTransform>();
        rect.anchorMin = ancora;
        rect.anchorMax = ancora;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = dimensione;
        Image immagine = elemento.GetComponent<Image>();
        immagine.color = new Color(0.38f, 0.25f, 0.16f, 0.98f);
        Button bottone = elemento.GetComponent<Button>();
        bottone.targetGraphic = immagine;
        ColorBlock colori = bottone.colors;
        colori.normalColor = Color.white;
        colori.highlightedColor = new Color(0.55f, 0.37f, 0.24f, 1f);
        colori.pressedColor = new Color(0.25f, 0.16f, 0.1f, 1f);
        bottone.colors = colori;
        CreaTestoUI(elemento.transform, "Etichetta", testo, new Vector2(0.5f, 0.5f), Vector2.zero, dimensione - new Vector2(12f, 8f), 22f);
        return elemento;
    }

    TextMeshProUGUI CreaTestoUI(Transform genitore, string nome, string testo, Vector2 ancora, Vector2 posizione, Vector2 dimensione, float grandezza)
    {
        GameObject elemento = CreaElementoUI(nome, genitore, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform rect = elemento.GetComponent<RectTransform>();
        rect.anchorMin = ancora;
        rect.anchorMax = ancora;
        rect.anchoredPosition = posizione;
        rect.sizeDelta = dimensione;
        TextMeshProUGUI componenteTesto = elemento.GetComponent<TextMeshProUGUI>();
        componenteTesto.text = GameLocalization.TraduciSeNecessario(testo);
        componenteTesto.font = TMP_Settings.defaultFontAsset;
        componenteTesto.fontSize = grandezza;
        componenteTesto.color = Color.white;
        componenteTesto.alignment = TextAlignmentOptions.Center;
        componenteTesto.enableAutoSizing = true;
        componenteTesto.fontSizeMin = Mathf.Max(12f, grandezza * 0.65f);
        componenteTesto.fontSizeMax = grandezza;
        componenteTesto.raycastTarget = false;
        return componenteTesto;
    }

    void ImpostaRect(RectTransform rect, Vector2 ancora, Vector2 posizione, Vector2 dimensione)
    {
        rect.anchorMin = ancora;
        rect.anchorMax = ancora;
        rect.anchoredPosition = posizione;
        rect.sizeDelta = dimensione;
    }

    void ApriSelettoreScheda()
    {
        if (taskCorrente != StatoTask.Facile && taskCorrente != StatoTask.Media && taskCorrente != StatoTask.Difficile)
            return;

        indiceSchedaSelezionata = -1;
        indiceSchedaMostrata = indiceSchedaInserita >= 0 ? indiceSchedaInserita : 0;
        pannelloSelezioneScheda.SetActive(true);
        AggiornaAnteprimaScheda();
    }

    void CambiaScheda(int direzione)
    {
        if (schedePerforate == null || schedePerforate.Length != 3) return;
        indiceSchedaMostrata = (indiceSchedaMostrata + direzione + schedePerforate.Length) % schedePerforate.Length;
        indiceSchedaSelezionata = -1;
        AggiornaAnteprimaScheda();
    }

    void SelezionaSchedaCorrente()
    {
        if (schedePerforate == null || schedePerforate.Length != 3 || anteprimaScheda == null || anteprimaScheda.sprite == null)
            return;
        indiceSchedaSelezionata = indiceSchedaMostrata;
        contornoAnteprimaScheda.enabled = true;
        testoDettaglioScheda.text = GameLocalization.TraduciSeNecessario(
            $"{NomeScheda(indiceSchedaSelezionata)} selezionata. Premi INSERIRE per caricarla.");
        AggiornaStatoBottoneScheda();
    }

    void AggiornaAnteprimaScheda()
    {
        if (anteprimaScheda == null || schedePerforate == null || schedePerforate.Length != 3)
            return;

        anteprimaScheda.sprite = schedePerforate[indiceSchedaMostrata];
        anteprimaScheda.preserveAspect = true;
        if (contornoAnteprimaScheda != null)
            contornoAnteprimaScheda.enabled = indiceSchedaSelezionata >= 0;
        if (testoDettaglioScheda != null)
            testoDettaglioScheda.text = GameLocalization.TraduciSeNecessario(indiceSchedaSelezionata >= 0
                ? $"{NomeScheda(indiceSchedaSelezionata)} selezionata. Premi INSERIRE per caricarla."
                : $"Scheda {indiceSchedaMostrata + 1} di {schedePerforate.Length}: tocca l'immagine per selezionarla.");
        AggiornaStatoBottoneScheda();
    }

    void AggiornaStatoBottoneScheda()
    {
        if (testoBottoneInserisciScheda != null)
            testoBottoneInserisciScheda.text = indiceSchedaInserita >= 0 ? "RIMUOVI SCHEDA" : "INSERIRE";
        if (bottoneInserisciScheda != null)
            bottoneInserisciScheda.interactable = indiceSchedaInserita >= 0 || indiceSchedaSelezionata >= 0;
    }

    void InserisciORimuoviScheda()
    {
        if (indiceSchedaInserita >= 0)
        {
            indiceSchedaInserita = -1;
            if (immagineSfondoScheda != null)
                immagineSfondoScheda.sprite = sfondoNoScheda;
            indiceSchedaSelezionata = -1;
            AggiornaAnteprimaScheda();
            if (levaPower != null && levaPower.isOn)
                MostraPromptSchedaRichiesta();
            return;
        }

        if (indiceSchedaSelezionata < 0)
        {
            testoDettaglioScheda.text = GameLocalization.TraduciSeNecessario(
                "Prima seleziona una scheda toccando la sua immagine.");
            return;
        }

        indiceSchedaInserita = indiceSchedaSelezionata;
        if (immagineSfondoScheda != null && sfondoSchedaInserita != null)
            immagineSfondoScheda.sprite = sfondoSchedaInserita;
        AggiornaStatoBottoneScheda();

        bool corretta = indiceSchedaInserita == IndiceSchedaRichiesta();
        testoDettaglioScheda.text = GameLocalization.TraduciSeNecessario(corretta
            ? $"{NomeScheda(indiceSchedaInserita)} inserita. La macchina può leggere i dati."
            : $"{NomeScheda(indiceSchedaInserita)} inserita, ma non è quella richiesta in questa fase.");
        if (levaPower != null && levaPower.isOn)
        {
            if (corretta)
                ValutaInterruttori();
            else
                MostraPromptSchedaRichiesta();
        }
    }

    void SpegniTutteLeLeveSenzaNotifica(bool mantieniPower = false)
    {
        if (levaPower != null && !mantieniPower) levaPower.SetIsOnWithoutNotify(false);
        if (levaInputA != null) levaInputA.SetIsOnWithoutNotify(false);
        if (levaInputB != null) levaInputB.SetIsOnWithoutNotify(false);
        if (levaProcess != null) levaProcess.SetIsOnWithoutNotify(false);
        if (levaOutput != null) levaOutput.SetIsOnWithoutNotify(false);
        if (levaLoopExecute != null) levaLoopExecute.SetIsOnWithoutNotify(false);
        if (levaStatus != null) levaStatus.SetIsOnWithoutNotify(false);
    }

    public void ApriHelp()
    {
        GameAnalytics.RegistraAiuto();
        if (inTransizione) return;

        if (pannelloHelp == null || testoHelp == null) return;

        switch (taskCorrente)
        {
            case StatoTask.Facile:
                testoHelp.text = "FASE 1 - ENIAC\n\nCOME COMPLETARE L'ATTIVITA':\nApri SCHEDA, seleziona la scheda dati dell'esercizio (Scheda 1) e premi INSERIRE. Accendi POWER, carica INPUT A e INPUT B, aziona PROCESS e poi OUTPUT. Il risultato è 17, stampato su una scheda perforata.\n\nCONTESTO STORICO E SEMPLIFICAZIONE:\nL'ENIAC veniva configurato collegando cavi e impostando interruttori; le schede perforate potevano essere usate per dati e risultati. Nel gioco i comandi rappresentano l'operazione, ma i collegamenti fisici non sono simulati. L'ENIAC non aveva uno schermo come quello mostrato: aggiunto per aiutarti a seguire le operazioni e comprendere i risultati. Il lettore e la scheda scelta sono ausili didattici.";
                break;
            case StatoTask.Media:
                testoHelp.text = "FASE 2 - PROGRAMMA IN MEMORIA\n\nCOME COMPLETARE L'ATTIVITA':\nApri SCHEDA, seleziona la scheda-guida dell'esercizio (Scheda 2) e premi INSERIRE. Carica i dati con LOAD A e ADD B, poi attiva PROCESS. Il modello esegue LOAD A, ADD B, STORE R e STOP.\n\nCONTESTO STORICO E SEMPLIFICAZIONE:\nIl Manchester Baby dimostrò il programma conservato in memoria insieme ai dati. Qui la scheda selezionata è un ausilio del gioco, non il supporto storico usato dal Baby; le istruzioni sono mnemoniche semplificate.";
                break;
            case StatoTask.Difficile:
                testoHelp.text = "FASE 3 - RIPETIZIONE MANUALE\n\nCOME COMPLETARE L'ATTIVITA':\nInserisci Scheda 3 e accendi POWER. Per ciascuna delle tre ripetizioni, attiva INPUT A e INPUT B, poi PROCESS e OUTPUT.\n\nCONTESTO STORICO E SEMPLIFICAZIONE:\nLe istruzioni di salto permettevano ai programmi memorizzati di ripetere sequenze. In questo gioco la ripetizione è attivata manualmente: la scheda è un supporto didattico, non un nastro perforato storico né un programma eseguito automaticamente.";
                break;
        }
        if (animazioneHelp != null) StopCoroutine(animazioneHelp);
        MenuManager.ConfiguraTestoAccessibilitaCompatto(testoHelp);
        MenuManager.ConfiguraPannelloHelpResponsive(pannelloHelp, testoHelp);
        animazioneHelp = StartCoroutine(MenuManager.AnimaPannelloHelp(pannelloHelp, true));
    }

    // Ritorno al menu sfumando a NERO
    public void TornaAlMenu()
    {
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

    void AggiornaPopupObiettivo()
    {
        if (testoObiettivo == null) return;

        switch (taskCorrente)
        {
            case StatoTask.Facile:
                testoObiettivo.text = "OBIETTIVO 1: ENIAC - RICOSTRUZIONE DIDATTICA\nInserisci la scheda dati Scheda 1. Accendi POWER, carica INPUT A e INPUT B, attiva PROCESS e poi OUTPUT per stampare il risultato su una scheda perforata.";
                break;
            case StatoTask.Media:
                testoObiettivo.text = "OBIETTIVO 2: PROGRAMMA IN MEMORIA\nInserisci la scheda-guida Scheda 2. Carica A e B e aziona PROCESS per eseguire LOAD/ADD/STORE/STOP in forma mnemonica.";
                break;
            case StatoTask.Difficile:
                testoObiettivo.text = "OBIETTIVO 3: RIPETIZIONE MANUALE\nInserisci Scheda 3 e accendi POWER. Per ciascuna ripetizione, attiva INPUT A e INPUT B, poi PROCESS e OUTPUT. Ripeti la sequenza tre volte.";
                break;
        }
    }
}