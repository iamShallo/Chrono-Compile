using NUnit.Framework;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameAnalyticsTests
{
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
            Assert.That(testo, Does.Contain("19/24"));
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
            Assert.That(report, Does.Contain("Achievement speciali</color> <color=#00FF66>2/4"));
            Assert.That(report, Does.Contain("Totale:</color> <color=#00FF66>19/24"));
            Assert.That(GameAnalytics.ContaAchievementValidiClassifica(), Is.EqualTo(19));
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
