using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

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
                    if (!Contiene(parole, "somma", "addizione", "sommare", "aggiungi", "aggiungere"))
                        return EsitoPromptLivello4.NonRiconosciuto;

                    return Contiene(parole, "due", "2")
                        ? EsitoPromptLivello4.Valido
                        : EsitoPromptLivello4.RichiestaAmbigua;

                case StatoTask.Media:
                    if (!Contiene(parole, "dividi", "divisione", "dividere"))
                        return EsitoPromptLivello4.NonRiconosciuto;

                    return Contiene(parole, "zero", "errore", "eccezione", "0")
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
    [TextArea] public string fraseDebriefing = "Era finale: la sintassi e' scomparsa. La precisione ora vive nelle domande.";

    [Header("Pulsanti codice (assegna i pulsanti Copia e Incolla della scena)")]
    public Button bottoneCopiaCodice;
    public Button bottoneIncollaCodice;

    [Header("Tasto SUBMIT (Fine Gioco)")]
    public Button bottoneSubmit;
    public Image immagineBottoneSubmit;
    private Color coloreOriginaleSubmit;
    private Coroutine lampeggioVerdeCoroutine;
    private Coroutine animazioneHelp;
    private string codiceInAttesaDiCopia;
    private string codiceCopiato;

    private bool attesaIA = false;
    private bool primoMessaggioInviato = false;
    private bool codiceIncollato = false;
    private bool pulsanteCopiaConfigurato = false;
    private bool codiceGeneratoContieneBug = false;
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

        ConfiguraPulsantiCodice();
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

    // ==========================================
    // Risposte didattiche generate localmente dai prompt.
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
        StartCoroutine(ElaboraRispostaIA(promptUtente.ToLower()));
    }

    void AggiungiMessaggioChat(string mittente, string messaggio, string coloreHex)
    {
        testoChat.text += $"\n<color={coloreHex}><b>{mittente}:</b></color>\n{messaggio}\n";
        StartCoroutine(ScrollaInBasso());
    }

    IEnumerator AggiungiMessaggioChatTypewriter(string mittente, string messaggio, string coloreHex)
    {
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
        string tempMsg = "\n<color=#55aaff><b>IA locale:</b></color>\n<i>Sto elaborando...</i>\n";
        testoChat.text += tempMsg;
        StartCoroutine(ScrollaInBasso());

        yield return new WaitForSeconds(1.5f);

        testoChat.text = testoChat.text.Replace(tempMsg, "");

        // --- FASE 1: FACILE ---
        if (taskCorrente == StatoTask.Facile)
        {
            if (prompt.Contains("somma") || prompt.Contains("addizione") || prompt.Contains("sommare"))
            {
                List<int> operandi = EstraiOperandiSomma(prompt);
                if (prompt.Contains("due") || prompt.Contains("2") || operandi.Count == 2)
                {
                    int a = operandi.Count > 0 ? operandi[0] : 5;
                    int b = operandi.Count > 1 ? operandi[1] : 3;
                    string codice = $"def somma(a, b):\n    return a + b\n\n\ndef main():\n    a = {a}\n    b = {b}\n    risultato = somma(a, b)\n    print(\"Risultato:\", a, \"+\", b, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("IA locale", "Certamente, ecco il codice Python per eseguire un'addizione di due variabili:", "#55aaff"));
                    yield return StartCoroutine(GeneraCodiceAnimato(codice));
                    yield return StartCoroutine(EseguiTerminale(codice, true));
                }
                else
                {
                    SegnalaPromptNonValido("due numeri");
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("IA locale", "Hai chiesto una somma, ma il tuo prompt è ambiguo. Quanti numeri devo sommare? Specifica 'due numeri'.", "#55aaff"));
                }
            }
            else
            {
                SegnalaPromptNonValido("somma di due numeri");
                yield return StartCoroutine(AggiungiMessaggioChatTypewriter("IA locale", "Non posso aiutarti su questo ora. Il tuo obiettivo attuale è generare una funzione di **somma**.", "#55aaff"));
            }
        }
        // --- FASE 2: MEDIA ---
        else if (taskCorrente == StatoTask.Media)
        {
            if (prompt.Contains("dividi") || prompt.Contains("divisione") || prompt.Contains("dividere"))
            {
                if (prompt.Contains("zero") || prompt.Contains("errore") || prompt.Contains("eccezione") || prompt.Contains("0"))
                {
                    List<int> numeri = EstraiNumeriPrompt(prompt);
                    int numeratore = numeri.Count > 0 ? numeri[0] : 10;
                    int denominatore = numeri.Count > 1 ? numeri[1] : 0;
                    string codice = $"def dividi(a, b):\n    try:\n        return a / b\n    except ZeroDivisionError:\n        return \"Errore: divisione per zero\"\n\n\ndef main():\n    numeratore = {numeratore}\n    denominatore = {denominatore}\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("IA locale", "Ottima richiesta. Ho generato il codice includendo il blocco Try/Except per gestire la divisione per zero in sicurezza.", "#55aaff"));
                    yield return StartCoroutine(GeneraCodiceAnimato(codice));
                    yield return StartCoroutine(EseguiTerminale(codice, true));
                }
                else
                {
                    List<int> numeri = EstraiNumeriPrompt(prompt);
                    int numeratore = numeri.Count > 0 ? numeri[0] : 10;
                    int denominatore = numeri.Count > 1 ? numeri[1] : 0;
                    string codice = $"def dividi(a, b):\n    return a / b\n\n\ndef main():\n    numeratore = {numeratore}\n    denominatore = {denominatore}\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("IA locale", "Ecco una funzione base per la divisione:", "#55aaff"));
                    SegnalaPromptNonValido("gestire l'errore zero");
                    yield return StartCoroutine(GeneraCodiceAnimato(codice, true));
                    yield return StartCoroutine(EseguiTerminale(codice, false));
                }
            }
            else
            {
                SegnalaPromptNonValido("divisione con gestione dello zero");
                yield return StartCoroutine(AggiungiMessaggioChatTypewriter("IA locale", "Restiamo concentrati. Per favore, chiedimi di eseguire una **divisione**.", "#55aaff"));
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
                    string codice = $"def main():\n    for i in range({limite}):\n        print(\"Elaborazione:\", i)\n    print(\"Ciclo terminato correttamente.\")\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("IA locale", "Perfetto. Ho creato un ciclo con un limite quantitativo preciso, in modo da evitare sovraccarichi.", "#55aaff"));
                    yield return StartCoroutine(GeneraCodiceAnimato(codice));
                    yield return StartCoroutine(EseguiTerminale(codice, true));
                }
                else
                {
                    string codice = "def main():\n    while True:\n        print(\"Ciclo in esecuzione...\")\n\n\nif __name__ == \"__main__\":\n    main()";
                    yield return StartCoroutine(AggiungiMessaggioChatTypewriter("IA locale", "Non hai specificato un limite numerico. Mostro il codice generato, ma l'interprete bloccherà il ciclo infinito senza eseguirlo.", "#55aaff"));
                    SegnalaPromptNonValido("ciclo for con limite 10");
                    yield return StartCoroutine(GeneraCodiceAnimato(codice, true));
                    yield return StartCoroutine(EseguiTerminale(codice, false));
                }
            }
            else
            {
                SegnalaPromptNonValido("ciclo for con un limite");
                yield return StartCoroutine(AggiungiMessaggioChatTypewriter("IA locale", "Ho bisogno che tu specifichi chiaramente la generazione di un **ciclo** o un loop.", "#55aaff"));
            }
        }

        attesaIA = false;
    }

    IEnumerator GeneraCodiceAnimato(string codice, bool contieneBug = false)
    {
        codiceIncollato = false;
        codiceCopiato = null;
        codiceGeneratoContieneBug = contieneBug;
        codiceInAttesaDiCopia = codice;
        pulsanteCopiaConfigurato = ConfiguraPulsantiCodice();
        string coloreCodice = contieneBug ? "#FF3333" : "#00FF66";
        yield return StartCoroutine(
            AggiungiMessaggioChatTypewriter("IA locale", $"<color={coloreCodice}>{codice}</color>", "#55aaff"));

        if (testoCodiceGenerato == null || !pulsanteCopiaConfigurato)
        {
            if (testoTerminale != null)
                testoTerminale.text = "> ERRORE: assegna i pulsanti Copia e Incolla nel manager Livello 4.";
            Debug.LogError("Pulsanti Copia/Incolla non assegnati. Trascina i pulsanti esistenti nei riferimenti del Livello4Manager.");
            yield break;
        }

        bottoneCopiaCodice.gameObject.SetActive(true);
        bottoneIncollaCodice.gameObject.SetActive(false);

        if (testoTerminale != null)
            testoTerminale.text = "> CODICE AGGIUNTO ALLA CRONOLOGIA.\n> PREMI COPIA, POI INCOLLA PER ESEGUIRLO.";
        StartCoroutine(ScrollaInBasso());
    }

    bool ConfiguraPulsantiCodice()
    {
        if (bottoneCopiaCodice == null || bottoneIncollaCodice == null)
        {
            foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (button.gameObject.scene != gameObject.scene)
                    continue;

                string identificatore = button.name.ToLowerInvariant();
                foreach (TMP_Text label in button.GetComponentsInChildren<TMP_Text>(true))
                    identificatore += " " + label.text.ToLowerInvariant();
                foreach (UnityEngine.UI.Text label in button.GetComponentsInChildren<UnityEngine.UI.Text>(true))
                    identificatore += " " + label.text.ToLowerInvariant();

                if (bottoneCopiaCodice == null &&
                    (identificatore.Contains("cop") || identificatore.Contains("copy")))
                    bottoneCopiaCodice = button;
                else if (bottoneIncollaCodice == null &&
                         (identificatore.Contains("incoll") ||
                          identificatore.Contains("paste") ||
                          identificatore.Contains("esegui") ||
                          identificatore.Contains("run")))
                    bottoneIncollaCodice = button;
            }
        }

        if (bottoneCopiaCodice == null || bottoneIncollaCodice == null)
            return false;

        bottoneCopiaCodice.onClick.RemoveListener(CopiaCodiceGenerato);
        bottoneCopiaCodice.onClick.AddListener(CopiaCodiceGenerato);
        bottoneIncollaCodice.onClick.RemoveListener(IncollaCodiceNelPannello);
        bottoneIncollaCodice.onClick.AddListener(IncollaCodiceNelPannello);
        bottoneCopiaCodice.gameObject.SetActive(false);
        bottoneIncollaCodice.gameObject.SetActive(false);
        return true;
    }

    void CopiaCodiceGenerato()
    {
        if (!pulsanteCopiaConfigurato || codiceIncollato || string.IsNullOrEmpty(codiceInAttesaDiCopia))
            return;

        codiceCopiato = codiceInAttesaDiCopia;
        bottoneCopiaCodice.gameObject.SetActive(false);
        bottoneIncollaCodice.gameObject.SetActive(true);
        if (testoTerminale != null)
            testoTerminale.text = "> CODICE COPIATO DALLA CRONOLOGIA.\n> PREMI INCOLLA PER TRASFERIRLO E AVVIARE IL TEST.";
    }

    void IncollaCodiceNelPannello()
    {
        if (!pulsanteCopiaConfigurato || codiceIncollato || string.IsNullOrEmpty(codiceCopiato))
            return;

        bottoneIncollaCodice.gameObject.SetActive(false);
        StartCoroutine(AnimaIncollaCodice());
    }

    IEnumerator AnimaIncollaCodice()
    {
        if (testoTerminale != null)
            testoTerminale.text = "> INCOLLO DEL CODICE NEL PANNELLO COMPILAZIONE...";

        yield return new WaitForSeconds(0.25f);
        testoCodiceGenerato.text = "";
        string coloreCodice = codiceGeneratoContieneBug ? "#FF3333" : "#00FF66";
        for (int indice = 1; indice <= codiceCopiato.Length; indice++)
        {
            testoCodiceGenerato.text = $"<color={coloreCodice}>{codiceCopiato.Substring(0, indice)}</color>";
            if (testoTerminale != null && (indice == codiceCopiato.Length || indice % 24 == 0))
                testoTerminale.text = $"> INCOLLA NEL CAMPO CODICE: {Mathf.RoundToInt(indice * 100f / codiceCopiato.Length)}%";
            yield return new WaitForSeconds(0.012f);
        }

        codiceIncollato = true;
        if (testoTerminale != null)
            testoTerminale.text = "> CODICE INCOLLATO.\n> CONTROLLO IN CORSO...";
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
            @"^[ \t]*def somma\(a, b\):\n[ \t]+return a \+ b\n\n\n[ \t]*def main\(\):\n[ \t]+a = (-?\d+)\n[ \t]+b = (-?\d+)\n[ \t]+risultato = somma\(a, b\)\n[ \t]+print\(""Risultato:"", a, ""\+"", b, ""="", risultato\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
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
            @"^[ \t]*def dividi\(a, b\):\n[ \t]+try:\n[ \t]+return a / b\n[ \t]+except ZeroDivisionError:\n[ \t]+return ""([^""]+)""\n\n\n[ \t]*def main\(\):\n[ \t]+numeratore = (-?\d+)\n[ \t]+denominatore = (-?\d+)\n[ \t]+risultato = dividi\(numeratore, denominatore\)\n[ \t]+print\(""Risultato divisione:"", numeratore, ""/"", denominatore, ""="", risultato\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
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
            @"^[ \t]*def main\(\):\n[ \t]+for i in range\((\d+)\):\n[ \t]+print\(""Elaborazione:"", i\)\n[ \t]+print\(""Ciclo terminato correttamente\.""\)\n\n\nif __name__ == ""__main__"":\n[ \t]+main\(\)[ \t]*$",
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

    IEnumerator EseguiTerminale(string codice, bool richiestaConforme)
    {
        if (!pulsanteCopiaConfigurato)
        {
            GameAnalytics.RegistraErrore();
            yield break;
        }

        if (testoTerminale != null)
            testoTerminale.text = "> PREMI COPIA E POI INCOLLA PER AVVIARE IL TEST.";
        while (!codiceIncollato)
            yield return null;

        if (taskCorrente == StatoTask.Difficile && testoCodiceGenerato != null)
            testoCodiceGenerato.text = "";

        if (testoTerminale != null)
            testoTerminale.text = "> PANNELLO COMPILAZIONE\n> Validazione Python didattica in corso...";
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
                testoTerminale.text = $"> python programma.py\n> OUTPUT:\n{output}";
                if (!richiestaConforme)
                    testoTerminale.text += "\n> OBIETTIVO NON SUPERATO: specifica tutti i vincoli richiesti.";
                else
                    testoTerminale.text += "\n> ESECUZIONE COMPLETATA CON SUCCESSO.";
            }
            else
            {
                testoTerminale.text = $"> COMPILAZIONE/ESECUZIONE: ERRORE\n> {errore}";
            }
        }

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
        yield return Livello2Manager.AnimazioneIngressoLivello.ScriviTestoDebriefing(testoDebriefing, fraseDebriefing);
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
                testoHelp.text = "MANUALE 2020+ - FASE 1 (La fine della sintassi)\n\nGUIDA:\nUsa il linguaggio naturale per chiedere la risoluzione del problema. Non preoccuparti del codice.\n\nANALISI COGNITIVA:\nIn questa era, i Large Language Models (LLM) come ChatGPT o Gemini hanno azzerato il 'Carico Cognitivo Estraneo' (ricordarsi punti e virgola o parole chiave di sistema). L'attenzione si sposta interamente sul problema logico.";
                break;
            case StatoTask.Media:
                testoHelp.text = "MANUALE 2020+ - FASE 2 (L'invisibilità dell'Edge Case)\n\nGUIDA:\nChiedi all'IA di dividere, ma ricordale espressamente cosa fare in caso di errore.\n\nANALISI COGNITIVA:\nL'IA è condiscendente. Se le chiedi una funzione base, te la dà, omettendo la sicurezza del codice. Il 'Carico Cognitivo Intrinseco' (la difficoltà reale del problema) ora consiste nel prevedere gli errori e comunicarli alla macchina in anticipo.";
                break;
            case StatoTask.Difficile:
                testoHelp.text = "MANUALE 2020+ - FASE 3 (Il Prompt Engineering)\n\nGUIDA:\nDefinisci vincoli esatti per il ciclo iterativo, inserendo numeri o limiti.\n\nANALISI COGNITIVA:\nIl linguaggio naturale è ambiguo, mentre il codice era deterministico. La sfida suprema del programmatore moderno (Prompt Engineer) è usare l'italiano o l'inglese con la stessa precisione chirurgica che si usava per il C++ o il Java, per non far deragliare l'AI.";
                break;
        }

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