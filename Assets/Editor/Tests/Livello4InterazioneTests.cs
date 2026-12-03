using System.Collections;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class Livello4InterazioneTests
{
    [UnityTest]
    public IEnumerator InvioEPosizioneTerminale_RispettanoLaFaseELaFineDellAnimazione()
    {
        yield return new EnterPlayMode();
        GameObject root = new GameObject("TestLivello4");
        Livello4Manager manager = root.AddComponent<Livello4Manager>();
        manager.campoPrompt = new GameObject("Prompt", typeof(RectTransform), typeof(TMP_InputField)).GetComponent<TMP_InputField>();
        manager.testoChat = new GameObject("Chat", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoCodiceGenerato = new GameObject("Codice", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.testoTerminale = new GameObject("Compilazione", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        manager.bottoneCopiaCodice = new GameObject("Copia", typeof(RectTransform), typeof(Image), typeof(Button)).GetComponent<Button>();
        manager.bottoneIncollaCodice = new GameObject("Incolla", typeof(RectTransform), typeof(Image), typeof(Button)).GetComponent<Button>();
        manager.campoPrompt.transform.SetParent(root.transform);
        manager.testoChat.transform.SetParent(root.transform);
        manager.testoCodiceGenerato.transform.SetParent(root.transform);
        manager.testoTerminale.transform.SetParent(root.transform);
        manager.bottoneCopiaCodice.transform.SetParent(root.transform);
        manager.bottoneIncollaCodice.transform.SetParent(root.transform);
        manager.testoTerminale.rectTransform.anchoredPosition = new Vector2(12f, -223.4f);
        manager.taskCorrente = Livello4Manager.StatoTask.Difficile;
        yield return null;
        MethodInfo scorciatoie = typeof(Livello4Manager).GetMethod("GestisciScorciatoie", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(scorciatoie, Is.Not.Null);
        scorciatoie.Invoke(manager, new object[] { true, false });
        Assert.That(manager.bottoneIncollaCodice.gameObject.activeSelf, Is.False);

        manager.campoPrompt.text = "ciclo fino a 3";
        manager.campoPrompt.onSubmit.Invoke(manager.campoPrompt.text);
        Assert.That(manager.campoPrompt.text, Is.Empty);
        Assert.That(manager.testoChat.text, Does.Contain("ciclo fino a 3"));
        manager.campoPrompt.text = "secondo prompt";
        manager.campoPrompt.onSubmit.Invoke(manager.campoPrompt.text);
        Assert.That(manager.campoPrompt.text, Is.EqualTo("secondo prompt"));
        Assert.That(manager.testoChat.text, Does.Not.Contain("secondo prompt"));

        float scadenza = Time.realtimeSinceStartup + 15f;
        while (!manager.bottoneCopiaCodice.gameObject.activeSelf && Time.realtimeSinceStartup < scadenza)
            yield return null;
        Assert.That(manager.bottoneCopiaCodice.gameObject.activeSelf, Is.True);
        scorciatoie.Invoke(manager, new object[] { true, false });
        Assert.That(manager.campoPrompt.isFocused, Is.False);
        Assert.That(manager.bottoneCopiaCodice.gameObject.activeSelf, Is.False);
        Assert.That(manager.bottoneIncollaCodice.gameObject.activeSelf, Is.True);
        scorciatoie.Invoke(manager, new object[] { false, true });
        Assert.That(manager.bottoneIncollaCodice.gameObject.activeSelf, Is.False);
        Assert.That(manager.testoTerminale.rectTransform.anchoredPosition.y, Is.EqualTo(-223.4f).Within(0.01f));

        scadenza = Time.realtimeSinceStartup + 10f;
        while (manager.testoTerminale.rectTransform.anchoredPosition.y != 107f && Time.realtimeSinceStartup < scadenza)
            yield return null;
        Assert.That(manager.testoTerminale.rectTransform.anchoredPosition, Is.EqualTo(new Vector2(12f, 107f)));

        manager.StopAllCoroutines();
        foreach (Livello4Manager.StatoTask fase in new[] { Livello4Manager.StatoTask.Facile, Livello4Manager.StatoTask.Media })
        {
            manager.taskCorrente = fase;
            manager.testoTerminale.rectTransform.anchoredPosition = new Vector2(12f, -223.4f);
            yield return manager.StartCoroutine("AnimaIncollaCodice");
            Assert.That(manager.testoTerminale.rectTransform.anchoredPosition, Is.EqualTo(new Vector2(12f, -223.4f)));
        }

        Object.Destroy(root);
        yield return new ExitPlayMode();
    }
}
