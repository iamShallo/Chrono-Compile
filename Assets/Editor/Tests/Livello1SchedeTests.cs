using System.Collections;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class Livello1SchedeTests
{
    [UnityTest]
    public IEnumerator ApriHelp_MetteIlPannelloSopraIlFoglio()
    {
        yield return new EnterPlayMode();
        GameObject canvas = new GameObject("CanvasHelpTest", typeof(RectTransform), typeof(Canvas));
        RectTransform radice = canvas.GetComponent<RectTransform>();
        radice.sizeDelta = new Vector2(1920f, 1080f);
        GameObject foglio = new GameObject("Foglio", typeof(RectTransform));
        foglio.transform.SetParent(canvas.transform, false);
        GameObject pannello = new GameObject("Help", typeof(RectTransform), typeof(Image));
        pannello.transform.SetParent(canvas.transform, false);
        TextMeshProUGUI testoHelp = new GameObject("TestoHelp", typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        testoHelp.transform.SetParent(pannello.transform, false);
        GameObject managerObject = new GameObject("ManagerHelp");
        Livello1Manager manager = managerObject.AddComponent<Livello1Manager>();
        manager.enabled = false;
        manager.pannelloHelp = pannello;
        manager.testoHelp = testoHelp;

        manager.ApriHelp();
        Assert.That(pannello.transform.GetSiblingIndex(), Is.GreaterThan(foglio.transform.GetSiblingIndex()));

        manager.StopAllCoroutines();
        Object.Destroy(managerObject);
        Object.Destroy(canvas);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator FoglioPassaggi_UsaIlFontDislessicoInModoLeggibile()
    {
        yield return new EnterPlayMode();
        bool fontEsistente = PlayerPrefs.HasKey("font_dislessia");
        int fontOriginale = PlayerPrefs.GetInt("font_dislessia", 0);
        GameObject canvas = new GameObject("CanvasFontTest", typeof(RectTransform), typeof(Canvas));
        GameObject oggetto = new GameObject("TestFontLivello1");
        oggetto.transform.SetParent(canvas.transform);
        Livello1Manager manager = oggetto.AddComponent<Livello1Manager>();
        manager.enabled = false;
        manager.immagineSfondoScheda = new GameObject("Sfondo", typeof(RectTransform), typeof(Image))
            .GetComponent<Image>();
        manager.immagineSfondoScheda.transform.SetParent(oggetto.transform);
        manager.testoObiettivo = new GameObject("Obiettivo", typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        manager.testoObiettivo.transform.SetParent(oggetto.transform);
        manager.testoObiettivo.fontSize = 25f;

        try
        {
            PlayerPrefs.SetInt("font_dislessia", 1);
            MenuManager.ApplicaFontAccessibilita();
            MethodInfo creaTaccuino = typeof(Livello1Manager).GetMethod(
                "CreaTaccuinoTerminale",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(creaTaccuino, Is.Not.Null);
            creaTaccuino.Invoke(manager, null);

            TextMeshProUGUI testo = manager.schermoTerminale;
            Assert.That(testo.font, Is.EqualTo(MenuManager.OttieniFontAccessibilita()));
            Assert.That(testo.fontStyle, Is.EqualTo(FontStyles.Bold));
            Assert.That(testo.enableAutoSizing, Is.True);
            Assert.That(testo.fontSizeMax, Is.EqualTo(14f));
            Assert.That(testo.fontSizeMin, Is.LessThan(testo.fontSizeMax));
            Assert.That(testo.lineSpacing, Is.GreaterThan(0f));
            Assert.That(manager.testoObiettivo.fontSizeMax, Is.EqualTo(manager.testoObiettivo.fontSize));

            MethodInfo costruisciTerminale = typeof(Livello1Manager).GetMethod(
                "CostruisciTerminale",
                BindingFlags.Instance | BindingFlags.NonPublic);
            testo.text = (string)costruisciTerminale.Invoke(manager, null);
            Canvas.ForceUpdateCanvases();
            testo.ForceMeshUpdate(true, true);
            Assert.That(testo.isTextOverflowing, Is.False, "Il testo del foglio deve restare leggibile e visibile.");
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
    public IEnumerator LettoreERecuperoErrore_MantengonoLaSchedaCorrettaEMostranoIlRisultato()
    {
        yield return new EnterPlayMode();
        GameObject canvas = new GameObject("CanvasTest", typeof(RectTransform), typeof(Canvas));
        GameObject oggetto = new GameObject("TestLivello1");
        oggetto.transform.SetParent(canvas.transform);
        Livello1Manager manager = oggetto.AddComponent<Livello1Manager>();
        manager.enabled = false;
        manager.taskCorrente = Livello1Manager.StatoTask.Difficile;
        manager.schermoTerminale = new GameObject("Terminale", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.schermoTerminale.transform.SetParent(oggetto.transform);
        manager.levaPower = CreaLeva(oggetto.transform);
        manager.levaInputA = CreaLeva(oggetto.transform);
        manager.levaInputB = CreaLeva(oggetto.transform);
        manager.levaProcess = CreaLeva(oggetto.transform);
        manager.levaOutput = CreaLeva(oggetto.transform);
        manager.immagineSfondoScheda = new GameObject("Sfondo", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        manager.immagineSfondoScheda.transform.SetParent(oggetto.transform);
        manager.bottoneScheda = new GameObject("Scheda", typeof(RectTransform), typeof(Image), typeof(Button)).GetComponent<Button>();
        manager.bottoneScheda.transform.SetParent(oggetto.transform);
        Texture2D texture = new Texture2D(1, 1);
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f);
        manager.sfondoNoScheda = sprite;
        manager.sfondoSchedaInserita = sprite;
        manager.schedePerforate = new[] { sprite, sprite, sprite };
        typeof(Livello1Manager).GetMethod("CreaInterfacciaScheda", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(manager, null);

        manager.bottoneScheda.onClick.Invoke();
        Transform finestra = canvas.transform.Find("PannelloSelezioneScheda/FinestraSelezioneScheda");
        Button avanti = finestra.Find("SchedaSuccessiva").GetComponent<Button>();
        Button inserisci = finestra.Find("BottoneInserisciScheda").GetComponent<Button>();
        TextMeshProUGUI dettaglio = finestra.Find("DettaglioScheda").GetComponent<TextMeshProUGUI>();
        Assert.That(inserisci.interactable, Is.True);
        inserisci.onClick.Invoke();
        Assert.That(dettaglio.text, Does.Contain("non è quella richiesta"));
        inserisci.onClick.Invoke();
        avanti.onClick.Invoke();
        avanti.onClick.Invoke();
        Assert.That(inserisci.interactable, Is.True);
        inserisci.onClick.Invoke();
        Assert.That(dettaglio.text, Does.Contain("Scheda 3 inserita"));

        manager.levaPower.SetIsOnWithoutNotify(true);
        manager.levaProcess.SetIsOnWithoutNotify(true);
        manager.ValutaInterruttori();
        Assert.That(manager.levaInputA.interactable, Is.False);
        float scadenza = Time.realtimeSinceStartup + 12f;
        while (!manager.levaInputA.interactable && Time.realtimeSinceStartup < scadenza)
            yield return null;
        Assert.That(manager.levaInputA.interactable, Is.True);
        Assert.That(manager.schermoTerminale.text, Does.Not.Contain("NON RICONOSCIUTA"));
        Assert.That(manager.schermoTerminale.text, Does.Contain("INPUT A"));

        manager.levaInputA.SetIsOnWithoutNotify(true);
        manager.levaInputB.SetIsOnWithoutNotify(true);
        manager.levaProcess.SetIsOnWithoutNotify(true);
        manager.levaOutput.SetIsOnWithoutNotify(true);
        manager.ValutaInterruttori();
        Transform risultato = canvas.transform.Find("SchedaRisultato");
        Assert.That(risultato.gameObject.activeSelf, Is.True);
        Assert.That(risultato.Find("Carta/RisultatoStampato").GetComponent<TextMeshProUGUI>().text, Does.Contain("25000"));

        manager.taskCorrente = Livello1Manager.StatoTask.Facile;
        typeof(Livello1Manager).GetField("indiceSchedaInserita", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(manager, 0);
        manager.levaInputA.SetIsOnWithoutNotify(true);
        manager.levaInputB.SetIsOnWithoutNotify(true);
        manager.levaProcess.SetIsOnWithoutNotify(true);
        manager.levaOutput.SetIsOnWithoutNotify(true);
        manager.ValutaInterruttori();
        Assert.That(risultato.Find("Carta/RisultatoStampato").GetComponent<TextMeshProUGUI>().text, Does.Contain("202357"));

        Object.Destroy(oggetto);
        Object.Destroy(canvas);
        Object.Destroy(sprite);
        Object.Destroy(texture);
        yield return new ExitPlayMode();
    }

    static Toggle CreaLeva(Transform genitore)
    {
        Toggle leva = new GameObject("Leva", typeof(RectTransform), typeof(Toggle)).GetComponent<Toggle>();
        leva.transform.SetParent(genitore);
        return leva;
    }

    [TestCase(0, Livello1Manager.StatoTask.Facile, "Scheda 1", "Card 1", "numeri in ingresso", "input numbers")]
    [TestCase(1, Livello1Manager.StatoTask.Media, "Scheda 2", "Card 2", "Manchester Baby (1948)", "Manchester Baby (1948)")]
    [TestCase(2, Livello1Manager.StatoTask.Difficile, "Scheda 3", "Card 3", "automatizzare i cicli", "automating loops")]
    public void NomeSchedaEObiettivoDidattico_SonoTradottiSenzaIstruzioniOperative(
        int indice, Livello1Manager.StatoTask fase, string italiano, string inglese,
        string concettoItaliano, string concettoInglese)
    {
        bool linguaEsistente = PlayerPrefs.HasKey("game_language_english");
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        GameObject oggetto = new GameObject("TestLivello1");
        try
        {
            Livello1Manager manager = oggetto.AddComponent<Livello1Manager>();
            manager.testoObiettivo = new GameObject("Obiettivo", typeof(RectTransform), typeof(TextMeshProUGUI))
                .GetComponent<TextMeshProUGUI>();
            manager.testoObiettivo.transform.SetParent(oggetto.transform);
            manager.taskCorrente = fase;

            MethodInfo nomeScheda = typeof(Livello1Manager).GetMethod("NomeScheda", BindingFlags.Instance | BindingFlags.NonPublic);
            MethodInfo aggiornaObiettivo = typeof(Livello1Manager).GetMethod("AggiornaPopupObiettivo", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(nomeScheda, Is.Not.Null);
            Assert.That(aggiornaObiettivo, Is.Not.Null);
            string nome = (string)nomeScheda.Invoke(manager, new object[] { indice });
            aggiornaObiettivo.Invoke(manager, null);

            PlayerPrefs.SetInt("game_language_english", 0);
            Assert.That(nome, Is.EqualTo(italiano));
            Assert.That(manager.testoObiettivo.text, Does.Contain(concettoItaliano));
            Assert.That(manager.testoObiettivo.text, Does.Contain("Scopo:"));
            Assert.That(manager.testoObiettivo.text, Does.Not.Contain("Come:"));
            Assert.That(manager.testoObiettivo.text, Does.Not.Contain("INPUT A"));

            PlayerPrefs.SetInt("game_language_english", 1);
            Assert.That(GameLocalization.TraduciSeNecessario(nome), Is.EqualTo(inglese));
            string obiettivoTradotto = GameLocalization.TraduciSeNecessario(manager.testoObiettivo.text);
            Assert.That(obiettivoTradotto, Does.Contain(concettoInglese));
            Assert.That(obiettivoTradotto, Does.Contain("Goal:"));
            Assert.That(obiettivoTradotto, Does.Not.Contain("How:"));
            Assert.That(obiettivoTradotto, Does.Not.Contain("INPUT A"));
        }
        finally
        {
            Object.DestroyImmediate(oggetto);
            if (linguaEsistente) PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            else PlayerPrefs.DeleteKey("game_language_english");
        }
    }
}
