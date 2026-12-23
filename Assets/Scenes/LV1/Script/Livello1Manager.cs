using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Livello1Manager : MonoBehaviour
{
    const int AddendoA = 123456;
    const int AddendoB = 78901;
    const int IncrementoCiclo = 25000;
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
    private int indiceSchedaInserita = -1;
    private GameObject pannelloSelezioneScheda;
    private Image anteprimaScheda;
    private TextMeshProUGUI testoDettaglioScheda;
    private Button bottoneInserisciScheda;
    private TextMeshProUGUI testoBottoneInserisciScheda;
    private GameObject schedaRisultato;
    private RectTransform cartaRisultato;
    private TextMeshProUGUI testoRisultatoScheda;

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
    [TextArea] public string fraseDebriefing = "Salvare il programma in memoria eliminò il ricablaggio manuale, ma restavano limiti importanti: memoria ridotta, costi elevati e grande difficoltà nello scrivere istruzioni numeriche a basso livello. Per diffondere davvero i computer servivano linguaggi più vicini al modo di ragionare umano e un accesso più pratico alla macchina. Il problema fu affrontato con i terminali e il time-sharing, che permettevano a più utenti di collegarsi contemporaneamente allo stesso computer centrale, condividendone il tempo di elaborazione.";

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
        DisattivaRaycastClipboard();
        CreaTaccuinoTerminale();
        CreaLuciPannello();
        AggiornaPopupObiettivo();
        AggiornaEtichetteLeve();

        if (schermoTerminale != null)
            schermoTerminale.text = CostruisciTerminale();

        // Avvia direttamente il Fade-In NERO all'inizio
        if (pannelloTransizione != null) StartCoroutine(EffettoFadeIn());
    }

    void LateUpdate()
    {
        if (schermoTerminale == null) return;
        string pulito = Minimalizza(schermoTerminale.text);
        if (pulito != schermoTerminale.text) schermoTerminale.text = pulito;
    }

    // Il blocco appunti non e' piu un terminale: toglie intestazioni tra parentesi e prefissi di comando.
    static string Minimalizza(string t)
    {
        if (string.IsNullOrEmpty(t)) return t;
        t = System.Text.RegularExpressions.Regex.Replace(t, @"^\[(?![^\]]*(ITERAZIONE|ITERATION))[^\]\n]*\]\s*\n", "");
        t = System.Text.RegularExpressions.Regex.Replace(t, @"\n*\[RESETTING CIRCUIT[IS]\]", "");
        t = t.Replace("[CHRONOS]: ", "");
        t = System.Text.RegularExpressions.Regex.Replace(t, @"> (AZIONE|ACTION): ", "");
        return t;
    }

    static string Passo(bool fatto, string testo)
    {
        return (fatto ? "[x] " : "[ ] ") + GameLocalization.TraduciSeNecessario(testo);
    }

    // Elenco dei passi della fase con spunta e suggerimento sul prossimo da fare.
    string CostruisciTerminale()
    {
        bool scheda = indiceSchedaInserita == IndiceSchedaRichiesta();
        bool power = levaPower != null && levaPower.isOn;
        bool dati = levaInputA != null && levaInputA.isOn && levaInputB != null && levaInputB.isOn;
        bool process = levaProcess != null && levaProcess.isOn;
        bool output = levaOutput != null && levaOutput.isOn;
        int nScheda = IndiceSchedaRichiesta() + 1;

        string titolo;
        string passoProcess = "4. PROCESS: la macchina calcola";
        string suggerimentoProcess = "Ora: aziona PROCESS.";
        bool conOutput = true;
        switch (taskCorrente)
        {
            case StatoTask.Media:
                titolo = "Fase 2: esegui il programma in memoria";
                passoProcess = "4. PROCESS: esegue il programma";
                suggerimentoProcess = "Ora: aziona PROCESS (esegue LOAD A, ADD B, STORE R, STOP).";
                conOutput = false;
                break;
            case StatoTask.Difficile:
                titolo = $"Fase 3: ripetizione {Mathf.Min(iterazioniCicloCompletate + 1, 3)} di 3";
                break;
            default:
                titolo = "Fase 1: somma A=123456 e B=78901";
                break;
        }

        string passoDati = taskCorrente == StatoTask.Media ? "3. INPUT A e B in memoria" : "3. INPUT A e B caricati";
        var sb = new System.Text.StringBuilder();
        sb.Append(GameLocalization.TraduciSeNecessario(titolo)).Append('\n');
        sb.Append(Passo(scheda, $"1. Scheda {nScheda} nel lettore")).Append('\n');
        sb.Append(Passo(power, "2. POWER acceso")).Append('\n');
        sb.Append(Passo(dati, passoDati)).Append('\n');
        sb.Append(Passo(process, passoProcess)).Append('\n');
        if (conOutput) sb.Append(Passo(output, "5. OUTPUT: scheda perforata")).Append('\n');

        string suggerimento;
        if (!scheda) suggerimento = $"Ora: premi SCHEDA e inserisci Scheda {nScheda}.";
        else if (!power) suggerimento = "Ora: aziona POWER.";
        else if (!dati) suggerimento = "Ora: aziona INPUT A e INPUT B.";
        else if (!process) suggerimento = suggerimentoProcess;
        else suggerimento = "Ora: aziona OUTPUT, il risultato esce sulla scheda.";
        sb.Append('\n').Append(GameLocalization.TraduciSeNecessario(suggerimento));
        return sb.ToString();
    }

    public void ValutaInterruttori()
    {
        if (schermoTerminale == null) return;

        if (inTransizione) return;

        if (levaPower == null || !levaPower.isOn)
        {
            schermoTerminale.text = CostruisciTerminale();
            powerEraAttivo = false;
            return;
        }

        if (!powerEraAttivo)
        {
            powerEraAttivo = true;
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
                    ? "Nessuna scheda nel lettore."
                    : "Questa scheda non va bene per la fase.";
                StartCoroutine(MostraErrore($"Errore: scheda sbagliata.\n{dettaglio} Premi SCHEDA e inserisci quella richiesta."));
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
        if (levaOutput.isOn && !levaProcess.isOn) { StartCoroutine(MostraErrore("Errore: OUTPUT usato troppo presto.\nPrima la macchina deve calcolare: aziona PROCESS, poi OUTPUT.")); return; }
        if (levaProcess.isOn && (!levaInputA.isOn || !levaInputB.isOn)) { StartCoroutine(MostraErrore("Errore: mancano dei dati.\nPer calcolare servono sia INPUT A sia INPUT B.")); return; }
        if ((levaInputA.isOn || levaInputB.isOn) && !levaPower.isOn) { StartCoroutine(MostraErrore("Errore: macchina spenta.\nAccendi POWER prima di caricare i dati.")); return; }
        if (levaLoopExecute != null && levaLoopExecute.isOn) { StartCoroutine(MostraErrore("ERRORE:\nEXECUTE non appartiene a questa configurazione cablata.")); return; }

        if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn && levaOutput.isOn)
        {
            MostraSchedaRisultato(AddendoA + AddendoB);
            schermoTerminale.text = GameLocalization.TraduciSeNecessario("Fase 1 completata!\nLa scheda perforata contiene il risultato.\nPasso alla fase 2...");
            StartCoroutine(FlashTesto(new Color(0.05f, 0.6f, 0.2f)));
            GameAnalytics.SbloccaAchievement(1, 1);
            StartCoroutine(AvanzaBarraTemporale(0.33f));
            StartCoroutine(PassaggioFase(StatoTask.Media, 9f));
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn)
        {
            schermoTerminale.text = CostruisciTerminale();
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn)
        {
            schermoTerminale.text = CostruisciTerminale();
        }
        else if (levaPower.isOn && (levaInputA.isOn || levaInputB.isOn))
        {
            schermoTerminale.text = CostruisciTerminale();
        }
        else if (levaPower.isOn)
        {
            schermoTerminale.text = CostruisciTerminale();
        }
        else
        {
            schermoTerminale.text = CostruisciTerminale();
        }
    }

    void GestisciTaskMedia()
    {
        if (levaLoopExecute != null && levaLoopExecute.isOn) { StartCoroutine(MostraErrore("ERRORE:\nEXECUTE non appartiene a questa fase.")); return; }
        if (levaOutput.isOn) { StartCoroutine(MostraErrore("Errore: in questa fase non serve OUTPUT.\nIl programma è già in memoria: carica INPUT A e B e aziona PROCESS.")); return; }
        if (levaProcess.isOn && (!levaInputA.isOn || !levaInputB.isOn)) { StartCoroutine(MostraErrore("Errore: mancano dei dati.\nCarica INPUT A e INPUT B prima di PROCESS.")); return; }
        if ((levaInputA.isOn || levaInputB.isOn) && !levaPower.isOn) { StartCoroutine(MostraErrore("Errore: macchina spenta.\nAccendi POWER prima di caricare i dati.")); return; }

        if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn)
        {
            MostraSchedaRisultato(AddendoA + AddendoB, true);
            schermoTerminale.text = GameLocalization.TraduciSeNecessario("Fase 2 completata!\nIl programma ha eseguito LOAD A, ADD B, STORE R, STOP.\nPasso alla fase 3...");
            StartCoroutine(FlashTesto(new Color(0.05f, 0.6f, 0.2f)));
            GameAnalytics.SbloccaAchievement(1, 2);
            StartCoroutine(AvanzaBarraTemporale(0.66f));
            StartCoroutine(PassaggioFase(StatoTask.Difficile, 9f));
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn)
        {
            schermoTerminale.text = CostruisciTerminale();
        }
        else if (levaPower.isOn)
        {
            schermoTerminale.text = CostruisciTerminale();
        }
        else
        {
            schermoTerminale.text = CostruisciTerminale();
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

        if (levaProcess.isOn && (!levaInputA.isOn || !levaInputB.isOn)) { StartCoroutine(MostraErrore("Errore: mancano dei dati.\nCarica INPUT A e INPUT B prima di PROCESS.")); return; }
        if ((levaInputA.isOn || levaInputB.isOn) && !levaPower.isOn) { StartCoroutine(MostraErrore("Errore: macchina spenta.\nAccendi POWER prima di caricare i dati.")); return; }

        if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn &&
            levaProcess.isOn && levaOutput.isOn)
        {
            CompletaIterazioneManualmente();
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn)
        {
            schermoTerminale.text = CostruisciTerminale();
        }
        else if (levaPower.isOn)
        {
            schermoTerminale.text = CostruisciTerminale();
        }
        else
        {
            schermoTerminale.text = CostruisciTerminale();
        }
    }

    void CompletaIterazioneManualmente()
    {
        iterazioniCicloCompletate++;
        levaInputA.SetIsOnWithoutNotify(false);
        levaInputB.SetIsOnWithoutNotify(false);
        levaProcess.SetIsOnWithoutNotify(false);
        levaOutput.SetIsOnWithoutNotify(false);
        int valoreContatore = iterazioniCicloCompletate * IncrementoCiclo;
        MostraSchedaRisultato(valoreContatore);

        if (iterazioniCicloCompletate < 3)
        {
            schermoTerminale.text = GameLocalization.TraduciSeNecessario($"Ripetizione {iterazioniCicloCompletate} di 3 completata.") + "\n" + GameLocalization.TraduciSeNecessario("Ripeti la sequenza: INPUT A e B, PROCESS, OUTPUT.");
            StartCoroutine(FlashTesto(new Color(0.05f, 0.6f, 0.2f)));
            StartCoroutine(AvanzaBarraTemporale(0.66f + (iterazioniCicloCompletate * 0.11f)));
            return;
        }

        StartCoroutine(AvanzaBarraTemporale(1f));
        livelloCompletato = true;
        GameAnalytics.CompletaLivello(1);
        GameAnalytics.SbloccaAchievement(1, 3);
        schermoTerminale.text = GameLocalization.TraduciSeNecessario("Livello completato!\nHai ripetuto la sequenza 3 volte.\nPremi SUBMIT per continuare.");
        StartCoroutine(FlashTesto(new Color(0.05f, 0.6f, 0.2f)));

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
        if (schedaRisultato != null) schedaRisultato.SetActive(false);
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
            "Anni ’40 — Completato nel 1945 e presentato al pubblico nel 1946, l’ENIAC velocizzava drasticamente i calcoli, ma era privo di monitor: per cambiare programma bisognava riconfigurare manualmente cavi e interruttori. Senza uno schermo interattivo, risultati e anomalie si controllavano tramite spie luminose e output su schede perforate. Nel 1948 il Manchester Baby segnò un passo decisivo diventando il primo computer elettronico a eseguire un programma conservato nella propria memoria: un’innovazione enorme, pur con appena 32 parole di capacità.",
            false,
            fonteFotoPeriodo);
        inTransizione = false;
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
        Toggle[] leve = { levaPower, levaInputA, levaInputB, levaProcess, levaOutput, levaLoopExecute };
        bool[] interattive = new bool[leve.Length];
        for (int i = 0; i < leve.Length; i++)
        {
            if (leve[i] == null) continue;
            interattive[i] = leve[i].interactable;
            leve[i].interactable = false;
        }
        GameAnalytics.RegistraErrore();
        StartCoroutine(EffettoScreenShake());
        SpegniTutteLeLeveSenzaNotifica(true);
        schermoTerminale.text = messaggioErrore;
        StartCoroutine(FlashTesto(new Color(0.85f, 0.05f, 0.05f)));
        yield return new WaitForSeconds(4f);
        for (int i = 0; i < leve.Length; i++)
            if (leve[i] != null) leve[i].interactable = interattive[i];
        inTransizione = false;
        if (levaPower != null && levaPower.isOn)
            ValutaInterruttori();
    }

    Image[] luciPannello;
    static Sprite spriteLuce;
    static readonly float[] luciX = { 670, 731, 793, 854, 916, 977, 1038, 1100, 1160, 1221 };
    static readonly float[] luciY = { 116, 140, 164, 188, 214 };

    static readonly Vector2 posizioneTaccuino = new Vector2(-740f, 380f);
    static readonly Vector2 dimensioneTaccuino = new Vector2(380f, 260f);

    // Il testo di stato viene scritto su un taccuino a righe sotto il blocco appunti.
    void CreaTaccuinoTerminale()
    {
        if (immagineSfondoScheda == null) return;
        Transform radice = immagineSfondoScheda.transform.parent;

        GameObject taccuino = new GameObject("TaccuinoTerminale", typeof(RectTransform), typeof(Image));
        taccuino.transform.SetParent(radice, false);
        // Sotto il pannello di transizione, cosi' compare dopo il fade come il resto della scena.
        Transform clipboard = testoObiettivo != null ? testoObiettivo.transform.parent : null;
        if (clipboard != null && clipboard.parent == radice)
            taccuino.transform.SetSiblingIndex(clipboard.GetSiblingIndex() + 1);
        else if (pannelloTransizione != null && pannelloTransizione.transform.parent == radice)
            taccuino.transform.SetSiblingIndex(pannelloTransizione.transform.GetSiblingIndex());
        RectTransform rt = (RectTransform)taccuino.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posizioneTaccuino;
        rt.sizeDelta = dimensioneTaccuino;
        rt.localRotation = Quaternion.Euler(0f, 0f, -1.5f);
        Image carta = taccuino.GetComponent<Image>();
        carta.color = new Color(0.97f, 0.95f, 0.86f, 1f);
        carta.raycastTarget = false;

        const float passo = 27f;
        for (float y = dimensioneTaccuino.y / 2f - 52f; y > -dimensioneTaccuino.y / 2f + 10f; y -= passo)
        {
            GameObject riga = new GameObject("Riga", typeof(RectTransform), typeof(Image));
            riga.transform.SetParent(taccuino.transform, false);
            RectTransform rr = (RectTransform)riga.transform;
            rr.anchorMin = rr.anchorMax = new Vector2(0.5f, 0.5f);
            rr.anchoredPosition = new Vector2(0f, y);
            rr.sizeDelta = new Vector2(dimensioneTaccuino.x - 30f, 1.5f);
            Image img = riga.GetComponent<Image>();
            img.color = new Color(0.45f, 0.6f, 0.85f, 0.8f);
            img.raycastTarget = false;
        }
        GameObject margine = new GameObject("Margine", typeof(RectTransform), typeof(Image));
        margine.transform.SetParent(taccuino.transform, false);
        RectTransform mr = (RectTransform)margine.transform;
        mr.anchorMin = mr.anchorMax = new Vector2(0.5f, 0.5f);
        mr.anchoredPosition = new Vector2(-dimensioneTaccuino.x / 2f + 38f, 0f);
        mr.sizeDelta = new Vector2(2f, dimensioneTaccuino.y);
        margine.GetComponent<Image>().color = new Color(0.85f, 0.3f, 0.3f, 0.8f);
        margine.GetComponent<Image>().raycastTarget = false;

        if (schermoTerminale == null)
        {
            GameObject testoGo = new GameObject("TestoTaccuino", typeof(RectTransform), typeof(TextMeshProUGUI));
            schermoTerminale = testoGo.GetComponent<TextMeshProUGUI>();
            if (testoObiettivo != null) schermoTerminale.font = testoObiettivo.font;
        }
        schermoTerminale.transform.SetParent(taccuino.transform, false);
        RectTransform tr = schermoTerminale.rectTransform;
        tr.localRotation = Quaternion.identity;
        tr.localScale = Vector3.one;
        tr.anchorMin = tr.anchorMax = new Vector2(0.5f, 0.5f);
        tr.anchoredPosition = new Vector2(20f, -6f);
        tr.sizeDelta = new Vector2(dimensioneTaccuino.x - 80f, dimensioneTaccuino.y - 40f);
        bool fontDislessiaAttivo = MenuManager.FontDislessiaAttivo;
        schermoTerminale.fontSize = fontDislessiaAttivo ? 14f : 17f;
        schermoTerminale.enableAutoSizing = fontDislessiaAttivo;
        schermoTerminale.fontSizeMax = schermoTerminale.fontSize;
        schermoTerminale.fontSizeMin = fontDislessiaAttivo ? 12f : 14f;
        schermoTerminale.lineSpacing = fontDislessiaAttivo ? 3f : 0f;
        schermoTerminale.fontStyle = FontStyles.Bold;
        schermoTerminale.textWrappingMode = TextWrappingModes.Normal;
        schermoTerminale.alignment = TextAlignmentOptions.TopLeft;
        schermoTerminale.color = coloreBaseTesto;
        schermoTerminale.raycastTarget = false;

        if (testoObiettivo != null && testoObiettivo.transform.parent != null)
        {
            Transform separatore = testoObiettivo.transform.parent.Find("SeparatoreBlocco");
            if (separatore != null) separatore.gameObject.SetActive(false);
            testoObiettivo.rectTransform.sizeDelta = new Vector2(290f, 215f);
            testoObiettivo.enableAutoSizing = true;
            testoObiettivo.fontSizeMax = fontDislessiaAttivo ? testoObiettivo.fontSize : 26f;
            testoObiettivo.fontSizeMin = fontDislessiaAttivo
                ? Mathf.Max(11f, testoObiettivo.fontSize * 0.8f)
                : 14f;
        }
    }

    void DisattivaRaycastClipboard()
    {
        if (testoObiettivo == null || testoObiettivo.transform.parent == null) return;
        foreach (Graphic g in testoObiettivo.transform.parent.GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = false;
    }

    void CreaLuciPannello()
    {
        if (immagineSfondoScheda == null) return;
        if (spriteLuce == null)
        {
            const int n = 32;
            Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                    tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((1f - d) * 4f)));
                }
            tex.Apply();
            spriteLuce = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
        }

        Transform radice = immagineSfondoScheda.transform;
        luciPannello = new Image[luciX.Length * luciY.Length];
        int k = 0;
        foreach (float y in luciY)
            foreach (float x in luciX)
            {
                GameObject go = new GameObject("LuceENIAC", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(radice.parent, false);
                go.transform.SetSiblingIndex(radice.GetSiblingIndex() + 1);
                RectTransform rt = (RectTransform)go.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(x - 960f, 540f - y);
                rt.sizeDelta = new Vector2(22, 22);
                Image img = go.GetComponent<Image>();
                img.sprite = spriteLuce;
                img.raycastTarget = false;
                img.color = new Color(1f, 0.6f, 0.1f, 0f);
                luciPannello[k++] = img;
            }
        StartCoroutine(AnimaLuciPannello());
    }

    IEnumerator AnimaLuciPannello()
    {
        float[] intensita = new float[luciPannello.Length];
        float[] bersaglio = new float[luciPannello.Length];
        float prossimo = 0f;
        while (true)
        {
            bool acceso = levaPower != null && levaPower.isOn;
            prossimo -= Time.deltaTime;
            for (int i = 0; i < luciPannello.Length; i++)
            {
                if (!acceso) bersaglio[i] = 0f;
                else if (prossimo <= 0f && Random.value < 0.25f) bersaglio[i] = Random.value < 0.5f ? 0f : Random.Range(0.6f, 1f);
                intensita[i] = Mathf.MoveTowards(intensita[i], bersaglio[i], Time.deltaTime * 2.5f);
                Color c = luciPannello[i].color;
                c.a = intensita[i];
                luciPannello[i].color = c;
            }
            if (prossimo <= 0f) prossimo = 0.35f;
            yield return null;
        }
    }

    readonly Color coloreBaseTesto = new Color(0.1f, 0.1f, 0.14f, 1f);

    IEnumerator FlashTesto(Color colore)
    {
        TextMeshProUGUI bersaglio = schermoTerminale;
        if (bersaglio == null) yield break;
        RectTransform rt = bersaglio.rectTransform;
        float t = 0f;
        const float durata = 0.9f;
        while (t < durata)
        {
            t += Time.deltaTime;
            float impulso = Mathf.Sin(Mathf.Clamp01(t / durata) * Mathf.PI);
            bersaglio.color = Color.Lerp(coloreBaseTesto, colore, impulso);
            rt.localScale = Vector3.one * (1f + impulso * 0.04f);
            yield return null;
        }
        bersaglio.color = coloreBaseTesto;
        rt.localScale = Vector3.one;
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
        while (animazioneRisultato != null) yield return null;
        taskCorrente = nuovaFase;
        if (schedaRisultato != null) schedaRisultato.SetActive(false);
        EspelliSchedaInserita();
        if (nuovaFase == StatoTask.Difficile)
            iterazioniCicloCompletate = 0;
        AggiornaPopupObiettivo();
        AggiornaEtichetteLeve();
        SpegniTutteLeLeveSenzaNotifica(true);
        inTransizione = false;
        schermoTerminale.text = CostruisciTerminale();
    }

    void EspelliSchedaInserita()
    {
        indiceSchedaInserita = -1;
        indiceSchedaMostrata = Mathf.Clamp(IndiceSchedaRichiesta(), 0, 2);
        if (immagineSfondoScheda != null && sfondoNoScheda != null)
            immagineSfondoScheda.sprite = sfondoNoScheda;
        if (pannelloSelezioneScheda != null)
            pannelloSelezioneScheda.SetActive(false);
        AggiornaAnteprimaScheda();
    }

    void AggiornaEtichetteLeve()
    {
        ImpostaEtichettaLeva(levaInputA, "INPUT A");
        ImpostaEtichettaLeva(levaInputB, "INPUT B");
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
        schermoTerminale.text = CostruisciTerminale();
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

        schedaRisultato = CreaElementoUI("SchedaRisultato", canvas.transform, typeof(RectTransform), typeof(RectMask2D));
        ImpostaRect(schedaRisultato.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), posizioneFessura - new Vector2(0f, AltezzaMaschera / 2f), new Vector2(460f, AltezzaMaschera));
        GameObject carta = CreaElementoUI("Carta", schedaRisultato.transform, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        cartaRisultato = carta.GetComponent<RectTransform>();
        ImpostaRect(cartaRisultato, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420f, 120f));
        Image sfondoRisultato = carta.GetComponent<Image>();
        sfondoRisultato.color = new Color(0.92f, 0.84f, 0.65f, 1f);
        sfondoRisultato.raycastTarget = false;
        for (int i = 0; i < 16; i++)
        {
            Image foro = CreaImmagineUI("Foro", carta.transform, Vector2.zero);
            ImpostaRect(foro.rectTransform, new Vector2((i + 1f) / 17f, 0.14f), Vector2.zero, new Vector2(9f, 12f));
            foro.color = new Color(0.32f, 0.25f, 0.16f, 1f);
            foro.raycastTarget = false;
        }
        testoRisultatoScheda = CreaTestoUI(carta.transform, "RisultatoStampato", "", new Vector2(0.5f, 0.6f), Vector2.zero, new Vector2(400f, 76f), 20f);
        testoRisultatoScheda.color = new Color(0.12f, 0.09f, 0.06f, 1f);
        schedaRisultato.SetActive(false);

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
        CreaTestoUI(finestra.transform, "IstruzioniSelezioneScheda", "Usa le frecce per sfogliare, poi premi INSERIRE per caricare la scheda mostrata.", new Vector2(0.5f, 0.83f), new Vector2(0f, 0f), new Vector2(960f, 44f), 20f);

        anteprimaScheda = CreaImmagineUI("AnteprimaScheda", finestra.transform, Vector2.zero);
        ImpostaRect(anteprimaScheda.rectTransform, new Vector2(0.5f, 0.53f), Vector2.zero, new Vector2(820f, 410f));
        anteprimaScheda.preserveAspect = true;
        anteprimaScheda.raycastTarget = false;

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
        if (inTransizione) return;
        if (taskCorrente != StatoTask.Facile && taskCorrente != StatoTask.Media && taskCorrente != StatoTask.Difficile)
            return;

        indiceSchedaMostrata = indiceSchedaInserita >= 0 ? indiceSchedaInserita : 0;
        pannelloSelezioneScheda.SetActive(true);
        AggiornaAnteprimaScheda();
    }

    void CambiaScheda(int direzione)
    {
        if (schedePerforate == null || schedePerforate.Length != 3) return;
        indiceSchedaMostrata = (indiceSchedaMostrata + direzione + schedePerforate.Length) % schedePerforate.Length;
        AggiornaAnteprimaScheda();
    }

    Coroutine animazioneRisultato;
    static readonly Vector2 posizioneSchedaRisultato = new Vector2(0f, 0f);
    static readonly Vector2 posizioneFessura = new Vector2(424f, -293f);
    const float AltezzaMaschera = 460f;
    const float LunghezzaScheda = 420f;

    void MostraSchedaRisultato(int valore, bool daProgramma = false)
    {
        if (schedaRisultato == null || testoRisultatoScheda == null) return;
        testoRisultatoScheda.text = daProgramma
            ? GameLocalization.TraduciSeNecessario("Programma in memoria eseguito") + $"\nR = {AddendoA} + {AddendoB} = {valore}"
            : GameLocalization.TraduciSeNecessario("Scheda di output perforata e letta dalla tabulatrice") + "\n" +
              GameLocalization.TraduciSeNecessario("RISULTATO:") + " " + valore;
        if (animazioneRisultato != null) StopCoroutine(animazioneRisultato);
        schedaRisultato.SetActive(true);
        schedaRisultato.transform.SetAsLastSibling();
        animazioneRisultato = StartCoroutine(AnimaStampaScheda());
    }

    // La scheda esce in verticale verso il basso dalla fessura (maschera), poi ruota in orizzontale e va al centro dello schermo.
    IEnumerator AnimaStampaScheda()
    {
        testoRisultatoScheda.ForceMeshUpdate();
        int totale = testoRisultatoScheda.textInfo.characterCount;
        testoRisultatoScheda.maxVisibleCharacters = 0;

        RectMask2D maschera = schedaRisultato.GetComponent<RectMask2D>();
        maschera.enabled = true;
        Vector2 centroMaschera = posizioneFessura - new Vector2(0f, AltezzaMaschera / 2f);
        Vector2 finale = posizioneSchedaRisultato - centroMaschera;
        const float fuoriuscita = 240f;
        Vector2 partenza = new Vector2(0f, AltezzaMaschera / 2f + LunghezzaScheda / 2f);
        Vector2 uscita = partenza - new Vector2(0f, fuoriuscita);
        cartaRisultato.localRotation = Quaternion.Euler(0f, 0f, 90f);

        const float durataUscita = 1.8f;
        const int passi = 18;
        float t = 0f;
        while (t < durataUscita)
        {
            t += Time.deltaTime;
            float p = Mathf.Floor(Mathf.Clamp01(t / durataUscita) * passi) / passi;
            float vibrazione = Mathf.Sin(t * 90f) * 1.5f * (1f - p);
            cartaRisultato.anchoredPosition = Vector2.Lerp(partenza, uscita, p) + new Vector2(vibrazione, 0f);
            yield return null;
        }

        maschera.enabled = false;
        const float durataRotazione = 0.8f;
        t = 0f;
        while (t < durataRotazione)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / durataRotazione));
            cartaRisultato.anchoredPosition = Vector2.Lerp(uscita, finale, p);
            cartaRisultato.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(90f, 0f, p));
            yield return null;
        }
        cartaRisultato.anchoredPosition = finale;
        cartaRisultato.localRotation = Quaternion.identity;

        float intervallo = 0.03f;
        for (int i = 1; i <= totale; i++)
        {
            testoRisultatoScheda.maxVisibleCharacters = i;
            yield return new WaitForSeconds(intervallo);
        }
        testoRisultatoScheda.maxVisibleCharacters = 99999;

        yield return new WaitForSeconds(5f);
        const float durataScomparsa = 0.7f;
        t = 0f;
        while (t < durataScomparsa)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / durataScomparsa);
            cartaRisultato.anchoredPosition = finale + new Vector2(-1600f * p * p, 0f);
            yield return null;
        }
        schedaRisultato.SetActive(false);
        animazioneRisultato = null;
    }

    void AggiornaAnteprimaScheda()
    {
        if (anteprimaScheda == null || schedePerforate == null || schedePerforate.Length != 3)
            return;

        anteprimaScheda.sprite = schedePerforate[indiceSchedaMostrata];
        anteprimaScheda.preserveAspect = true;
        if (testoDettaglioScheda != null)
            testoDettaglioScheda.text = indiceSchedaInserita >= 0
                ? GameLocalization.TraduciSeNecessario($"{NomeScheda(indiceSchedaInserita)} inserita. Premi RIMUOVI SCHEDA per rimuoverla.")
                : GameLocalization.TraduciSeNecessario($"Scheda {indiceSchedaMostrata + 1} di {schedePerforate.Length}: premi INSERIRE per caricarla.");
        AggiornaStatoBottoneScheda();
    }

    void AggiornaStatoBottoneScheda()
    {
        if (testoBottoneInserisciScheda != null)
            testoBottoneInserisciScheda.text = indiceSchedaInserita >= 0 ? "RIMUOVI SCHEDA" : "INSERIRE";
        if (bottoneInserisciScheda != null)
            bottoneInserisciScheda.interactable = indiceSchedaInserita >= 0 || (anteprimaScheda != null && anteprimaScheda.sprite != null);
    }

    void InserisciORimuoviScheda()
    {
        if (indiceSchedaInserita >= 0)
        {
            indiceSchedaInserita = -1;
            if (immagineSfondoScheda != null)
                immagineSfondoScheda.sprite = sfondoNoScheda;
            AggiornaAnteprimaScheda();
            if (levaPower != null && levaPower.isOn)
                MostraPromptSchedaRichiesta();
            return;
        }

        if (anteprimaScheda == null || anteprimaScheda.sprite == null) return;
        indiceSchedaInserita = indiceSchedaMostrata;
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
        if (!corretta)
        {
            if (espulsioneScheda != null) StopCoroutine(espulsioneScheda);
            espulsioneScheda = StartCoroutine(EspelliSchedaErrata(indiceSchedaInserita));
        }
    }

    Coroutine espulsioneScheda;

    IEnumerator EspelliSchedaErrata(int indice)
    {
        yield return new WaitForSeconds(1.5f);
        espulsioneScheda = null;
        if (indiceSchedaInserita != indice) yield break;
        indiceSchedaInserita = -1;
        if (immagineSfondoScheda != null) immagineSfondoScheda.sprite = sfondoNoScheda;
        AggiornaAnteprimaScheda();
        if (levaPower != null && levaPower.isOn) MostraPromptSchedaRichiesta();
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
                testoHelp.text = "FASE 1 - ENIAC\n\nCOSA FARE:\nApri SCHEDA, scegli Scheda 1 e premi INSERIRE. Accendi POWER, attiva INPUT A e INPUT B, poi PROCESS e OUTPUT. La scheda di output mostra 123456 + 78901 = 202357.\n\nSCHEDA SBAGLIATA?\nViene espulsa automaticamente: scegli e inserisci quella richiesta.\n\nCONTESTO:\nL'ENIAC veniva configurato con cavi e interruttori. Non aveva un monitor interattivo: i risultati si controllavano con indicatori luminosi e stampe, quindi non era possibile leggere e correggere il flusso in tempo reale come oggi. Nel gioco i comandi e il lettore sono ausili didattici; le schede rappresentano i dati e l'output, non la programmazione fisica dell'ENIAC.";
                break;
            case StatoTask.Media:
                testoHelp.text = "FASE 2 - PROGRAMMA IN MEMORIA\n\nCOSA FARE:\nApri SCHEDA, scegli Scheda 2 e premi INSERIRE. Assicurati che POWER sia acceso, poi attiva INPUT A e INPUT B e infine PROCESS. Non usare OUTPUT: PROCESS esegue il programma e mostra la scheda del risultato.\n\nSCHEDA SBAGLIATA?\nViene espulsa automaticamente: scegli e inserisci quella richiesta.\n\nCONTESTO:\nIl Manchester Baby dimostrò che istruzioni e dati potevano risiedere nella stessa memoria. La scheda è un ausilio del gioco, non il supporto del Baby. LOAD, ADD, STORE e STOP sono pseudocodice didattico, non le istruzioni reali del Baby.";
                break;
            case StatoTask.Difficile:
                testoHelp.text = "FASE 3 - RIPETIZIONE MANUALE\n\nCOSA FARE:\nApri SCHEDA, scegli Scheda 3 e premi INSERIRE. Assicurati che POWER sia acceso. Ripeti tre volte INPUT A, INPUT B, PROCESS e OUTPUT: aggiungi 25000 ogni volta, ottenendo 25000, 50000 e 75000. Poi premi SUBMIT.\n\nSCHEDA SBAGLIATA?\nViene espulsa automaticamente: scegli e inserisci quella richiesta.\n\nCONTESTO:\nLe istruzioni di salto permettevano ai programmi memorizzati di ripetere sequenze. Qui ripeti i comandi manualmente: la scheda è un ausilio didattico, non un programma eseguito automaticamente.";
                break;
        }
        if (animazioneHelp != null) StopCoroutine(animazioneHelp);
        MenuManager.ConfiguraTestoAccessibilitaCompatto(testoHelp);
        MenuManager.ConfiguraPannelloHelpResponsive(pannelloHelp, testoHelp);
        pannelloHelp.transform.SetAsLastSibling();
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
                testoObiettivo.text = "OBIETTIVO 1: ENIAC - CALCOLO ELETTRONICO\nScopo: osservare il percorso dai numeri in ingresso alla somma stampata su scheda, in una macchina configurata con cavi e interruttori.";
                break;
            case StatoTask.Media:
                testoObiettivo.text = "OBIETTIVO 2: PROGRAMMA IN MEMORIA\nScopo: capire la novità del Manchester Baby (1948): istruzioni e dati restano in memoria, così il programma si cambia senza ricablare la macchina.";
                break;
            case StatoTask.Difficile:
                testoObiettivo.text = "OBIETTIVO 3: RIPETIZIONE MANUALE\nScopo: provare il costo di ripetere a mano una sequenza e capire perché automatizzare i cicli fa risparmiare passaggi.";
                break;
        }
    }
}