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
    const string CodiceMediaFisso = "10 LET RES = 10 - 15\n20 GOTO 60";
    const string CodiceMediaSalti = "30 PRINT \"NEGATIVO\"\n40 GOTO 90\n60 IF RES < 0 THEN GOTO 30\n70 PRINT \"POSITIVO\"\n90 END";
    const string CodiceDifficileFisso = "10 LET I = 0\n20 IF I >= 3 THEN GOTO 60\n30 PRINT \"CICLO: \"; I";
    const string CodiceDifficileSalti = "40 LET I = I + 1\n50 GOTO 20\n60 END";

    [Header("Stato Corrente")]
    public StatoTask taskCorrente = StatoTask.Facile;
    private bool inTransizione = false;
    private bool livelloCompletato = false;

    [Header("Transizione")]
    public Image pannelloTransizione;
    public Sprite fotoPeriodo;
    public string fonteFotoPeriodo = "Delcampe Blog";

    [Header("Schermo CRT")]
    public TextMeshProUGUI testoCodiceFisso;
    public TextMeshProUGUI terminaleLog;

    [Header("Pulsante SUBMIT")]
    public Button bottoneSubmit;
    public Image immagineBottoneSubmit;
    private Color coloreOriginaleSubmit;
    private Coroutine lampeggioVerdeCoroutine;
    private Coroutine animazioneClipboard;
    private Vector3 scalaClipboardOriginale;
    private Vector3 posizioneClipboardOriginale;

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
    [TextArea] public string fraseDebriefing = "Sostituire molti GOTO con cicli FOR/NEXT e blocchi IF/ELSE rese il flusso dei programmi più semplice da leggere e correggere. La programmazione strutturata non eliminò GOTO, ma offrì modi più chiari per esprimere iterazioni e condizioni. Restava però un ostacolo rilevante: il software era spesso legato alla specifica piattaforma per cui era stato creato — cioè alla combinazione di architettura hardware (processore) e sistema operativo — e andava quindi adattato o ricompilato per funzionare su macchine diverse.";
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
            testo.enableAutoSizing = true;
            testo.fontSizeMax = testo.fontSize;
            testo.fontSizeMin = Mathf.Min(14f, testo.fontSizeMax);
            testo.textWrappingMode = TextWrappingModes.Normal;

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
                testoFonte.text = GameLocalization.TraduciSeNecessario($"Riferimento visivo: {fonteFotoPeriodo}");
                testoFonte.alignment = TextAlignmentOptions.Right;
                testoFonte.fontSize = 12f;
                testoFonte.color = new Color(0.8f, 0.8f, 0.8f, 0f);
                testoFonte.raycastTarget = false;
                RectTransform rettangoloFonte = testoFonte.rectTransform;
                rettangoloFonte.anchorMin = new Vector2(0.05f, 0.285f);
                rettangoloFonte.anchorMax = new Vector2(0.95f, 0.325f);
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
            float dimensioneMassima = testo.enableAutoSizing ? testo.fontSizeMax : testo.fontSize;
            testo.enableAutoSizing = true;
            testo.fontSizeMin = Mathf.Min(18f, dimensioneMassima);
            testo.fontSizeMax = dimensioneMassima;
            testo.textWrappingMode = TextWrappingModes.Normal;
            testo.text = contenuto;
            testo.maxVisibleCharacters = 0;
            testo.ForceMeshUpdate();
            int caratteriTotali = testo.textInfo.characterCount;
            for (int carattere = 1; carattere <= caratteriTotali; carattere++)
            {
                testo.maxVisibleCharacters = carattere;
                yield return AttendiScrittura(0.04f);
            }
            testo.maxVisibleCharacters = caratteriTotali;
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
            "Anni ’60 — Grazie ai terminali, si lasciarono alle spalle cavi e interruttori del livello precedente. In questo contesto il BASIC (1964) offriva parole chiave simili all’inglese, pensate per avvicinare anche i principianti alla programmazione. L’istruzione GOTO dava grande flessibilità, ma molti salti rendevano difficile seguire il flusso di esecuzione; FOR/NEXT e, nei dialetti successivi, IF/ELSE permisero invece di organizzare in modo più ordinato ripetizioni e scelte, migliorando la leggibilità del codice senza garantire di per sé maggiore velocità.",
            true,
            fonteFotoPeriodo);
        inTransizione = false;
    }

    void ImpostaFaseCorrente()
    {
        RipristinaClipboard();
        if (bottoneFacile) bottoneFacile.SetActive(taskCorrente == StatoTask.Facile);
        if (bottoneMedia) bottoneMedia.SetActive(taskCorrente == StatoTask.Media);
        if (bottoneDifficile) bottoneDifficile.SetActive(taskCorrente == StatoTask.Difficile);

        switch (taskCorrente)
        {
            case StatoTask.Facile:
                if (testoObiettivo) testoObiettivo.text = "FASE 1: IL GOTO SUPERFLUO\nGOTO 60 salta alla riga subito successiva: il programma ci arriverebbe comunque. Cliccalo per rimuoverlo.";
                if (testoCodiceFisso) testoCodiceFisso.text = "10 LET X = 12\n20 LET Y = 5\n30 LET RES = X + Y\n40 PRINT RES";
                if (testoRigaFacile) testoRigaFacile.text = "50 GOTO 60   <color=#FFFF00>[ <size=80%>CLICCA PER ELIMINARE</size> ]</color>\n60 END";
                ImpostaTerminale("> ANALISI: Questo salto porta alla riga immediatamente successiva e non serve.\n> AZIONE RICHIESTA: Rimuovere il GOTO superfluo.");
                break;

            case StatoTask.Media:
                if (testoObiettivo) testoObiettivo.text = "FASE 2: SPAGHETTI CODE\nI salti intrecciano il percorso. Clicca il codice per seguirli e confrontarli con IF/ELSE.";
                if (testoCodiceFisso) testoCodiceFisso.text = CodiceMediaFisso;
                if (testoRigaMedia) testoRigaMedia.text = CodiceMediaSalti.Insert(CodiceMediaSalti.IndexOf('\n'), " <color=#FFFF00>[ <size=80%>CLICCA PER SEGUIRE I SALTI</size> ]</color>");
                ImpostaTerminale("> SPAGHETTI CODE: tanti salti intrecciano il flusso come spaghetti.\n> Clicca il codice e segui le righe evidenziate.");
                break;

            case StatoTask.Difficile:
                if (testoObiettivo) testoObiettivo.text = "FASE 3: IL CICLO FOR\nClicca il codice e segui i salti ripetuti. Poi confrontali con un ciclo FOR/NEXT.";
                if (testoCodiceFisso) testoCodiceFisso.text = CodiceDifficileFisso;
                if (testoRigaDifficile) testoRigaDifficile.text = CodiceDifficileSalti.Insert(CodiceDifficileSalti.IndexOf('\n'), " <color=#FFFF00>[ <size=80%>CLICCA PER SEGUIRE I SALTI</size> ]</color>");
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

        RipristinaClipboard();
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
        ImpostaTerminale("> ELIMINAZIONE IN CORSO...\n> Senza GOTO si passa comunque alla riga 60.");

        if (testoRigaFacile) testoRigaFacile.text = "<color=#FF3333><s>50 GOTO 60</s></color>\n60 END";
        yield return StartCoroutine(EffettoDistruzioneGoto(testoRigaFacile, "50 GOTO 60"));
        GameAnalytics.SbloccaAchievement(2, 1);

        if (testoCodiceFisso) testoCodiceFisso.text = "10 LET X = 12\n20 LET Y = 5\n30 LET RES = X + Y\n40 PRINT RES";
        if (testoRigaFacile) testoRigaFacile.text = "60 END";

        MostraConfronto("PRIMA E DOPO\nPrima: 40 → 50 → 60, con GOTO 60.\nOra: 40 → 60 direttamente.\nEntrambi stampano 17: il salto non serviva.");
        ImpostaTerminale("> GOTO 60 rimosso: si arriva comunque a END.");

        yield return StartCoroutine(AvanzaBarra(0.33f));
        yield return new WaitForSeconds(8.0f);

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

        yield return MostraPercorsoSalti(testoRigaMedia, CodiceMediaFisso, CodiceMediaSalti,
            new[] { 10, 20, 60, 30, 40, 90 });

        if (testoRigaMedia) testoRigaMedia.text = "<color=#FF3333><s>30 PRINT \"NEGATIVO\"\n...[SPAGHETTI CODE]...</s></color>";
        ImpostaTerminale("> RIFERIMENTO STORICO: nel 1968 Edsger Dijkstra criticò l'uso indiscriminato del GOTO.");
        yield return StartCoroutine(EffettoDistruzioneGoto(testoRigaMedia, "30 PRINT \"NEGATIVO\"\n...[SPAGHETTI CODE]..."));

        if (testoCodiceFisso) testoCodiceFisso.text = "LET RES = 10 - 15";

        string codiceDaScrivere = "<color=#00FF66>IF RES >= 0 THEN\n    PRINT \"POSITIVO\"\nELSE\n    PRINT \"NEGATIVO\"\nEND IF</color>";

        yield return StartCoroutine(TypewriterEffect(testoRigaMedia, codiceDaScrivere, 0.05f));
        GameAnalytics.SbloccaAchievement(2, 2);

        MostraConfronto("PRIMA E DOPO\nPrima: salti tra righe da seguire.\nOra: IF/ELSE mostra insieme i casi. Il risultato non cambia: e' piu' facile leggere, modificare e correggere.");
        ImpostaTerminale("> IF/ELSE: stessi risultati.\n> LEGGI IL CONFRONTO SULLA CLIPBOARD.");

        yield return StartCoroutine(AvanzaBarra(0.66f));
        yield return new WaitForSeconds(8.0f);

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

        yield return MostraPercorsoSalti(testoRigaDifficile, CodiceDifficileFisso, CodiceDifficileSalti,
            new[] { 10, 20, 30, 40, 50, 20, 30, 40, 50, 20, 30, 40, 50, 20, 60 });

        if (testoRigaDifficile) testoRigaDifficile.text = "<color=#FF3333><s>40 LET I = I + 1\n50 GOTO 20\n60 END</s></color>";
        ImpostaTerminale("> RACCOLTA VARIABILI: Incapsulamento di Inizializzazione, Condizione e Incremento...");
        yield return StartCoroutine(EffettoDistruzioneGoto(testoRigaDifficile, "40 LET I = I + 1\n50 GOTO 20\n60 END"));

        if (testoCodiceFisso) testoCodiceFisso.text = "";

        string codiceDaScrivere = "<color=#00FF66>FOR I = 0 TO 2\n    PRINT \"CICLO: \"; I\nNEXT I</color>";

        yield return StartCoroutine(TypewriterEffect(testoRigaDifficile, codiceDaScrivere, 0.05f));
        yield return new WaitForSeconds(1.5f);

        ImpostaTerminale("> CICLO STRUTTURATO: FOR/NEXT riunisce contatore e ripetizione.\n> Il GOTO resta disponibile, ma qui non serve.");

        yield return StartCoroutine(AvanzaBarra(1.0f));

        livelloCompletato = true;
        GameAnalytics.CompletaLivello(2);
        GameAnalytics.SbloccaAchievement(2, 3);
        MostraConfronto("PRIMA E DOPO\nPrima: il GOTO riportava alla condizione.\nOra: FOR/NEXT riunisce contatore e ripetizione. Stessi valori, codice piu' facile da seguire.");
        ImpostaTerminale("> FOR/NEXT: stessi valori, senza salti da seguire.\n> <color=#00FF66>PREMI SUBMIT PER AVVIARE IL SALTO TEMPORALE.</color>");

        lampeggioVerdeCoroutine = StartCoroutine(RespiroVerdeContinuo());
    }

    // ==========================================
    // EFFETTI SPECIALI & UTILS
    // ==========================================

    void MostraConfronto(string testo)
    {
        if (testoObiettivo == null) return;
        testoObiettivo.text = testo;
        RipristinaClipboard();
        if (contenitoreObiettivo == null || !contenitoreObiettivo.activeInHierarchy) return;
        scalaClipboardOriginale = contenitoreObiettivo.transform.localScale;
        posizioneClipboardOriginale = contenitoreObiettivo.transform.localPosition;
        animazioneClipboard = StartCoroutine(RichiamaAttenzioneClipboard());
    }

    IEnumerator RichiamaAttenzioneClipboard()
    {
        const float durataIngresso = 1.2f;
        const float durataPausa = 2.4f;
        const float durataRitorno = 0.9f;
        const float durata = durataIngresso + durataPausa + durataRitorno;
        float tempo = 0f;
        while (tempo < durata)
        {
            tempo += Time.deltaTime;
            float movimento;
            float ingrandimento;
            if (tempo < durataIngresso)
            {
                float avanzamento = tempo / durataIngresso;
                float residuo = avanzamento - 1f;
                movimento = 1f + 2.5f * residuo * residuo * residuo + 1.5f * residuo * residuo;
                ingrandimento = 0.05f * movimento +
                    0.035f * Mathf.Sin(avanzamento * 3f * Mathf.PI) * Mathf.Exp(-2f * avanzamento);
            }
            else
            {
                movimento = tempo < durataIngresso + durataPausa
                    ? 1f
                    : 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((tempo - durataIngresso - durataPausa) / durataRitorno));
                ingrandimento = 0.05f * movimento;
            }
            if (contenitoreObiettivo != null)
            {
                contenitoreObiettivo.transform.localPosition = posizioneClipboardOriginale + new Vector3(-145f, -24f, 0f) * movimento;
                contenitoreObiettivo.transform.localScale = scalaClipboardOriginale * (1f + ingrandimento);
            }
            yield return null;
        }
        if (contenitoreObiettivo != null)
        {
            contenitoreObiettivo.transform.localPosition = posizioneClipboardOriginale;
            contenitoreObiettivo.transform.localScale = scalaClipboardOriginale;
        }
        animazioneClipboard = null;
    }

    void RipristinaClipboard()
    {
        if (animazioneClipboard != null)
        {
            StopCoroutine(animazioneClipboard);
            animazioneClipboard = null;
            if (contenitoreObiettivo != null)
            {
                contenitoreObiettivo.transform.localPosition = posizioneClipboardOriginale;
                contenitoreObiettivo.transform.localScale = scalaClipboardOriginale;
            }
        }
    }

    void OnDisable()
    {
        RipristinaClipboard();
    }

    IEnumerator MostraPercorsoSalti(TextMeshProUGUI testoSalti, string codiceFisso, string codiceSalti, int[] percorso)
    {
        int precedente = -1;
        foreach (int riga in percorso)
        {
            if (testoCodiceFisso) testoCodiceFisso.text = EvidenziaRiga(codiceFisso, riga);
            if (testoSalti) testoSalti.text = EvidenziaRiga(codiceSalti, riga);
            string percorsoVisibile = precedente < 0 ? riga.ToString() : precedente + " → " + riga;
            ImpostaTerminale(GameLocalization.TraduciSeNecessario("> ESECUZIONE: segui la riga evidenziata.") +
                "\n" + GameLocalization.TraduciSeNecessario("> PERCORSO: ") + percorsoVisibile);
            precedente = riga;
            yield return new WaitForSeconds(0.8f);
        }
    }

    static string EvidenziaRiga(string codice, int numero)
    {
        string[] righe = codice.Split('\n');
        string prefisso = numero + " ";
        for (int i = 0; i < righe.Length; i++)
        {
            if (righe[i].StartsWith(prefisso))
                righe[i] = "<color=#FFFF00><b>▶ " + righe[i] + "</b></color>";
        }
        return string.Join("\n", righe);
    }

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
                testoHelp.text = "FASE 1 - BASIC A RIGHE NUMERATE\n\nCOSA FARE:\nClicca GOTO 60 per eliminarlo. La riga 60 END è subito dopo: il programma ci arriva anche senza saltare. Il risultato resta 17 e le altre righe restano numerate.\n\nCONTESTO:\nBASIC fu creato al Dartmouth College nel 1964. Negli esempi, LET assegna un valore, PRINT lo stampa e GOTO salta a una riga. Le regole cambiano tra le versioni del linguaggio.";
                break;
            case StatoTask.Media:
                testoHelp.text = "FASE 2 - SPAGHETTI CODE\n\nCOSA FARE:\nClicca il codice e segui le righe evidenziate. Con RES = -5 il percorso è 10 → 20 → 60 → 30 → 40 → 90 e stampa NEGATIVO. Il gioco lo riscrive poi con IF/ELSE.\n\nPERCHÉ SPAGHETTI?\nMolti salti possono intrecciare il percorso come spaghetti: seguire il flusso e trovare errori diventa difficile. Non ogni GOTO causa questo problema.\n\nDOPO:\nIF/ELSE raccoglie i due casi e dà lo stesso risultato, con un flusso più facile da leggere e modificare. I blocchi IF/ELSE comparvero in BASIC successivi, come QuickBASIC.";
                break;
            case StatoTask.Difficile:
                testoHelp.text = "FASE 3 - CICLO FOR/NEXT\n\nCOSA FARE:\nClicca il blocco di codice e segui le righe evidenziate: GOTO riporta più volte alla condizione. Il gioco sostituisce poi i salti con FOR I = 0 TO 2 e NEXT I. Premi SUBMIT quando richiesto.\n\nPERCHÉ CAMBIARE?\nFOR/NEXT riunisce contatore e ripetizione in un unico blocco. Come prima, stampa 0, 1 e 2, ma il ciclo è più facile da seguire. Non è automaticamente più veloce.\n\nCONTESTO:\nFOR/NEXT è presente in molte versioni BASIC; i dettagli della sintassi possono variare.";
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