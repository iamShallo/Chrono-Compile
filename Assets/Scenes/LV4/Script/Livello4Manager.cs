using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class Livello4Manager : MonoBehaviour
{
    public enum StatoTask { Facile, Media, Difficile }
    public enum EsitoPromptLivello4
    {
        Valido,
        RichiestaAmbigua,
        NonRiconosciuto,
        GestioneErroreMancante,
        LimiteQuantitativoMancante
    }

    public static class PromptClassifierLivello4
    {
        public static EsitoPromptLivello4 Valuta(StatoTask task, string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                return EsitoPromptLivello4.NonRiconosciuto;

            string[] parole = System.Text.RegularExpressions.Regex.Split(
                prompt.ToLowerInvariant(),
                @"[^\p{L}\p{N}]+");

            switch (task)
            {
                case StatoTask.Facile:
                    if (!Contiene(parole, "somma", "addizione", "sommare", "aggiungi", "aggiungere", "add", "addition", "sum", "sumar"))
                        return EsitoPromptLivello4.NonRiconosciuto;

                    return Contiene(parole, "due", "two", "2")
                        ? EsitoPromptLivello4.Valido
                        : EsitoPromptLivello4.RichiestaAmbigua;

                case StatoTask.Media:
                    if (!Contiene(parole, "dividi", "divisione", "dividere", "divide", "division"))
                        return EsitoPromptLivello4.NonRiconosciuto;

                    return Contiene(parole, "zero", "errore", "eccezione", "error", "exception", "handle", "0")
                        ? EsitoPromptLivello4.Valido
                        : EsitoPromptLivello4.GestioneErroreMancante;

                case StatoTask.Difficile:
                    if (!Contiene(parole, "ciclo", "loop", "for", "while"))
                        return EsitoPromptLivello4.NonRiconosciuto;

                    return HaLimiteQuantitativo(parole)
                        ? EsitoPromptLivello4.Valido
                        : EsitoPromptLivello4.LimiteQuantitativoMancante;

                default:
                    return EsitoPromptLivello4.NonRiconosciuto;
            }
        }

        static bool Contiene(string[] parole, params string[] termini)
        {
            foreach (string parola in parole)
            {
                foreach (string termine in termini)
                {
                    if (parola == termine)
                        return true;
                }
            }

            return false;
        }

        static bool HaLimiteQuantitativo(string[] parole)
        {
            foreach (string parola in parole)
            {
                if (parola.Length == 0)
                    continue;

                bool numerica = true;
                foreach (char carattere in parola)
                {
                    if (!char.IsDigit(carattere))
                    {
                        numerica = false;
                        break;
                    }
                }

                if (numerica)
                    return true;
            }

            return false;
        }
    }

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
    public string fonteFotoPeriodo = "messaanuovo.it";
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
    [TextArea] public string fraseDebriefing = "Dagli interruttori degli anni ’40 agli assistenti odierni, ogni salto tecnologico ha rimosso un ostacolo introducendo nuovi vincoli: dal ricablaggio alla memoria limitata, dai salti confusi alla dipendenza dai runtime, fino al controllo dell’output dell’IA. Gli strumenti evolvono, ma fissare requisiti chiari, comprendere la logica del codice, collaudarlo e assumersi la responsabilità del risultato finale restano compiti umani.";

    [Header("Tasto SUBMIT (Fine Gioco)")]
    public Button bottoneSubmit;
    public Image immagineBottoneSubmit;
    private Color coloreOriginaleSubmit;
    private Coroutine lampeggioVerdeCoroutine;
    private Coroutine animazioneHelp;
    private string codiceInAttesaDiCopia;
    private string codiceCopiato;
    private string rigaErrataDaCorreggere;
    private string rigaCorrettaAttesa;

    private bool attesaIA = false;
    private bool primoMessaggioInviato = false;
    private bool rispostaPromptInglese;
    private bool codiceIncollato = false;
    private bool trasferimentoDisponibile = false;
    private bool incollaInCorso = false;
    private int erroriPromptConsecutivi = 0;
    private StatoTask faseUltimoErrore;
    private Vector2 posizioneTerminaleOriginale;
    private GameObject contenitoreOutput;
    private Transform genitoreTerminale;
    private Vector2 terminaleAnchorMin;
    private Vector2 terminaleAnchorMax;
    private Vector2 terminalePivot;
    private Vector2 terminaleDimensione;
    private Vector2 terminalePosizione;
    private int terminaleIndice;
    private ContentSizeFitter adattatoreOutput;
    private LayoutElement layoutOutput;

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
        if (testoTerminale != null) posizioneTerminaleOriginale = testoTerminale.rectTransform.anchoredPosition;
        if (campoPrompt != null) campoPrompt.onSubmit.AddListener(InviaPromptDaTastiera);

        MenuManager.ApplicaFontAccessibilita();
        ConfiguraTestiResponsive();

        testoChat.text = "";
        testoCodiceGenerato.text = GameLocalization.IngleseAttivo
            ? "<color=#555555>// Waiting for a prompt to generate code...</color>"
            : "<color=#555555>// In attesa del prompt per la generazione...</color>";
        testoTerminale.text = "> STANDBY";

        if (pannelloTransizione != null) StartCoroutine(EffettoFadeIn());

        AggiornaInterfacciaMetaGioco();
    }

    void ConfiguraTestiResponsive()
    {
        ConfiguraTestoResponsive(campoPrompt != null ? campoPrompt.textComponent : null);
        ConfiguraTestoResponsive(testoChat, false);
        ConfiguraTestoResponsive(testoCodiceGenerato);
        ConfiguraTestoResponsive(testoTerminale, false);
        ConfiguraTestoResponsive(testoObiettivo);
        ConfiguraTestoResponsive(testoHelp);
        ConfiguraTestoResponsive(testoAchievement);
        ConfiguraTestoResponsive(testoDebriefing);
    }

    static void ConfiguraTestoResponsive(TMP_Text testo, bool adattaDimensione = true)
    {
        if (testo == null || !MenuManager.FontDislessiaAttivo)
            return;

        testo.textWrappingMode = TextWrappingModes.Normal;
        if (adattaDimensione)
        {
            testo.enableAutoSizing = true;
            testo.fontSizeMax = testo.fontSize;
            testo.fontSizeMin = Mathf.Max(10f, testo.fontSize * 0.75f);
        }
    }

    void OnDestroy()
    {
        if (campoPrompt != null) campoPrompt.onSubmit.RemoveListener(InviaPromptDaTastiera);
    }

    void Update()
    {
        Keyboard tastiera = Keyboard.current;
        if (tastiera == null || inTransizione || giocoFinito)
            return;

        bool modificatore = tastiera.ctrlKey.isPressed || tastiera.leftCommandKey.isPressed || tastiera.rightCommandKey.isPressed;
        if (modificatore && !tastiera.altKey.isPressed)
            GestisciScorciatoie(tastiera.cKey.wasPressedThisFrame, tastiera.vKey.wasPressedThisFrame);
    }

    void GestisciScorciatoie(bool copia, bool incolla)
    {
        GameObject selezionato = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (selezionato != null &&
            ((selezionato.TryGetComponent(out TMP_InputField campoTmp) && campoTmp.isFocused) ||
             (selezionato.TryGetComponent(out InputField campoTesto) && campoTesto.isFocused)))
            return;
        if (campoPrompt != null && campoPrompt.isFocused)
            return;

        if (copia)
            CopiaCodiceGenerato();
        else if (incolla)
            IncollaCodiceNelPannello();
    }

    IEnumerator EffettoFadeIn()
    {
        inTransizione = true;
        yield return Livello2Manager.AnimazioneIngressoLivello.Esegui(
            pannelloTransizione,
            fotoPeriodo,
            "Presente — A differenza dei linguaggi tradizionali, l’IA generativa permette di descrivere un obiettivo in linguaggio naturale e ottenere subito una bozza di codice. Questo velocizza il lavoro e abbassa la barriera d’ingresso, ma i modelli non sono infallibili e possono inventare dettagli inesistenti. Attenzione soprattutto all’abuso: delegare tutto ciecamente, copiando risposte senza comprenderle, espone al rischio di deskilling, cioè la perdita progressiva delle proprie capacità di analisi e ragionamento autonomo.",
            false,
            fonteFotoPeriodo);
        inTransizione = false;
    }

    void AggiornaInterfacciaMetaGioco()
    {
        if (testoObiettivo != null && taskCorrente == StatoTask.Facile)
        {
            testoObiettivo.text = GameLocalization.TraduciSeNecessario(
                "OBIETTIVO 1: SOMMA\nChiedi la somma di due numeri.\n\nL'IA può sbagliare, quindi dopo CTRL+C e CTRL+V controlla e correggi il codice.");
        }
        else if (testoObiettivo != null && taskCorrente == StatoTask.Media)
        {
            testoObiettivo.text = GameLocalization.TraduciSeNecessario(
                "OBIETTIVO 2: CASI PARTICOLARI\nChiedi una divisione che gestisca lo zero.\n\nL'IA può sbagliare, quindi dopo CTRL+C e CTRL+V controlla e correggi il codice.");
        }
        else if (testoObiettivo != null && taskCorrente == StatoTask.Difficile)
        {
            testoObiettivo.text = GameLocalization.TraduciSeNecessario(
                "OBIETTIVO 3: IL CICLO\nChiedi un ciclo FOR da 0 a 100 iterazioni.\n\nL'IA può sbagliare, quindi dopo CTRL+C e CTRL+V controlla e correggi il codice.");
        }

        AggiornaPlaceholderPrompt();
    }

    void AggiornaPlaceholderPrompt()
    {
        if (campoPrompt == null || campoPrompt.placeholder == null)
            return;

        TMP_Text placeholder = campoPrompt.placeholder.GetComponent<TMP_Text>();
        if (placeholder == null)
            return;

        placeholder.text = GameLocalization.IngleseAttivo ? "Write here..." : "Scrivi qui...";
    }

    // ==========================================
    // Risposte didattiche generate localmente dai prompt.
    // ==========================================

    public void InviaPrompt()
    {
        if (attesaIA || inTransizione || giocoFinito) return;
        if (campoPrompt == null || string.IsNullOrWhiteSpace(campoPrompt.text)) return;

        RipristinaTerminale();
        if (testoTerminale != null)
            testoTerminale.rectTransform.anchoredPosition = posizioneTerminaleOriginale;
        string promptUtente = campoPrompt.text;
        campoPrompt.text = "";
        campoPrompt.DeactivateInputField();
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == campoPrompt.gameObject)
            EventSystem.current.SetSelectedGameObject(null);
        rispostaPromptInglese = PromptInglese(promptUtente);

        if (!primoMessaggioInviato)
        {
            primoMessaggioInviato = true;
            if (coperturaLogoIA != null) coperturaLogoIA.SetActive(true);
        }

        AggiungiMessaggioChat("Utente", promptUtente, "#FFFFFF");
        StartCoroutine(ElaboraRispostaIA(promptUtente.ToLowerInvariant()));
    }

    void InviaPromptDaTastiera(string prompt)
    {
        InviaPrompt();
    }

    void AggiungiMessaggioChat(string mittente, string messaggio, string coloreHex)
    {
        testoChat.text += $"\n<color={coloreHex}><b>{GameLocalization.TraduciSeNecessario(mittente)}:</b></color>\n{GameLocalization.TraduciSeNecessario(messaggio)}\n";
        StartCoroutine(ScrollaInBasso());
    }

    static bool PromptInglese(string prompt)
    {
        string[] parole = Regex.Split(prompt.ToLowerInvariant(), @"[^\p{L}\p{N}]+");
        string[] paroleInglesi =
        {
            "add", "addition", "sum", "two", "numbers", "number", "divide", "division",
            "error", "handle", "exception", "print", "loop", "for", "while", "up",
            "with", "limit", "create", "make", "please", "the", "and", "write"
        };
        string[] paroleItaliane =
        {
            "somma", "addizione", "sommare", "aggiungi", "aggiungere", "due", "numeri",
            "numero", "dividi", "divisione", "errore", "gestisci", "eccezione", "stampa",
            "ciclo", "con", "limite", "crea", "fai", "per", "una", "il", "e", "scrivi"
        };

        int punteggioInglese = 0;
        int punteggioItaliano = 0;
        foreach (string parola in parole)
        {
            if (System.Array.IndexOf(paroleInglesi, parola) >= 0)
                punteggioInglese++;
            if (System.Array.IndexOf(paroleItaliane, parola) >= 0)
                punteggioItaliano++;
        }

        return punteggioInglese == punteggioItaliano
            ? GameLocalization.IngleseAttivo
            : punteggioInglese > punteggioItaliano;
    }

    IEnumerator AggiungiRispostaIA(string messaggio)
    {
        if (!rispostaPromptInglese)
        {
            yield return StartCoroutine(AggiungiMessaggioChatTypewriter("ChronoAI", messaggio, "#55aaff"));
            yield break;
        }

        switch (messaggio)
        {
            case "Sure, here's a complete Python program that adds two numbers:":
                messaggio = "Here is a Python example that adds two values:";
                break;
            case "Your request is ambiguous. How many numbers should I add? Please specify two numbers.":
                messaggio = "Your request is unclear. How many values should I add? Please specify two.";
                break;
            case "I can't help with that yet. Your current objective is to generate an addition program.":
                messaggio = "I can only generate an addition program for this task.";
                break;
            case "Good request. The generated program uses try/except to handle division by zero safely.":
                messaggio = "Good prompt. This program handles division by zero safely.";
                break;
            case "Here is a basic division program:":
                messaggio = "Here is a simple division example:";
                break;
            case "Let's stay focused. Please ask me to perform a division.":
                messaggio = "Please ask me to divide values and handle division by zero.";
                break;
            case "Done. I created a loop with a precise limit to prevent runaway execution.":
                messaggio = "Done. I created a loop with a clear limit so it will not run indefinitely.";
                break;
            case "You didn't specify a numeric limit. I'll show the code, but the interpreter will block the unbounded loop before running it.":
                messaggio = "No numeric limit was provided. I will show the code, but it will not run because the loop has no bound.";
                break;
            case "Please clearly ask me to generate a loop.":
                messaggio = "Please ask me clearly to create a loop.";
                break;
        }

        yield return StartCoroutine(AggiungiMessaggioChatTypewriter("ChronoAI", messaggio, "#55aaff", false));
    }

    IEnumerator AggiungiMessaggioChatTypewriter(string mittente, string messaggio, string coloreHex, bool localizza = true)
    {
        if (localizza)
        {
            mittente = GameLocalization.TraduciSeNecessario(mittente);
            messaggio = GameLocalization.TraduciSeNecessario(messaggio);
        }
        testoChat.text += $"\n<color={coloreHex}><b>{mittente}:</b></color>\n";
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
        testoChat.text += "\n";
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
        string tempMsg = rispostaPromptInglese
            ? "\n<color=#55aaff><b>ChronoAI:</b></color>\n<i>Processing...</i>\n"
            : "\n<color=#55aaff><b>ChronoAI:</b></color>\n<i>Sto elaborando...</i>\n";
        testoChat.text += tempMsg;
        StartCoroutine(ScrollaInBasso());

        yield return new WaitForSeconds(1.5f);

        testoChat.text = testoChat.text.Replace(tempMsg, "");

        // --- FASE 1: FACILE ---
        if (taskCorrente == StatoTask.Facile)
        {
            if (prompt.Contains("somma") || prompt.Contains("addizione") || prompt.Contains("sommare") ||
                prompt.Contains("add") || prompt.Contains("sum"))
            {
                List<int> operandi = EstraiOperandiSomma(prompt);
                if (prompt.Contains("due") || prompt.Contains("two") || prompt.Contains("2") || operandi.Count == 2)
                {
                    int a = operandi.Count > 0 ? operandi[0] : 5;
                    int b = operandi.Count > 1 ? operandi[1] : 3;
                    string codice = $"def somma(a, b):\n    return a + b\n\n\ndef main():\n    a = {a}\n    b = {b}\n    risultato = somma(a, b)\n    print(\"Risultato:\", a, \"+\", b, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiRispostaIA("Sure, here's a complete Python program that adds two numbers:"));
                    yield return StartCoroutine(GeneraCodiceAnimato(codice, richiedeCorrezione: true));
                    yield return StartCoroutine(EseguiTerminale(codice, true));
                }
                else
                {
                    SegnalaPromptNonValido();
                    yield return StartCoroutine(AggiungiRispostaIA("Your request is ambiguous. How many numbers should I add? Please specify two numbers."));
                }
            }
            else
            {
                SegnalaPromptNonValido();
                yield return StartCoroutine(AggiungiRispostaIA("I can't help with that yet. Your current objective is to generate an addition program."));
            }
        }
        // --- FASE 2: MEDIA ---
        else if (taskCorrente == StatoTask.Media)
        {
            if (prompt.Contains("dividi") || prompt.Contains("divisione") || prompt.Contains("dividere") ||
                prompt.Contains("divide") || prompt.Contains("division"))
            {
                if (prompt.Contains("zero") || prompt.Contains("errore") || prompt.Contains("eccezione") ||
                    prompt.Contains("error") || prompt.Contains("exception") || prompt.Contains("handle") ||
                    Regex.IsMatch(prompt, @"(?<!\d)0(?!\d)"))
                {
                    List<int> numeri = EstraiNumeriPrompt(prompt);
                    int numeratore = numeri.Count > 0 ? numeri[0] : 10;
                    int denominatore = numeri.Count > 1 ? numeri[1] : 0;
                    string codice = $"def dividi(a, b):\n    try:\n        return a / b\n    except ZeroDivisionError:\n        return \"Errore: divisione per zero\"\n\n\ndef main():\n    numeratore = {numeratore}\n    denominatore = {denominatore}\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiRispostaIA("Here is the requested division program:"));
                    yield return StartCoroutine(GeneraCodiceAnimato(codice, richiedeCorrezione: true));
                    yield return StartCoroutine(EseguiTerminale(codice, true));
                }
                else
                {
                    List<int> numeri = EstraiNumeriPrompt(prompt);
                    int numeratore = numeri.Count > 0 ? numeri[0] : 10;
                    int denominatore = numeri.Count > 1 ? numeri[1] : 0;
                    string codice = $"def dividi(a, b):\n    return a / b\n\n\ndef main():\n    numeratore = {numeratore}\n    denominatore = {denominatore}\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiRispostaIA("Here is a basic division program:"));
                    SegnalaPromptNonValido();
                    yield return StartCoroutine(GeneraCodiceAnimato(codice, true));
                    yield return StartCoroutine(EseguiTerminale(codice, false));
                }
            }
            else
            {
                SegnalaPromptNonValido();
                yield return StartCoroutine(AggiungiRispostaIA("Let's stay focused. Please ask me to perform a division."));
            }
        }
        // --- FASE 3: DIFFICILE ---
        else if (taskCorrente == StatoTask.Difficile)
        {
            if (prompt.Contains("ciclo") || prompt.Contains("loop") || prompt.Contains("for") || prompt.Contains("while"))
            {
                List<int> numeri = EstraiNumeriPrompt(prompt);
                bool limiteSpecificato = numeri.Count > 0;
                if (limiteSpecificato)
                {
                    int limite = numeri[0];
                    if (limite < 0 || limite > 100)
                    {
                        SegnalaPromptNonValido();
                        yield return StartCoroutine(AggiungiRispostaIA("Please specify a number of iterations between 0 and 100."));
                        attesaIA = false;
                        yield break;
                    }
                    string codice = $"def main():\n    for i in range({limite}):\n        print(\"Elaborazione:\", i)\n    print(\"Ciclo terminato correttamente.\")\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiRispostaIA("Here is the requested loop:"));
                    yield return StartCoroutine(GeneraCodiceAnimato(codice, richiedeCorrezione: true));
                    yield return StartCoroutine(EseguiTerminale(codice, true));
                }
                else
                {
                    string codice = "def main():\n    while True:\n        print(\"Ciclo in esecuzione...\")\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiRispostaIA("No numeric limit was provided. Review and correct the loop before running it."));
                    SegnalaPromptNonValido();
                    yield return StartCoroutine(GeneraCodiceAnimato(codice, true));
                    yield return StartCoroutine(EseguiTerminale(codice, false));
                }
            }
            else
            {
                SegnalaPromptNonValido();
                yield return StartCoroutine(AggiungiRispostaIA("Please clearly ask me to generate a loop."));
            }
        }

        attesaIA = false;
    }

    IEnumerator GeneraCodiceAnimato(string codice, bool richiedeCorrezione = false)
    {
        codiceIncollato = false;
        incollaInCorso = false;
        trasferimentoDisponibile = false;
        codiceCopiato = null;
        codiceInAttesaDiCopia = null;
        rigaErrataDaCorreggere = null;
        rigaCorrettaAttesa = null;
        string codiceMostrato = codice;
        string rigaErrata = null;
        string rigaCorretta = null;
        if (richiedeCorrezione && !PreparaCorrezione(codice, out codiceMostrato, out rigaErrata, out rigaCorretta))
        {
            Debug.LogError("Impossibile preparare la correzione guidata del codice.");
            if (testoTerminale != null)
                testoTerminale.text = GameLocalization.TraduciSeNecessario("> ERRORE: impossibile preparare la correzione guidata.");
            yield break;
        }
        codiceInAttesaDiCopia = codiceMostrato;
        rigaErrataDaCorreggere = rigaErrata;
        rigaCorrettaAttesa = rigaCorretta;
        string coloreCodice = "#00FF66";
        const string mittente = "ChronoAI";
        yield return StartCoroutine(
            AggiungiMessaggioChatTypewriter(mittente, $"<color={coloreCodice}>{codiceMostrato}</color>", "#55aaff", !rispostaPromptInglese));

        if (testoCodiceGenerato == null)
        {
            if (testoTerminale != null)
                testoTerminale.text = GameLocalization.TraduciSeNecessario("> ERRORE: manca il pannello del codice.");
            Debug.LogError("Testo del codice non assegnato nel Livello4Manager.");
            yield break;
        }

        trasferimentoDisponibile = true;

        if (testoTerminale != null)
            testoTerminale.text = GameLocalization.TraduciSeNecessario("> CODICE PRONTO.\n> SULLA TASTIERA PREMI CTRL+C, POI CTRL+V.");
        StartCoroutine(ScrollaInBasso());
    }

    bool PreparaCorrezione(string codice, out string codiceErrato, out string rigaErrata, out string rigaCorretta)
    {
        switch (taskCorrente)
        {
            case StatoTask.Facile:
                rigaCorretta = "return a + b";
                rigaErrata = "return a - b";
                break;
            case StatoTask.Media:
                if (codice.Contains("except ZeroDivisionError:"))
                {
                    rigaCorretta = "except ZeroDivisionError:";
                    rigaErrata = "except ValueError:";
                }
                else
                {
                    rigaErrata = "return a / b";
                    rigaCorretta = "return a / b if b != 0 else \"Errore: divisione per zero\"";
                    codiceErrato = codice.Contains(rigaErrata) ? codice : null;
                    return codiceErrato != null;
                }
                break;
            case StatoTask.Difficile:
                if (codice.Contains("while True:"))
                {
                    rigaErrata = "while True:";
                    rigaCorretta = "for i in range(10):";
                    codiceErrato = codice;
                    return true;
                }
                Match limite = Regex.Match(codice, @"for i in range\((-?\d+)\):");
                if (!limite.Success)
                {
                    codiceErrato = null;
                    rigaErrata = null;
                    rigaCorretta = null;
                    return false;
                }
                string numero = limite.Groups[1].Value;
                rigaCorretta = $"for i in range({numero}):";
                rigaErrata = $"for i in range({numero} + 1):";
                break;
            default:
                codiceErrato = null;
                rigaErrata = null;
                rigaCorretta = null;
                return false;
        }

        if (!codice.Contains(rigaCorretta))
        {
            codiceErrato = null;
            return false;
        }

        codiceErrato = codice.Replace(rigaCorretta, rigaErrata);
        return true;
    }

    IEnumerator CorrezioneGuidata(string codiceErrato, string rigaErrata, string rigaCorretta)
    {
        string codiceAtteso = codiceErrato.Replace(rigaErrata, rigaCorretta);
        if (!EseguiCodicePythonDidattico(codiceAtteso, out string outputAtteso, out string erroreAtteso))
        {
            trasferimentoDisponibile = false;
            Debug.LogError("Impossibile verificare il codice atteso: " + erroreAtteso);
            if (testoTerminale != null)
                testoTerminale.text = GameLocalization.TraduciSeNecessario("> ERRORE: impossibile preparare la correzione guidata.");
            yield break;
        }

        if (testoTerminale != null)
            testoTerminale.rectTransform.anchoredPosition = posizioneTerminaleOriginale;
        TextMeshProUGUI anteprima = testoCodiceGenerato;
        bool anteprimaVisibile = anteprima.enabled;
        anteprima.enabled = false;

        GameObject pannello = new GameObject("CorrezioneGuidata", typeof(RectTransform));
        pannello.transform.SetParent(testoCodiceGenerato.transform.parent, false);
        RectTransform rettangolo = pannello.GetComponent<RectTransform>();
        rettangolo.anchorMin = rettangolo.anchorMax = new Vector2(0.5f, 0.5f);
        rettangolo.anchoredPosition = posizioneTerminaleOriginale;
        rettangolo.sizeDelta = new Vector2(665f, 82f);

        TextMeshProUGUI feedback = CreaTestoCorrezione(pannello.transform, "Feedback", "CONTROLLA E MODIFICA IL CODICE, POI PREMI VERIFICA. SCORRI PER LEGGERE TUTTO.", 0f, 78f, 19f);
        feedback.rectTransform.anchoredPosition = new Vector2(-85f, 0f);
        feedback.rectTransform.sizeDelta = new Vector2(470f, 78f);
        bool terminaleVisibile = testoTerminale != null && testoTerminale.enabled;
        if (testoTerminale != null)
            testoTerminale.enabled = false;
        bool corretto = false;
        int verificheErrate = 0;
        Button verifica = CreaPulsanteCorrezione(pannello.transform, "Verifica", "VERIFICA", 0f);
        verifica.GetComponent<RectTransform>().anchoredPosition = new Vector2(245f, 0f);
        verifica.GetComponent<RectTransform>().sizeDelta = new Vector2(150f, 43f);
        verifica.GetComponentInChildren<TextMeshProUGUI>().rectTransform.sizeDelta = new Vector2(140f, 39f);
        TMP_InputField campo = CreaCampoCorrezione(anteprima);
        campo.text = codiceErrato;
        verifica.onClick.AddListener(() =>
        {
            if (corretto)
                return;
            string codiceModificato = campo.text.Replace("\r\n", "\n");
            bool cicloSenzaLimite = rigaErrata == "while True:";
            bool divisioneSenzaGestione = rigaErrata == "return a / b";
            if (!EseguiCodicePythonDidattico(codiceModificato, out string output, out _) ||
                (divisioneSenzaGestione && !codiceModificato.Contains("return a / b if b != 0 else \"")) ||
                (!cicloSenzaLimite && output != outputAtteso))
            {
                GameAnalytics.RegistraErrore();
                verificheErrate++;
                string messaggio = verificheErrate >= 3
                    ? cicloSenzaLimite
                        ? "Suggerimento: prova for i in range(10): per eseguire dieci iterazioni."
                        : rigaErrata == "return a / b"
                            ? "Suggerimento: usa return a / b if b != 0 else \"Errore: divisione per zero\"."
                            : taskCorrente == StatoTask.Facile
                        ? "Suggerimento: per sommare i due valori, usa l'operatore + invece di -."
                        : taskCorrente == StatoTask.Media
                            ? "Suggerimento: per gestire la divisione per zero, usa ZeroDivisionError invece di ValueError."
                            : "Suggerimento: rimuovi + 1 dal limite di range."
                    : "Il codice non supera la verifica. Controllalo e riprova.";
                feedback.text = GameLocalization.TraduciSeNecessario(messaggio);
                return;
            }

            codiceCopiato = codiceModificato;
            if (verificheErrate == 0 && codiceModificato != codiceErrato)
                GameAnalytics.SbloccaCorrezionePrimaVerifica();
            anteprima.text = "<color=#00FF66>" + codiceCopiato + "</color>";
            campo.interactable = false;
            verifica.interactable = false;
            feedback.text = GameLocalization.TraduciSeNecessario(
                rigaErrata == "while True:"
                    ? "Corretto: il ciclo ora ha un limite."
                    : rigaErrata == "return a / b"
                        ? "Corretto: la divisione per zero viene gestita."
                        : taskCorrente == StatoTask.Facile
                    ? "Corretto: + somma i valori; - li sottrae."
                    : taskCorrente == StatoTask.Media
                        ? "Corretto: ZeroDivisionError intercetta la divisione per zero."
                        : "Corretto: range(n) esegue n iterazioni, da 0 a n-1.");
            corretto = true;
        });

        yield return new WaitUntil(() => corretto);
        yield return new WaitForSeconds(1f);
        AggiungiMessaggioChat("SISTEMA", "Correzione applicata.", "#00FF66");
        Destroy(campo.gameObject);
        Destroy(pannello);
        anteprima.enabled = anteprimaVisibile;
        if (testoTerminale != null)
            testoTerminale.enabled = terminaleVisibile;
    }

    TMP_InputField CreaCampoCorrezione(TextMeshProUGUI anteprima)
    {
        GameObject oggetto = new GameObject("ModificaCodice", typeof(RectTransform), typeof(Image));
        oggetto.SetActive(false);
        oggetto.transform.SetParent(anteprima.transform, false);
        RectTransform area = oggetto.GetComponent<RectTransform>();
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = area.offsetMax = Vector2.zero;
        Image sfondo = oggetto.GetComponent<Image>();
        sfondo.color = Color.clear;

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
        viewport.transform.SetParent(oggetto.transform, false);
        RectTransform areaTesto = viewport.GetComponent<RectTransform>();
        areaTesto.anchorMin = Vector2.zero;
        areaTesto.anchorMax = Vector2.one;
        areaTesto.offsetMin = new Vector2(3f, 0f);
        areaTesto.offsetMax = new Vector2(-3f, 0f);
        GameObject testo = new GameObject("TestoRigaEditabileLivello4", typeof(RectTransform), typeof(TextMeshProUGUI));
        testo.transform.SetParent(viewport.transform, false);
        TextMeshProUGUI testoCampo = testo.GetComponent<TextMeshProUGUI>();
        testoCampo.rectTransform.anchorMin = Vector2.zero;
        testoCampo.rectTransform.anchorMax = Vector2.one;
        testoCampo.rectTransform.offsetMin = testoCampo.rectTransform.offsetMax = Vector2.zero;
        testoCampo.font = anteprima.font;
        testoCampo.fontStyle = anteprima.fontStyle;
        testoCampo.fontSize = anteprima.fontSize;
        testoCampo.color = new Color(0f, 1f, 0.4f);
        testoCampo.alignment = TextAlignmentOptions.TopLeft;
        testoCampo.textWrappingMode = TextWrappingModes.NoWrap;
        testoCampo.richText = false;
        testoCampo.raycastTarget = false;

        TMP_InputField campo = oggetto.AddComponent<TMP_InputField>();
        campo.targetGraphic = sfondo;
        campo.textViewport = areaTesto;
        campo.textComponent = testoCampo;
        campo.lineType = TMP_InputField.LineType.MultiLineNewline;
        campo.onFocusSelectAll = false;
        campo.customCaretColor = true;
        campo.caretColor = testoCampo.color;
        campo.caretWidth = 3;
        oggetto.SetActive(true);
        return campo;
    }

    TextMeshProUGUI CreaTestoCorrezione(Transform parent, string nome, string testo, float y, float altezza, float dimensione)
    {
        GameObject oggetto = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        oggetto.transform.SetParent(parent, false);
        TextMeshProUGUI etichetta = oggetto.GetComponent<TextMeshProUGUI>();
        etichetta.rectTransform.anchorMin = etichetta.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        etichetta.rectTransform.anchoredPosition = new Vector2(0f, y);
        etichetta.rectTransform.sizeDelta = new Vector2(610f, altezza);
        etichetta.font = testoCodiceGenerato.font;
        etichetta.fontSize = MenuManager.FontDislessiaAttivo ? dimensione * 0.68f : dimensione;
        etichetta.enableAutoSizing = true;
        etichetta.fontSizeMin = Mathf.Max(9f, etichetta.fontSize * 0.75f);
        etichetta.fontSizeMax = etichetta.fontSize;
        etichetta.alignment = TextAlignmentOptions.Center;
        etichetta.raycastTarget = false;
        etichetta.text = GameLocalization.TraduciSeNecessario(testo);
        return etichetta;
    }

    Button CreaPulsanteCorrezione(Transform parent, string nome, string testo, float y)
    {
        GameObject oggetto = new GameObject(nome, typeof(RectTransform), typeof(Image), typeof(Button));
        oggetto.transform.SetParent(parent, false);
        RectTransform rettangolo = oggetto.GetComponent<RectTransform>();
        rettangolo.anchorMin = rettangolo.anchorMax = new Vector2(0.5f, 0.5f);
        rettangolo.anchoredPosition = new Vector2(0f, y);
        rettangolo.sizeDelta = new Vector2(570f, 43f);
        oggetto.GetComponent<Image>().color = new Color(0.12f, 0.29f, 0.39f, 1f);
        TextMeshProUGUI etichetta = CreaTestoCorrezione(oggetto.transform, "Testo", testo, 0f, 39f, 21f);
        etichetta.rectTransform.sizeDelta = new Vector2(550f, 39f);
        etichetta.richText = false;
        return oggetto.GetComponent<Button>();
    }

    void CopiaCodiceGenerato()
    {
        if (!trasferimentoDisponibile || incollaInCorso || codiceIncollato ||
            !string.IsNullOrEmpty(codiceCopiato) || string.IsNullOrEmpty(codiceInAttesaDiCopia))
            return;

        codiceCopiato = codiceInAttesaDiCopia;
        if (testoTerminale != null)
            testoTerminale.text = GameLocalization.TraduciSeNecessario("> CODICE COPIATO.\n> PREMI CTRL+V PER TRASFERIRLO.");
    }

    void IncollaCodiceNelPannello()
    {
        if (!trasferimentoDisponibile || incollaInCorso || codiceIncollato || string.IsNullOrEmpty(codiceCopiato))
            return;

        incollaInCorso = true;
        StartCoroutine(AnimaIncollaCodice());
    }

    IEnumerator AnimaIncollaCodice()
    {
        RipristinaTerminale();
        testoCodiceGenerato.enabled = true;
        if (testoTerminale != null)
            testoTerminale.text = GameLocalization.TraduciSeNecessario("> INCOLLO DEL CODICE NEL PANNELLO COMPILAZIONE...");

        yield return new WaitForSeconds(0.25f);
        testoCodiceGenerato.text = "";
        string coloreCodice = "#00FF66";
        for (int indice = 1; indice <= codiceCopiato.Length; indice++)
        {
            testoCodiceGenerato.text = $"<color={coloreCodice}>{codiceCopiato.Substring(0, indice)}</color>";
            if (testoTerminale != null && (indice == codiceCopiato.Length || indice % 24 == 0))
                testoTerminale.text = GameLocalization.TraduciSeNecessario("> INCOLLA NEL CAMPO CODICE:") + $" {Mathf.RoundToInt(indice * 100f / codiceCopiato.Length)}%";
            yield return new WaitForSeconds(0.012f);
        }

        codiceIncollato = true;
        if (testoTerminale != null)
            testoTerminale.text = GameLocalization.TraduciSeNecessario("> CODICE INCOLLATO.\n> CONTROLLA IL CODICE E PREMI VERIFICA.");
        StartCoroutine(ScrollaInBasso());
    }

    static List<int> EstraiNumeriPrompt(string prompt)
    {
        List<int> numeri = new List<int>();
        MatchCollection corrispondenze = Regex.Matches(prompt, @"(?<!\w)-?\d+");
        foreach (Match corrispondenza in corrispondenze)
        {
            if (int.TryParse(corrispondenza.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int valore))
                numeri.Add(valore);
        }
        return numeri;
    }

    public static bool EseguiCodicePythonDidattico(string codice, out string output, out string errore)
    {
        Match match = Regex.Match(
            codice,
            @"^[ \t]*def somma\(a, b\):\n[ \t]+return[ \t]+a[ \t]*\+[ \t]*b[ \t]*\n\n\n[ \t]*def main\(\):\n[ \t]+a = (-?\d+)\n[ \t]+b = (-?\d+)\n[ \t]+risultato = somma\(a, b\)\n[ \t]+print\(""Risultato:"", a, ""\+"", b, ""="", risultato\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
            RegexOptions.CultureInvariant);
        if (match.Success &&
            int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int addendoA) &&
            int.TryParse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int addendoB))
        {
            long somma = (long)addendoA + addendoB;
            output = $"Risultato: {addendoA} + {addendoB} = {somma.ToString(CultureInfo.InvariantCulture)}";
            errore = null;
            return true;
        }

        match = Regex.Match(
            codice,
            @"^[ \t]*def dividi\(a, b\):\n[ \t]+try:\n[ \t]+return a / b\n[ \t]+except[ \t]+ZeroDivisionError[ \t]*:[ \t]*\n[ \t]+return ""([^""]+)""\n\n\n[ \t]*def main\(\):\n[ \t]+numeratore = (-?\d+)\n[ \t]+denominatore = (-?\d+)\n[ \t]+risultato = dividi\(numeratore, denominatore\)\n[ \t]+print\(""Risultato divisione:"", numeratore, ""/"", denominatore, ""="", risultato\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
            RegexOptions.CultureInvariant);
        if (match.Success &&
            int.TryParse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int numeratoreGestito) &&
            int.TryParse(match.Groups[3].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int denominatoreGestito))
        {
            if (denominatoreGestito == 0)
                output = $"Risultato divisione: {match.Groups[1].Value}";
            else
                output = $"Risultato divisione: {numeratoreGestito} / {denominatoreGestito} = {FormatDivisionePython(numeratoreGestito, denominatoreGestito)}";
            errore = null;
            return true;
        }

        match = Regex.Match(
            codice,
            @"^[ \t]*def dividi\(a, b\):\n[ \t]+return a / b if b != 0 else ""([^""]+)""\n\n\n[ \t]*def main\(\):\n[ \t]+numeratore = (-?\d+)\n[ \t]+denominatore = (-?\d+)\n[ \t]+risultato = dividi\(numeratore, denominatore\)\n[ \t]+print\(""Risultato divisione:"", numeratore, ""/"", denominatore, ""="", risultato\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
            RegexOptions.CultureInvariant);
        if (match.Success &&
            int.TryParse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int numeratoreCondizionale) &&
            int.TryParse(match.Groups[3].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int denominatoreCondizionale))
        {
            output = denominatoreCondizionale == 0
                ? $"Risultato divisione: {match.Groups[1].Value}"
                : $"Risultato divisione: {numeratoreCondizionale} / {denominatoreCondizionale} = {FormatDivisionePython(numeratoreCondizionale, denominatoreCondizionale)}";
            errore = null;
            return true;
        }

        match = Regex.Match(
            codice,
            @"^[ \t]*def dividi\(a, b\):\n[ \t]+return a / b\n\n\n[ \t]*def main\(\):\n[ \t]+numeratore = (-?\d+)\n[ \t]+denominatore = (-?\d+)\n[ \t]+risultato = dividi\(numeratore, denominatore\)\n[ \t]+print\(""Risultato divisione:"", numeratore, ""/"", denominatore, ""="", risultato\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
            RegexOptions.CultureInvariant);
        if (match.Success &&
            int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int numeratore) &&
            int.TryParse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int denominatore))
        {
            if (denominatore == 0)
            {
                output = null;
                errore = "ZeroDivisionError: division by zero";
                return false;
            }

            output = $"Risultato divisione: {numeratore} / {denominatore} = {FormatDivisionePython(numeratore, denominatore)}";
            errore = null;
            return true;
        }

        match = Regex.Match(
            codice,
            @"^[ \t]*def main\(\):\n[ \t]+for[ \t]+i[ \t]+in[ \t]+range[ \t]*\([ \t]*(\d+)[ \t]*\)[ \t]*:[ \t]*\n[ \t]+print\(""Elaborazione:"", i\)\n[ \t]+print\(""Ciclo terminato correttamente\.""\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
            RegexOptions.CultureInvariant);
        if (match.Success &&
            int.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int limite))
        {
            if (limite > 100)
            {
                output = null;
                errore = "Limite di esecuzione superato: massimo 100 iterazioni.";
                return false;
            }

            StringBuilder risultatoCiclo = new StringBuilder();
            for (int indice = 0; indice < limite; indice++)
            {
                if (indice > 0)
                    risultatoCiclo.Append('\n');
                risultatoCiclo.Append("Elaborazione: ").Append(indice.ToString(CultureInfo.InvariantCulture));
            }
            if (limite > 0)
                risultatoCiclo.Append('\n');
            risultatoCiclo.Append("Ciclo terminato correttamente.");
            output = risultatoCiclo.ToString();
            errore = null;
            return true;
        }

        match = Regex.Match(
            codice,
            @"^[ \t]*def main\(\):\n[ \t]+for[ \t]+i[ \t]+in[ \t]+range[ \t]*\([ \t]*(\d+)[ \t]*\)[ \t]*:[ \t]*\n[ \t]+print\(""Ciclo in esecuzione\.\.\.""\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
            RegexOptions.CultureInvariant);
        if (match.Success &&
            int.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int limiteCorretto))
        {
            if (limiteCorretto > 100)
            {
                output = null;
                errore = "Limite di esecuzione superato: massimo 100 iterazioni.";
                return false;
            }
            output = string.Join("\n", System.Linq.Enumerable.Repeat("Ciclo in esecuzione...", limiteCorretto));
            errore = null;
            return true;
        }

        if (Regex.IsMatch(
            codice,
            @"^[ \t]*def main\(\):\n[ \t]+while True:\n[ \t]+print\(""Ciclo in esecuzione\.\.\.""\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
            RegexOptions.CultureInvariant))
        {
            output = null;
            errore = "Esecuzione bloccata: ciclo senza limite rilevato prima dell'avvio.";
            return false;
        }

        output = null;
        errore = "Errore di sintassi: codice non supportato dall'interprete Python didattico.";
        return false;
    }

    static string FormatDivisionePython(int numeratore, int denominatore)
    {
        string risultato = ((double)numeratore / denominatore).ToString("R", CultureInfo.InvariantCulture);
        if (!risultato.Contains(".") && !risultato.Contains("E") && !risultato.Contains("e"))
            risultato += ".0";
        return risultato;
    }

    static List<int> EstraiOperandiSomma(string prompt)
    {
        Match match = Regex.Match(prompt, @"(?<!\w)(-?\d+)\s*(?:e|,)\s*(-?\d+)(?!\w)");
        List<int> operandi = new List<int>();
        if (match.Success &&
            int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int a) &&
            int.TryParse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int b))
        {
            operandi.Add(a);
            operandi.Add(b);
        }
        return operandi;
    }

    void SegnalaPromptNonValido()
    {
        if (faseUltimoErrore != taskCorrente)
        {
            faseUltimoErrore = taskCorrente;
            erroriPromptConsecutivi = 0;
        }
        erroriPromptConsecutivi++;
        if (erroriPromptConsecutivi >= 2)
            AggiornaSuggerimentoInput();
    }

    void AggiornaSuggerimentoInput()
    {
        if (campoPrompt == null || campoPrompt.placeholder == null) return;
        TMP_Text testoPlaceholder = campoPrompt.placeholder.GetComponent<TMP_Text>();
        if (testoPlaceholder != null)
        {
            string suggerimentoPerLingua = GameLocalization.IngleseAttivo
                ? taskCorrente == StatoTask.Facile
                    ? "add two numbers, for example 5 and 3"
                    : taskCorrente == StatoTask.Media
                        ? "divide 10 by 0 and handle the error"
                        : "run a loop for 10 iterations"
                : taskCorrente == StatoTask.Facile
                    ? "somma due numeri, per esempio 5 e 3"
                    : taskCorrente == StatoTask.Media
                        ? "dividi 10 per 0 e gestisci l'errore"
                        : "esegui un ciclo per 10 iterazioni";
            testoPlaceholder.text = GameLocalization.IngleseAttivo
                ? $"<i>Write here. Chronos hint: try '{suggerimentoPerLingua}'...</i>"
                : $"<i>Scrivi qui. Suggerimento Chronos: prova '{suggerimentoPerLingua}'...</i>";
        }
    }

    IEnumerator EseguiTerminale(string codice, bool richiestaConforme)
    {
        if (!trasferimentoDisponibile)
        {
            GameAnalytics.RegistraErrore();
            yield break;
        }

        if (testoTerminale != null)
            testoTerminale.text = GameLocalization.TraduciSeNecessario("> SULLA TASTIERA PREMI CTRL+C, POI CTRL+V.");
        while (!codiceIncollato)
            yield return null;

        if (rigaErrataDaCorreggere != null)
        {
            yield return StartCoroutine(CorrezioneGuidata(codiceCopiato, rigaErrataDaCorreggere, rigaCorrettaAttesa));
            if (!trasferimentoDisponibile)
                yield break;
            richiestaConforme = true;
        }

        if (testoTerminale != null)
            testoTerminale.text = GameLocalization.TraduciSeNecessario("> PANNELLO COMPILAZIONE\n> Validazione Python didattica in corso...");
        yield return new WaitForSeconds(0.8f);

        bool esecuzioneRiuscita;
        string output;
        string errore;
        if (codiceIncollato && !string.IsNullOrEmpty(codiceCopiato))
            esecuzioneRiuscita = EseguiCodicePythonDidattico(codiceCopiato, out output, out errore);
        else
        {
            esecuzioneRiuscita = false;
            output = null;
            errore = "Il codice copiato non è arrivato al pannello Compilazione.";
        }
        bool successo = esecuzioneRiuscita && richiestaConforme;
        if (testoTerminale != null)
        {
            if (esecuzioneRiuscita)
            {
                string intestazione = taskCorrente == StatoTask.Difficile
                    ? "> python programma.py\n> OUTPUT (SCORRI):\n"
                    : "> python programma.py\n> OUTPUT:\n";
                testoTerminale.text = intestazione + output;
                if (!richiestaConforme)
                    testoTerminale.text += GameLocalization.TraduciSeNecessario("\n> OBIETTIVO NON SUPERATO: specifica tutti i vincoli richiesti.");
                else
                    testoTerminale.text += GameLocalization.TraduciSeNecessario("\n> ESECUZIONE COMPLETATA CON SUCCESSO.");
            }
            else
            {
                testoTerminale.text = $"> COMPILAZIONE/ESECUZIONE: ERRORE\n> {errore}";
            }
            if (taskCorrente == StatoTask.Difficile)
                ConfiguraOutputScorrevole();
        }

        if (successo)
        {
            erroriPromptConsecutivi = 0;
            AggiornaPlaceholderPrompt();
            yield return new WaitForSeconds(taskCorrente == StatoTask.Difficile ? 3f : 3.5f);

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
                MostraOutputAlPostoDelCodice();
                GameAnalytics.CompletaLivello(4);
                GameAnalytics.SbloccaAchievement(4, 3);
                yield return StartCoroutine(AvanzaBarra(1.0f));
                giocoFinito = true;
                testoChat.text += "\n<color=#00FF66><b>" + GameLocalization.TraduciSeNecessario("SISTEMA") + ":</b>\n" +
                    GameLocalization.TraduciSeNecessario("Simulazione completata. Un prompt preciso aiuta, ma il codice va sempre controllato e verificato.\nPremi SUBMIT per terminare.") +
                    "</color>\n";
                StartCoroutine(ScrollaInBasso());
                lampeggioVerdeCoroutine = StartCoroutine(RespiroVerdeSubmit());
            }

            AggiornaInterfacciaMetaGioco();
        }
        else
        {
            GameAnalytics.RegistraErrore();
            StartCoroutine(EffettoScreenShake());
            yield return new WaitForSeconds(2.0f);
        }
    }

    void ConfiguraOutputScorrevole()
    {
        RipristinaTerminale();
        RectTransform testo = testoTerminale.rectTransform;
        genitoreTerminale = testo.parent;
        terminaleAnchorMin = testo.anchorMin;
        terminaleAnchorMax = testo.anchorMax;
        terminalePivot = testo.pivot;
        terminaleDimensione = testo.sizeDelta;
        terminalePosizione = testo.anchoredPosition;
        terminaleIndice = testo.GetSiblingIndex();
        float altezza = testo.rect.height;

        contenitoreOutput = new GameObject("OutputScorrevole", typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
        RectTransform viewport = contenitoreOutput.GetComponent<RectTransform>();
        viewport.SetParent(genitoreTerminale, false);
        viewport.anchorMin = terminaleAnchorMin;
        viewport.anchorMax = terminaleAnchorMax;
        viewport.pivot = terminalePivot;
        viewport.sizeDelta = terminaleDimensione;
        viewport.anchoredPosition = terminalePosizione;
        viewport.SetSiblingIndex(terminaleIndice);
        contenitoreOutput.GetComponent<Image>().color = Color.clear;

        testo.SetParent(viewport, false);
        testo.anchorMin = new Vector2(0f, 1f);
        testo.anchorMax = Vector2.one;
        testo.pivot = new Vector2(0.5f, 1f);
        testo.sizeDelta = new Vector2(0f, altezza);
        testo.anchoredPosition = Vector2.zero;
        layoutOutput = testo.gameObject.AddComponent<LayoutElement>();
        layoutOutput.minHeight = altezza;
        adattatoreOutput = testo.gameObject.AddComponent<ContentSizeFitter>();
        adattatoreOutput.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = contenitoreOutput.GetComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = testo;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30f;
        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition = 1f;
    }

    void MostraOutputAlPostoDelCodice()
    {
        if (contenitoreOutput == null || testoCodiceGenerato == null)
            return;

        RectTransform viewport = contenitoreOutput.GetComponent<RectTransform>();
        Transform genitore = viewport.parent;
        Vector3[] angoliCodice = new Vector3[4];
        Vector3[] angoliOutput = new Vector3[4];
        testoCodiceGenerato.rectTransform.GetWorldCorners(angoliCodice);
        viewport.GetWorldCorners(angoliOutput);
        Bounds area = new Bounds(genitore.InverseTransformPoint(angoliCodice[0]), Vector3.zero);
        foreach (Vector3 angolo in angoliCodice)
            area.Encapsulate(genitore.InverseTransformPoint(angolo));
        foreach (Vector3 angolo in angoliOutput)
            area.Encapsulate(genitore.InverseTransformPoint(angolo));

        testoCodiceGenerato.enabled = false;
        viewport.anchorMin = viewport.anchorMax = new Vector2(0.5f, 0.5f);
        viewport.pivot = new Vector2(0.5f, 0.5f);
        viewport.sizeDelta = new Vector2(area.size.x, area.size.y);
        viewport.localPosition = area.center;
        layoutOutput.minHeight = viewport.rect.height;
        Canvas.ForceUpdateCanvases();
        contenitoreOutput.GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;
    }

    void RipristinaTerminale()
    {
        if (contenitoreOutput == null || testoTerminale == null)
            return;

        adattatoreOutput.enabled = false;
        layoutOutput.enabled = false;
        Destroy(adattatoreOutput);
        Destroy(layoutOutput);
        RectTransform testo = testoTerminale.rectTransform;
        testo.SetParent(genitoreTerminale, false);
        testo.anchorMin = terminaleAnchorMin;
        testo.anchorMax = terminaleAnchorMax;
        testo.pivot = terminalePivot;
        testo.sizeDelta = terminaleDimensione;
        testo.anchoredPosition = terminalePosizione;
        testo.SetSiblingIndex(terminaleIndice);
        Destroy(contenitoreOutput);
        contenitoreOutput = null;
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
            testoTerminale.text = GameLocalization.TraduciSeNecessario("> <color=#FF3333>ACCESSO NEGATO. Completa tutti i prompt prima di procedere.</color>");
        }
    }

    IEnumerator EffettoViaggioNelTempoUscita()
    {
        inTransizione = true;
        if (testoDebriefing != null) testoDebriefing.text = "";
        testoTerminale.text = GameLocalization.TraduciSeNecessario("> SALVATAGGIO PROGRESSI...\n> USCITA DALLA SIMULAZIONE IN CORSO.");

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
                testoHelp.text = "MANUALE 2020+ - FASE 1\n\nChiedi la somma di due numeri, premi CTRL+C e CTRL+V, poi controlla e modifica il codice prima di premere VERIFICA. Dopo tre verifiche errate riceverai un suggerimento.\n\nL'IA può sbagliare anche con richieste chiare, quindi una persona deve controllare, correggere e testare il codice. Qui la risposta è simulata e l'errore è intenzionale.";
                break;
            case StatoTask.Media:
                testoHelp.text = "MANUALE 2020+ - FASE 2\n\nChiedi una divisione con gestione della divisione per zero, premi CTRL+C e CTRL+V, poi controlla e modifica il codice prima di premere VERIFICA. Dopo tre verifiche errate riceverai un suggerimento.\n\nL'IA può sbagliare anche con richieste chiare, quindi una persona deve controllare, correggere e testare il codice. Qui la risposta è simulata e l'errore è intenzionale.";
                break;
            case StatoTask.Difficile:
                testoHelp.text = "MANUALE 2020+ - FASE 3\n\nChiedi un ciclo da 0 a 100 iterazioni, premi CTRL+C e CTRL+V, poi controlla e modifica il codice prima di premere VERIFICA. Ricorda che range(n) esegue n iterazioni, da 0 a n-1. Dopo tre verifiche errate riceverai un suggerimento.\n\nL'IA può sbagliare, quindi spetta a una persona controllare e correggere il risultato. Qui la risposta è simulata e l'errore è intenzionale.";
                break;
        }

        testoHelp.text = GameLocalization.TraduciSeNecessario(testoHelp.text);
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