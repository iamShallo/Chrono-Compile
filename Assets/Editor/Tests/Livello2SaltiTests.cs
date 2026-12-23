using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class Livello2SaltiTests
{
    [Test]
    public void TransizioniSerializzate_CorrispondonoAlCodiceESonoTradotte()
    {
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        System.Type[] tipi = { typeof(Livello1Manager), typeof(Livello2Manager), typeof(Livello3Manager), typeof(Livello4Manager) };
        string[] attesi = { "time-sharing", "hardware architecture", "compatible JVM", "taking responsibility" };
        try
        {
            PlayerPrefs.SetInt("game_language_english", 1);
            for (int i = 0; i < tipi.Length; i++)
            {
                string percorso = $"Assets/Scenes/LV{i + 1}/LV{i + 1}.unity";
                Scene scena = SceneManager.GetSceneByPath(percorso);
                bool giaAperta = scena.IsValid() && scena.isLoaded;
                if (!giaAperta)
                    scena = EditorSceneManager.OpenScene(percorso, OpenSceneMode.Additive);
                GameObject modello = new GameObject("TestTransizione");
                try
                {
                    Component manager = null;
                    foreach (GameObject radice in scena.GetRootGameObjects())
                    {
                        manager = radice.GetComponentInChildren(tipi[i], true);
                        if (manager != null) break;
                    }
                    Assert.That(manager, Is.Not.Null, percorso);
                    FieldInfo campo = tipi[i].GetField("fraseDebriefing");
                    string testoScena = (string)campo.GetValue(manager);
                    string testoCodice = (string)campo.GetValue(modello.AddComponent(tipi[i]));
                    Assert.That(testoScena, Is.EqualTo(testoCodice), percorso);
                    Assert.That(GameLocalization.TraduciSeNecessario(testoScena), Does.Contain(attesi[i]), percorso);
                }
                finally
                {
                    Object.DestroyImmediate(modello);
                    if (!giaAperta)
                        EditorSceneManager.CloseScene(scena, true);
                }
            }
        }
        finally
        {
            if (linguaEsistente) PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            else PlayerPrefs.DeleteKey("game_language_english");
        }
    }

    [UnityTest]
    public IEnumerator Introduzioni_SonoTradotteEVisibili()
    {
        yield return new EnterPlayMode();
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        bool fontEsistente = PlayerPrefs.HasKey("font_dislessia");
        int fontOriginale = PlayerPrefs.GetInt("font_dislessia", 0);
        GameObject canvas = new GameObject("CanvasIntroduzioni", typeof(RectTransform), typeof(Canvas));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(1920f, 1080f);
        System.Type[] tipi = { typeof(Livello1Manager), typeof(Livello2Manager), typeof(Livello3Manager), typeof(Livello4Manager) };
        string[] attesiItaliano = { "Anni ’40", "Anni ’60", "Anni ’90", "Presente —" };
        string[] attesiInglese = { "1940s —", "1960s —", "1990s —", "Present —" };
        string[] introduzioniItaliane = new string[tipi.Length];
        Vector2[] dimensioniCanvas = { new Vector2(1920f, 1080f), new Vector2(1663f, 1247f), new Vector2(2217f, 935f) };
        try
        {
            for (int font = 0; font < 2; font++)
            {
                PlayerPrefs.SetInt("font_dislessia", font);
                for (int lingua = 0; lingua < 2; lingua++)
                {
                    PlayerPrefs.SetInt("game_language_english", lingua);
                    for (int i = 0; i < tipi.Length; i++)
                    {
                        GameObject pannello = new GameObject("Pannello", typeof(RectTransform), typeof(Image));
                        pannello.transform.SetParent(canvas.transform, false);
                        RectTransform area = pannello.GetComponent<RectTransform>();
                        area.anchorMin = Vector2.zero;
                        area.anchorMax = Vector2.one;
                        area.offsetMin = area.offsetMax = Vector2.zero;
                        GameObject oggetto = new GameObject("ManagerIntroduzione");
                        MonoBehaviour manager = (MonoBehaviour)oggetto.AddComponent(tipi[i]);
                        manager.enabled = false;
                        tipi[i].GetField("pannelloTransizione").SetValue(manager, pannello.GetComponent<Image>());
                        IEnumerator introduzione = (IEnumerator)tipi[i].GetMethod("EffettoFadeIn", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(manager, null);
                        manager.StartCoroutine(introduzione);
                        yield return null;
                        TextMeshProUGUI testo = pannello.transform.Find("TestoPeriodoIngresso").GetComponent<TextMeshProUGUI>();
                        Assert.That(testo.text, Does.Contain(lingua == 0 ? attesiItaliano[i] : attesiInglese[i]));
                        if (lingua == 0)
                            introduzioniItaliane[i] = testo.text.Substring(testo.text.IndexOf("</b>\n", System.StringComparison.Ordinal) + 5);
                        else
                            Assert.That(testo.text, Does.Contain(GameLocalization.TraduciSeNecessario(introduzioniItaliane[i])));
                        testo.maxVisibleCharacters = int.MaxValue;
                        foreach (Vector2 dimensione in dimensioniCanvas)
                        {
                            canvas.GetComponent<RectTransform>().sizeDelta = dimensione;
                            Canvas.ForceUpdateCanvases();
                            testo.ForceMeshUpdate(true, true);
                            Assert.That(testo.isTextOverflowing, Is.False, $"Introduzione tagliata: livello {i + 1}, lingua {lingua}, font {font}, area {dimensione}");
                        }

                        TextMeshProUGUI debriefing = new GameObject("Debriefing", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
                        debriefing.transform.SetParent(pannello.transform, false);
                        debriefing.rectTransform.sizeDelta = new Vector2(1009f, 283f);
                        debriefing.fontSize = 40f;
                        if (font == 1) MenuManager.ConfiguraTestoDinamico(debriefing);
                        string contenuto = (string)tipi[i].GetField("fraseDebriefing").GetValue(manager);
                        string contenutoPassato = i >= 2 ? GameLocalization.TraduciSeNecessario(contenuto) : contenuto;
                        IEnumerator scrittura = Livello2Manager.AnimazioneIngressoLivello.ScriviTestoDebriefing(debriefing, contenutoPassato);
                        scrittura.MoveNext();
                        Assert.That(debriefing.text, Is.EqualTo(GameLocalization.TraduciSeNecessario(contenuto)));
                        debriefing.maxVisibleCharacters = int.MaxValue;
                        Canvas.ForceUpdateCanvases();
                        debriefing.ForceMeshUpdate(true, true);
                        Assert.That(debriefing.isTextOverflowing, Is.False, $"Transizione tagliata: livello {i + 1}, lingua {lingua}, font {font}");
                        manager.StopAllCoroutines();
                        Object.Destroy(oggetto);
                        Object.Destroy(pannello);
                        yield return null;
                    }
                }
            }
        }
        finally
        {
            if (linguaEsistente) PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            else PlayerPrefs.DeleteKey("game_language_english");
            if (fontEsistente) PlayerPrefs.SetInt("font_dislessia", fontOriginale);
            else PlayerPrefs.DeleteKey("font_dislessia");
            Object.Destroy(canvas);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator HelpDescriveLeMeccanicheInEntrambeLeLingue()
    {
        yield return new EnterPlayMode();
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        GameObject canvas = new GameObject("CanvasHelpTest", typeof(RectTransform), typeof(Canvas));
        GameObject contenitore = new GameObject("Area", typeof(RectTransform));
        contenitore.transform.SetParent(canvas.transform, false);
        contenitore.GetComponent<RectTransform>().sizeDelta = new Vector2(1280f, 720f);
        GameObject pannello = new GameObject("Help", typeof(RectTransform), typeof(Image));
        pannello.transform.SetParent(contenitore.transform, false);
        TextMeshProUGUI testo = CreaTesto(pannello.transform);
        GameObject oggetto = new GameObject("ManagerHelp");
        Livello1Manager livello1 = oggetto.AddComponent<Livello1Manager>();
        Livello2Manager livello2 = oggetto.AddComponent<Livello2Manager>();
        livello1.enabled = false;
        livello2.enabled = false;
        livello1.pannelloHelp = livello2.pannelloHelp = pannello;
        livello1.testoHelp = livello2.testoHelp = testo;
        string[] attesiItaliano = { "espulsa automaticamente", "Non usare OUTPUT", "25000, 50000 e 75000",
            "Clicca GOTO 60", "Il gioco lo riscrive", "Il gioco sostituisce poi" };
        string[] attesiInglese = { "ejected automatically", "Do not use OUTPUT", "25000, 50000 and 75000",
            "Click GOTO 60", "The game then rewrites", "The game then replaces" };
        try
        {
            for (int i = 0; i < attesiItaliano.Length; i++)
            {
                if (i < 3)
                {
                    livello1.taskCorrente = (Livello1Manager.StatoTask)i;
                    livello1.ApriHelp();
                }
                else
                {
                    livello2.taskCorrente = (Livello2Manager.StatoTask)(i - 3);
                    livello2.ApriHelp();
                }

                Assert.That(testo.text, Does.Contain(attesiItaliano[i]));
                PlayerPrefs.SetInt("game_language_english", 1);
                string traduzione = GameLocalization.TraduciSeNecessario(testo.text);
                Assert.That(traduzione, Does.Contain(attesiInglese[i]));
                PlayerPrefs.SetInt("game_language_english", 0);

                foreach (string contenuto in new[] { testo.text, traduzione })
                {
                    testo.text = contenuto;
                    Canvas.ForceUpdateCanvases();
                    testo.ForceMeshUpdate();
                    Assert.That(testo.isTextOverflowing, Is.False, "Testo Help tagliato: fase " + i);
                }
            }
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

    [Test]
    public void IntroduzioneSpaghettiCodeDisponibileInInglese()
    {
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        GameObject oggetto = new GameObject("TestLivello2");
        try
        {
            Livello2Manager manager = oggetto.AddComponent<Livello2Manager>();
            manager.testoObiettivo = CreaTesto(oggetto.transform);
            manager.terminaleLog = CreaTesto(oggetto.transform);
            manager.taskCorrente = Livello2Manager.StatoTask.Media;
            typeof(Livello2Manager).GetMethod("ImpostaFaseCorrente", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(manager, null);
            PlayerPrefs.SetInt("game_language_english", 1);
            Assert.That(GameLocalization.TraduciSeNecessario(manager.testoObiettivo.text), Does.Contain("Jumps tangle the path"));
            Assert.That(GameLocalization.TraduciSeNecessario(manager.terminaleLog.text), Does.Contain("tangle the flow like spaghetti"));
            manager.taskCorrente = Livello2Manager.StatoTask.Facile;
            typeof(Livello2Manager).GetMethod("ImpostaFaseCorrente", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(manager, null);
            Assert.That(GameLocalization.TraduciSeNecessario(manager.testoObiettivo.text), Does.Contain("the program would reach it anyway"));
        }
        finally
        {
            if (linguaEsistente) PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            else PlayerPrefs.DeleteKey("game_language_english");
            Object.DestroyImmediate(oggetto);
        }
    }

    [TestCase(Livello2Manager.StatoTask.Media, "CodiceMediaFisso", "CodiceMediaSalti",
        new[] { 10, 20, 60, 30, 40, 90 })]
    [TestCase(Livello2Manager.StatoTask.Difficile, "CodiceDifficileFisso", "CodiceDifficileSalti",
        new[] { 10, 20, 30, 40, 50, 20, 30, 40, 50, 20, 30, 40, 50, 20, 60 })]
    public void PercorsoEvidenziaLeRigheNellOrdineEseguito(
        Livello2Manager.StatoTask fase, string nomeFisso, string nomeSalti, int[] percorso)
    {
        GameObject oggetto = new GameObject("TestLivello2");
        try
        {
            Livello2Manager manager = oggetto.AddComponent<Livello2Manager>();
            manager.testoCodiceFisso = CreaTesto(oggetto.transform);
            manager.terminaleLog = CreaTesto(oggetto.transform);
            TextMeshProUGUI salti = CreaTesto(oggetto.transform);
            manager.taskCorrente = fase;
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
            string fisso = (string)typeof(Livello2Manager).GetField(nomeFisso, flags).GetRawConstantValue();
            string codiceSalti = (string)typeof(Livello2Manager).GetField(nomeSalti, flags).GetRawConstantValue();
            IEnumerator animazione = (IEnumerator)typeof(Livello2Manager)
                .GetMethod("MostraPercorsoSalti", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(manager, new object[] { salti, fisso, codiceSalti, percorso });

            for (int i = 0; i < percorso.Length; i++)
            {
                Assert.That(animazione.MoveNext(), Is.True);
                string codice = manager.testoCodiceFisso.text + "\n" + salti.text;
                Assert.That(codice, Does.Contain("▶ " + percorso[i] + " "));
                Assert.That(codice.Split('▶').Length, Is.EqualTo(2));
                if (i > 0)
                    Assert.That(manager.terminaleLog.text, Does.Contain(percorso[i - 1] + " → " + percorso[i]));
            }
            Assert.That(animazione.MoveNext(), Is.False);
        }
        finally
        {
            Object.DestroyImmediate(oggetto);
        }
    }

    [UnityTest]
    public IEnumerator FaseUnoSpiegaIlSaltoERichiamaLaClipboard()
    {
        yield return new EnterPlayMode();
        GameObject oggetto = new GameObject("TestLivello2");
        Livello2Manager manager = oggetto.AddComponent<Livello2Manager>();
        manager.enabled = false;
        manager.contenitoreObiettivo = new GameObject("Clipboard", typeof(RectTransform));
        manager.contenitoreObiettivo.transform.SetParent(oggetto.transform);
        Vector3 scalaIniziale = new Vector3(0.8f, 0.9f, 1f);
        manager.contenitoreObiettivo.transform.localScale = scalaIniziale;
        manager.testoObiettivo = CreaTesto(manager.contenitoreObiettivo.transform);
        manager.testoRigaFacile = CreaTesto(oggetto.transform);
        manager.terminaleLog = CreaTesto(oggetto.transform);
        manager.taskCorrente = Livello2Manager.StatoTask.Facile;
        float scalaTempoOriginale = Time.timeScale;
        try
        {
            typeof(Livello2Manager).GetMethod("ImpostaFaseCorrente", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(manager, null);
            Assert.That(manager.testoObiettivo.text, Does.Contain("riga subito successiva"));
            Time.timeScale = 4f;
            manager.CliccatoRigaFacile();
            float scadenza = Time.realtimeSinceStartup + 10f;
            while (!manager.testoObiettivo.text.Contains("PRIMA E DOPO") && Time.realtimeSinceStartup < scadenza)
                yield return null;

            Assert.That(manager.testoObiettivo.text, Does.Contain("40 → 50 → 60"));
            Assert.That(manager.testoObiettivo.text, Does.Contain("stampano 17"));
            Assert.That(manager.testoRigaFacile.text, Is.EqualTo("60 END"));

            bool ingrandita = false;
            FieldInfo animazione = typeof(Livello2Manager).GetField("animazioneClipboard", BindingFlags.Instance | BindingFlags.NonPublic);
            while (animazione.GetValue(manager) != null && Time.realtimeSinceStartup < scadenza)
            {
                if (manager.contenitoreObiettivo.transform.localScale.x > scalaIniziale.x + 0.001f)
                    ingrandita = true;
                yield return null;
            }
            Assert.That(ingrandita, Is.True);
            Assert.That(animazione.GetValue(manager), Is.Null);
            Assert.That(manager.contenitoreObiettivo.transform.localScale, Is.EqualTo(scalaIniziale));
        }
        finally
        {
            Time.timeScale = scalaTempoOriginale;
            Object.Destroy(oggetto);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator FaseCondizionaleMostraSaltiPoiLaSceltaStrutturata()
    {
        yield return new EnterPlayMode();
        GameObject oggetto = new GameObject("TestLivello2");
        Livello2Manager manager = oggetto.AddComponent<Livello2Manager>();
        manager.enabled = false;
        manager.contenitoreObiettivo = new GameObject("Clipboard", typeof(RectTransform));
        manager.contenitoreObiettivo.transform.SetParent(oggetto.transform, false);
        manager.testoCodiceFisso = CreaTesto(oggetto.transform);
        manager.testoRigaMedia = CreaTesto(oggetto.transform);
        manager.testoObiettivo = CreaTesto(manager.contenitoreObiettivo.transform);
        manager.testoObiettivo.text = "";
        manager.terminaleLog = CreaTesto(oggetto.transform);
        manager.taskCorrente = Livello2Manager.StatoTask.Media;
        float scalaOriginale = Time.timeScale;
        try
        {
            Time.timeScale = 5f;
            manager.CliccatoRigaMedia();
            var passaggi = new HashSet<string>();
            float scadenza = Time.realtimeSinceStartup + 15f;
            while (!manager.testoObiettivo.text.Contains("PRIMA E DOPO") &&
                   Time.realtimeSinceStartup < scadenza)
            {
                if (manager.terminaleLog.text.Contains("20 → 60")) passaggi.Add("20 → 60");
                if (manager.terminaleLog.text.Contains("60 → 30")) passaggi.Add("60 → 30");
                if (manager.terminaleLog.text.Contains("40 → 90")) passaggi.Add("40 → 90");
                yield return null;
            }

            Assert.That(passaggi, Is.EquivalentTo(new[] { "20 → 60", "60 → 30", "40 → 90" }));
            Assert.That(manager.testoCodiceFisso.text, Is.EqualTo("LET RES = 10 - 15"));
            Assert.That(manager.testoRigaMedia.text, Does.Contain("IF RES >= 0 THEN"));
            Assert.That(manager.testoRigaMedia.text, Does.Contain("END IF</color>"));
            Assert.That(manager.testoRigaMedia.text, Does.Not.Contain("GOTO"));
            Assert.That(manager.testoObiettivo.text, Does.Contain("Il risultato non cambia"));
            Assert.That(manager.testoObiettivo.text, Does.Contain("correggere"));
            Assert.That(manager.terminaleLog.text, Does.Contain("LEGGI IL CONFRONTO SULLA CLIPBOARD"));
            Assert.That(typeof(Livello2Manager).GetField("animazioneClipboard", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(manager), Is.Not.Null);
        }
        finally
        {
            Time.timeScale = scalaOriginale;
            Object.Destroy(oggetto);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator ClipboardSiMuoveInOgniFaseETornaAllaPosizioneOriginale()
    {
        yield return new EnterPlayMode();
        GameObject oggetto = new GameObject("TestAnimazioneClipboard");
        Livello2Manager manager = oggetto.AddComponent<Livello2Manager>();
        manager.enabled = false;
        manager.contenitoreObiettivo = new GameObject("Clipboard", typeof(RectTransform));
        manager.contenitoreObiettivo.transform.SetParent(oggetto.transform, false);
        Transform clipboard = manager.contenitoreObiettivo.transform;
        Vector3 posizione = new Vector3(712f, 348f, 0f);
        Vector3 scala = new Vector3(0.8f, 0.9f, 1f);
        clipboard.localPosition = posizione;
        clipboard.localScale = scala;
        manager.testoObiettivo = CreaTesto(clipboard);
        MethodInfo mostra = typeof(Livello2Manager).GetMethod("MostraConfronto", BindingFlags.Instance | BindingFlags.NonPublic);
        MethodInfo ripristina = typeof(Livello2Manager).GetMethod("RipristinaClipboard", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo animazione = typeof(Livello2Manager).GetField("animazioneClipboard", BindingFlags.Instance | BindingFlags.NonPublic);
        float scalaTempoOriginale = Time.timeScale;
        try
        {
            Time.timeScale = 4f;
            foreach (Livello2Manager.StatoTask fase in System.Enum.GetValues(typeof(Livello2Manager.StatoTask)))
            {
                manager.taskCorrente = fase;
                mostra.Invoke(manager, new object[] { "Spiegazione" });
                Assert.That(animazione.GetValue(manager), Is.Not.Null);
                float spostamentoMassimo = 0f;
                float tempoVicino = 0f;
                bool rimbalzo = false;
                bool ingrandita = false;
                float scadenza = Time.realtimeSinceStartup + 5f;
                while (animazione.GetValue(manager) != null && Time.realtimeSinceStartup < scadenza)
                {
                    float spostamento = posizione.x - clipboard.localPosition.x;
                    spostamentoMassimo = Mathf.Max(spostamentoMassimo, spostamento);
                    if (spostamentoMassimo > 150f && spostamento < spostamentoMassimo - 1f && spostamento > 140f)
                        rimbalzo = true;
                    if (spostamento > 140f)
                        tempoVicino += Time.deltaTime;
                    if (clipboard.localScale.x > scala.x * 1.04f)
                        ingrandita = true;
                    yield return null;
                }
                Assert.That(animazione.GetValue(manager), Is.Null, fase.ToString());
                Assert.That(spostamentoMassimo, Is.GreaterThan(150f), fase.ToString());
                Assert.That(rimbalzo, Is.True, fase.ToString());
                Assert.That(tempoVicino, Is.GreaterThan(2f), fase.ToString());
                Assert.That(ingrandita, Is.True, fase.ToString());
                Assert.That(clipboard.localPosition, Is.EqualTo(posizione));
                Assert.That(clipboard.localScale, Is.EqualTo(scala));
                Assert.That(manager.testoObiettivo.transform.Find("BordoLuminosoClipboard"), Is.Null);
            }

            mostra.Invoke(manager, new object[] { "Spiegazione" });
            float fineAttesa = Time.realtimeSinceStartup + 5f;
            while (clipboard.localPosition.x > posizione.x - 5f && Time.realtimeSinceStartup < fineAttesa)
                yield return null;
            Assert.That(clipboard.localPosition.x, Is.LessThan(posizione.x - 5f));
            ripristina.Invoke(manager, null);
            Assert.That(animazione.GetValue(manager), Is.Null);
            Assert.That(clipboard.localPosition, Is.EqualTo(posizione));
            Assert.That(clipboard.localScale, Is.EqualTo(scala));
        }
        finally
        {
            Time.timeScale = scalaTempoOriginale;
            Object.Destroy(oggetto);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator FaseCicloMostraSaltiPoiSoloIlCicloStrutturato()
    {
        yield return new EnterPlayMode();
        GameObject oggetto = new GameObject("TestLivello2");
        Livello2Manager manager = oggetto.AddComponent<Livello2Manager>();
        manager.enabled = false;
        manager.testoCodiceFisso = CreaTesto(oggetto.transform);
        manager.testoRigaDifficile = CreaTesto(oggetto.transform);
        manager.terminaleLog = CreaTesto(oggetto.transform);
        manager.taskCorrente = Livello2Manager.StatoTask.Difficile;
        float scalaOriginale = Time.timeScale;
        try
        {
            Time.timeScale = 20f;
            manager.CliccatoRigaDifficile();
            yield return null;
            Assert.That(manager.testoCodiceFisso.text, Does.Contain("▶ 10 "));

            float scadenza = Time.realtimeSinceStartup + 15f;
            while (!manager.testoRigaDifficile.text.Contains("NEXT I</color>") &&
                   Time.realtimeSinceStartup < scadenza)
                yield return null;

            Assert.That(manager.testoCodiceFisso.text, Is.Empty);
            Assert.That(manager.testoRigaDifficile.text, Does.Contain("FOR I = 0 TO 2"));
            Assert.That(manager.testoRigaDifficile.text, Does.Contain("NEXT I</color>"));
            Assert.That(manager.testoRigaDifficile.text, Does.Not.Contain("GOTO"));
            Assert.That(manager.testoRigaDifficile.text, Does.Not.Contain("REM"));
        }
        finally
        {
            Time.timeScale = scalaOriginale;
            Object.Destroy(oggetto);
        }
        yield return new ExitPlayMode();
    }

    static TextMeshProUGUI CreaTesto(Transform genitore)
    {
        GameObject oggetto = new GameObject("Testo", typeof(RectTransform), typeof(TextMeshProUGUI));
        oggetto.transform.SetParent(genitore);
        return oggetto.GetComponent<TextMeshProUGUI>();
    }
}