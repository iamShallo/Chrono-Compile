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
    [TextArea] public string fraseDebriefing = "Prima era: la macchina eseguiva. Prossima era: il codice iniziera' a ricordare.";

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

    void GestisciTaskFacile()
    {
        if (levaOutput.isOn && !levaProcess.isOn) { StartCoroutine(MostraErrore("[CHRONOS]: La scheda dati non puo' essere stampata prima dell'elaborazione. Aziona PROCESS.")); return; }
        if (levaProcess.isOn && (!levaInputA.isOn || !levaInputB.isOn)) { StartCoroutine(MostraErrore("[CHRONOS]: Collegamento incompleto. La scheda dati richiede entrambi gli operandi, A=12 e B=5.")); return; }
        if ((levaInputA.isOn || levaInputB.isOn) && !levaPower.isOn) { StartCoroutine(MostraErrore("ERRORE DI SISTEMA:\nCircuiti non alimentati. Accendi il POWER.")); return; }
        if (levaLoopExecute != null && levaLoopExecute.isOn) { StartCoroutine(MostraErrore("ERRORE:\nEXECUTE non appartiene a questa configurazione cablata.")); return; }

        if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn && levaOutput.isOn)
        {
            schermoTerminale.text = ">>> CONFIGURAZIONE CABLATA COMPLETATA <<<\nScheda dati + collegamenti fisici\n[POWER: ON] -> A=12, B=5\n[CONFIGURAZIONE]: ADD 12 + 5\n[RISULTATO]: 17\n[SCHEDE IN USCITA]: risultato perforato [17]\n\nSUCCESS! PASSAGGIO ALLA FASE DI PROGRAMMA MEMORIZZATO...";
            StartCoroutine(FeedbackSuccessoVisivo());
            GameAnalytics.SbloccaAchievement(1, 1);
            StartCoroutine(AvanzaBarraTemporale(0.33f));
            StartCoroutine(PassaggioFase(StatoTask.Media, 9f));
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn && levaProcess.isOn)
        {
            schermoTerminale.text = "[CONFIGURAZIONE ATTIVA]\nScheda dati letta: A=12, B=5.\nRete cablata configurata per ADD.\nALU: 12 + 5 = 17.\n\n> AZIONE: Aziona OUTPUT per produrre una scheda perforata con il risultato.";
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn)
        {
            schermoTerminale.text = "[SCHEDE E COLLEGAMENTI]\nOperandi letti dalla scheda dati.\n\n> AZIONE: Tira PROCESS per elaborare l'addizione.";
        }
        else if (levaPower.isOn && (levaInputA.isOn || levaInputB.isOn))
        {
            schermoTerminale.text = "[CONFIGURAZIONE INCOMPLETA]\nIn attesa della scheda dati completa: sono necessari A e B.";
        }
        else if (levaPower.isOn)
        {
            schermoTerminale.text = "[CONFIGURAZIONE CABLATA]\nSchedaSomma riconosciuta. Energia principale stabilita.\n\n> AZIONE: Carica INPUT A e INPUT B.";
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
            schermoTerminale.text = ">>> PROGRAMMA MEMORIZZATO COMPLETATO <<<\nISTRUZIONE 0: LOAD A\nISTRUZIONE 1: ADD B\nISTRUZIONE 2: STORE R\nISTRUZIONE 3: STOP\n\nLa memoria contiene sia dati sia istruzioni.\nRappresentazione mnemonica semplificata.\n\nSUCCESS! PASSAGGIO AL CONTROLLO DI FLUSSO...";
            StartCoroutine(FeedbackSuccessoVisivo());
            GameAnalytics.SbloccaAchievement(1, 2);
            StartCoroutine(AvanzaBarraTemporale(0.66f));
            StartCoroutine(PassaggioFase(StatoTask.Difficile, 9f));
        }
        else if (levaPower.isOn && levaInputA.isOn && levaInputB.isOn)
        {
            schermoTerminale.text = "[MEMORIA CARICATA]\nLOAD A / ADD B / STORE R / STOP\n\n> AZIONE: Attiva PROCESS per eseguire le istruzioni conservate in memoria.";
        }
        else if (levaPower.isOn)
        {
            schermoTerminale.text = "[FASE 2: PROGRAMMA MEMORIZZATO]\nCarica le parole LOAD/ADD e le celle dati nei registri A e B.";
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
            schermoTerminale.text = "NASTRO DI CONTROLLO (rappresentazione mnemonica)\nLOAD CONTATORE\nADD 1\nSTORE CONTATORE\nBRANCH SE CONTATORE < 5\nOUTPUT CONTATORE\n\n> AZIONE: Aziona OUTPUT per completare manualmente questa iterazione.";
        }
        else if (levaPower.isOn)
        {
            schermoTerminale.text = "[FASE 3: SALTO E CICLO]\nConfigura il nastro attivando INPUT A, INPUT B e PROCESS.";
        }
        else
        {
            schermoTerminale.text = "[DISPLAY: ONLINE]\nAttiva il POWER per preparare il circuito iterativo.";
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
            schermoTerminale.text = $"[ITERAZIONE {iterazioniCicloCompletate} DI 3 COMPLETATA]\nCONTATORE: {valoreContatore}\nBRANCH: MANUALE\n\n> AZIONE: Ripeti INPUT A, INPUT B, PROCESS e OUTPUT.";
            StartCoroutine(FeedbackSuccessoVisivo());
            StartCoroutine(AvanzaBarraTemporale(0.66f + (iterazioniCicloCompletate * 0.11f)));
            return;
        }

        StartCoroutine(AvanzaBarraTemporale(1f));
        livelloCompletato = true;
        GameAnalytics.CompletaLivello(1);
        GameAnalytics.SbloccaAchievement(1, 3);
        schermoTerminale.text = "[SEQUENZA E CONTROLLO COMPLETATI]\nVALORE FINALE DEL CONTATORE: 15\nOUTPUT: emesso dopo la terza iterazione manuale\n\n>>> LIVELLO COMPLETATO.\n<color=#00FF66>PREMI SUBMIT PER CONTINUARE.</color>";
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

        foreach (char carattere in fraseDebriefing)
        {
            testoDebriefing.text += carattere;
            yield return new WaitForSeconds(0.04f);
        }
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
        ImpostaEtichettaLeva(levaInputA, taskCorrente == StatoTask.Facile ? "INPUT A" : taskCorrente == StatoTask.Media ? "LOAD A" : "LOAD CONT.");
        ImpostaEtichettaLeva(levaInputB, taskCorrente == StatoTask.Facile ? "INPUT B" : taskCorrente == StatoTask.Media ? "ADD B" : "ADD 1");
        ImpostaEtichettaLeva(levaProcess, taskCorrente == StatoTask.Facile ? "PROCESS" : taskCorrente == StatoTask.Media ? "ESEGUI" : "STORE");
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
            case 0: return "SchedaSomma";
            case 1: return "SchedaIntermedia";
            case 2: return "SchedaLoop";
            default: return "Nessuna scheda";
        }
    }

    void MostraPromptSchedaRichiesta()
    {
        if (schermoTerminale == null) return;

        string schedaRichiesta = NomeScheda(IndiceSchedaRichiesta());
        if (indiceSchedaInserita < 0)
            schermoTerminale.text = $"[LETTORE SCHEDE: VUOTO]\nIl computer non può elaborare i dati senza una scheda.\n\n> AZIONE: Premi SCHEDA, scegli {schedaRichiesta} e premi INSERIRE.";
        else
            schermoTerminale.text = $"[SCHEDA NON RICONOSCIUTA]\n{NomeScheda(indiceSchedaInserita)} non è valida per questa fase.\n\n> AZIONE: Rimuovila e inserisci {schedaRichiesta}.";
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
        componenteTesto.text = testo;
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
        testoDettaglioScheda.text = $"{NomeScheda(indiceSchedaSelezionata)} selezionata. Premi INSERIRE per caricarla.";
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
            testoDettaglioScheda.text = indiceSchedaSelezionata >= 0
                ? $"{NomeScheda(indiceSchedaSelezionata)} selezionata. Premi INSERIRE per caricarla."
                : $"Scheda {indiceSchedaMostrata + 1} di {schedePerforate.Length}: tocca l'immagine per selezionarla.";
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
            testoDettaglioScheda.text = "Prima seleziona una scheda toccando la sua immagine.";
            return;
        }

        indiceSchedaInserita = indiceSchedaSelezionata;
        if (immagineSfondoScheda != null && sfondoSchedaInserita != null)
            immagineSfondoScheda.sprite = sfondoSchedaInserita;
        AggiornaStatoBottoneScheda();

        bool corretta = indiceSchedaInserita == IndiceSchedaRichiesta();
        testoDettaglioScheda.text = corretta
            ? $"{NomeScheda(indiceSchedaInserita)} inserita. La macchina può leggere i dati."
            : $"{NomeScheda(indiceSchedaInserita)} inserita, ma non è quella richiesta in questa fase.";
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
                testoHelp.text = "MANUALE OPERATIVO - FASE 1 (1945)\n\nGUIDA:\nPremi SCHEDA per aprire il lettore. Sfoglia con le frecce, tocca SchedaSomma per selezionarla e premi INSERIRE. Solo dopo l'inserimento corretto accendi POWER, carica INPUT A e B, aziona PROCESS e usa OUTPUT.\n\nCENNI STORICI:\nL'ENIAC veniva configurato collegando cavi e impostando interruttori; le schede perforate servivano soprattutto per dati e risultati. Il lettore e la scelta della scheda in questo gioco sono una semplificazione didattica.";
                break;
            case StatoTask.Media:
                testoHelp.text = "MANUALE OPERATIVO - FASE 2 (1948)\n\nGUIDA:\nApri SCHEDA, sfoglia fino a SchedaIntermedia, selezionala toccandola e premi INSERIRE. Con la scheda corretta inserita, carica A e B e attiva PROCESS per eseguire LOAD A, ADD B, STORE R e STOP.\n\nCENNI STORICI:\nIl Manchester Baby dimostrò il programma conservato in memoria, insieme ai dati. Le istruzioni qui mostrate sono mnemoniche semplificate: la scheda del gioco è un espediente didattico, non il supporto di programmazione originale della macchina.";
                break;
            case StatoTask.Difficile:
                testoHelp.text = "MANUALE OPERATIVO - FASE 3 (1949)\n\nGUIDA:\nApri SCHEDA, sfoglia fino a SchedaLoop, selezionala toccandola e premi INSERIRE. Con la scheda corretta inserita, completa manualmente INPUT A, INPUT B, PROCESS e OUTPUT. Ripeti la sequenza per tre iterazioni.\n\nCENNI STORICI:\nSistemi come EDSAC usavano istruzioni di salto per eseguire cicli automaticamente; l'ingresso dei programmi avveniva tramite nastro perforato. Qui scheda e ripetizione manuale sono semplificazioni didattiche, non una ricostruzione dell'EDSAC.";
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
                testoObiettivo.text = "OBIETTIVO 1: 1945 - CONFIGURAZIONE CABLATA\nApri SCHEDA, seleziona e inserisci SchedaSomma. Poi accendi POWER, carica A e B, aziona PROCESS e stampa il risultato.";
                break;
            case StatoTask.Media:
                testoObiettivo.text = "OBIETTIVO 2: 1948 - PROGRAMMA IN MEMORIA\nInserisci SchedaIntermedia. Poi carica A e B e aziona PROCESS per eseguire LOAD/ADD/STORE/STOP.";
                break;
            case StatoTask.Difficile:
                testoObiettivo.text = "OBIETTIVO 3: 1949 - CICLO MANUALE\nInserisci SchedaLoop. Completa 3 volte la sequenza A, B, PROCESS e OUTPUT.";
                break;
        }
    }
}