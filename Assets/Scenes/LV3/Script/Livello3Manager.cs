using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Livello3Manager : MonoBehaviour
{
    const float RallentamentoJVM = 1.5f;
    public enum StatoTask { Facile, Media, Difficile }
    public enum TipoBlocco { Vuoto, InputA, InputB, Add, Output, BivioY, LoopAnello, Increment }

    sealed class OverlayCaricamento
    {
        public Image banner;
        public Image riempimento;
        public TextMeshProUGUI stato;
        public Outline contorno;
    }

    [Header("Stato Livello")]
    public StatoTask taskCorrente = StatoTask.Facile;
    private int slotSelezionato = -1;
    private bool inTransizione = false;
    private bool giocoFinito = false;

    [Header("UI - Finestra Principale")]
    public GameObject containerFacile;
    public GameObject containerMedia;
    public GameObject containerDifficile;
    public TextMeshProUGUI logConsole;
    public Image pannelloTransizione;
    public Sprite fotoPeriodo;
    public string fonteFotoPeriodo = "Fastweb";

    [Header("Cambio Scena Finale")]
    public string nomeScenaSuccessiva = "LV4";

    [Header("Anteprima Codice (Live)")]
    public TextMeshProUGUI testoCodiceAnteprima;

    [Header("Interfaccia e Obiettivi")]
    public TextMeshProUGUI testoObiettivo;
    public Image barraTemporaleFill;

    [Header("Sistema Help")]
    public GameObject pannelloHelp;
    public TextMeshProUGUI testoHelp;
    public GameObject pannelloAchievement;
    public TextMeshProUGUI testoAchievement;

    [Header("Effetto Shake")]
    public RectTransform pannelloDaScuotere;

    [Header("Debriefing")]
    public TextMeshProUGUI testoDebriefing;
    [TextArea] public string fraseDebriefing = "Java affrontò la frammentazione delle piattaforme: il bytecode ridusse la necessità di riadattare il codice a ogni singolo sistema, ma per eseguirlo restava comunque indispensabile una JVM compatibile. Anche con linguaggi strutturati e portabili, tuttavia, scrivere programmi rimaneva un’attività manuale, soggetta a regole sintattiche precise.";

    [Header("Slots FACILE (4 Blocchi)")]
    public Image[] slotsFacileImg = new Image[4];
    public TextMeshProUGUI[] slotsFacileTxt = new TextMeshProUGUI[4];
    private TipoBlocco[] blocchiFacile = new TipoBlocco[4];

    [Header("Slots MEDIA (3 Blocchi)")]
    public Image[] slotsMediaImg = new Image[3];
    public TextMeshProUGUI[] slotsMediaTxt = new TextMeshProUGUI[3];
    private TipoBlocco[] blocchiMedia = new TipoBlocco[3];

    [Header("Slots DIFFICILE (2 Blocchi)")]
    public Image[] slotsDifficileImg = new Image[2];
    public TextMeshProUGUI[] slotsDifficileTxt = new TextMeshProUGUI[2];
    private TipoBlocco[] blocchiDifficile = new TipoBlocco[2];

    [Header("Popup Scelta Blocchi")]
    public GameObject pannelloPopupBlocchi;

    [Header("Virtual Machine (Windows, Mac, Linux)")]
    public GameObject finestraWindows;
    public GameObject finestraMac;
    public GameObject finestraLinux;

    [Header("Tasto CHECK (Invio - per verificare)")]
    public Button bottoneCheck;
    public Image immagineBottoneCheck;
    private Color coloreOriginaleCheck;

    [Header("Tasto SUBMIT (Fine Gioco)")]
    public Button bottoneSubmit;
    public Image immagineBottoneSubmit;
    private Color coloreOriginaleSubmit;
    private Coroutine lampeggioVerdeCoroutine;
    private Coroutine animazioneHelp;
    private readonly Dictionary<GameObject, OverlayCaricamento> overlayCaricamento =
        new Dictionary<GameObject, OverlayCaricamento>();


    void Start()
    {
        if (pannelloAchievement == null) pannelloAchievement = pannelloHelp;
        if (testoAchievement == null) testoAchievement = testoHelp;
        AchievementNotification notificaAchievement = gameObject.AddComponent<AchievementNotification>();
        notificaAchievement.Configura(pannelloAchievement, testoAchievement);
        GameAnalytics.IniziaLivello(3);
        if (pannelloHelp != null) pannelloHelp.SetActive(false);
        if (pannelloPopupBlocchi != null) pannelloPopupBlocchi.SetActive(false);

        if (finestraWindows != null) finestraWindows.SetActive(false);
        if (finestraMac != null) finestraMac.SetActive(false);
        if (finestraLinux != null) finestraLinux.SetActive(false);

        if (barraTemporaleFill != null) barraTemporaleFill.fillAmount = 0f;

        if (immagineBottoneSubmit != null) coloreOriginaleSubmit = immagineBottoneSubmit.color;
        if (immagineBottoneCheck != null) coloreOriginaleCheck = immagineBottoneCheck.color;

        ConfiguraFontDislessico();

        for (int i = 0; i < 4; i++) blocchiFacile[i] = TipoBlocco.Vuoto;
        for (int i = 0; i < 3; i++) blocchiMedia[i] = TipoBlocco.Vuoto;
        for (int i = 0; i < 2; i++) blocchiDifficile[i] = TipoBlocco.Vuoto;

        if (pannelloTransizione != null) StartCoroutine(EffettoFadeIn());

        ImpostaFase();
    }

    IEnumerator EffettoFadeIn()
    {
        inTransizione = true;
        yield return Livello2Manager.AnimazioneIngressoLivello.Esegui(
            pannelloTransizione,
            fotoPeriodo,
            "Anni ’90 — Un programma compilato per una determinata combinazione di hardware e sistema operativo doveva spesso essere adattato o ricompilato per girare su un’altra. Nel Green Project di Sun Microsystems, James Gosling e il suo team avviarono nel 1991 il progetto Oak per dispositivi differenti; rinominato Java, fu presentato nel 1995. Il compilatore produce bytecode, un formato intermedio che una Java Virtual Machine (JVM) compatibile può eseguire su sistemi diversi: un grande vantaggio per la portabilità, senza però garantire il funzionamento automatico su qualunque dispositivo.",
            true,
            fonteFotoPeriodo);
        inTransizione = false;
    }

    void ImpostaFase()
    {
        if (containerFacile != null) containerFacile.SetActive(taskCorrente == StatoTask.Facile);
        if (containerMedia != null) containerMedia.SetActive(taskCorrente == StatoTask.Media);
        if (containerDifficile != null) containerDifficile.SetActive(taskCorrente == StatoTask.Difficile);

        AggiornaPopupObiettivo();
        AggiornaAnteprimaCodice();

        if (logConsole != null)
        {
            if (taskCorrente == StatoTask.Facile)
                logConsole.text = "> JVM READY.\n> Assembla la sequenza base. Usa il tasto INVIO per compilare e testare.";
            else if (taskCorrente == StatoTask.Media)
                logConsole.text = "> JVM READY.\n> Calcola, scegli con BIVIO Y e stampa. Premi INVIO per il test.";
            else if (taskCorrente == StatoTask.Difficile)
                logConsole.text = "> JVM READY.\n> Inserisci LOOP e INCREMENTO. Premi INVIO per il test finale.";
        }

    }

    void ConfiguraFontDislessico()
    {
        if (!MenuManager.FontDislessiaAttivo)
            return;

        if (logConsole != null) logConsole.fontStyle = FontStyles.Bold;
        if (testoCodiceAnteprima != null) testoCodiceAnteprima.fontStyle = FontStyles.Bold;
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

    public void CliccatoSlot(int indice)
    {
        if (inTransizione || giocoFinito) return;

        if (taskCorrente == StatoTask.Facile && (indice < 0 || indice >= 4)) return;
        if (taskCorrente == StatoTask.Media && (indice < 0 || indice >= 3)) return;
        if (taskCorrente == StatoTask.Difficile && (indice < 0 || indice >= 2)) return;

        slotSelezionato = indice;
        EvidenziaSlotDiGiallo(indice);

        if (pannelloPopupBlocchi != null)
            pannelloPopupBlocchi.SetActive(true);
    }

    public void ScegliBloccoDalMenu(int idBlocco)
    {
        if (slotSelezionato < 0) return;

        TipoBlocco bloccoScelto = (TipoBlocco)idBlocco;

        if (taskCorrente == StatoTask.Facile && slotSelezionato < 4)
        {
            blocchiFacile[slotSelezionato] = bloccoScelto;
            AggiornaGraficaSlot(slotsFacileImg[slotSelezionato], slotsFacileTxt[slotSelezionato], bloccoScelto);
            StartCoroutine(EffettoPopUI(slotsFacileImg[slotSelezionato].transform));
        }
        else if (taskCorrente == StatoTask.Media && slotSelezionato < 3)
        {
            blocchiMedia[slotSelezionato] = bloccoScelto;
            AggiornaGraficaSlot(slotsMediaImg[slotSelezionato], slotsMediaTxt[slotSelezionato], bloccoScelto);
            StartCoroutine(EffettoPopUI(slotsMediaImg[slotSelezionato].transform));
        }
        else if (taskCorrente == StatoTask.Difficile && slotSelezionato < 2)
        {
            blocchiDifficile[slotSelezionato] = bloccoScelto;
            AggiornaGraficaSlot(slotsDifficileImg[slotSelezionato], slotsDifficileTxt[slotSelezionato], bloccoScelto);
            StartCoroutine(EffettoPopUI(slotsDifficileImg[slotSelezionato].transform));
        }

        if (pannelloPopupBlocchi != null) pannelloPopupBlocchi.SetActive(false);
        PulisciEvidenziature();
        AggiornaAnteprimaCodice();
        slotSelezionato = -1;
    }

    void AggiornaGraficaSlot(Image img, TextMeshProUGUI txt, TipoBlocco blocco)
    {
        if (img == null || txt == null) return;

        switch (blocco)
        {
            case TipoBlocco.Vuoto: img.color = Color.white; txt.text = ""; break;
            case TipoBlocco.InputA: img.color = new Color32(0, 145, 255, 255); txt.text = "INPUT A"; break;
            case TipoBlocco.InputB: img.color = new Color32(0, 75, 235, 255); txt.text = "INPUT B"; break;
            case TipoBlocco.Add: img.color = new Color32(255, 45, 70, 255); txt.text = "ADD"; break;
            case TipoBlocco.Output: img.color = new Color32(0, 190, 85, 255); txt.text = "OUTPUT"; break;
            case TipoBlocco.BivioY: img.color = new Color32(160, 45, 230, 255); txt.text = "BIVIO Y"; break;
            case TipoBlocco.LoopAnello: img.color = new Color32(255, 105, 0, 255); txt.text = "LOOP"; break;
            case TipoBlocco.Increment: img.color = new Color32(255, 195, 0, 255); txt.text = "++"; break;
        }

        txt.color = blocco == TipoBlocco.Increment ? new Color32(35, 35, 35, 255) : Color.white;
        txt.fontStyle = FontStyles.Bold;
    }

    void EvidenziaSlotDiGiallo(int indice)
    {
        PulisciEvidenziature();

        if (taskCorrente == StatoTask.Facile && indice < slotsFacileImg.Length && slotsFacileImg[indice] != null)
            slotsFacileImg[indice].color = Color.yellow;
        else if (taskCorrente == StatoTask.Media && indice < slotsMediaImg.Length && slotsMediaImg[indice] != null)
            slotsMediaImg[indice].color = Color.yellow;
        else if (taskCorrente == StatoTask.Difficile && indice < slotsDifficileImg.Length && slotsDifficileImg[indice] != null)
            slotsDifficileImg[indice].color = Color.yellow;
    }

    void PulisciEvidenziature()
    {
        for (int i = 0; i < 4; i++) { if (slotsFacileImg[i] != null) AggiornaGraficaSlot(slotsFacileImg[i], slotsFacileTxt[i], blocchiFacile[i]); }
        for (int i = 0; i < 3; i++) { if (slotsMediaImg[i] != null) AggiornaGraficaSlot(slotsMediaImg[i], slotsMediaTxt[i], blocchiMedia[i]); }
        for (int i = 0; i < 2; i++) { if (slotsDifficileImg[i] != null) AggiornaGraficaSlot(slotsDifficileImg[i], slotsDifficileTxt[i], blocchiDifficile[i]); }
    }

    IEnumerator EffettoPopUI(Transform oggettoUI, float fattoreDurata = 1f)
    {
        if (oggettoUI == null) yield break;
        Vector3 scalaOriginale = oggettoUI.localScale;
        oggettoUI.localScale = scalaOriginale * 0.5f;
        float tempo = 0f;
        while (tempo < 1f)
        {
            tempo += Time.deltaTime * 8f / fattoreDurata;
            float curva = Mathf.Sin(Mathf.Clamp01(tempo) * Mathf.PI * 0.5f);
            oggettoUI.localScale = Vector3.Lerp(scalaOriginale * 0.5f, scalaOriginale * 1.15f, curva);
            yield return null;
        }
        oggettoUI.localScale = scalaOriginale;
    }

    void AggiornaAnteprimaCodice()
    {
        if (testoCodiceAnteprima == null) return;

        string codiceGenerato = ColoraCodice("public class", "#C792EA") + " " + ColoraCodice("Calcoli", "#82AAFF") + " {\n";
        codiceGenerato += "    " + ColoraCodice("public static void", "#C792EA") + " " + ColoraCodice("main", "#82AAFF") + "(" + ColoraCodice("String", "#FFCB6B") + "[] args) {\n";
        if (taskCorrente == StatoTask.Media)
        {
            codiceGenerato += "        " + ColoraCodice("int", "#FFCB6B") + " a = " + ColoraCodice("12", "#F78C6C") + ";\n";
            codiceGenerato += "        " + ColoraCodice("int", "#FFCB6B") + " b = " + ColoraCodice("5", "#F78C6C") + ";\n";
        }
        else if (taskCorrente == StatoTask.Difficile)
        {
            codiceGenerato += "        " + ColoraCodice("int", "#FFCB6B") + " i = " + ColoraCodice("0", "#F78C6C") + ";\n";
            codiceGenerato += "        " + ColoraCodice("int", "#FFCB6B") + " total = " + ColoraCodice("0", "#F78C6C") + ";\n";
        }

        if (taskCorrente == StatoTask.Facile)
            for (int i = 0; i < 4; i++) { codiceGenerato += "        " + RitornaCodiceDaBlocco(blocchiFacile[i]) + "\n"; }
        else if (taskCorrente == StatoTask.Media)
            for (int i = 0; i < 3; i++) { codiceGenerato += "        " + RitornaCodiceDaBlocco(blocchiMedia[i]) + "\n"; }
        else if (taskCorrente == StatoTask.Difficile)
            for (int i = 0; i < 2; i++) { codiceGenerato += "        " + RitornaCodiceDaBlocco(blocchiDifficile[i]) + "\n"; }

        codiceGenerato += "    }\n}";
        testoCodiceAnteprima.text = codiceGenerato;
    }

    string ColoraCodice(string testo, string colore)
    {
        return $"<color={colore}>{testo}</color>";
    }

    string RitornaCodiceDaBlocco(TipoBlocco blocco)
    {
        switch (blocco)
        {
            case TipoBlocco.InputA: return ColoraCodice("int", "#FFCB6B") + " a = " + ColoraCodice("12", "#F78C6C") + ";";
            case TipoBlocco.InputB: return ColoraCodice("int", "#FFCB6B") + " b = " + ColoraCodice("5", "#F78C6C") + ";";
            case TipoBlocco.Add: return ColoraCodice("int", "#FFCB6B") + " result = a + b;";
            case TipoBlocco.Output: return ColoraCodice("System.out.println", "#82AAFF") + "(" + ColoraCodice("\"Risultato: \"", "#C3E88D") + " + result);";
            case TipoBlocco.BivioY: return ColoraCodice("if", "#C792EA") + " (result >= " + ColoraCodice("0", "#F78C6C") + ") { " + ColoraCodice("System.out.println", "#82AAFF") + "(" + ColoraCodice("\"POSITIVO\"", "#C3E88D") + "); } " + ColoraCodice("else", "#C792EA") + " { " + ColoraCodice("System.out.println", "#82AAFF") + "(" + ColoraCodice("\"NEGATIVO\"", "#C3E88D") + "); }";
            case TipoBlocco.LoopAnello: return ColoraCodice("while", "#C792EA") + " (i < " + ColoraCodice("3", "#F78C6C") + ") {\n            total += " + ColoraCodice("5", "#F78C6C") + ";\n            " + ColoraCodice("System.out.println", "#82AAFF") + "(" + ColoraCodice("\"Totale: \"", "#C3E88D") + " + total);";
            case TipoBlocco.Increment: return "i++;\n        }";
            case TipoBlocco.Vuoto: return ColoraCodice("// slot vuoto", "#7F848E");
            default: return "";
        }
    }

    string EseguiProgrammaDidattico()
    {
        switch (taskCorrente)
        {
            case StatoTask.Facile:
                int somma = 12 + 5;
                return $"Risultato: {somma}";
            case StatoTask.Media:
                int risultato = 12 + 5;
                return $"{(risultato >= 0 ? "POSITIVO" : "NEGATIVO")}\nRisultato: {risultato}";
            case StatoTask.Difficile:
                return "Totale: 5\nTotale: 10\nTotale: 15";
            default:
                return string.Empty;
        }
    }

    OverlayCaricamento OttieniOverlayCaricamento(GameObject finestra)
    {
        if (finestra == null)
            return null;

        if (overlayCaricamento.TryGetValue(finestra, out OverlayCaricamento overlay))
            return overlay;

        RectTransform genitore = finestra.GetComponent<RectTransform>();
        if (genitore == null)
        {
            Debug.LogError($"La finestra '{finestra.name}' deve avere un RectTransform per mostrare il caricamento.", finestra);
            return null;
        }

        GameObject oggettoBanner = new GameObject("OverlayCaricamento", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Outline));
        oggettoBanner.layer = finestra.layer;
        oggettoBanner.transform.SetParent(genitore, false);
        RectTransform bannerRect = oggettoBanner.GetComponent<RectTransform>();
        bannerRect.anchorMin = new Vector2(0.06f, 0.04f);
        bannerRect.anchorMax = new Vector2(0.94f, 0.74f);
        bannerRect.offsetMin = Vector2.zero;
        bannerRect.offsetMax = Vector2.zero;

        Image banner = oggettoBanner.GetComponent<Image>();
        banner.color = new Color(0.015f, 0.04f, 0.09f, 0.94f);
        banner.raycastTarget = false;

        Outline contorno = oggettoBanner.GetComponent<Outline>();
        contorno.effectColor = new Color(0.1f, 0.75f, 1f, 0.95f);
        contorno.effectDistance = new Vector2(2f, 2f);

        GameObject oggettoStato = new GameObject("StatoCaricamento", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        oggettoStato.layer = finestra.layer;
        oggettoStato.transform.SetParent(oggettoBanner.transform, false);
        RectTransform statoRect = oggettoStato.GetComponent<RectTransform>();
        statoRect.anchorMin = new Vector2(0.04f, 0.22f);
        statoRect.anchorMax = new Vector2(0.96f, 0.96f);
        statoRect.offsetMin = Vector2.zero;
        statoRect.offsetMax = Vector2.zero;
        TextMeshProUGUI stato = oggettoStato.GetComponent<TextMeshProUGUI>();
        stato.font = logConsole != null ? logConsole.font : TMP_Settings.defaultFontAsset;
        stato.fontSize = 15f;
        stato.fontStyle = FontStyles.Bold;
        stato.alignment = TextAlignmentOptions.Center;
        stato.color = Color.white;
        stato.enableAutoSizing = true;
        stato.fontSizeMin = 10f;
        stato.fontSizeMax = 15f;
        stato.raycastTarget = false;

        GameObject oggettoTraccia = new GameObject("BarraCaricamento", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        oggettoTraccia.layer = finestra.layer;
        oggettoTraccia.transform.SetParent(oggettoBanner.transform, false);
        RectTransform tracciaRect = oggettoTraccia.GetComponent<RectTransform>();
        tracciaRect.anchorMin = new Vector2(0.08f, 0.06f);
        tracciaRect.anchorMax = new Vector2(0.92f, 0.14f);
        tracciaRect.offsetMin = Vector2.zero;
        tracciaRect.offsetMax = Vector2.zero;
        Image traccia = oggettoTraccia.GetComponent<Image>();
        traccia.color = new Color(0.18f, 0.24f, 0.31f, 1f);
        traccia.raycastTarget = false;

        GameObject oggettoRiempimento = new GameObject("Avanzamento", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        oggettoRiempimento.layer = finestra.layer;
        oggettoRiempimento.transform.SetParent(oggettoTraccia.transform, false);
        RectTransform riempimentoRect = oggettoRiempimento.GetComponent<RectTransform>();
        riempimentoRect.anchorMin = Vector2.zero;
        riempimentoRect.anchorMax = Vector2.one;
        riempimentoRect.offsetMin = Vector2.zero;
        riempimentoRect.offsetMax = Vector2.zero;
        Image riempimento = oggettoRiempimento.GetComponent<Image>();
        riempimento.color = new Color(0.12f, 0.72f, 1f, 1f);
        riempimento.type = Image.Type.Filled;
        riempimento.fillMethod = Image.FillMethod.Horizontal;
        riempimento.fillOrigin = (int)Image.OriginHorizontal.Left;
        riempimento.fillAmount = 0f;
        riempimento.raycastTarget = false;

        overlay = new OverlayCaricamento
        {
            banner = banner,
            riempimento = riempimento,
            stato = stato,
            contorno = contorno
        };
        overlayCaricamento.Add(finestra, overlay);
        oggettoBanner.SetActive(false);
        return overlay;
    }

    IEnumerator AnimaCaricamentoSistema(GameObject finestra, string sistema, string risultato, float durata)
    {
        OverlayCaricamento overlay = OttieniOverlayCaricamento(finestra);
        if (overlay == null)
        {
            yield return new WaitForSeconds(durata);
            yield break;
        }

        overlay.banner.gameObject.SetActive(true);
        overlay.banner.transform.SetAsLastSibling();
        overlay.banner.color = new Color(0.015f, 0.04f, 0.09f, 0.94f);
        overlay.contorno.effectColor = new Color(0.1f, 0.75f, 1f, 0.95f);
        overlay.riempimento.color = new Color(0.12f, 0.72f, 1f, 1f);
        overlay.riempimento.fillAmount = 0f;

        float tempo = 0f;
        while (tempo < durata)
        {
            tempo += Time.deltaTime;
            float progresso = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tempo / durata));
            overlay.riempimento.fillAmount = progresso;
            overlay.stato.text = "JVM " + sistema + "\n" +
                GameLocalization.TraduciSeNecessario("Esecuzione simulata") + "\nCalcoli.class\n" +
                Mathf.RoundToInt(progresso * 100f) + "%";
            yield return null;
        }

        overlay.riempimento.fillAmount = 1f;
        overlay.riempimento.color = new Color(0.2f, 1f, 0.42f, 1f);
        overlay.stato.text = "JVM " + sistema + "\nCalcoli.class\n" +
            GameLocalization.TraduciSeNecessario("OUTPUT (simulato):") + "\n" +
            GameLocalization.TraduciSeNecessario(risultato);
    }

    IEnumerator AnimaInvioBytecode(GameObject finestra)
    {
        Canvas canvas = finestra.GetComponentInParent<Canvas>();
        if (canvas == null || testoCodiceAnteprima == null)
        {
            Debug.LogWarning("Impossibile animare il bytecode: Canvas o anteprima del codice mancanti.", this);
            yield break;
        }

        RectTransform area = canvas.transform as RectTransform;
        RectTransform origine = testoCodiceAnteprima.rectTransform;
        RectTransform destinazione = (RectTransform)finestra.transform;
        GameObject copia = new GameObject("BytecodeInViaggio", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        copia.transform.SetParent(area, false);
        copia.transform.SetAsLastSibling();
        RectTransform rettangolo = copia.GetComponent<RectTransform>();
        rettangolo.anchorMin = rettangolo.anchorMax = area.pivot;
        rettangolo.sizeDelta = new Vector2(160f, 60f);
        Image sfondo = copia.GetComponent<Image>();
        sfondo.color = new Color(0.03f, 0.18f, 0.3f, 0.97f);
        sfondo.raycastTarget = false;

        GameObject etichetta = new GameObject("Etichetta", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        etichetta.transform.SetParent(copia.transform, false);
        RectTransform rettangoloTesto = etichetta.GetComponent<RectTransform>();
        rettangoloTesto.anchorMin = Vector2.zero;
        rettangoloTesto.anchorMax = Vector2.one;
        rettangoloTesto.offsetMin = Vector2.zero;
        rettangoloTesto.offsetMax = Vector2.zero;
        TextMeshProUGUI testo = etichetta.GetComponent<TextMeshProUGUI>();
        testo.font = logConsole != null ? logConsole.font : TMP_Settings.defaultFontAsset;
        testo.text = "Calcoli.class";
        testo.fontSize = 17f;
        testo.fontStyle = FontStyles.Bold;
        testo.alignment = TextAlignmentOptions.Center;
        testo.color = Color.white;
        testo.raycastTarget = false;

        Vector3 inizio = area.InverseTransformPoint(origine.TransformPoint(origine.rect.center));
        Vector3 fine = area.InverseTransformPoint(destinazione.TransformPoint(destinazione.rect.center));
        float tempo = 0f;
        const float durata = 0.5f * RallentamentoJVM;
        while (tempo < durata)
        {
            tempo += Time.deltaTime;
            rettangolo.anchoredPosition = Vector2.Lerp(inizio, fine, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tempo / durata)));
            yield return null;
        }
        Destroy(copia);
    }

    public void CliccatoCheck()
    {
        if (inTransizione || giocoFinito) return;

        bool corretto = false;
        string logTesto = "";

        if (taskCorrente == StatoTask.Facile)
        {
            int blocchiVuoti = 0;
            for (int i = 0; i < 4; i++) { if (blocchiFacile[i] == TipoBlocco.Vuoto) blocchiVuoti++; }

            if (blocchiVuoti > 0) logTesto = $"> CONFIGURAZIONE INCOMPLETA.\n> Trovati {blocchiVuoti} blocchi non definiti.";
            else if (blocchiFacile[0] == TipoBlocco.InputA && blocchiFacile[1] == TipoBlocco.InputB &&
                     blocchiFacile[2] == TipoBlocco.Add && blocchiFacile[3] == TipoBlocco.Output) corretto = true;
            else if (blocchiFacile[3] != TipoBlocco.Output) logTesto = "> ERRORE LOGICO.\n> Il programma deve restituire un OUTPUT.";
            else if (blocchiFacile[0] != TipoBlocco.InputA && blocchiFacile[0] != TipoBlocco.InputB) logTesto = "> ERRORE DI FLUSSO.\n> Prima inserisci INPUT A e INPUT B.";
            else logTesto = "> ERRORE DI FLUSSO.\n> L'ordine corretto è: Input, Input, Calcolo, Stampa.";
        }
        else if (taskCorrente == StatoTask.Media)
        {
            int blocchiVuoti = 0;
            for (int i = 0; i < 3; i++) { if (blocchiMedia[i] == TipoBlocco.Vuoto) blocchiVuoti++; }

            if (blocchiVuoti > 0) logTesto = $"> CONFIGURAZIONE INCOMPLETA.\n> Hai lasciato {blocchiVuoti} slot vuoti.";
            else if (blocchiMedia[0] == TipoBlocco.Add && blocchiMedia[1] == TipoBlocco.BivioY && blocchiMedia[2] == TipoBlocco.Output) corretto = true;
            else logTesto = "> ERRORE DI FLUSSO.\n> Calcola i dati (ADD), scegli il ramo (BIVIO Y), poi stampa (OUTPUT).";
        }
        else if (taskCorrente == StatoTask.Difficile)
        {
            int blocchiVuoti = 0;
            for (int i = 0; i < 2; i++) { if (blocchiDifficile[i] == TipoBlocco.Vuoto) blocchiVuoti++; }

            if (blocchiVuoti > 0) logTesto = $"> CONFIGURAZIONE INCOMPLETA.\n> Mancano dei blocchi nel costrutto iterativo.";
            // ORA LA FASE DIFFICILE RICHIEDE IL BLOCCO LOOP E IL BLOCCO INCREMENT
            else if (blocchiDifficile[0] == TipoBlocco.LoopAnello && blocchiDifficile[1] == TipoBlocco.Increment) corretto = true;
            else if (blocchiDifficile[0] == TipoBlocco.Increment) logTesto = "> ERRORE DI FLUSSO.\n> Inserisci LOOP prima dell'INCREMENTO, per ripeterlo a ogni iterazione.";
            else logTesto = "> ERRORE LOGICO.\n> Per iterare devi inserire il blocco LOOP seguito dall'INCREMENTO.";
        }

        if (corretto)
        {
            if (immagineBottoneCheck != null) immagineBottoneCheck.color = Color.green;
            StartCoroutine(RoutineTestMultiPiattaforma(EseguiProgrammaDidattico()));
        }
        else
        {
            GameAnalytics.RegistraErrore();
            StartCoroutine(EffettoScreenShake());
            StartCoroutine(FlashRosso(immagineBottoneCheck, coloreOriginaleCheck));
            if (logConsole != null) logConsole.text = logTesto;
        }
    }

    IEnumerator RoutineTestMultiPiattaforma(string risultatoEsecuzione)
    {
        inTransizione = true;

        if (finestraWindows == null || finestraMac == null || finestraLinux == null ||
            !(finestraWindows.transform is RectTransform) || !(finestraMac.transform is RectTransform) ||
            !(finestraLinux.transform is RectTransform))
        {
            Debug.LogError("Dimostrazione JVM non disponibile: assegnare le tre finestre UI dei sistemi operativi.", this);
            if (logConsole != null)
                logConsole.text = GameLocalization.TraduciSeNecessario("> ERRORE: finestre JVM non configurate.");
            if (immagineBottoneCheck != null) immagineBottoneCheck.color = coloreOriginaleCheck;
            inTransizione = false;
            yield break;
        }

        if (logConsole != null)
            logConsole.text = GameLocalization.TraduciSeNecessario("> BUILD SIMULATA: javac Calcoli.java\n> Compilazione del sorgente Java in bytecode...");
        yield return new WaitForSeconds(1f * RallentamentoJVM);

        if (testoCodiceAnteprima != null)
            testoCodiceAnteprima.text = GameLocalization.TraduciSeNecessario("<color=#82AAFF>BUILD SIMULATA RIUSCITA</color>\n\nCalcoli.java → javac → Calcoli.class\nLo stesso bytecode passa a tre JVM compatibili.");
        if (testoObiettivo != null)
            testoObiettivo.text = GameLocalization.TraduciSeNecessario("1 BUILD → Calcoli.class\n3 JVM, lo stesso file.\n\nStesso risultato su sistemi diversi, senza ricompilare.");
        ConfiguraTestoObiettivo();
        if (logConsole != null)
            logConsole.text = GameLocalization.TraduciSeNecessario("> BUILD SIMULATA RIUSCITA: Calcoli.class\n> Compilato una volta. Ora eseguiamo lo stesso bytecode su tre JVM.");
        yield return new WaitForSeconds(1.5f * RallentamentoJVM);

        GameObject[] finestre = { finestraWindows, finestraMac, finestraLinux };
        string[] sistemi = { "Windows 95", "Mac OS 9", "Linux" };
        for (int i = 0; i < finestre.Length; i++)
        {
            yield return StartCoroutine(AnimaInvioBytecode(finestre[i]));
            finestre[i].SetActive(true);
            finestre[i].transform.SetAsLastSibling();
            StartCoroutine(EffettoPopUI(finestre[i].transform, RallentamentoJVM));
            yield return StartCoroutine(AnimaCaricamentoSistema(finestre[i], sistemi[i], risultatoEsecuzione, 0.7f * RallentamentoJVM));
        }

        if (logConsole != null)
            logConsole.text = GameLocalization.TraduciSeNecessario("> UNA BUILD, TRE JVM.\n> Stesso file e risultato, senza ricompilare.\n> Esecuzioni simulate.");
        yield return new WaitForSeconds(10f);

        if (taskCorrente == StatoTask.Facile)
        {
            yield return StartCoroutine(AvanzaBarra(0.33f));
        }
        else if (taskCorrente == StatoTask.Media)
        {
            yield return StartCoroutine(AvanzaBarra(0.66f));
        }
        else if (taskCorrente == StatoTask.Difficile)
        {
            yield return StartCoroutine(AvanzaBarra(1.0f));
        }

        if (immagineBottoneCheck != null) immagineBottoneCheck.color = coloreOriginaleCheck;
        StartCoroutine(PassaggioFaseSuccessiva());
    }

    IEnumerator PassaggioFaseSuccessiva()
    {
        yield return new WaitForSeconds(0.5f);

        if (finestraWindows != null) finestraWindows.SetActive(false);
        if (finestraMac != null) finestraMac.SetActive(false);
        if (finestraLinux != null) finestraLinux.SetActive(false);

        if (taskCorrente == StatoTask.Facile)
        {
            GameAnalytics.SbloccaAchievement(3, 1);
            taskCorrente = StatoTask.Media;
            ImpostaFase();
            inTransizione = false;
        }
        else if (taskCorrente == StatoTask.Media)
        {
            GameAnalytics.SbloccaAchievement(3, 2);
            taskCorrente = StatoTask.Difficile;
            ImpostaFase();
            inTransizione = false;
        }
        else if (taskCorrente == StatoTask.Difficile)
        {
            GameAnalytics.CompletaLivello(3);
            GameAnalytics.SbloccaAchievement(3, 3);
            giocoFinito = true;
            inTransizione = false;

            if (logConsole != null) logConsole.text = "> MODULO ANNI '90 COMPLETATO CON SUCCESSO.\n> <color=#00FF66>PREMI SUBMIT PER CONCLUDERE LA SIMULAZIONE.</color>";

            if (immagineBottoneCheck != null) immagineBottoneCheck.color = new Color(0.4f, 0.4f, 0.4f);
            lampeggioVerdeCoroutine = StartCoroutine(RespiroVerdeSubmit());
        }
    }

    IEnumerator AvanzaBarra(float targetValue)
    {
        if (barraTemporaleFill == null) yield break;
        float inizio = Time.time;
        float valIniziale = barraTemporaleFill.fillAmount;
        float durataAnimazione = 1.5f * RallentamentoJVM;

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
        if (inTransizione) return;

        if (giocoFinito)
        {
            if (lampeggioVerdeCoroutine != null) StopCoroutine(lampeggioVerdeCoroutine);
            if (immagineBottoneSubmit != null) immagineBottoneSubmit.color = Color.green;
            StartCoroutine(EffettoViaggioNelTempoUscita());
        }
        else
        {
            StartCoroutine(FlashRosso(immagineBottoneSubmit, coloreOriginaleSubmit));
            if (logConsole != null) logConsole.text = "> ACCESSO NEGATO.\n> Devi completare e verificare (INVIO) tutte le fasi prima di procedere al salto temporale.";
        }
    }

    IEnumerator EffettoViaggioNelTempoUscita()
    {
        inTransizione = true;
        if (testoDebriefing != null) testoDebriefing.text = "";
        if (logConsole != null) logConsole.text = "> INIZIALIZZAZIONE SALTO TEMPORALE...\n> RITORNO AL PRESENTE IN CORSO.";

        if (bottoneSubmit != null) bottoneSubmit.gameObject.SetActive(false);
        if (bottoneCheck != null) bottoneCheck.gameObject.SetActive(false);
        if (containerFacile != null) containerFacile.SetActive(false);
        if (containerMedia != null) containerMedia.SetActive(false);
        if (containerDifficile != null) containerDifficile.SetActive(false);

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
        yield return Livello2Manager.AnimazioneIngressoLivello.ScriviTestoDebriefing(
            testoDebriefing,
            GameLocalization.TraduciSeNecessario(fraseDebriefing));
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

        if (animazioneHelp != null) StopCoroutine(animazioneHelp);

        switch (taskCorrente)
        {
            case StatoTask.Facile:
                testoHelp.text = "FASE 1 - JAVA E JVM\n\nCOSA FARE:\nScegli INPUT A, INPUT B, ADD e OUTPUT negli slot, poi premi INVIO. I blocchi dichiarano i valori, calcolano e stampano la somma.\n\nBUILD E JVM:\nLa dimostrazione simula javac: il sorgente Java diventa bytecode in un file .class. Lo stesso file può essere eseguito senza ricompilarlo su sistemi diversi con una JVM compatibile. I blocchi visivi e le finestre sono una simulazione didattica: Windows 95 (1995), Mac OS 9 (1999) e Linux rappresentano piattaforme diverse, non installazioni coeve dello stesso anno.\n\nCONTESTO:\nNel 1991 il Green Project di Sun, guidato da James Gosling, avviò Oak, un linguaggio per dispositivi diversi. Rinominato Java, fu presentato nel 1995. «Write once, run anywhere» esprimeva l'obiettivo della portabilità, non una garanzia: occorreva una JVM compatibile con il sistema.";
                break;
            case StatoTask.Media:
                testoHelp.text = "FASE 2 - BIVIO LOGICO\n\nCOSA FARE:\nInserisci ADD, BIVIO Y e OUTPUT, poi premi INVIO. ADD somma A e B; il bivio stampa POSITIVO o NEGATIVO; OUTPUT stampa il risultato.\n\nPERCHÉ?\nLa condizione IF/ELSE sceglie un ramo in base al valore. Qui non stai gestendo un'eccezione: la dimostrazione mostra come lo stesso bytecode può funzionare su JVM compatibili diverse.";
                break;
            case StatoTask.Difficile:
                testoHelp.text = "FASE 3 - CICLO E AMBITO\n\nCOSA FARE:\nInserisci LOOP e poi INCREMENTO, quindi premi INVIO. A ogni iterazione il programma aggiunge 5 al totale e aumenta il contatore, fino a stampare 5, 10 e 15.\n\nAMBITO:\nLe parentesi graffe delimitano il corpo del ciclo. Una variabile dichiarata dentro un blocco è visibile nel suo ambito; qui i e total sono dichiarate prima del ciclo e rimangono accessibili anche dopo. La dimostrazione è simulata.";
                break;
        }

        MenuManager.ConfiguraTestoAccessibilitaCompatto(testoHelp);
        MenuManager.ConfiguraPannelloHelpResponsive(pannelloHelp, testoHelp);
        animazioneHelp = StartCoroutine(MenuManager.AnimaPannelloHelp(pannelloHelp, true));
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
                testoObiettivo.text = "OBIETTIVO 1: WORA\nIncastra i blocchi (A, B, Calcolo, Stampa). Controlla il codice Java autogenerato e premi INVIO per il test OS.";
                break;
            case StatoTask.Media:
                testoObiettivo.text = "OBIETTIVO 2: BIVIO LOGICO\nScegli il blocco a Y per indicare visivamente la ramificazione del programma. Premi INVIO.";
                break;
            case StatoTask.Difficile:
                testoObiettivo.text = "OBIETTIVO 3: CICLO\nInserisci LOOP e INCREMENTO: ripeti il calcolo tre volte. Premi INVIO.";
                break;
        }
        ConfiguraTestoObiettivo();
    }

    void ConfiguraTestoObiettivo()
    {
        if (testoObiettivo == null) return;

        float dimensioneMassima = testoObiettivo.enableAutoSizing
            ? testoObiettivo.fontSizeMax
            : testoObiettivo.fontSize;
        testoObiettivo.enableAutoSizing = true;
        testoObiettivo.fontSizeMax = dimensioneMassima;
        testoObiettivo.fontSizeMin = Mathf.Min(dimensioneMassima, Mathf.Max(12f, dimensioneMassima * 0.65f));
        testoObiettivo.textWrappingMode = TextWrappingModes.Normal;
        testoObiettivo.overflowMode = TextOverflowModes.Truncate;
    }
}