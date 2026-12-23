using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CreditiFinali
{
    readonly GameObject pannello;
    readonly RectTransform contenuto;
    float altezzaContenuto;

    public bool Aperti => pannello.activeSelf;

    static string Lingua(string italiano, string inglese) => GameLocalization.IngleseAttivo ? inglese : italiano;

    public CreditiFinali(Button modello)
    {
        Transform canvas = modello.transform.parent;
        Button apri = Object.Instantiate(modello, canvas);
        apri.name = "BottoneCrediti";
        apri.transform.SetSiblingIndex(modello.transform.GetSiblingIndex());
        apri.onClick = new Button.ButtonClickedEvent();
        RectTransform areaBottone = (RectTransform)apri.transform;
        areaBottone.anchorMin = areaBottone.anchorMax = new Vector2(0.5f, 0.5f);
        areaBottone.anchoredPosition = new Vector2(0f, -380f);
        ImpostaEtichetta(apri, Lingua("CREDITI", "CREDITS"));

        pannello = new GameObject("Crediti", typeof(RectTransform), typeof(Image));
        pannello.transform.SetParent(canvas, false);
        RectTransform area = (RectTransform)pannello.transform;
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = area.offsetMax = Vector2.zero;
        pannello.GetComponent<Image>().color = Color.black;

        TextMeshProUGUI titolo = CreaTesto(pannello.transform, "Titolo", 30f);
        titolo.text = Lingua("CREDITI", "CREDITS");
        titolo.alignment = TextAlignmentOptions.Center;
        RectTransform areaTitolo = titolo.rectTransform;
        areaTitolo.anchorMin = new Vector2(0.05f, 0.9f);
        areaTitolo.anchorMax = new Vector2(0.95f, 0.99f);
        areaTitolo.offsetMin = areaTitolo.offsetMax = Vector2.zero;

        GameObject vista = new GameObject("ElencoFonti", typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
        vista.transform.SetParent(pannello.transform, false);
        RectTransform areaVista = (RectTransform)vista.transform;
        areaVista.anchorMin = new Vector2(0.08f, 0.13f);
        areaVista.anchorMax = new Vector2(0.92f, 0.89f);
        areaVista.offsetMin = areaVista.offsetMax = Vector2.zero;
        vista.GetComponent<Image>().color = Color.clear;

        GameObject lista = new GameObject("Contenuto", typeof(RectTransform));
        lista.transform.SetParent(vista.transform, false);
        contenuto = (RectTransform)lista.transform;
        contenuto.anchorMin = new Vector2(0f, 1f);
        contenuto.anchorMax = new Vector2(1f, 1f);
        contenuto.pivot = new Vector2(0.5f, 1f);
        contenuto.anchoredPosition = Vector2.zero;
        ScrollRect scroll = vista.GetComponent<ScrollRect>();
        scroll.viewport = areaVista;
        scroll.content = contenuto;
        scroll.horizontal = false;
        scroll.scrollSensitivity = 35f;
        scroll.movementType = ScrollRect.MovementType.Clamped;

        AggiungiTesto(Lingua("Scorri per leggere", "Scroll to read"), 58f);
        AggiungiTesto(Lingua("AUTORE\nFrancesco Caldarelli", "AUTHOR\nFrancesco Caldarelli"), 100f);
        AggiungiTesto(Lingua("SUPERVISORE\nFabrizio Fornari", "SUPERVISOR\nFabrizio Fornari"), 100f);
        AggiungiTesto(Lingua("IMMAGINI GENERATE CON L'IA\nGemini", "AI-GENERATED IMAGES\nGemini"), 120f);
        AggiungiTesto(Lingua("FONTI DI APPROFONDIMENTO STORICO", "HISTORICAL REFERENCES"), 50f);
        AggiungiFonte("ENIAC - University of Pennsylvania", "https://www.engineering.upenn.edu/about/history-heritage/eniac/");
        AggiungiFonte("Manchester Baby - University of Manchester", "https://curation.cs.manchester.ac.uk/digital60/www.digital60.org/birth/thebaby/index-2.html");
        AggiungiFonte(Lingua("BASIC e time-sharing - Dartmouth College", "BASIC and time-sharing - Dartmouth College"), "https://www.dartmouth.edu/basicfifty/basic.html");
        AggiungiFonte(Lingua("GOTO e programmazione strutturata - Edsger Dijkstra", "GOTO and structured programming - Edsger Dijkstra"), "https://www.dcs.gla.ac.uk/~pat/cpM/jchoco/nqueens/Goto-Harmful-Dijkstra.pdf");
        AggiungiFonte(Lingua("Java e Green Project - Computer History Museum", "Java and the Green Project - Computer History Museum"), "https://computerhistory.org/profile/james-gosling/");
        AggiungiFonte("Java Virtual Machine - Oracle", "https://docs.oracle.com/javase/specs/jvms/se21/html/jvms-1.html");
        AggiungiFonte(Lingua("IA generativa e istruzione - UNESCO", "Generative AI and education - UNESCO"), "https://www.unesco.org/en/articles/guidance-generative-ai-education-and-research");

        AggiungiTesto(Lingua("IMMAGINI: RITRATTI", "IMAGES: PORTRAITS"), 50f);
        AggiungiFonte("Grace Hopper - James S. Davis / U.S. Navy", "https://commons.wikimedia.org/wiki/File:Grace_Hopper.jpg");
        AggiungiFonte("Margaret Hamilton - NASA", "https://commons.wikimedia.org/wiki/File:Margaret_Hamilton_1989.jpg");
        AggiungiFonte("Katherine Johnson - NASA / Adam Cuerden", "https://commons.wikimedia.org/wiki/File:Katherine_Johnson_at_NASA,_in_1966.jpg");

        AggiungiTesto(Lingua("IMMAGINI DI PERIODO: RIFERIMENTI INDICATI NEL PROGETTO",
            "PERIOD IMAGES: REFERENCES LISTED IN THE PROJECT"), 62f);
        AggiungiTesto(Lingua(
            "Anni 40: toscodata. Anni 60: Delcampe Blog. Anni 90: Fastweb. Presente: messaanuovo.it.\nPagine originali, autori e licenze non verificati.",
            "1940s: toscodata. 1960s: Delcampe Blog. 1990s: Fastweb. Present: messaanuovo.it.\nOriginal pages, authors and licences have not been verified."), 104f);
        AggiungiTesto(Lingua("Altre immagini del gioco: provenienza e licenza non documentate nel progetto.",
            "Other game images: origin and licence are not documented in the project."), 70f);
        AggiungiTesto(Lingua("FONT DI ACCESSIBILITÀ", "ACCESSIBILITY FONT"), 50f);
        AggiungiFonte("OpenDyslexic", "https://opendyslexic.org/");
        contenuto.sizeDelta = new Vector2(0f, altezzaContenuto + 12f);

        Button chiudi = Object.Instantiate(modello, pannello.transform);
        chiudi.name = "BottoneChiudiCrediti";
        chiudi.onClick = new Button.ButtonClickedEvent();
        RectTransform areaChiudi = (RectTransform)chiudi.transform;
        areaChiudi.anchorMin = areaChiudi.anchorMax = new Vector2(0.5f, 0f);
        areaChiudi.anchoredPosition = new Vector2(0f, 55f);
        ImpostaEtichetta(chiudi, Lingua("CHIUDI", "CLOSE"));
        Outline contorno = chiudi.gameObject.AddComponent<Outline>();
        contorno.effectColor = Color.white;
        contorno.effectDistance = new Vector2(1f, -1f);
        chiudi.onClick.AddListener(() => pannello.SetActive(false));
        apri.onClick.AddListener(() =>
        {
            pannello.transform.SetAsLastSibling();
            pannello.SetActive(true);
            scroll.verticalNormalizedPosition = 1f;
        });
        pannello.SetActive(false);
    }

    static TextMeshProUGUI CreaTesto(Transform padre, string nome, float dimensione)
    {
        GameObject oggetto = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        oggetto.transform.SetParent(padre, false);
        TextMeshProUGUI testo = oggetto.GetComponent<TextMeshProUGUI>();
        testo.fontSize = dimensione;
        testo.enableAutoSizing = true;
        testo.fontSizeMin = 14f;
        testo.fontSizeMax = dimensione;
        testo.color = Color.white;
        testo.raycastTarget = false;
        MenuManager.ConfiguraTestoDinamico(testo);
        return testo;
    }

    static void ImpostaEtichetta(Button bottone, string valore)
    {
        TextMeshProUGUI testo = bottone.GetComponentInChildren<TextMeshProUGUI>(true);
        if (testo == null) return;
        testo.text = valore;
        testo.enableAutoSizing = true;
        testo.fontSize = 20f;
        testo.fontSizeMin = 12f;
        testo.fontSizeMax = 20f;
        testo.color = Color.white;
        testo.alignment = TextAlignmentOptions.Center;
        testo.margin = new Vector4(8f, 4f, 8f, 4f);
        Image sfondo = bottone.GetComponent<Image>();
        if (sfondo != null) sfondo.color = Color.black;
        MenuManager.ConfiguraTestoDinamico(testo);
    }

    RectTransform NuovaRiga(float altezza)
    {
        GameObject oggetto = new GameObject("Riga", typeof(RectTransform));
        oggetto.transform.SetParent(contenuto, false);
        RectTransform riga = (RectTransform)oggetto.transform;
        riga.anchorMin = new Vector2(0f, 1f);
        riga.anchorMax = new Vector2(1f, 1f);
        riga.pivot = new Vector2(0.5f, 1f);
        riga.anchoredPosition = new Vector2(0f, -altezzaContenuto);
        riga.sizeDelta = new Vector2(-20f, altezza);
        altezzaContenuto += altezza;
        return riga;
    }

    void AggiungiTesto(string valore, float altezza)
    {
        RectTransform riga = NuovaRiga(altezza);
        TextMeshProUGUI testo = CreaTesto(riga, "Testo", 23f);
        testo.text = valore;
        testo.alignment = TextAlignmentOptions.Center;
        testo.rectTransform.anchorMin = Vector2.zero;
        testo.rectTransform.anchorMax = Vector2.one;
        testo.rectTransform.offsetMin = new Vector2(10f, 2f);
        testo.rectTransform.offsetMax = new Vector2(-10f, -2f);
    }

    void AggiungiFonte(string etichetta, string url)
    {
        AggiungiTesto(etichetta + "\n" + url, 120f);
    }
}