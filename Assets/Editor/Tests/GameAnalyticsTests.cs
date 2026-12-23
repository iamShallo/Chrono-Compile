using NUnit.Framework;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class GameAnalyticsTests
{
    [TestCase(0, 0, "CREDITI", "FONTI DI APPROFONDIMENTO STORICO")]
    [TestCase(1, 0, "CREDITS", "HISTORICAL REFERENCES")]
    [TestCase(0, 1, "CREDITI", "FONTI DI APPROFONDIMENTO STORICO")]
    [TestCase(1, 1, "CREDITS", "HISTORICAL REFERENCES")]
    public void Crediti_ScorronoEAbronoEChiudonoInEntrambeLeLingue(int lingua, int font, string titolo, string sezione)
    {
        int linguaOriginale = PlayerPrefs.GetInt("game_language_english", 0);
        int fontOriginale = PlayerPrefs.GetInt("font_dislessia", 0);
        PlayerPrefs.SetInt("game_language_english", lingua);
        PlayerPrefs.SetInt("font_dislessia", font);
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            GameObject menu = new GameObject("Menu", typeof(RectTransform), typeof(Image), typeof(Button));
            menu.transform.SetParent(canvas.transform, false);
            GameObject etichetta = new GameObject("Testo", typeof(RectTransform), typeof(TextMeshProUGUI));
            etichetta.transform.SetParent(menu.transform, false);
            CreditiFinali crediti = new CreditiFinali(menu.GetComponent<Button>());
            Button apri = canvas.transform.Find("BottoneCrediti").GetComponent<Button>();
            Transform pannello = canvas.transform.Find("Crediti");
            Assert.That(crediti.Aperti, Is.False);
            apri.onClick.Invoke();
            Assert.That(crediti.Aperti, Is.True);
            Assert.That(pannello.Find("Titolo").GetComponent<TextMeshProUGUI>().text, Is.EqualTo(titolo));
            Assert.That(pannello.GetComponent<Image>().color, Is.EqualTo(Color.black));
            Assert.That(apri.GetComponentInChildren<TextMeshProUGUI>().fontSizeMax, Is.EqualTo(20f));
            if (font == 1)
                Assert.That(pannello.Find("Titolo").GetComponent<TextMeshProUGUI>().font, Is.SameAs(MenuManager.OttieniFontAccessibilita()));
            ScrollRect scroll = pannello.Find("ElencoFonti").GetComponent<ScrollRect>();
            Assert.That(scroll.content.childCount, Is.GreaterThan(10));
            TextMeshProUGUI[] testi = scroll.content.GetComponentsInChildren<TextMeshProUGUI>();
            Assert.That(testi, Has.Some.Matches<TextMeshProUGUI>(t => t.text == sezione));
            Assert.That(testi, Has.Some.Matches<TextMeshProUGUI>(t => t.text.Contains("Francesco Caldarelli")));
            Assert.That(testi, Has.Some.Matches<TextMeshProUGUI>(t => t.text.Contains("Fabrizio Fornari")));
            Assert.That(testi, Has.Some.Matches<TextMeshProUGUI>(t => t.text.Contains("Gemini")));
            Assert.That(testi, Has.Some.Matches<TextMeshProUGUI>(t => t.text.Contains("https://")));
            Assert.That(testi, Has.All.Matches<TextMeshProUGUI>(t => t.color == Color.white && !t.text.Contains(">")));
            Assert.That(scroll.content.GetComponentsInChildren<Button>(), Is.Empty);
            Button chiudi = pannello.Find("BottoneChiudiCrediti").GetComponent<Button>();
            Assert.That(chiudi.GetComponentInChildren<TextMeshProUGUI>().fontSizeMax, Is.EqualTo(20f));
            chiudi.onClick.Invoke();
            Assert.That(crediti.Aperti, Is.False);
        }
        finally
        {
            Object.DestroyImmediate(canvas);
            PlayerPrefs.SetInt("game_language_english", linguaOriginale);
            PlayerPrefs.SetInt("font_dislessia", fontOriginale);
        }
    }

    [Test]
    public void FormFinale_ECollegatoAlManagerCheInizializzaLaScena()
    {
        Scene scena = EditorSceneManager.OpenScene("Assets/Scenes/Fine/Fine.unity", OpenSceneMode.Additive);
        try
        {
            Livello5Manager[] manager = null;
            Button form = null;
            foreach (GameObject radice in scena.GetRootGameObjects())
            {
                Livello5Manager[] trovati = radice.GetComponentsInChildren<Livello5Manager>(true);
                if (trovati.Length > 0) manager = trovati;
                foreach (Button bottone in radice.GetComponentsInChildren<Button>(true))
                    if (bottone.name == "Form") form = bottone;
            }
            Assert.That(manager, Is.Not.Null.And.Not.Empty);
            Assert.That(form, Is.Not.Null);
            Assert.That(form.onClick.GetPersistentTarget(0), Is.SameAs(manager[0]));
            Assert.That(form.onClick.GetPersistentMethodName(0), Is.EqualTo("ApriFormTesi"));
        }
        finally
        {
            EditorSceneManager.CloseScene(scena, true);
        }
    }

    [Test]
    public void Screenshot_RifiutaPannelliNonConfigurati()
    {
        Assert.Throws<System.ArgumentException>(() => ScreenshotStatistiche.Cattura(null, null));
        Assert.Throws<System.ArgumentException>(() => ScreenshotStatistiche.Rettangolo(null, 100, 100));
    }

    [Test]
    public void Screenshot_AdattaIlRitaglioAllaRisoluzioneERifiutaPannelliFuoriSchermo()
    {
        RectInt ritaglio = ScreenshotStatistiche.RitaglioSchermo(
            new Vector2(270f, 200f), new Vector2(370f, 280f), 640, 480, 1280, 960);
        Assert.That(ritaglio, Is.EqualTo(new RectInt(540, 400, 200, 160)));
        Assert.Throws<System.ArgumentException>(() => ScreenshotStatistiche.RitaglioSchermo(
            new Vector2(-1f, 0f), new Vector2(100f, 80f), 640, 480, 640, 480));
    }

    [Test]
    public void Classifica_CreaBottoneEPannelloSenzaPubblicarePartitaIncompleta()
    {
        GameAnalytics.ResetStatistiche();
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            GameObject menu = new GameObject("Menu", typeof(RectTransform), typeof(Image), typeof(Button));
            menu.transform.SetParent(canvas.transform, false);
            GameObject etichetta = new GameObject("Testo", typeof(RectTransform), typeof(TextMeshProUGUI));
            etichetta.transform.SetParent(menu.transform, false);
            ClassificaOnline classifica = canvas.AddComponent<ClassificaOnline>();
            classifica.Inizializza(menu.GetComponent<Button>());

            Transform bottone = canvas.transform.Find("BottoneClassifica");
            Transform pannello = canvas.transform.Find("Classifica");
            Assert.That(bottone, Is.Not.Null);
            Assert.That(bottone.GetComponent<Button>().interactable, Is.True);
            Assert.That(pannello, Is.Not.Null);
            Assert.That(pannello.gameObject.activeSelf, Is.False);
            Assert.That(pannello.Find("BottoneFasce"), Is.Null);
            Assert.That(pannello.Find("Fasce"), Is.Null);
            Assert.That(pannello.Find("Risultati").GetComponent<TextMeshProUGUI>(), Is.Not.Null);
            Assert.That(pannello.Find("BottoneChiudiClassifica"), Is.Not.Null);
            Assert.That(canvas.transform.Find("StatoClassifica").GetComponent<TextMeshProUGUI>().text, Is.Not.Empty);
        }
        finally
        {
            Object.DestroyImmediate(canvas);
            GameAnalytics.ResetStatistiche();
        }
    }

    [Test]
    public void Classifica_DistingueIlTotaleDaiValidiPerIlPunteggio()
    {
        GameAnalytics.ResetStatistiche();
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            GameObject menu = new GameObject("Menu", typeof(RectTransform), typeof(Image), typeof(Button));
            menu.transform.SetParent(canvas.transform, false);
            ClassificaOnline classifica = canvas.AddComponent<ClassificaOnline>();
            classifica.Inizializza(menu.GetComponent<Button>());
            System.Type tipoRighe = typeof(ClassificaOnline).GetNestedType("Righe", BindingFlags.NonPublic);
            MethodInfo mostraRighe = typeof(ClassificaOnline).GetMethod("MostraRighe", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(tipoRighe, Is.Not.Null);
            Assert.That(mostraRighe, Is.Not.Null);
            object righe = JsonUtility.FromJson("{\"righe\":[{\"posizione\":1,\"nickname\":\"AlanTuring01\",\"achievement\":19,\"validi\":19,\"mia\":true}]}", tipoRighe);
            mostraRighe.Invoke(classifica, new[] { righe });
            string testo = canvas.transform.Find("Classifica/Risultati").GetComponent<TextMeshProUGUI>().text;
            Assert.That(testo, Does.Contain("19/25"));
            Assert.That(testo, Does.Contain("19/19"));
            Assert.That(testo, Does.Contain(GameLocalization.IngleseAttivo ? "best game" : "miglior partita"));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(canvas);
            GameAnalytics.ResetStatistiche();
        }
    }

    [Test]
    public void AchievementValidi_EscludonoQuelliOttenutiCommettendoErrori()
    {
        GameAnalytics.ResetStatistiche();
        try
        {
            GameAnalytics.RegistraErrore();
            Assert.That(GameAnalytics.ContaAchievement(), Is.EqualTo(1));
            Assert.That(GameAnalytics.ContaAchievementValidiClassifica(), Is.Zero);
            GameAnalytics.SbloccaAchievement(1, 1);
            Assert.That(GameAnalytics.ContaAchievementValidiClassifica(), Is.EqualTo(1));
            GameAnalytics.CompletaLivello(1);
            Assert.That(GameAnalytics.ContaAchievement(), Is.EqualTo(4));
            Assert.That(GameAnalytics.ContaAchievementValidiClassifica(), Is.EqualTo(2));
        }
        finally
        {
            GameAnalytics.ResetStatistiche();
        }
    }

    [Test]
    public void ReportFinale_DistingueAchievementDiLivelloESpeciali()
    {
        GameAnalytics.ResetStatistiche();
        try
        {
            for (int livello = 1; livello <= 4; livello++)
            {
                for (int fase = 1; fase <= 3; fase++)
                    GameAnalytics.SbloccaAchievement(livello, fase);
                GameAnalytics.CompletaLivello(livello);
            }

            string report = GameAnalytics.OttieniReportAchievementFinale();
            Assert.That(report, Does.Contain("Livello 1</color> <color=#00FF66>4/5"));
            Assert.That(report, Does.Contain("Livello 2</color> <color=#00FF66>5/5"));
            Assert.That(report, Does.Contain("Achievement speciali</color> <color=#00FF66>2/5"));
            Assert.That(report, Does.Contain("Totale:</color> <color=#00FF66>19/25"));
            Assert.That(GameAnalytics.ContaAchievementValidiClassifica(), Is.EqualTo(19));
        }
        finally
        {
            GameAnalytics.ResetStatistiche();
        }
    }

    [Test]
    public void CorrezionePrimaVerifica_CompareNeiReportSenzaCambiareIlPunteggio()
    {
        GameAnalytics.ResetStatistiche();
        try
        {
            GameAnalytics.SbloccaCorrezionePrimaVerifica();
            GameAnalytics.SbloccaCorrezionePrimaVerifica();
            Assert.That(GameAnalytics.ContaAchievement(), Is.EqualTo(1));
            Assert.That(GameAnalytics.ContaAchievementValidiClassifica(), Is.Zero);
            Assert.That(GameAnalytics.OttieniReportAchievement(), Does.Contain("[X] Occhio critico"));
            Assert.That(GameAnalytics.OttieniDescrizioniAchievement(), Does.Contain("Occhio critico"));
            GameAnalytics.ResetStatistiche();
            Assert.That(GameAnalytics.ContaAchievement(), Is.Zero);
        }
        finally
        {
            GameAnalytics.ResetStatistiche();
        }
    }

    [Test]
    public void StatisticheClassifica_ContanoAchievementSenzaDuplicatiERichiedonoTuttiILivelli()
    {
        GameAnalytics.ResetStatistiche();
        try
        {
            GameAnalytics.SbloccaAchievement(1, 1);
            GameAnalytics.SbloccaAchievement(1, 1);
            GameAnalytics.RegistraErrore();
            Assert.That(GameAnalytics.ContaAchievement(), Is.EqualTo(2));
            Assert.That(GameAnalytics.TuttiLivelliCompletati(), Is.False);

            for (int livello = 1; livello <= 4; livello++)
                GameAnalytics.CompletaLivello(livello);
            Assert.That(GameAnalytics.TuttiLivelliCompletati(), Is.True);

            GameAnalytics.ResetStatistiche();
            Assert.That(GameAnalytics.ContaAchievement(), Is.Zero);
            Assert.That(GameAnalytics.TuttiLivelliCompletati(), Is.False);
        }
        finally
        {
            GameAnalytics.ResetStatistiche();
        }
    }
}
