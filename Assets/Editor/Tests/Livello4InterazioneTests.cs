using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Livello4InterazioneTests
{
    [UnityTest]
    public IEnumerator FontDislessico_SiAdattaAiRiquadriDiLivello4()
    {
        yield return new EnterPlayMode();
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        bool fontEsistente = PlayerPrefs.HasKey("font_dislessia");
        int fontOriginale = PlayerPrefs.GetInt("font_dislessia", 0);
        GameObject canvas = CreaCanvasTest("TestFontDislessicoLivello4");
        Livello4Manager manager = new GameObject("ManagerFontTest").AddComponent<Livello4Manager>();
        manager.enabled = false;
        manager.campoPrompt = new GameObject("Prompt", typeof(RectTransform), typeof(TMP_InputField)).GetComponent<TMP_InputField>();

        TextMeshProUGUI CreaTesto(string nome, float dimensione)
        {
            TextMeshProUGUI testo = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI))
                .GetComponent<TextMeshProUGUI>();
            testo.transform.SetParent(canvas.transform, false);
            testo.fontSize = dimensione;
            testo.rectTransform.sizeDelta = new Vector2(220f, 90f);
            testo.text = "A readable sentence that should fit inside a small responsive panel.";
            return testo;
        }

        TextMeshProUGUI testoPrompt = CreaTesto("TestoPrompt", 18f);
        manager.campoPrompt.textComponent = testoPrompt;
        manager.testoChat = CreaTesto("Chat", 20f);
        manager.testoCodiceGenerato = CreaTesto("Codice", 17f);
        manager.testoTerminale = CreaTesto("Terminale", 20f);
        manager.testoObiettivo = CreaTesto("Obiettivo", 25f);
        manager.testoHelp = CreaTesto("Help", 20f);
        manager.testoAchievement = CreaTesto("Achievement", 20f);
        manager.testoDebriefing = CreaTesto("Debriefing", 22f);

        try
        {
            PlayerPrefs.SetInt("font_dislessia", 1);
            MenuManager.ApplicaFontAccessibilita();
            MethodInfo configura = typeof(Livello4Manager).GetMethod(
                "ConfiguraTestiResponsive",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(configura, Is.Not.Null);
            configura.Invoke(manager, null);

            TextMeshProUGUI[] testiAdattivi =
            {
                testoPrompt,
                manager.testoCodiceGenerato,
                manager.testoObiettivo,
                manager.testoHelp,
                manager.testoAchievement,
                manager.testoDebriefing
            };
            foreach (TextMeshProUGUI testo in testiAdattivi)
            {
                Assert.That(testo.enableAutoSizing, Is.True, testo.name);
                Assert.That(testo.fontSizeMin, Is.LessThan(testo.fontSizeMax), testo.name);
                Assert.That(testo.textWrappingMode, Is.EqualTo(TextWrappingModes.Normal), testo.name);
            }

            Assert.That(manager.testoChat.enableAutoSizing, Is.False);
            Assert.That(manager.testoTerminale.enableAutoSizing, Is.False);
            Assert.That(manager.testoChat.textWrappingMode, Is.EqualTo(TextWrappingModes.Normal));
            Assert.That(manager.testoTerminale.textWrappingMode, Is.EqualTo(TextWrappingModes.Normal));

            foreach (TextMeshProUGUI testo in testiAdattivi)
            {
                testo.rectTransform.sizeDelta = new Vector2(160f, 90f);
                Canvas.ForceUpdateCanvases();
                testo.ForceMeshUpdate(true, true);
                Assert.That(testo.isTextOverflowing, Is.False, $"Testo tagliato nel riquadro {testo.name}");
            }
        }
        finally
        {
            if (linguaEsistente) PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            else PlayerPrefs.DeleteKey("game_language_english");
            if (fontEsistente) PlayerPrefs.SetInt("font_dislessia", fontOriginale);
            else PlayerPrefs.DeleteKey("font_dislessia");
            MenuManager.ApplicaFontAccessibilita();
            Object.Destroy(manager.gameObject);
            Object.Destroy(canvas);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator ObiettiviEHelp_SpieganoIlControlloUmanoSenzaTagliareIlTesto()
    {
        yield return new EnterPlayMode();
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        GameObject canvas = CreaCanvasTest("TestTestiLivello4");
        GameObject area = new GameObject("Area", typeof(RectTransform));
        area.transform.SetParent(canvas.transform, false);
        area.GetComponent<RectTransform>().sizeDelta = new Vector2(1280f, 720f);
        GameObject pannello = new GameObject("Help", typeof(RectTransform), typeof(Image));
        pannello.transform.SetParent(area.transform, false);
        TextMeshProUGUI help = new GameObject("TestoHelp", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        help.transform.SetParent(pannello.transform, false);
        TextMeshProUGUI obiettivo = new GameObject("Obiettivo", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        obiettivo.transform.SetParent(area.transform, false);
        obiettivo.rectTransform.sizeDelta = new Vector2(281.817f, 297.9948f);
        obiettivo.margin = new Vector4(12.669434f, 0f, 0f, 0f);
        obiettivo.fontSize = 25f;
        obiettivo.fontStyle = FontStyles.Bold;
        obiettivo.alignment = TextAlignmentOptions.TopLeft;
        Livello4Manager manager = new GameObject("ManagerTest").AddComponent<Livello4Manager>();
        manager.enabled = false;
        manager.testoObiettivo = obiettivo;
        manager.pannelloHelp = pannello;
        manager.testoHelp = help;
        MethodInfo aggiorna = typeof(Livello4Manager).GetMethod("AggiornaInterfacciaMetaGioco", BindingFlags.Instance | BindingFlags.NonPublic);
        try
        {
            for (int lingua = 0; lingua < 2; lingua++)
            {
                PlayerPrefs.SetInt("game_language_english", lingua);
                for (int fase = 0; fase < 3; fase++)
                {
                    manager.taskCorrente = (Livello4Manager.StatoTask)fase;
                    aggiorna.Invoke(manager, null);
                    manager.ApriHelp();
                    Assert.That(obiettivo.text, Does.Contain(lingua == 0 ? "L'IA può sbagliare" : "AI can make mistakes"));
                    Assert.That(obiettivo.text, Does.Contain(lingua == 0 ? "controlla e correggi" : "check and correct"));
                    Assert.That(obiettivo.text, Does.Contain("CTRL+C"));
                    Assert.That(obiettivo.text, Does.Contain("CTRL+V"));
                    Assert.That(help.text, Does.Contain(lingua == 0 ? "una persona" : "a person"));
                    Assert.That(help.text, Does.Contain(lingua == 0 ? "simulata" : "simulated"));
                    Assert.That(help.text, Does.Contain(lingua == 0 ? "intenzionale" : "intentional"));
                    Assert.That(help.text, Does.Contain(lingua == 0 ? "VERIFICA" : "CHECK"));
                    Assert.That(help.text, Does.Contain(lingua == 0 ? "prima di premere" : "before pressing"));
                    Canvas.ForceUpdateCanvases();
                    obiettivo.ForceMeshUpdate();
                    help.ForceMeshUpdate();
                    Assert.That(obiettivo.isTextOverflowing, Is.False, $"Obiettivo tagliato: fase {fase + 1}, lingua {lingua}");
                    Assert.That(help.isTextOverflowing, Is.False, $"Help tagliato: fase {fase + 1}, lingua {lingua}");
                }
            }
        }
        finally
        {
            if (linguaEsistente) PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            else PlayerPrefs.DeleteKey("game_language_english");
            Object.Destroy(manager.gameObject);
            Object.Destroy(canvas);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator InvioEPosizioneTerminale_RispettanoLaFaseELaFineDellAnimazione()
    {
        yield return new EnterPlayMode();
        GameObject root = CreaCanvasTest("TestLivello4");
        Livello4Manager manager = root.AddComponent<Livello4Manager>();
        manager.campoPrompt = new GameObject("Prompt", typeof(RectTransform), typeof(TMP_InputField)).GetComponent<TMP_InputField>();
        manager.testoChat = new GameObject("Chat", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoCodiceGenerato = new GameObject("Codice", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoTerminale = new GameObject("Compilazione", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.campoPrompt.transform.SetParent(root.transform);
        manager.testoChat.transform.SetParent(root.transform);
        manager.testoCodiceGenerato.transform.SetParent(root.transform);
        manager.testoTerminale.transform.SetParent(root.transform);
        manager.testoCodiceGenerato.rectTransform.sizeDelta = new Vector2(665f, 217.62f);
        manager.testoCodiceGenerato.rectTransform.anchoredPosition = new Vector2(1.62f, 40.5f);
        manager.testoCodiceGenerato.fontSize = 17f;
        manager.testoCodiceGenerato.alignment = TextAlignmentOptions.TopLeft;
        manager.testoTerminale.rectTransform.sizeDelta = new Vector2(665f, 82f);
        manager.testoTerminale.fontSize = 20f;
        manager.testoTerminale.rectTransform.anchoredPosition = new Vector2(12f, -223.4f);
        manager.taskCorrente = Livello4Manager.StatoTask.Difficile;
        yield return null;
        MethodInfo scorciatoie = typeof(Livello4Manager).GetMethod("GestisciScorciatoie", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo pronto = typeof(Livello4Manager).GetField("trasferimentoDisponibile", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo copiato = typeof(Livello4Manager).GetField("codiceCopiato", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo incollaInCorso = typeof(Livello4Manager).GetField("incollaInCorso", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(scorciatoie, Is.Not.Null);
        scorciatoie.Invoke(manager, new object[] { true, false });
        Assert.That(copiato.GetValue(manager), Is.Null);

        manager.campoPrompt.text = "ciclo fino a 3";
        manager.campoPrompt.onSubmit.Invoke(manager.campoPrompt.text);
        Assert.That(manager.campoPrompt.text, Is.Empty);
        Assert.That(manager.testoChat.text, Does.Contain("ciclo fino a 3"));
        manager.campoPrompt.text = "secondo prompt";
        manager.campoPrompt.onSubmit.Invoke(manager.campoPrompt.text);
        Assert.That(manager.campoPrompt.text, Is.EqualTo("secondo prompt"));
        Assert.That(manager.testoChat.text, Does.Not.Contain("secondo prompt"));

        float scadenza = Time.realtimeSinceStartup + 15f;
        while (!(bool)pronto.GetValue(manager) && Time.realtimeSinceStartup < scadenza)
            yield return null;
        Assert.That(pronto.GetValue(manager), Is.True);
        Assert.That(root.transform.Find("CorrezioneGuidata"), Is.Null);
        Assert.That(manager.testoChat.text, Does.Contain("range(3 + 1)"));
        scorciatoie.Invoke(manager, new object[] { false, true });
        Assert.That(incollaInCorso.GetValue(manager), Is.False);
        scorciatoie.Invoke(manager, new object[] { true, false });
        Assert.That((string)copiato.GetValue(manager), Does.Contain("range(3 + 1)"));
        Assert.That(root.transform.Find("CorrezioneGuidata"), Is.Null);
        scorciatoie.Invoke(manager, new object[] { false, true });
        Assert.That(incollaInCorso.GetValue(manager), Is.True);
        scorciatoie.Invoke(manager, new object[] { false, true });
        Assert.That(manager.testoTerminale.rectTransform.anchoredPosition.y, Is.EqualTo(-223.4f).Within(0.01f));

        scadenza = Time.realtimeSinceStartup + 10f;
        Transform correzione = null;
        while (correzione == null && Time.realtimeSinceStartup < scadenza)
        {
            correzione = root.transform.Find("CorrezioneGuidata");
            yield return null;
        }
        Assert.That(correzione, Is.Not.Null);
        Assert.That(manager.testoCodiceGenerato.text, Does.Contain("range(3 + 1)"));
        Assert.That(manager.testoCodiceGenerato.text, Does.StartWith("<color=#00FF66>"));
        Assert.That(manager.testoCodiceGenerato.rectTransform.anchoredPosition, Is.EqualTo(new Vector2(1.62f, 40.5f)));
        Assert.That(manager.testoCodiceGenerato.rectTransform.sizeDelta, Is.EqualTo(new Vector2(665f, 217.62f)));
        Assert.That(manager.testoCodiceGenerato.fontSize, Is.EqualTo(17f));
        Assert.That(manager.testoCodiceGenerato.enableAutoSizing, Is.False);
        TMP_InputField modifica = manager.testoCodiceGenerato.transform.Find("ModificaCodice").GetComponent<TMP_InputField>();
        Assert.That(modifica.gameObject.activeSelf, Is.True);
        Assert.That(modifica.lineType, Is.EqualTo(TMP_InputField.LineType.MultiLineNewline));
        Assert.That(modifica.text, Does.Contain("for i in range(3 + 1):"));
        Button verifica = correzione.Find("Verifica").GetComponent<Button>();
        TextMeshProUGUI feedback = correzione.Find("Feedback").GetComponent<TextMeshProUGUI>();
        Assert.That(verifica.gameObject.activeSelf, Is.True);
        Assert.That(feedback.text, Does.Not.Contain("Suggerimento"));
        string codiceOriginale = modifica.text;
        for (int tentativo = 0; tentativo < 3; tentativo++)
        {
            modifica.text = codiceOriginale.Replace("range(3 + 1)", "range(2)");
            verifica.onClick.Invoke();
            if (tentativo < 2)
                Assert.That(feedback.text, Does.Contain("non supera"));
        }
        Assert.That(feedback.text, Does.Contain("Suggerimento: rimuovi"));
        VerificaSuggerimento(correzione);
        modifica.text = codiceOriginale.Replace("range(3 + 1)", "range( 3 )");
        verifica.onClick.Invoke();
        Assert.That(manager.testoCodiceGenerato.text, Does.Contain("for i in range( 3 ):"));
        Assert.That(correzione.Find("Feedback").GetComponent<TextMeshProUGUI>().text, Does.Contain("range(n)"));

        scadenza = Time.realtimeSinceStartup + 10f;
        while (!manager.testoTerminale.text.Contains("Elaborazione: 2") && Time.realtimeSinceStartup < scadenza)
            yield return null;
        Assert.That(manager.testoTerminale.text, Does.Contain("Elaborazione: 2"));
        Assert.That(manager.testoCodiceGenerato.text, Does.Contain("for i in range( 3 ):"));
        Assert.That(manager.testoCodiceGenerato.rectTransform.anchoredPosition, Is.EqualTo(new Vector2(1.62f, 40.5f)));
        ScrollRect scroll = root.transform.Find("OutputScorrevole").GetComponent<ScrollRect>();
        float risultatoVisibileDa = Time.time;
        Assert.That(manager.testoCodiceGenerato.enabled, Is.True);
        Assert.That(scroll.GetComponent<RectTransform>().anchoredPosition, Is.EqualTo(new Vector2(12f, -223.4f)));
        yield return null;
        Canvas.ForceUpdateCanvases();
        Assert.That(scroll.content.rect.height, Is.GreaterThan(scroll.viewport.rect.height));
        scroll.verticalNormalizedPosition = 0f;
        Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(0f).Within(0.01f));

        while (Time.time - risultatoVisibileDa < 2.5f)
            yield return null;
        Assert.That(manager.testoCodiceGenerato.enabled, Is.True, "Il codice deve rimanere visibile durante l'attesa.");
        scadenza = Time.realtimeSinceStartup + 5f;
        while (manager.testoCodiceGenerato.enabled && Time.realtimeSinceStartup < scadenza)
            yield return null;
        Assert.That(manager.testoCodiceGenerato.enabled, Is.False);
        Assert.That(Time.time - risultatoVisibileDa, Is.GreaterThanOrEqualTo(2.85f).And.LessThan(4.5f));
        Vector3[] angoliCodice = new Vector3[4];
        Vector3[] angoliOutput = new Vector3[4];
        manager.testoCodiceGenerato.rectTransform.GetWorldCorners(angoliCodice);
        scroll.viewport.GetWorldCorners(angoliOutput);
        Assert.That(angoliOutput[1].y, Is.EqualTo(angoliCodice[1].y).Within(0.1f));
        Assert.That(scroll.viewport.rect.height, Is.GreaterThan(300f));

        FieldInfo finito = typeof(Livello4Manager).GetField("giocoFinito", BindingFlags.Instance | BindingFlags.NonPublic);
        scadenza = Time.realtimeSinceStartup + 10f;
        while (!(bool)finito.GetValue(manager) && Time.realtimeSinceStartup < scadenza)
            yield return null;
        Assert.That(finito.GetValue(manager), Is.True);
        Assert.That(manager.testoCodiceGenerato.text, Does.Contain("for i in range( 3 ):"));
        Assert.That(manager.testoTerminale.text, Does.Contain("Elaborazione: 2"));

        string outputOriginale = manager.testoTerminale.text;
        string programmaDieci = ((string)copiato.GetValue(manager)).Replace("range( 3 )", "range(10)");
        Assert.That(Livello4Manager.EseguiCodicePythonDidattico(programmaDieci, out string outputDieci, out _), Is.True);
        manager.testoTerminale.text = "> python programma.py\n> OUTPUT (SCORRI):\n" + outputDieci + "\n> ESECUZIONE COMPLETATA CON SUCCESSO.";
        yield return null;
        Canvas.ForceUpdateCanvases();
        Assert.That(manager.testoTerminale.preferredHeight, Is.LessThanOrEqualTo(scroll.viewport.rect.height),
            "L'output di dieci iterazioni deve essere interamente visibile.");
        string programmaLungo = ((string)copiato.GetValue(manager)).Replace("range( 3 )", "range(100)");
        Assert.That(Livello4Manager.EseguiCodicePythonDidattico(programmaLungo, out string outputLungo, out _), Is.True);
        manager.testoTerminale.text = outputLungo;
        yield return null;
        Canvas.ForceUpdateCanvases();
        Assert.That(scroll.content.rect.height, Is.GreaterThan(scroll.viewport.rect.height * 4f));
        scroll.verticalNormalizedPosition = 1f;
        PointerEventData rotella = new PointerEventData(EventSystem.current) { scrollDelta = new Vector2(0f, -1f) };
        scroll.OnScroll(rotella);
        Assert.That(scroll.verticalNormalizedPosition, Is.LessThan(1f));
        scroll.verticalNormalizedPosition = 0f;
        Assert.That(scroll.content.anchoredPosition.y, Is.GreaterThan(scroll.viewport.rect.height));
        Assert.That(manager.testoTerminale.text, Does.Contain("Elaborazione: 99"));
        Assert.That(manager.testoCodiceGenerato.text, Does.Contain("for i in range( 3 ):"));
        manager.testoTerminale.text = outputOriginale;

        manager.StopAllCoroutines();
        foreach (Livello4Manager.StatoTask fase in new[] { Livello4Manager.StatoTask.Facile, Livello4Manager.StatoTask.Media })
        {
            manager.taskCorrente = fase;
            manager.testoTerminale.rectTransform.anchoredPosition = new Vector2(12f, -223.4f);
            yield return manager.StartCoroutine("AnimaIncollaCodice");
            Assert.That(manager.testoCodiceGenerato.enabled, Is.True);
            Assert.That(manager.testoTerminale.rectTransform.anchoredPosition, Is.EqualTo(new Vector2(12f, -223.4f)));
            Assert.That(manager.testoTerminale.transform.parent, Is.EqualTo(root.transform));
            Assert.That(manager.testoTerminale.rectTransform.sizeDelta, Is.EqualTo(new Vector2(665f, 82f)));
        }

        Object.Destroy(root);
        yield return new ExitPlayMode();
    }

    [TestCase(Livello4Manager.StatoTask.Facile, "def somma(a, b):\n    return a + b\n\n\ndef main():\n    a = 5\n    b = 3\n    risultato = somma(a, b)\n    print(\"Risultato:\", a, \"+\", b, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()", "return a - b", "Risultato: 5 + 3 = 8")]
    [TestCase(Livello4Manager.StatoTask.Media, "def dividi(a, b):\n    try:\n        return a / b\n    except ZeroDivisionError:\n        return \"Errore: divisione per zero\"\n\n\ndef main():\n    numeratore = 10\n    denominatore = 0\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()", "except ValueError:", "Risultato divisione: Errore: divisione per zero")]
    [TestCase(Livello4Manager.StatoTask.Difficile, "def main():\n    for i in range(3):\n        print(\"Elaborazione:\", i)\n    print(\"Ciclo terminato correttamente.\")\n\n\nif __name__ == \"__main__\":\n    main()", "for i in range(3 + 1):", "Elaborazione: 0\nElaborazione: 1\nElaborazione: 2\nCiclo terminato correttamente.")]
    public void Correzioni_RipristinanoIlCodiceEseguibile(Livello4Manager.StatoTask fase, string codice, string rigaErrata, string outputAtteso)
    {
        GameObject root = new GameObject("TestCorrezione");
        Livello4Manager manager = root.AddComponent<Livello4Manager>();
        manager.taskCorrente = fase;
        MethodInfo prepara = typeof(Livello4Manager).GetMethod("PreparaCorrezione", BindingFlags.Instance | BindingFlags.NonPublic);
        object[] parametri = { codice, null, null, null };
        Assert.That(prepara.Invoke(manager, parametri), Is.True);
        string codiceErrato = (string)parametri[1];
        string rigaCorretta = (string)parametri[3];
        Assert.That(codiceErrato, Does.Contain(rigaErrata));
        Assert.That(codiceErrato.Replace(rigaErrata, rigaCorretta), Is.EqualTo(codice));
        Assert.That(Livello4Manager.EseguiCodicePythonDidattico(codice, out string output, out _), Is.True);
        Assert.That(output, Is.EqualTo(outputAtteso));
        Object.DestroyImmediate(root);
    }

    [UnityTest]
    public IEnumerator CorrezioneGuidata_PrimeFasiModificaIlCodiceDopoIncolla()
    {
        yield return new EnterPlayMode();
        GameObject root = CreaCanvasTest("TestModifica");
        Livello4Manager manager = root.AddComponent<Livello4Manager>();
        manager.testoChat = new GameObject("Chat", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoCodiceGenerato = new GameObject("Codice", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoTerminale = new GameObject("Terminale", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoChat.transform.SetParent(root.transform);
        manager.testoCodiceGenerato.transform.SetParent(root.transform);
        manager.testoTerminale.transform.SetParent(root.transform);
        manager.testoCodiceGenerato.rectTransform.sizeDelta = new Vector2(665f, 217.62f);
        manager.testoCodiceGenerato.rectTransform.anchoredPosition = new Vector2(1.62f, 40.5f);
        manager.testoCodiceGenerato.fontSize = 17f;
        manager.testoCodiceGenerato.alignment = TextAlignmentOptions.TopLeft;
        manager.testoTerminale.rectTransform.sizeDelta = new Vector2(665f, 82f);
        manager.testoTerminale.rectTransform.anchoredPosition = new Vector2(0f, -223.4f);
        yield return null;

        string[] codici =
        {
            "def somma(a, b):\n    return a + b\n\n\ndef main():\n    a = 5\n    b = 3\n    risultato = somma(a, b)\n    print(\"Risultato:\", a, \"+\", b, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()",
            "def dividi(a, b):\n    try:\n        return a / b\n    except ZeroDivisionError:\n        return \"Errore: divisione per zero\"\n\n\ndef main():\n    numeratore = 10\n    denominatore = 0\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()"
        };
        MethodInfo genera = typeof(Livello4Manager).GetMethod("GeneraCodiceAnimato", BindingFlags.Instance | BindingFlags.NonPublic);
        MethodInfo esegui = typeof(Livello4Manager).GetMethod("EseguiTerminale", BindingFlags.Instance | BindingFlags.NonPublic);
        MethodInfo scorciatoie = typeof(Livello4Manager).GetMethod("GestisciScorciatoie", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo pronto = typeof(Livello4Manager).GetField("trasferimentoDisponibile", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo copiato = typeof(Livello4Manager).GetField("codiceCopiato", BindingFlags.Instance | BindingFlags.NonPublic);
        float tempoOriginale = Time.timeScale;
        try
        {
            Time.timeScale = 10f;
            for (int fase = 0; fase < codici.Length; fase++)
            {
                manager.taskCorrente = (Livello4Manager.StatoTask)fase;
                manager.StartCoroutine((IEnumerator)genera.Invoke(manager, new object[] { codici[fase], true }));
                float scadenza = Time.realtimeSinceStartup + 20f;
                while (!(bool)pronto.GetValue(manager) && Time.realtimeSinceStartup < scadenza)
                    yield return null;
                Assert.That(pronto.GetValue(manager), Is.True);
                Assert.That(root.transform.Find("CorrezioneGuidata"), Is.Null);
                manager.StartCoroutine((IEnumerator)esegui.Invoke(manager, new object[] { codici[fase], true }));
                scorciatoie.Invoke(manager, new object[] { true, false });
                Assert.That((string)copiato.GetValue(manager), Does.Contain(fase == 0 ? "return a - b" : "except ValueError:"));
                Assert.That(root.transform.Find("CorrezioneGuidata"), Is.Null);
                scorciatoie.Invoke(manager, new object[] { false, true });
                Transform correzione = null;
                while (correzione == null && Time.realtimeSinceStartup < scadenza)
                {
                    correzione = root.transform.Find("CorrezioneGuidata");
                    yield return null;
                }
                Assert.That(correzione, Is.Not.Null);
                TMP_InputField modifica = manager.testoCodiceGenerato.transform.Find("ModificaCodice").GetComponent<TMP_InputField>();
                Assert.That(modifica.gameObject.activeSelf, Is.True);
                string codiceErrato = modifica.text;
                modifica.text = codiceErrato.Replace(fase == 0 ? "return a - b" : "except ValueError:", "riga non corretta");
                correzione.Find("Verifica").GetComponent<Button>().onClick.Invoke();
                Assert.That(correzione.Find("Feedback").GetComponent<TextMeshProUGUI>().text, Does.Contain("non supera"));
                string rigaOriginale = fase == 0 ? "return a + b" : "except ZeroDivisionError:";
                string rigaModificata = fase == 0 ? "return a+b" : "except ZeroDivisionError :";
                modifica.text = codiceErrato.Replace(fase == 0 ? "return a - b" : "except ValueError:", rigaModificata);
                correzione.Find("Verifica").GetComponent<Button>().onClick.Invoke();
                Assert.That(copiato.GetValue(manager), Is.EqualTo(codici[fase].Replace(rigaOriginale, rigaModificata)));
                Assert.That(Livello4Manager.EseguiCodicePythonDidattico((string)copiato.GetValue(manager), out _, out _), Is.True);
                scadenza = Time.realtimeSinceStartup + 10f;
                while (!manager.testoTerminale.text.Contains("ESECUZIONE COMPLETATA") && Time.realtimeSinceStartup < scadenza)
                    yield return null;
                Assert.That(manager.testoTerminale.text, Does.Contain("ESECUZIONE COMPLETATA"));
                while ((int)manager.taskCorrente == fase && Time.realtimeSinceStartup < scadenza)
                    yield return null;
                Assert.That((int)manager.taskCorrente, Is.EqualTo(fase + 1));
                Assert.That(manager.testoCodiceGenerato.text, Does.Contain(rigaModificata));
                Assert.That(manager.testoTerminale.text, Does.Contain("ESECUZIONE COMPLETATA"));
                manager.StopAllCoroutines();
                yield return null;
            }

            manager.taskCorrente = Livello4Manager.StatoTask.Difficile;
            MethodInfo elabora = typeof(Livello4Manager).GetMethod("ElaboraRispostaIA", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo attesa = typeof(Livello4Manager).GetField("attesaIA", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (string prompt in new[] { "ciclo -1", "ciclo 101" })
            {
                manager.testoChat.text = "";
                manager.StartCoroutine((IEnumerator)elabora.Invoke(manager, new object[] { prompt }));
                float scadenza = Time.realtimeSinceStartup + 10f;
                while ((bool)attesa.GetValue(manager) && Time.realtimeSinceStartup < scadenza)
                    yield return null;
                Assert.That(attesa.GetValue(manager), Is.False);
                Assert.That(manager.testoChat.text, Does.Contain("tra 0 e 100"));
                Assert.That(root.transform.Find("CorrezioneGuidata"), Is.Null);
            }

            manager.taskCorrente = Livello4Manager.StatoTask.Media;
            string divisioneSenzaGestione = "def dividi(a, b):\n    return a / b\n\n\ndef main():\n    numeratore = 10\n    denominatore = 0\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";
            manager.StartCoroutine((IEnumerator)genera.Invoke(manager, new object[] { divisioneSenzaGestione, false }));
            float scadenzaErrore = Time.realtimeSinceStartup + 20f;
            while (!(bool)pronto.GetValue(manager) && Time.realtimeSinceStartup < scadenzaErrore)
                yield return null;
            Assert.That(pronto.GetValue(manager), Is.True);
            manager.StartCoroutine((IEnumerator)esegui.Invoke(manager, new object[] { divisioneSenzaGestione, false }));
            scorciatoie.Invoke(manager, new object[] { true, false });
            scorciatoie.Invoke(manager, new object[] { false, true });
            while (!manager.testoTerminale.text.Contains("ZeroDivisionError") && Time.realtimeSinceStartup < scadenzaErrore)
                yield return null;
            Assert.That(manager.testoTerminale.text, Does.Contain("ZeroDivisionError"));
            Assert.That(root.transform.Find("CorrezioneGuidata"), Is.Null);

            manager.StopAllCoroutines();
            manager.taskCorrente = Livello4Manager.StatoTask.Difficile;
            string cicloSenzaLimite = "def main():\n    while True:\n        print(\"Ciclo in esecuzione...\")\n\n\nif __name__ == \"__main__\":\n    main()";
            manager.StartCoroutine((IEnumerator)genera.Invoke(manager, new object[] { cicloSenzaLimite, false }));
            scadenzaErrore = Time.realtimeSinceStartup + 20f;
            while (!(bool)pronto.GetValue(manager) && Time.realtimeSinceStartup < scadenzaErrore)
                yield return null;
            Assert.That(pronto.GetValue(manager), Is.True);
            manager.StartCoroutine((IEnumerator)esegui.Invoke(manager, new object[] { cicloSenzaLimite, false }));
            scorciatoie.Invoke(manager, new object[] { true, false });
            scorciatoie.Invoke(manager, new object[] { false, true });
            while (!manager.testoTerminale.text.Contains("Esecuzione bloccata") && Time.realtimeSinceStartup < scadenzaErrore)
                yield return null;
            Assert.That(manager.testoTerminale.text, Does.Contain("Esecuzione bloccata"));
            float erroreVisibileDa = Time.time;
            while (Time.time - erroreVisibileDa < 3.2f)
                yield return null;
            Assert.That(manager.testoCodiceGenerato.enabled, Is.True);
            Assert.That(manager.testoCodiceGenerato.text, Does.Contain("while True:"));
            Assert.That(root.transform.Find("OutputScorrevole").GetComponent<RectTransform>().anchoredPosition,
                Is.EqualTo(new Vector2(0f, -223.4f)));
        }
        finally
        {
            Time.timeScale = tempoOriginale;
            Object.Destroy(root);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator PromptIncompleti_PermettonoDiCorreggerePrimaDiEseguire()
    {
        yield return new EnterPlayMode();
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        PlayerPrefs.SetInt("game_language_english", 0);
        GameObject root = CreaCanvasTest("TestPromptIncompleti");
        Livello4Manager manager = root.AddComponent<Livello4Manager>();
        manager.testoChat = new GameObject("Chat", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoCodiceGenerato = new GameObject("Codice", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoTerminale = new GameObject("Terminale", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoChat.transform.SetParent(root.transform, false);
        manager.testoCodiceGenerato.transform.SetParent(root.transform, false);
        manager.testoTerminale.transform.SetParent(root.transform, false);
        manager.testoCodiceGenerato.rectTransform.sizeDelta = new Vector2(665f, 217.62f);
        manager.testoCodiceGenerato.rectTransform.anchoredPosition = new Vector2(1.62f, 40.5f);
        manager.testoCodiceGenerato.fontSize = 17f;
        manager.testoCodiceGenerato.alignment = TextAlignmentOptions.TopLeft;
        manager.testoTerminale.rectTransform.sizeDelta = new Vector2(665f, 82f);
        manager.testoTerminale.rectTransform.anchoredPosition = new Vector2(0f, -223.4f);
        yield return null;

        MethodInfo elabora = typeof(Livello4Manager).GetMethod("ElaboraRispostaIA", BindingFlags.Instance | BindingFlags.NonPublic);
        MethodInfo scorciatoie = typeof(Livello4Manager).GetMethod("GestisciScorciatoie", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo pronto = typeof(Livello4Manager).GetField("trasferimentoDisponibile", BindingFlags.Instance | BindingFlags.NonPublic);
        float tempoOriginale = Time.timeScale;
        try
        {
            Time.timeScale = 10f;
            string[] prompt = { "dividi 10", "dividi 10 e 2", "crea un ciclo" };
            string[] iniziali = { "return a / b", "return a / b", "while True:" };
            string[] errate = { "return a / b", "return a / b", "for i in range(101):" };
            string[] corrette = { "return a / b if b != 0 else \"Errore: divisione per zero\"",
                "return a / b if b != 0 else \"Errore: divisione per zero\"", "for i in range(7):" };
            for (int i = 0; i < prompt.Length; i++)
            {
                manager.taskCorrente = i < 2 ? Livello4Manager.StatoTask.Media : Livello4Manager.StatoTask.Difficile;
                pronto.SetValue(manager, false);
                manager.StartCoroutine((IEnumerator)elabora.Invoke(manager, new object[] { prompt[i] }));
                float scadenza = Time.realtimeSinceStartup + 20f;
                while (!(bool)pronto.GetValue(manager) && Time.realtimeSinceStartup < scadenza)
                    yield return null;
                Assert.That(pronto.GetValue(manager), Is.True);
                scorciatoie.Invoke(manager, new object[] { true, false });
                scorciatoie.Invoke(manager, new object[] { false, true });
                Transform correzione = null;
                while (correzione == null && Time.realtimeSinceStartup < scadenza)
                {
                    correzione = root.transform.Find("CorrezioneGuidata");
                    yield return null;
                }
                Assert.That(correzione, Is.Not.Null);
                Assert.That(manager.testoCodiceGenerato.text, Does.Contain(iniziali[i]));
                TMP_InputField modifica = manager.testoCodiceGenerato.transform.Find("ModificaCodice").GetComponent<TMP_InputField>();
                string codiceErrato = modifica.text;
                modifica.text = codiceErrato.Replace(iniziali[i], errate[i]);
                correzione.Find("Verifica").GetComponent<Button>().onClick.Invoke();
                Assert.That(correzione.Find("Feedback").GetComponent<TextMeshProUGUI>().text, Does.Contain("non supera"));
                modifica.text = codiceErrato.Replace(iniziali[i], corrette[i]);
                correzione.Find("Verifica").GetComponent<Button>().onClick.Invoke();
                while (!manager.testoTerminale.text.Contains("ESECUZIONE COMPLETATA CON SUCCESSO") &&
                       Time.realtimeSinceStartup < scadenza)
                    yield return null;
                Assert.That(manager.testoTerminale.text, Does.Contain("ESECUZIONE COMPLETATA CON SUCCESSO"));
                Assert.That(manager.testoCodiceGenerato.text, Does.Contain(corrette[i]));
                manager.StopAllCoroutines();
            }
        }
        finally
        {
            Time.timeScale = tempoOriginale;
            if (linguaEsistente) PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            else PlayerPrefs.DeleteKey("game_language_english");
            Object.Destroy(root);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator PrimaVerifica_PremiaSoloLaCorrezioneSenzaTentativiErrati()
    {
        yield return new EnterPlayMode();
        GameObject root = CreaCanvasTest("TestPrimaVerifica");
        Livello4Manager manager = root.AddComponent<Livello4Manager>();
        manager.testoChat = new GameObject("Chat", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoCodiceGenerato = new GameObject("Codice", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoTerminale = new GameObject("Terminale", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoChat.transform.SetParent(root.transform, false);
        manager.testoCodiceGenerato.transform.SetParent(root.transform, false);
        manager.testoTerminale.transform.SetParent(root.transform, false);
        manager.testoCodiceGenerato.rectTransform.sizeDelta = new Vector2(665f, 217f);
        yield return null;

        const string codice = "def somma(a, b):\n    return a - b\n\n\ndef main():\n    a = 5\n    b = 3\n    risultato = somma(a, b)\n    print(\"Risultato:\", a, \"+\", b, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";
        MethodInfo correzione = typeof(Livello4Manager).GetMethod("CorrezioneGuidata", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo copiato = typeof(Livello4Manager).GetField("codiceCopiato", BindingFlags.Instance | BindingFlags.NonPublic);
        float tempoOriginale = Time.timeScale;
        try
        {
            Time.timeScale = 10f;
            for (int tentativo = 0; tentativo < 2; tentativo++)
            {
                GameAnalytics.ResetStatistiche();
                manager.StartCoroutine((IEnumerator)correzione.Invoke(manager, new object[] { codice, "return a - b", "return a + b" }));
                Transform pannello = root.transform.Find("CorrezioneGuidata");
                TMP_InputField editor = manager.testoCodiceGenerato.transform.Find("ModificaCodice").GetComponent<TMP_InputField>();
                Button verifica = pannello.Find("Verifica").GetComponent<Button>();
                Assert.That(editor.text, Is.EqualTo(codice));
                Assert.That(editor.image.color.a, Is.Zero, "Il campo non deve coprire lo sfondo del codice.");
                Assert.That(editor.textViewport.Find("Caret"), Is.Not.Null, "Il cursore deve essere creato per il campo codice.");
                Assert.That(editor.caretColor, Is.EqualTo(editor.textComponent.color));
                Assert.That(editor.caretWidth, Is.GreaterThanOrEqualTo(2));
                yield return null;
                Canvas.ForceUpdateCanvases();
                editor.textComponent.ForceMeshUpdate(true, true);
                Assert.That(editor.textComponent.textInfo.characterCount, Is.GreaterThan(0));
                Vector2 punto = RectTransformUtility.WorldToScreenPoint(null, editor.transform.TransformPoint(new Vector3(0f, 80f, 0f)));
                PointerEventData clic = new PointerEventData(EventSystem.current) { position = punto };
                List<RaycastResult> risultati = new List<RaycastResult>();
                EventSystem.current.RaycastAll(clic, risultati);
                Assert.That(risultati.Exists(r => r.gameObject == editor.gameObject), Is.True,
                    $"Il campo codice deve ricevere i clic. Profondità: {editor.image.depth}, risultati: {string.Join(", ", risultati.ConvertAll(r => r.gameObject.name))}");
                editor.caretBlinkRate = 0f;
                ExecuteEvents.Execute(editor.gameObject, clic, ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(editor.gameObject, clic, ExecuteEvents.pointerClickHandler);
                yield return null;
                Assert.That(editor.isFocused, Is.True, "Il giocatore deve poter modificare il codice.");
                Assert.That(editor.selectionAnchorPosition, Is.EqualTo(editor.selectionFocusPosition), "Il primo clic non deve selezionare tutto il codice.");
                Canvas.ForceUpdateCanvases();
                Mesh cursore = (Mesh)typeof(TMP_InputField).GetField("m_Mesh", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(editor);
                Assert.That(cursore, Is.Not.Null);
                Assert.That(cursore.vertexCount, Is.EqualTo(4), "Il cursore deve essere disegnato.");
                Assert.That(cursore.colors32[0], Is.EqualTo((Color32)editor.textComponent.color));
                Assert.That(GameAnalytics.erroriTotali, Is.Zero, "L'incolla non deve avviare verifiche.");
                Assert.That(GameAnalytics.OttieniReportAchievement(), Does.Not.Contain("[X] Occhio critico"));
                if (tentativo == 1)
                {
                    verifica.onClick.Invoke();
                    Assert.That(GameAnalytics.erroriTotali, Is.EqualTo(1));
                    Assert.That(verifica.interactable, Is.True);
                }

                editor.text = codice.Replace("return a - b", "return a + b");
                Assert.That(GameAnalytics.OttieniReportAchievement(), Does.Not.Contain("[X] Occhio critico"));
                verifica.onClick.Invoke();
                Assert.That(copiato.GetValue(manager), Is.EqualTo(editor.text));
                Assert.That(GameAnalytics.OttieniReportAchievement(), tentativo == 0
                    ? Does.Contain("[X] Occhio critico")
                    : Does.Not.Contain("[X] Occhio critico"));
                float scadenza = Time.realtimeSinceStartup + 5f;
                while (root.transform.Find("CorrezioneGuidata") != null && Time.realtimeSinceStartup < scadenza)
                    yield return null;
                Assert.That(root.transform.Find("CorrezioneGuidata"), Is.Null);
            }
        }
        finally
        {
            Time.timeScale = tempoOriginale;
            GameAnalytics.ResetStatistiche();
            Object.Destroy(root);
        }
        yield return new ExitPlayMode();
    }

    static GameObject CreaCanvasTest(string nome)
    {
        GameObject root = new GameObject(nome, typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        if (EventSystem.current == null)
            new GameObject("EventSystem", typeof(EventSystem)).transform.SetParent(root.transform);
        return root;
    }

    static void VerificaSuggerimento(Transform correzione)
    {
        TextMeshProUGUI feedback = correzione.Find("Feedback").GetComponent<TextMeshProUGUI>();
        Assert.That(feedback.text, Does.Contain("Suggerimento:"));
        Canvas.ForceUpdateCanvases();
        feedback.ForceMeshUpdate(true, true);
        Assert.That(feedback.isTextOverflowing, Is.False, "Il suggerimento deve essere interamente visibile.");
    }

}
