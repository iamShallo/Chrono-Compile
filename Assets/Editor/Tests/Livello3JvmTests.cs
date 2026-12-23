using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class Livello3JvmTests
{
    const BindingFlags Privato = BindingFlags.Instance | BindingFlags.NonPublic;

    [TestCase(Livello3Manager.StatoTask.Facile, "blocchiFacile", new[] {
        Livello3Manager.TipoBlocco.InputA, Livello3Manager.TipoBlocco.InputB,
        Livello3Manager.TipoBlocco.Add, Livello3Manager.TipoBlocco.Output })]
    [TestCase(Livello3Manager.StatoTask.Media, "blocchiMedia", new[] {
        Livello3Manager.TipoBlocco.Add, Livello3Manager.TipoBlocco.BivioY,
        Livello3Manager.TipoBlocco.Output })]
    [TestCase(Livello3Manager.StatoTask.Difficile, "blocchiDifficile", new[] {
        Livello3Manager.TipoBlocco.LoopAnello, Livello3Manager.TipoBlocco.Increment })]
    public void AnteprimaJavaDichiaraSoloLeVariabiliNecessarie(
        Livello3Manager.StatoTask fase, string nomeBlocchi, Livello3Manager.TipoBlocco[] blocchi)
    {
        GameObject oggetto = new GameObject("TestLivello3");
        try
        {
            Livello3Manager manager = oggetto.AddComponent<Livello3Manager>();
            manager.testoCodiceAnteprima = CreaTesto(oggetto.transform);
            manager.taskCorrente = fase;
            typeof(Livello3Manager).GetField(nomeBlocchi, Privato).SetValue(manager, blocchi);
            typeof(Livello3Manager).GetMethod("AggiornaAnteprimaCodice", Privato).Invoke(manager, null);
            string codice = Regex.Replace(manager.testoCodiceAnteprima.text, "</?color(?:=[^>]*)?>", "");

            Assert.That(codice, Does.Contain("public class Calcoli"));
            if (fase != Livello3Manager.StatoTask.Difficile)
            {
                Assert.That(Regex.Matches(codice, @"\ba\s*=\s*12;").Count, Is.EqualTo(1));
                Assert.That(Regex.Matches(codice, @"\bb\s*=\s*5;").Count, Is.EqualTo(1));
                Assert.That(codice, Does.Contain("int result = a + b;"));
                Assert.That(codice, Does.Not.Contain("result = 0"));
            }
            else
            {
                Assert.That(codice, Does.Contain("while (i < 3)"));
                Assert.That(codice, Does.Not.Contain("int a"));
            }
        }
        finally
        {
            Object.DestroyImmediate(oggetto);
        }
    }

    [UnityTest]
    public IEnumerator IntroduzioneCollocaJavaNegliAnniNovanta()
    {
        yield return new EnterPlayMode();
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        GameObject pannello = new GameObject("Transizione", typeof(RectTransform), typeof(Image));
        pannello.transform.SetParent(canvas.transform, false);
        GameObject oggetto = new GameObject("TestLivello3");
        Livello3Manager manager = oggetto.AddComponent<Livello3Manager>();
        manager.enabled = false;
        manager.pannelloTransizione = pannello.GetComponent<Image>();
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        try
        {
            PlayerPrefs.SetInt("game_language_english", 0);
            IEnumerator intro = (IEnumerator)typeof(Livello3Manager).GetMethod("EffettoFadeIn", Privato).Invoke(manager, null);
            manager.StartCoroutine(intro);
            yield return null;
            Transform testo = pannello.transform.Find("TestoPeriodoIngresso");
            Assert.That(testo, Is.Not.Null);
            string contenuto = testo.GetComponent<TextMeshProUGUI>().text;
            Assert.That(contenuto, Does.Contain("Anni ’90"));
            Assert.That(contenuto, Does.Contain("1995"));
            Assert.That(contenuto, Does.Contain("Green Project di Sun"));
            Assert.That(contenuto, Does.Contain("James Gosling"));
            Assert.That(contenuto, Does.Contain("Oak"));
            Assert.That(contenuto, Does.Contain("hardware e sistema operativo"));
            Assert.That(contenuto, Does.Contain("Java Virtual Machine (JVM) compatibile"));
            Assert.That(contenuto, Does.Not.Contain("anni '80 in foto"));
            Assert.That(contenuto, Does.Not.Contain("demo è simulata"));
            PlayerPrefs.SetInt("game_language_english", 1);
            string traduzione = GameLocalization.TraduciSeNecessario(contenuto);
            Assert.That(traduzione, Does.Contain("1990s"));
            Assert.That(traduzione, Does.Contain("James Gosling"));
            Assert.That(traduzione, Does.Contain("Green Project"));
            Assert.That(traduzione, Does.Contain("hardware and operating system"));
            Assert.That(traduzione, Does.Contain("compatible Java Virtual Machine (JVM)"));
        }
        finally
        {
            if (linguaEsistente) PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            else PlayerPrefs.DeleteKey("game_language_english");
            Object.Destroy(oggetto);
            Object.Destroy(canvas);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator FontDislessico_EnfatizzaLoSchermoEAdattaIlPannelloObiettivi()
    {
        yield return new EnterPlayMode();
        bool fontEsistente = PlayerPrefs.HasKey("font_dislessia");
        int fontOriginale = PlayerPrefs.GetInt("font_dislessia", 0);
        GameObject canvas = new GameObject("CanvasFontTest", typeof(RectTransform), typeof(Canvas));
        GameObject oggetto = new GameObject("TestFontLivello3");
        oggetto.transform.SetParent(canvas.transform);
        Livello3Manager manager = oggetto.AddComponent<Livello3Manager>();
        manager.enabled = false;
        manager.logConsole = CreaTesto(canvas.transform);
        manager.testoCodiceAnteprima = CreaTesto(canvas.transform);
        manager.testoObiettivo = CreaTesto(canvas.transform);
        manager.logConsole.fontSize = 28f;
        manager.testoCodiceAnteprima.fontSize = 19f;
        manager.testoObiettivo.fontSize = 28f;
        manager.testoObiettivo.rectTransform.sizeDelta = new Vector2(281f, 180f);

        try
        {
            PlayerPrefs.SetInt("font_dislessia", 1);
            MenuManager.ApplicaFontAccessibilita();
            typeof(Livello3Manager).GetMethod("ConfiguraFontDislessico", Privato).Invoke(manager, null);
            typeof(Livello3Manager).GetMethod("ConfiguraTestoObiettivo", Privato).Invoke(manager, null);

            Assert.That(manager.logConsole.fontStyle, Is.EqualTo(FontStyles.Bold));
            Assert.That(manager.testoCodiceAnteprima.fontStyle, Is.EqualTo(FontStyles.Bold));
            Assert.That(manager.testoObiettivo.enableAutoSizing, Is.True);
            Assert.That(manager.testoObiettivo.fontSizeMin, Is.LessThan(manager.testoObiettivo.fontSizeMax));

            manager.testoObiettivo.text =
                "1 BUILD → Calcoli.class\n3 JVM, lo stesso file.\n\nStesso risultato su sistemi diversi, senza ricompilare.";
            Canvas.ForceUpdateCanvases();
            manager.testoObiettivo.ForceMeshUpdate(true, true);
            Assert.That(manager.testoObiettivo.isTextOverflowing, Is.False, "Il testo dell'obiettivo non deve uscire dal riquadro.");
        }
        finally
        {
            if (fontEsistente) PlayerPrefs.SetInt("font_dislessia", fontOriginale);
            else PlayerPrefs.DeleteKey("font_dislessia");
            MenuManager.ApplicaFontAccessibilita();
            Object.Destroy(oggetto);
            Object.Destroy(canvas);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator BuildUnicaEMedesimoOutputSuTreJVM()
    {
        yield return new EnterPlayMode();
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        GameObject oggetto = new GameObject("TestLivello3");
        Livello3Manager manager = oggetto.AddComponent<Livello3Manager>();
        manager.enabled = false;
        manager.testoCodiceAnteprima = CreaTesto(canvas.transform);
        manager.logConsole = CreaTesto(canvas.transform);
        manager.testoObiettivo = CreaTesto(canvas.transform);
        manager.testoObiettivo.rectTransform.sizeDelta = new Vector2(281.817f, 310.6645f);
        manager.testoObiettivo.fontSize = 28f;
        manager.finestraWindows = CreaFinestra(canvas.transform, "Windows");
        manager.finestraMac = CreaFinestra(canvas.transform, "Mac OS 9");
        manager.finestraLinux = CreaFinestra(canvas.transform, "Linux");
        GameObject[] finestre = { manager.finestraWindows, manager.finestraMac, manager.finestraLinux };
        Vector2[] posizioni = { new Vector2(30f, 130f), new Vector2(-190f, -70f), new Vector2(180f, 20f) };
        for (int i = 0; i < finestre.Length; i++)
            ((RectTransform)finestre[i].transform).anchoredPosition = posizioni[i];
        float scalaOriginale = Time.timeScale;
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        try
        {
            PlayerPrefs.SetInt("game_language_english", 0);
            Time.timeScale = 6f;
            string[] risultatiAttesi = { "Risultato: 17", "POSITIVO\nRisultato: 17", "Totale: 5\nTotale: 10\nTotale: 15" };
            for (int fase = 0; fase < 3; fase++)
            {
                manager.taskCorrente = (Livello3Manager.StatoTask)fase;
                string risultato = (string)typeof(Livello3Manager).GetMethod("EseguiProgrammaDidattico", Privato)
                    .Invoke(manager, null);
                Assert.That(risultato, Is.EqualTo(risultatiAttesi[fase]));
                IEnumerator routine = (IEnumerator)typeof(Livello3Manager)
                    .GetMethod("RoutineTestMultiPiattaforma", Privato).Invoke(manager, new object[] { risultato });
                float inizio = Time.time;
                Coroutine animazione = manager.StartCoroutine(routine);
                Assert.That(manager.logConsole.text, Does.Contain("BUILD SIMULATA: javac Calcoli.java"));
                float scadenza = Time.realtimeSinceStartup + 15f;
                var copieViste = new HashSet<int>();
                while (!manager.logConsole.text.Contains("UNA BUILD, TRE JVM") && Time.realtimeSinceStartup < scadenza)
                {
                    Transform copia = canvas.transform.Find("BytecodeInViaggio");
                    if (copia != null)
                    {
                        copieViste.Add(copia.gameObject.GetInstanceID());
                        Assert.That(copia.Find("Etichetta").GetComponent<TextMeshProUGUI>().text, Is.EqualTo("Calcoli.class"));
                    }
                    yield return null;
                }

                Assert.That(copieViste.Count, Is.EqualTo(3));
                Assert.That(Time.time - inizio, Is.GreaterThanOrEqualTo(8.9f), "La sequenza JVM termina troppo presto.");
                Assert.That(manager.logConsole.text, Does.Contain("senza ricompilare"));
                Assert.That(manager.testoCodiceAnteprima.text, Does.Contain("Calcoli.java → javac → Calcoli.class"));
                Assert.That(manager.testoObiettivo.text, Does.Contain("3 JVM, lo stesso file"));
                manager.testoObiettivo.ForceMeshUpdate();
                Assert.That(manager.testoObiettivo.isTextOverflowing, Is.False, "Confronto sulla clipboard tagliato");
                PlayerPrefs.SetInt("game_language_english", 1);
                string obiettivoTradotto = GameLocalization.TraduciSeNecessario(manager.testoObiettivo.text);
                Assert.That(obiettivoTradotto, Does.Contain("without recompiling"));
                manager.testoObiettivo.text = obiettivoTradotto;
                manager.testoObiettivo.ForceMeshUpdate();
                Assert.That(manager.testoObiettivo.isTextOverflowing, Is.False, "Confronto inglese tagliato");
                PlayerPrefs.SetInt("game_language_english", 0);
                for (int i = 0; i < finestre.Length; i++)
                {
                    GameObject finestra = finestre[i];
                    Assert.That(finestra.activeSelf, Is.True);
                    Assert.That(((RectTransform)finestra.transform).anchoredPosition, Is.EqualTo(posizioni[i]));
                    TextMeshProUGUI stato = finestra.transform.Find("OverlayCaricamento/StatoCaricamento")
                        .GetComponent<TextMeshProUGUI>();
                    Assert.That(stato.text, Does.Contain("Calcoli.class"));
                    Assert.That(stato.text, Does.Contain("JVM " + finestra.name));
                    Assert.That(stato.text, Does.Contain("OUTPUT (simulato):"));
                    Assert.That(stato.text, Does.Contain(risultato));
                    Canvas.ForceUpdateCanvases();
                    stato.ForceMeshUpdate();
                    Assert.That(stato.isTextOverflowing, Is.False, "Output tagliato: " + finestra.name);
                    PlayerPrefs.SetInt("game_language_english", 1);
                    string traduzione = GameLocalization.TraduciSeNecessario(stato.text);
                    Assert.That(traduzione, Does.Contain("OUTPUT (simulated):"));
                    Assert.That(traduzione, Does.Contain(fase == 2 ? "Total: 15" : "Result: 17"));
                    PlayerPrefs.SetInt("game_language_english", 0);
                }
                if (fase == 0)
                {
                    yield return new WaitForSeconds(9f);
                    Assert.That(manager.taskCorrente, Is.EqualTo(Livello3Manager.StatoTask.Facile));
                    Assert.That(manager.finestraWindows.activeSelf, Is.True);
                }
                manager.StopCoroutine(animazione);
            }
        }
        finally
        {
            Time.timeScale = scalaOriginale;
            if (linguaEsistente) PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            else PlayerPrefs.DeleteKey("game_language_english");
            Object.Destroy(oggetto);
            Object.Destroy(canvas);
        }
        yield return new ExitPlayMode();
    }

    static TextMeshProUGUI CreaTesto(Transform genitore)
    {
        GameObject oggetto = new GameObject("Testo", typeof(RectTransform), typeof(TextMeshProUGUI));
        oggetto.transform.SetParent(genitore, false);
        return oggetto.GetComponent<TextMeshProUGUI>();
    }

    static GameObject CreaFinestra(Transform genitore, string nome)
    {
        GameObject finestra = new GameObject(nome, typeof(RectTransform), typeof(Image));
        finestra.transform.SetParent(genitore, false);
        finestra.GetComponent<RectTransform>().sizeDelta = new Vector2(265f, 250f);
        finestra.SetActive(false);
        return finestra;
    }
}
