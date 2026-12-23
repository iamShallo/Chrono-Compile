using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Livello5Manager : MonoBehaviour
{
    [Header("Transizione")]
    public Image pannelloTransizione;
    public TextMeshProUGUI testoStatistiche;
    public GameObject pannelloAchievement;
    public TextMeshProUGUI testoAchievement;
    public Button bottoneTornaMenu;

    Button bottoneForm;
    TextMeshProUGUI statoForm;
    CreditiFinali crediti;
    byte[] screenshotStatistiche;
    bool preparazioneScreenshot;
    const string UrlForm = "https://docs.google.com/forms/d/e/1FAIpQLSfDlH9NSJmjMWG__ETkYMKI3LbaTiKRsv11I60BZ_ZuhfiX_A/viewform?usp=sharing&ouid=109398919092185628014";

    void Start()
    {
        Livello5Manager[] managerSulLivello = GetComponents<Livello5Manager>();
        if (managerSulLivello.Length > 0 && managerSulLivello[0] != this) return;

        ImpostaImmagineFinaleLingua();
        MenuManager.ConfiguraTestoAccessibilitaCompatto(testoStatistiche);
        MenuManager.ConfiguraTestoAccessibilitaCompatto(testoAchievement);
        if (testoStatistiche != null) testoStatistiche.text = "";
        if (testoAchievement != null && testoAchievement != testoStatistiche) testoAchievement.text = "";
        if (pannelloAchievement != null)
            pannelloAchievement.SetActive(testoAchievement == testoStatistiche);
        if (bottoneTornaMenu != null) bottoneTornaMenu.onClick.AddListener(TornaAlMenu);
        gameObject.AddComponent<ClassificaOnline>().Inizializza(bottoneTornaMenu);
        if (bottoneTornaMenu != null)
        {
            crediti = new CreditiFinali(bottoneTornaMenu);
            Transform form = bottoneTornaMenu.transform.parent.Find("Form");
            bottoneForm = form != null ? form.GetComponent<Button>() : null;
            if (bottoneForm == null)
                Debug.LogError("La scena Fine deve contenere il bottone Form.", this);
#if UNITY_WEBGL && !UNITY_EDITOR
            else
            {
                CreaStatoForm();
                bottoneForm.interactable = false;
                MostraStatoForm("Preparazione dello screenshot...", "Preparing the screenshot...");
            }
#endif
        }
        StartCoroutine(MostraRisultatiAnimati());
        // Avvia il fade-in morbido da schermo nero appena entri nel LV5
        if (pannelloTransizione != null) StartCoroutine(EffettoFadeIn());
    }

    IEnumerator MostraRisultatiAnimati()
    {
        string reportStatistiche = GameLocalization.TraduciSeNecessario(GameAnalytics.OttieniReportFinale());
        yield return StartCoroutine(MostraTestoProgressivamente(testoStatistiche, reportStatistiche));

        if (pannelloAchievement != null)
        {
            pannelloAchievement.SetActive(true);
            pannelloAchievement.transform.localScale = Vector3.one * 0.82f;
            yield return StartCoroutine(EffettoCelebrazioneDiscreta(pannelloAchievement.transform));
        }

        if (testoAchievement != null && testoAchievement != testoStatistiche)
        {
            string reportAchievement = GameLocalization.TraduciSeNecessario(GameAnalytics.OttieniReportAchievementFinale());
            yield return StartCoroutine(MostraTestoProgressivamente(testoAchievement, reportAchievement));
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        if (bottoneForm != null) yield return StartCoroutine(PreparaScreenshot());
#endif
    }

    void ImpostaImmagineFinaleLingua()
    {
        Image[] immagini = FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Image immagineItaliana = null;
        Image immagineInglese = null;
        foreach (Image immagine in immagini)
        {
            if (immagine.gameObject.scene != gameObject.scene)
                continue;

            if (immagine.gameObject.name == "FineIt")
                immagineItaliana = immagine;
            else if (immagine.gameObject.name == "FineEng")
                immagineInglese = immagine;
        }

        if (immagineItaliana == null || immagineInglese == null)
        {
            Debug.LogError("La scena Fine deve contenere le immagini UI FineIt e FineEng.", this);
            return;
        }

        bool inglese = GameLocalization.IngleseAttivo;
        immagineItaliana.gameObject.SetActive(!inglese);
        immagineInglese.gameObject.SetActive(inglese);
    }

    IEnumerator MostraTestoProgressivamente(TextMeshProUGUI testo, string contenuto)
    {
        if (testo == null) yield break;

        testo.text = contenuto;
        testo.maxVisibleCharacters = 0;
        testo.ForceMeshUpdate();
        int caratteriTotali = testo.textInfo.characterCount;
        for (int carattere = 1; carattere <= caratteriTotali; carattere++)
        {
            testo.maxVisibleCharacters = carattere;
            yield return new WaitForSeconds(0.018f);
        }

        testo.maxVisibleCharacters = int.MaxValue;
    }

    IEnumerator EffettoCelebrazioneDiscreta(Transform pannello)
    {
        if (pannello == null) yield break;

        Vector3 scalaFinale = Vector3.one;
        float tempo = 0f;
        const float durata = 0.42f;
        while (tempo < durata)
        {
            tempo += Time.deltaTime;
            float t = Mathf.Clamp01(tempo / durata);
            float scala = t < 0.7f
                ? Mathf.Lerp(0.82f, 1.04f, t / 0.7f)
                : Mathf.Lerp(1.04f, 1f, (t - 0.7f) / 0.3f);
            pannello.localScale = scalaFinale * scala;
            yield return null;
        }

        pannello.localScale = scalaFinale;
    }

    // ==========================================
    // AZIONI DEI BOTTONI
    // ==========================================

    public void ApriFormTesi()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (screenshotStatistiche == null)
        {
            if (!preparazioneScreenshot) StartCoroutine(PreparaScreenshot());
            return;
        }

        int risultato = ScreenshotStatistiche.ScaricaEApriForm(screenshotStatistiche, UrlForm);
        if (risultato == 0)
            MostraStatoForm("Controlla i download e allega il PNG al Form.", "Check your downloads and attach the PNG to the form.");
        else if (risultato == 2)
            MostraStatoForm("Popup bloccato: abilitalo e premi di nuovo FORM.", "Pop-up blocked: allow it and press FORM again.");
        else
            MostraStatoForm("Download non riuscito: controlla il browser e riprova.", "Download failed: check your browser and try again.");
#else
        Application.OpenURL(UrlForm);
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    void CreaStatoForm()
    {
        GameObject oggetto = new GameObject("StatoScreenshot", typeof(RectTransform), typeof(TextMeshProUGUI));
        oggetto.transform.SetParent(bottoneTornaMenu.transform.parent, false);
        RectTransform area = (RectTransform)oggetto.transform;
        area.anchorMin = area.anchorMax = new Vector2(0.5f, 0.5f);
        area.anchoredPosition = new Vector2(0f, -215f);
        area.sizeDelta = new Vector2(680f, 44f);
        statoForm = oggetto.GetComponent<TextMeshProUGUI>();
        statoForm.fontSize = 21f;
        statoForm.enableAutoSizing = true;
        statoForm.fontSizeMin = 14f;
        statoForm.fontSizeMax = 21f;
        statoForm.alignment = TextAlignmentOptions.Center;
        statoForm.raycastTarget = false;
        MenuManager.ConfiguraTestoDinamico(statoForm);
    }

    void MostraStatoForm(string italiano, string inglese)
    {
        if (statoForm != null) statoForm.text = GameLocalization.IngleseAttivo ? inglese : italiano;
    }

    IEnumerator PreparaScreenshot()
    {
        preparazioneScreenshot = true;
        bottoneForm.interactable = false;
        MostraStatoForm("Preparazione dello screenshot...", "Preparing the screenshot...");
        Transform classifica = bottoneTornaMenu.transform.parent.Find("Classifica");
        while ((crediti != null && crediti.Aperti) || (classifica != null && classifica.gameObject.activeInHierarchy))
            yield return null;
        yield return new WaitForEndOfFrame();

        try
        {
            screenshotStatistiche = ScreenshotStatistiche.Cattura(
                testoStatistiche != null ? testoStatistiche.transform.parent as RectTransform : null,
                pannelloAchievement != null ? pannelloAchievement.transform as RectTransform : null);
            MostraStatoForm("Premi FORM, poi allega il PNG scaricato.", "Press FORM, then attach the downloaded PNG.");
        }
        catch (System.ArgumentException eccezione)
        {
            Debug.LogError("Screenshot statistiche: " + eccezione.Message, this);
            MostraStatoForm("Screenshot non disponibile: premi FORM per riprovare.", "Screenshot unavailable: press FORM to retry.");
        }
        catch (UnityException eccezione)
        {
            Debug.LogError("Screenshot statistiche: " + eccezione.Message, this);
            MostraStatoForm("Screenshot non disponibile: premi FORM per riprovare.", "Screenshot unavailable: press FORM to retry.");
        }
        preparazioneScreenshot = false;
        bottoneForm.interactable = true;
    }
#endif

    // Collega questo al bottone "TORNA AL MENU"
    public void TornaAlMenu()
    {
        StartCoroutine(EffettoFadeMenu());
    }

    // ==========================================
    // EFFETTI VISIVI (FADE)
    // ==========================================

    IEnumerator EffettoFadeIn()
    {
        if (pannelloTransizione != null)
        {
            pannelloTransizione.gameObject.SetActive(true);
            pannelloTransizione.raycastTarget = true;
            pannelloTransizione.color = new Color(0f, 0f, 0f, 1f); // Parte tutto nero

            float durataFade = 2.0f;
            float tempoInizio = Time.time;

            while (Time.time < tempoInizio + durataFade)
            {
                float t = (Time.time - tempoInizio) / durataFade;
                pannelloTransizione.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01(t));
                yield return null;
            }

            pannelloTransizione.color = new Color(0f, 0f, 0f, 0f);
            pannelloTransizione.raycastTarget = false;
            pannelloTransizione.gameObject.SetActive(false);
        }
    }

    IEnumerator EffettoFadeMenu()
    {
        if (pannelloTransizione != null)
        {
            pannelloTransizione.gameObject.SetActive(true);
            pannelloTransizione.raycastTarget = true;
            pannelloTransizione.color = new Color(0f, 0f, 0f, 0f);

            float durataFade = 1.5f;
            float tempoInizio = Time.time;

            while (Time.time < tempoInizio + durataFade)
            {
                float t = (Time.time - tempoInizio) / durataFade;
                pannelloTransizione.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t));
                yield return null;
            }
            pannelloTransizione.color = new Color(0f, 0f, 0f, 1f); // Torna tutto nero
        }

        yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene("Menu"); // Torna alla scrivania iniziale
    }
}