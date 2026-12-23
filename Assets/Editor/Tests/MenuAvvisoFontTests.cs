using System.Collections;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class MenuAvvisoFontTests
{
    [UnityTest]
    public IEnumerator AvvioMenu_MantieneLaPreferenzaDelFontDislessico()
    {
        yield return new EnterPlayMode();
        bool fontEsistente = PlayerPrefs.HasKey("font_dislessia");
        int fontOriginale = PlayerPrefs.GetInt("font_dislessia", 0);
        GameObject canvas = new GameObject("CanvasTest", typeof(RectTransform), typeof(Canvas));
        GameObject oggetto = new GameObject("MenuTest");
        oggetto.transform.SetParent(canvas.transform);
        MenuManager manager = oggetto.AddComponent<MenuManager>();
        manager.enabled = false;
        Texture2D texture = new Texture2D(1, 1);
        Sprite sfondo = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f);
        manager.sfondoMenuItaliano = sfondo;
        manager.sfondoMenuInglese = sfondo;
        manager.sfondoConBottoni = CreaSfondo("SfondoConBottoni", oggetto.transform);
        manager.sfondoSenzaBottoni = CreaSfondo("SfondoSenzaBottoni", oggetto.transform);
        manager.bottoneFontDislessia = new GameObject("Font", typeof(RectTransform), typeof(Image), typeof(Button))
            .GetComponent<Button>();
        manager.bottoneFontDislessia.transform.SetParent(oggetto.transform);

        try
        {
            PlayerPrefs.SetInt("font_dislessia", 1);
            MethodInfo inizializza = typeof(MenuManager).GetMethod(
                "InizializzaFontPredefinito",
                BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(inizializza, Is.Not.Null);
            inizializza.Invoke(null, null);
            Assert.That(MenuManager.FontDislessiaAttivo, Is.False);

            PlayerPrefs.SetInt("font_dislessia", 1);
            MethodInfo avvio = typeof(MenuManager).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(avvio, Is.Not.Null);
            avvio.Invoke(manager, null);
            Assert.That(MenuManager.FontDislessiaAttivo, Is.True);
        }
        finally
        {
            if (fontEsistente) PlayerPrefs.SetInt("font_dislessia", fontOriginale);
            else PlayerPrefs.DeleteKey("font_dislessia");
            MenuManager.ApplicaFontAccessibilita();
            Object.Destroy(canvas);
            Object.Destroy(sfondo);
            Object.Destroy(texture);
        }

        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator AvvisoSiChiudeDuranteLaNavigazioneESiPuoMostrareDiNuovo()
    {
        yield return new EnterPlayMode();
        GameObject canvas = new GameObject("CanvasTest", typeof(RectTransform), typeof(Canvas));
        GameObject oggetto = new GameObject("MenuTest");
        MenuManager manager = oggetto.AddComponent<MenuManager>();
        Texture2D texture = new Texture2D(1, 1);
        Sprite sfondo = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f);
        manager.sfondoMenuItaliano = sfondo;
        manager.sfondoMenuInglese = sfondo;
        manager.bottoneFontDislessia = new GameObject("Font", typeof(RectTransform), typeof(Image), typeof(Button))
            .GetComponent<Button>();
        manager.bottoneFontDislessia.transform.SetParent(oggetto.transform);
        manager.pannelloPrincipale = new GameObject("Principale");
        manager.pannelloPrincipale.transform.SetParent(oggetto.transform);
        manager.pannelloLivelli = new GameObject("Livelli");
        manager.pannelloLivelli.transform.SetParent(oggetto.transform);
        manager.pannelloAchievement = new GameObject("Achievement", typeof(RectTransform), typeof(CanvasGroup));
        manager.pannelloAchievement.transform.SetParent(oggetto.transform);
        manager.testoAchievement = new GameObject("TestoAchievement", typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        manager.testoAchievement.transform.SetParent(manager.pannelloAchievement.transform);
        manager.pannelloFade = new GameObject("Fade", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image))
            .GetComponent<Image>();
        manager.pannelloFade.transform.SetParent(oggetto.transform);
        manager.durataFade = 10f;
        yield return null;

        MethodInfo mostra = typeof(MenuManager).GetMethod("MostraAvvisoFontDislessia", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo campoAvviso = typeof(MenuManager).GetField("avvisoFontDislessia", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(mostra, Is.Not.Null);
        Assert.That(campoAvviso, Is.Not.Null);
        TextMeshProUGUI avviso = (TextMeshProUGUI)campoAvviso.GetValue(manager);
        Assert.That(avviso, Is.Not.Null);

        mostra.Invoke(manager, new object[] { true });
        Assert.That(avviso.gameObject.activeSelf, Is.True);
        yield return new WaitForSecondsRealtime(2.2f);
        manager.ApriPannelloLivelli();
        Assert.That(avviso.gameObject.activeSelf, Is.False);
        mostra.Invoke(manager, new object[] { true });
        yield return new WaitForSecondsRealtime(2.2f);
        Assert.That(avviso.gameObject.activeSelf, Is.True);
        Assert.That(avviso.GetComponent<CanvasGroup>().alpha, Is.EqualTo(1f));

        manager.ChiudiPannelloLivelli();
        Assert.That(avviso.gameObject.activeSelf, Is.False);
        mostra.Invoke(manager, new object[] { true });
        manager.ApriAchievement();
        Assert.That(avviso.gameObject.activeSelf, Is.False);
        mostra.Invoke(manager, new object[] { false });
        manager.ChiudiAchievement();
        Assert.That(avviso.gameObject.activeSelf, Is.False);
        mostra.Invoke(manager, new object[] { true });
        GameLocalization localizzazione = Object.FindFirstObjectByType<GameLocalization>();
        Assert.That(localizzazione, Is.Not.Null);
        MethodInfo cambiaLingua = typeof(GameLocalization).GetMethod("InvertiLingua", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(cambiaLingua, Is.Not.Null);
        cambiaLingua.Invoke(localizzazione, null);
        Assert.That(avviso.gameObject.activeSelf, Is.False);
        mostra.Invoke(manager, new object[] { true });
        manager.VaiALivello1();
        Assert.That(avviso.gameObject.activeSelf, Is.False);
        Assert.That(avviso.GetComponent<CanvasGroup>().alpha, Is.Zero);

        Object.Destroy(oggetto);
        Object.Destroy(canvas);
        Object.Destroy(sfondo);
        Object.Destroy(texture);
        yield return new ExitPlayMode();
    }

    static GameObject CreaSfondo(string nome, Transform genitore)
    {
        GameObject oggetto = new GameObject(nome, typeof(RectTransform), typeof(Image));
        oggetto.transform.SetParent(genitore, false);
        return oggetto;
    }
}
