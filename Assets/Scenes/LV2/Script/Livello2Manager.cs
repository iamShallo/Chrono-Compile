using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Livello2Manager : MonoBehaviour
{
    public enum StatoTask { Facile, Media, Difficile }
    const string IntestazioneTerminale = "> LINGUAGGIO: BASIC\n";

    [Header("Stato Corrente")]
    public StatoTask taskCorrente = StatoTask.Facile;
    private bool inTransizione = false;
    private bool livelloCompletato = false;

    [Header("Transizione")]
    public Image pannelloTransizione;
    public Sprite fotoPeriodo;
    public string fonteFotoPeriodo = "delcampe blog";

    [Header("Schermo CRT")]
    public TextMeshProUGUI testoCodiceFisso;
    public TextMeshProUGUI terminaleLog;

    [Header("Pulsante SUBMIT")]
    public Button bottoneSubmit;
    public Image immagineBottoneSubmit;
    private Color coloreOriginaleSubmit;
    private Coroutine lampeggioVerdeCoroutine;

    [Header("Bottoni Interattivi")]
    public GameObject bottoneFacile;
    public TextMeshProUGUI testoRigaFacile;

    public GameObject bottoneMedia;
    public TextMeshProUGUI testoRigaMedia;

    public GameObject bottoneDifficile;
    public TextMeshProUGUI testoRigaDifficile;

    [Header("Interfaccia e Obiettivi")]
    public TextMeshProUGUI testoObiettivo;
    public Image barraTemporaleFill;
    public GameObject contenitoreBarraTemporale;
    public GameObject contenitoreObiettivo;

    [Header("Sistema Help")]
    public GameObject pannelloHelp;
    public TextMeshProUGUI testoHelp;
    public GameObject pannelloAchievement;
    public TextMeshProUGUI testoAchievement;

    [Header("Debriefing")]
    public TextMeshProUGUI testoDebriefing;
    [TextArea] public string fraseDebriefing = "Il labirinto dei salti ciechi cade nel silenzio. Dalle ceneri dello Spaghetti Code sorge una nuova architettura: il codice trova la sua struttura. Una nuova era si avvicina: Java viene compilato in bytecode, eseguito dalla Java Virtual Machine. Con una JVM compatibile su Windows, Linux o macOS, lo stesso bytecode puo' essere eseguito su sistemi diversi senza ricompilare il programma per ciascuno.";
    private bool cursoreVisibile;
    private Coroutine animazioneHelp;

    void Start()
    {
        if (pannelloAchievement == null) pannelloAchievement = pannelloHelp;
        if (testoAchievement == null) testoAchievement = testoHelp;
        AchievementNotification notificaAchievement = gameObject.AddComponent<AchievementNotification>();
        notificaAchievement.Configura(pannelloAchievement, testoAchievement);
        GameAnalytics.IniziaLivello(2);
        if (pannelloHelp != null) pannelloHelp.SetActive(false);
        if (barraTemporaleFill != null) barraTemporaleFill.fillAmount = 0f;

        if (immagineBottoneSubmit != null) coloreOriginaleSubmit = immagineBottoneSubmit.color;

        if (pannelloTransizione != null) StartCoroutine(EffettoFadeIn());
        MenuManager.ApplicaFontAccessibilita();

        ImpostaFaseCorrente();
        StartCoroutine(CursoreLampeggiante());
    }

    public static class AnimazioneIngressoLivello
    {
        private static float accelerazioneScritturaFinoA;
        private const float DurataAccelerazioneScrittura = 0.7f;
        private const float MoltiplicatoreAccelerazioneScrittura = 0.15f;

        public static IEnumerator Esegui(Image pannelloTransizione, Sprite fotoPeriodo, string descrizionePeriodo, bool entraDaDestra, string fonteFotoPeriodo = null)
        {
            if (pannelloTransizione == null)
                yield break;

            pannelloTransizione.gameObject.SetActive(true);
            pannelloTransizione.raycastTarget = true;
            pannelloTransizione.color = Color.black;

            Image foto = null;
            TextMeshProUGUI testo = null;
            if (fotoPeriodo != null)
            {
                GameObject oggettoFoto = new GameObject("FotoIngressoLivello", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                oggettoFoto.transform.SetParent(pannelloTransizione.transform, false);
                foto = oggettoFoto.GetComponent<Image>();
                foto.sprite = fotoPeriodo;
                foto.preserveAspect = true;
                foto.raycastTarget = false;

                RectTransform rettangoloFoto = foto.rectTransform;
                rettangoloFoto.anchorMin = new Vector2(0.15f, 0.31f);
                rettangoloFoto.anchorMax = new Vector2(0.85f, 0.75f);
                rettangoloFoto.offsetMin = Vector2.zero;
                rettangoloFoto.offsetMax = Vector2.zero;
                rettangoloFoto.anchoredPosition = new Vector2(entraDaDestra ? 1200f : -1200f, 0f);
                rettangoloFoto.localScale = Vector3.one * 0.82f;
                oggettoFoto.transform.SetAsLastSibling();
            }

            GameObject oggettoTesto = new GameObject("TestoPeriodoIngresso", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            oggettoTesto.transform.SetParent(pannelloTransizione.transform, false);
            testo = oggettoTesto.GetComponent<TextMeshProUGUI>();
            string descrizioneTradotta = GameLocalization.TraduciSeNecessario(descrizionePeriodo);
            testo.text = GameLocalization.TraduciSeNecessario(
                $"<size=70%>ARCHIVIO CRONOLOGICO // COORDINATA TEMPORALE</size>\n<b>PERIODO INDIVIDUATO</b>\n{descrizioneTradotta}");
            testo.alignment = TextAlignmentOptions.Center;
            testo.fontSize = 27f;
            testo.color = Color.white;
            testo.maxVisibleCharacters = 0;
            testo.raycastTarget = false;
            if (MenuManager.FontDislessiaAttivo)
                MenuManager.ConfiguraTestoDinamico(testo);

            RectTransform rettangoloTesto = testo.rectTransform;
            rettangoloTesto.anchorMin = new Vector2(0.12f, 0.08f);
            rettangoloTesto.anchorMax = new Vector2(0.88f, 0.28f);
            rettangoloTesto.offsetMin = Vector2.zero;
            rettangoloTesto.offsetMax = Vector2.zero;
            oggettoTesto.transform.SetAsLastSibling();

            GameObject oggettoFonte = null;
            TextMeshProUGUI testoFonte = null;
            if (!string.IsNullOrWhiteSpace(fonteFotoPeriodo))
            {
                oggettoFonte = new GameObject("FonteFotoPeriodo", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                oggettoFonte.transform.SetParent(pannelloTransizione.transform, false);
                testoFonte = oggettoFonte.GetComponent<TextMeshProUGUI>();
                testoFonte.text = GameLocalization.TraduciSeNecessario($"Fonte immagine: {fonteFotoPeriodo}");
                testoFonte.alignment = TextAlignmentOptions.Right;
                testoFonte.fontSize = 17f;
                testoFonte.color = new Color(0.65f, 0.65f, 0.65f, 0f);
                testoFonte.raycastTarget = false;
                RectTransform rettangoloFonte = testoFonte.rectTransform;
                rettangoloFonte.anchorMin = new Vector2(0.52f, 0.285f);
                rettangoloFonte.anchorMax = new Vector2(0.88f, 0.32f);
                rettangoloFonte.offsetMin = Vector2.zero;
                rettangoloFonte.offsetMax = Vector2.zero;
                oggettoFonte.transform.SetAsLastSibling();
            }

            GameObject oggettoAvviso = new GameObject("AvvisoClickIngresso", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            oggettoAvviso.transform.SetParent(pannelloTransizione.transform, false);
            TextMeshProUGUI avviso = oggettoAvviso.GetComponent<TextMeshProUGUI>();
            avviso.alignment = TextAlignmentOptions.Center;
            avviso.fontSize = 18f;
            avviso.color = Color.white;
            avviso.raycastTarget = false;
            RectTransform rettangoloAvviso = avviso.rectTransform;
            rettangoloAvviso.anchorMin = new Vector2(0.12f, 0.015f);
            rettangoloAvviso.anchorMax = new Vector2(0.88f, 0.075f);
            rettangoloAvviso.offsetMin = Vector2.zero;
            rettangoloAvviso.offsetMax = Vector2.zero;
            oggettoAvviso.transform.SetAsLastSibling();
            oggettoAvviso.SetActive(false);

            float durataIngresso = 3.8f;
            float tempoInizio = Time.time;
            while (Time.time < tempoInizio + durataIngresso)
            {
                float t = Mathf.Clamp01((Time.time - tempoInizio) / durataIngresso);
                float andamento = Mathf.SmoothStep(0f, 1f, t);

                if (foto != null)
                {
                    foto.rectTransform.anchoredPosition = new Vector2(
                        Mathf.Lerp(entraDaDestra ? 1200f : -1200f, 0f, andamento), 0f);
                    foto.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.82f, 1f, andamento);
                    foto.color = Color.white;
                }
                yield return null;
            }

            if (foto != null)
                foto.rectTransform.anchoredPosition = Vector2.zero;
            if (testoFonte != null)
            {
                float durataComparsaFonte = 0.8f;
                tempoInizio = Time.time;
                while (Time.time < tempoInizio + durataComparsaFonte)
                {
                    float t = Mathf.Clamp01((Time.time - tempoInizio) / durataComparsaFonte);
                    testoFonte.color = new Color(0.65f, 0.65f, 0.65f, Mathf.SmoothStep(0f, 1f, t));
                    yield return null;
                }
                testoFonte.color = new Color(0.65f, 0.65f, 0.65f, 1f);
            }
            yield return ScriviTesto(testo);
            yield return AttendiClickMouse(avviso, "CLICCA PER SALTO TEMPORALE");

            float durataUscita = 3.2f;
            tempoInizio = Time.time;
            while (Time.time < tempoInizio + durataUscita)
            {
                float t = Mathf.Clamp01((Time.time - tempoInizio) / durataUscita);
                float andamentoUscita = Mathf.SmoothStep(0f, 1f, t);
                if (foto != null)
                {
                    foto.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 2.6f, andamentoUscita);
                    foto.color = new Color(1f, 1f, 1f, 1f - andamentoUscita);
                }
                if (testo != null)
                    testo.color = new Color(1f, 1f, 1f, 1f - andamentoUscita);
                if (testoFonte != null)
                    testoFonte.color = new Color(0.65f, 0.65f, 0.65f, 1f - andamentoUscita);
                yield return null;
            }

            // La foto scompare nel nero, poi il livello viene rivelato dal fade.
            yield return new WaitForSeconds(0.6f);
            tempoInizio = Time.time;
            while (Time.time < tempoInizio + 1.8f)
            {
                float t = Mathf.Clamp01((Time.time - tempoInizio) / 1.8f);
                pannelloTransizione.color = new Color(0f, 0f, 0f, 1f - Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }

            Object.Destroy(oggettoTesto);
            if (oggettoFonte != null)
                Object.Destroy(oggettoFonte);
            Object.Destroy(oggettoAvviso);
            if (foto != null)
                Object.Destroy(foto.gameObject);
            pannelloTransizione.color = new Color(0f, 0f, 0f, 0f);
            pannelloTransizione.raycastTarget = false;
            pannelloTransizione.gameObject.SetActive(false);
        }

        private static IEnumerator AttendiClickMouse(TextMeshProUGUI avviso, string messaggio)
        {
            if (avviso == null)
                yield break;

            avviso.text = GameLocalization.TraduciSeNecessario(messaggio);
            avviso.gameObject.SetActive(true);
            Color coloreOriginale = avviso.color;
            while (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            {
                float alpha = AlphaLampeggioLento();
                avviso.color = new Color(coloreOriginale.r, coloreOriginale.g, coloreOriginale.b, coloreOriginale.a * alpha);
                yield return null;
            }
            avviso.color = coloreOriginale;
            avviso.gameObject.SetActive(false);
        }

        public static IEnumerator AttendiContinuazione(TextMeshProUGUI testoDebriefing)
        {
            if (testoDebriefing == null)
                yield break;

            Canvas canvas = testoDebriefing.canvas;
            Transform genitoreAvviso = canvas != null ? canvas.rootCanvas.transform : testoDebriefing.transform.parent;
            RectTransform areaAvviso = genitoreAvviso as RectTransform;
            float altezzaAvviso = 44f;
            float larghezzaAvviso = areaAvviso != null ? areaAvviso.rect.width : testoDebriefing.rectTransform.rect.width;

            GameObject oggettoAvviso = new GameObject("AvvisoContinuazioneDebriefing", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            oggettoAvviso.transform.SetParent(genitoreAvviso, false);
            oggettoAvviso.transform.SetAsLastSibling();
            TextMeshProUGUI avviso = oggettoAvviso.GetComponent<TextMeshProUGUI>();
            avviso.text = GameLocalization.TraduciSeNecessario("CLICCA PER CONTINUARE");
            avviso.font = testoDebriefing.font;
            avviso.fontSharedMaterial = testoDebriefing.fontSharedMaterial;
            avviso.fontSize = testoDebriefing.fontSize * 0.8f;
            avviso.fontStyle = FontStyles.Bold;
            avviso.alignment = TextAlignmentOptions.Center;
            avviso.verticalAlignment = VerticalAlignmentOptions.Middle;
            avviso.color = testoDebriefing.color;
            avviso.raycastTarget = false;

            RectTransform rettangoloAvviso = avviso.rectTransform;
            rettangoloAvviso.anchorMin = new Vector2(0.5f, 0f);
            rettangoloAvviso.anchorMax = new Vector2(0.5f, 0f);
            rettangoloAvviso.pivot = new Vector2(0.5f, 0f);
            rettangoloAvviso.sizeDelta = new Vector2(larghezzaAvviso, altezzaAvviso);
            rettangoloAvviso.anchoredPosition = new Vector2(0f, 12f);

            Color coloreOriginale = avviso.color;
            while (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            {
                float alpha = AlphaLampeggioLento();
                avviso.color = new Color(coloreOriginale.r, coloreOriginale.g, coloreOriginale.b, coloreOriginale.a * alpha);
                yield return null;
            }
            avviso.color = coloreOriginale;
            Object.Destroy(oggettoAvviso);
        }

        private static float AlphaLampeggioLento()
        {
            return Mathf.Lerp(0.35f, 1f, (Mathf.Sin(Time.unscaledTime * 2f) + 1f) * 0.5f);
        }

        private static IEnumerator ScriviTesto(TextMeshProUGUI testo)
        {
            if (testo == null)
                yield break;

            testo.text = GameLocalization.TraduciSeNecessario(testo.text);
            testo.ForceMeshUpdate();
            int caratteriTotali = testo.textInfo.characterCount;
            testo.maxVisibleCharacters = 0;

            for (int carattere = 1; carattere <= caratteriTotali; carattere++)
            {
                testo.maxVisibleCharacters = carattere;
                testo.ForceMeshUpdate();

                char ultimoCarattere = testo.textInfo.characterInfo[carattere - 1].character;
                float ritardo = 0.045f;
                if (ultimoCarattere == '.' || ultimoCarattere == ':' || ultimoCarattere == '—')
                    ritardo = 0.24f;
                else if (ultimoCarattere == ',' || ultimoCarattere == '\n')
                    ritardo = 0.14f;

                yield return AttendiScrittura(ritardo);
            }

            testo.maxVisibleCharacters = caratteriTotali;
        }

        public static IEnumerator ScriviTestoDebriefing(TextMeshProUGUI testo, string contenuto)
        {
            if (testo == null)
                yield break;

            contenuto = GameLocalization.TraduciSeNecessario(contenuto);
            testo.text = "";
            foreach (char carattere in contenuto)
            {
                testo.text += carattere;
                yield return AttendiScrittura(0.04f);
            }
        }

        private static IEnumerator AttendiScrittura(float durata)
        {
            float trascorso = 0f;
            while (trascorso < durata)
            {
                if ((Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
                    (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame))
                {
                    accelerazioneScritturaFinoA = Time.unscaledTime + DurataAccelerazioneScrittura;
                }

                float moltiplicatoreTempo = Time.unscaledTime < accelerazioneScritturaFinoA
                    ? 1f / MoltiplicatoreAccelerazioneScrittura
                    : 1f;
                trascorso += Time.unscaledDeltaTime * moltiplicatoreTempo;
                yield return null;
            }
        }
    }

    IEnumerator EffettoFadeIn()
    {
        inTransizione = true;
        yield return AnimazioneIngressoLivello.Esegui(
            pannelloTransizione,
            fotoPeriodo,
            "Anni 60 — La corsa verso il futuro accelera: i computer entrano nei laboratori e la programmazione diventa il linguaggio di una nuova epoca.",
            true,
            fonteFotoPeriodo);
        inTransizione = false;
    }

    void ImpostaFaseCorrente()
    {
        if (bottoneFacile) bottoneFacile.SetActive(taskCorrente == StatoTask.Facile);
        if (bottoneMedia) bottoneMedia.SetActive(taskCorrente == StatoTask.Media);
        if (bottoneDifficile) bottoneDifficile.SetActive(taskCorrente == StatoTask.Difficile);

        switch (taskCorrente)
        {
            case StatoTask.Facile:
                if (testoObiettivo) testoObiettivo.text = "FASE 1: I NUMERI DI RIGA E IL GOTO\nNegli anni '60 l'esecuzione seguiva i numeri di riga. Clicca il GOTO ridondante alla fine per pulire il codice.";
                if (testoCodiceFisso) testoCodiceFisso.text = "10 LET X = 12\n20 LET Y = 5\n30 LET RES = X + Y\n40 PRINT RES";
                if (testoRigaFacile) testoRigaFacile.text = "50 GOTO 60   <color=#FFFF00>[ <size=80%>CLICCA PER ELIMINARE</size> ]</color>\n60 END";
                ImpostaTerminale("> ANALISI: Il flusso salta a fine programma senza motivo (tic dell'epoca).\n> AZIONE RICHIESTA: Rimuovere il salto superfluo.");
                break;

            case StatoTask.Media:
                if (testoObiettivo) testoObiettivo.text = "FASE 2: LO 'SPAGHETTI CODE'\nSenza costrutti moderni, i programmatori usavano GOTO condizionali creando percorsi illeggibili. Cliccalo per modernizzarlo.";
                if (testoCodiceFisso) testoCodiceFisso.text = "10 LET RES = 10 - 15\n20 REM CONTROLLO SEGNO";
                if (testoRigaMedia) testoRigaMedia.text = "30 IF RES < 0 THEN GOTO 70   <color=#FFFF00>[ <size=80%>REFACTOR IN IF/ELSE</size> ]</color>\n40 PRINT \"POSITIVO\"\n50 GOTO 80\n70 PRINT \"NEGATIVO\"\n80 END";
                ImpostaTerminale("> ANALISI: Seguire la logica richiede salti mentali su e giu' per il file.\n> AZIONE RICHIESTA: Imporre blocco logico IF/ELSE.");
                break;

            case StatoTask.Difficile:
                if (testoObiettivo) testoObiettivo.text = "FASE 3: IL CICLO FOR\nPer contare fino a 3 servono ben 6 righe incasinate. Clicca il blocco finale per compattare tutto nell'elegante ciclo FOR.";
                if (testoCodiceFisso) testoCodiceFisso.text = "10 LET I = 0\n20 IF I >= 3 THEN GOTO 60\n30 PRINT \"CICLO: \" + I";
                if (testoRigaDifficile) testoRigaDifficile.text = "40 LET I = I + 1\n50 GOTO 20  <color=#FFFF00>[ <size=80%>REFACTOR IN FOR LOOP</size> ]</color>\n60 END";
                ImpostaTerminale("> ANALISI: Inizializzazione, condizione e incremento sono sparsi ovunque.\n> AZIONE RICHIESTA: Compattare nel costrutto moderno FOR.");
                break;
        }
    }

    void ImpostaTerminale(string testo)
    {
        if (terminaleLog != null)
            terminaleLog.text = IntestazioneTerminale + testo;
    }

    // --- MECCANICA TASTO SUBMIT ---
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

            StartCoroutine(EffettoViaggioNelTempoUscita());
        }
    }

    IEnumerator FlashErroreRosso()
    {
        GameAnalytics.RegistraErrore();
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

    IEnumerator EffettoViaggioNelTempoUscita()
    {
        inTransizione = true;
        if (testoDebriefing != null) testoDebriefing.text = "";
        ImpostaTerminale("> COMANDO ACCETTATO.\n> INIZIALIZZAZIONE SALTO TEMPORALE IN CORSO...");

        if (bottoneSubmit != null) bottoneSubmit.gameObject.SetActive(false);
        if (bottoneFacile != null) bottoneFacile.SetActive(false);
        if (bottoneMedia != null) bottoneMedia.SetActive(false);
        if (bottoneDifficile != null) bottoneDifficile.SetActive(false);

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

        // CARICAMENTO EFFETTIVO DELLA SCENA DEL LIVELLO 3
        SceneManager.LoadScene("LV3");
    }

    IEnumerator MostraDebriefing()
    {
        if (testoDebriefing == null)
        {
            yield return new WaitForSeconds(1f);
            yield break;
        }

        yield return AnimazioneIngressoLivello.ScriviTestoDebriefing(testoDebriefing, fraseDebriefing);
        yield return AnimazioneIngressoLivello.AttendiContinuazione(testoDebriefing);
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

    // --- FASE 1: FACILE ---
    public void CliccatoRigaFacile()
    {
        if (inTransizione || taskCorrente != StatoTask.Facile) return;
        StartCoroutine(RisolviFacileCoroutine());
    }

    IEnumerator RisolviFacileCoroutine()
    {
        inTransizione = true;
        ImpostaTerminale("> ELIMINAZIONE IN CORSO...\n> La macchina ora sa scorrere il codice verso il basso naturalmente.");

        if (testoRigaFacile) testoRigaFacile.text = "<color=#FF3333><s>50 GOTO 60</s></color>\n60 END";
        yield return StartCoroutine(EffettoDistruzioneGoto(testoRigaFacile, "50 GOTO 60"));
        GameAnalytics.SbloccaAchievement(2, 1);

        if (testoCodiceFisso) testoCodiceFisso.text = "10 LET X = 12\n20 LET Y = 5\n30 LET RES = X + Y\n40 PRINT RES";
        if (testoRigaFacile) testoRigaFacile.text = "60 END";

        ImpostaTerminale("> SUCCESSO: Flusso lineare ripristinato. Numeri di riga obsoleti rimossi.");

        yield return StartCoroutine(AvanzaBarra(0.33f));
        yield return new WaitForSeconds(4.0f);

        taskCorrente = StatoTask.Media;
        inTransizione = false;
        ImpostaFaseCorrente();
    }

    // --- FASE 2: MEDIA ---
    public void CliccatoRigaMedia()
    {
        if (inTransizione || taskCorrente != StatoTask.Media) return;
        StartCoroutine(RisolviMediaCoroutine());
    }

    IEnumerator RisolviMediaCoroutine()
    {
        inTransizione = true;

        if (testoRigaMedia) testoRigaMedia.text = "<color=#FF3333><s>30 IF RES < 0 THEN GOTO 70\n...[SPAGHETTI CODE]...</s></color>";
        ImpostaTerminale("> APPLICAZIONE 'PROGRAMMAZIONE STRUTTURATA' (Edsger Dijkstra, 1968)...");
        yield return StartCoroutine(EffettoDistruzioneGoto(testoRigaMedia, "30 IF RES < 0 THEN GOTO 70\n...[SPAGHETTI CODE]..."));

        if (testoCodiceFisso) testoCodiceFisso.text = "10 LET RES = 10 - 15\n20 REM CONTROLLO SEGNO\n";

        string codiceDaScrivere = "<color=#00FF66>IF RES >= 0 THEN\n    PRINT \"POSITIVO\"\nELSE\n    PRINT \"NEGATIVO\"\nEND IF</color>";

        yield return StartCoroutine(TypewriterEffect(testoRigaMedia, codiceDaScrivere, 0.05f));
        GameAnalytics.SbloccaAchievement(2, 2);

        ImpostaTerminale("> SUCCESSO: Logica organizzata nei rami IF/ELSE. Il codice ora e' leggibile.");

        yield return StartCoroutine(AvanzaBarra(0.66f));
        yield return new WaitForSeconds(5.0f);

        taskCorrente = StatoTask.Difficile;
        inTransizione = false;
        ImpostaFaseCorrente();
    }

    // --- FASE 3: DIFFICILE ---
    public void CliccatoRigaDifficile()
    {
        if (inTransizione || taskCorrente != StatoTask.Difficile) return;
        StartCoroutine(RisolviDifficileCoroutine());
    }

    IEnumerator RisolviDifficileCoroutine()
    {
        inTransizione = true;

        if (testoRigaDifficile) testoRigaDifficile.text = "<color=#FF3333><s>40 LET I = I + 1\n50 GOTO 20\n60 END</s></color>";
        ImpostaTerminale("> RACCOLTA VARIABILI: Incapsulamento di Inizializzazione, Condizione e Incremento...");
        yield return StartCoroutine(EffettoDistruzioneGoto(testoRigaDifficile, "40 LET I = I + 1\n50 GOTO 20\n60 END"));

        if (testoCodiceFisso) testoCodiceFisso.text = "10 LET I = 0\n20 REM CICLO CON FOR/NEXT\n";

        string codiceDaScrivere = "<color=#00FF66>FOR I = 0 TO 2\n    PRINT \"CICLO: \"; I\nNEXT I</color>";

        yield return StartCoroutine(TypewriterEffect(testoRigaDifficile, codiceDaScrivere, 0.05f));
        yield return new WaitForSeconds(1.5f);

        ImpostaTerminale("> RIVOLUZIONE COMPLETATA: 6 righe di Spaghetti Code ridotte a 3 righe eleganti.\n> L'era del GOTO e' finita.");

        yield return StartCoroutine(AvanzaBarra(1.0f));

        livelloCompletato = true;
        GameAnalytics.CompletaLivello(2);
        GameAnalytics.SbloccaAchievement(2, 3);
        ImpostaTerminale("> STRUTTURA DEL PROGRAMMA COMPLETATA. SISTEMA STABILE.\n> <color=#00FF66>PREMI SUBMIT PER AVVIARE IL SALTO TEMPORALE.</color>");

        lampeggioVerdeCoroutine = StartCoroutine(RespiroVerdeContinuo());
    }

    // ==========================================
    // EFFETTI SPECIALI & UTILS
    // ==========================================

    IEnumerator TypewriterEffect(TextMeshProUGUI casellaTesto, string testoCompleto, float ritardoLettera)
    {
        if (casellaTesto == null) yield break;
        casellaTesto.text = "";
        bool isRichTextTag = false;

        foreach (char lettera in testoCompleto.ToCharArray())
        {
            if (lettera == '<') isRichTextTag = true;
            casellaTesto.text += lettera;
            if (lettera == '>') isRichTextTag = false;

            if (!isRichTextTag)
                yield return new WaitForSeconds(ritardoLettera);
        }
    }

    IEnumerator EffettoDistruzioneGoto(TextMeshProUGUI testoTarget, string testoOriginale)
    {
        if (testoTarget == null) yield break;
        const string caratteriGlitch = "#@$%&*!?01";
        float tempo = 0f;
        while (tempo < 1.2f)
        {
            char[] caratteri = testoOriginale.ToCharArray();
            for (int i = 0; i < caratteri.Length; i++)
            {
                if (Random.value > 0.5f && caratteri[i] != ' ')
                    caratteri[i] = caratteriGlitch[Random.Range(0, caratteriGlitch.Length)];
            }
            testoTarget.text = $"<color=#FF3333><s>{new string(caratteri)}</s> [ELIMINAZIONE...]</color>";
            tempo += 0.08f;
            yield return new WaitForSeconds(0.08f);
        }
    }

    IEnumerator CursoreLampeggiante()
    {
        while (true)
        {
            if (terminaleLog != null && !string.IsNullOrEmpty(terminaleLog.text))
            {
                string testo = terminaleLog.text.Replace("\n█", "").Replace("█", "");
                terminaleLog.text = cursoreVisibile ? testo : testo + "\n█";
                cursoreVisibile = !cursoreVisibile;
            }
            yield return new WaitForSeconds(0.45f);
        }
    }

    IEnumerator AvanzaBarra(float targetValue)
    {
        if (barraTemporaleFill == null) yield break;
        float inizio = Time.time, valIniziale = barraTemporaleFill.fillAmount;
        float durataAnimazione = 2.5f;

        while (Time.time < inizio + durataAnimazione)
        {
            float t = (Time.time - inizio) / durataAnimazione;
            t = t * t * (3f - 2f * t);
            barraTemporaleFill.fillAmount = Mathf.Lerp(valIniziale, targetValue, t);
            yield return null;
        }
        barraTemporaleFill.fillAmount = targetValue;
    }

    // === FIX HELP LIVELLO 2 ===
    public void ApriHelp()
    {
        GameAnalytics.RegistraAiuto();
        if (inTransizione && livelloCompletato) return;
        if (pannelloHelp == null || testoHelp == null) return;

        if (animazioneHelp != null) StopCoroutine(animazioneHelp);

        switch (taskCorrente)
        {
            case StatoTask.Facile:
                testoHelp.text = "MANUALE - FASE 1: BASIC A RIGHE NUMERATE\n\nLINGUAGGIO:\nBASIC significa Beginner's All-purpose Symbolic Instruction Code. Fu creato al Dartmouth College nel 1964 per rendere la programmazione piu' accessibile. Gli esempi richiamano il BASIC classico: numeri di riga, LET per assegnare, PRINT per stampare e GOTO per saltare a una riga.\n\nCOME GIOCARE:\nRimuovi il GOTO 60 finale: in questo programma il salto non serve, perche' l'esecuzione arriva comunque alla riga END. Le altre righe restano numerate.\n\nCONTESTO:\nBASIC ebbe molte versioni e la sintassi cambio' nel tempo; LET, PRINT e GOTO sono comuni nelle prime versioni, ma non ogni dialetto richiede LET o usa le stesse regole.";
                break;
            case StatoTask.Media:
                testoHelp.text = "MANUALE - FASE 2: IF/ELSE STRUTTURATO\n\nLINGUAGGIO:\nIl codice di partenza usa BASIC classico a righe numerate: IF ... THEN GOTO trasferisce il controllo a un'altra riga. La versione riorganizzata mostra IF/ELSE a blocchi, una forma disponibile in dialetti BASIC successivi come QuickBASIC; non e' la sintassi del Dartmouth BASIC originale.\n\nCOME GIOCARE:\nSostituisci i salti tra righe con due rami espliciti: uno stampa POSITIVO, l'altro NEGATIVO.\n\nCONTESTO:\nLa programmazione strutturata promuove sequenza, selezione e iterazione, rendendo piu' chiaro il flusso. Il GOTO resta una caratteristica del linguaggio: il livello mostra perche' limitarne l'uso puo' facilitare la lettura.";
                break;
            case StatoTask.Difficile:
                testoHelp.text = "MANUALE - FASE 3: CICLO FOR/NEXT\n\nLINGUAGGIO:\nFOR ... TO ... NEXT e' un costrutto di ciclo presente in molte versioni BASIC. La forma mostrata segue la sintassi BASIC strutturata; i dettagli, come gli indici iniziali, possono variare tra le versioni.\n\nCOME GIOCARE:\nSostituisci il controllo e il salto all'indietro con FOR I = 0 TO 2 e NEXT I. Il ciclo stampa tre valori: 0, 1 e 2.\n\nCONTESTO:\nFOR/NEXT esprime un'iterazione con contatore, mentre il codice iniziale realizza la ripetizione con IF e GOTO. Sono due modi di descrivere il flusso; il costrutto non rende automaticamente ogni programma piu' veloce.";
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
}