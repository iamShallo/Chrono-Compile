using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public sealed class ClassificaOnline : MonoBehaviour
{
    const string Url = "https://awojkqztkbtgkuwqxvuz.supabase.co";
    const string ChiavePubblica = "sb_publishable_-SNv8XAAyK6PsRl_FrFwHg_afQz_wwa";
    const string ChiaveSessione = "classifica_refresh_token";
    [Serializable] class Sessione { public string access_token; public string refresh_token; }
    [Serializable] class Credenziali { public string refresh_token; }
    [Serializable] class Risultato
    {
        public int p_errori;
        public int p_aiuti;
        public int p_secondi;
        public int p_achievement;
        public int p_validi;
    }
    [Serializable] class Riga
    {
        public int posizione;
        public string nickname;
        public int errori;
        public int aiuti;
        public int secondi;
        public int achievement;
        public int validi;
        public int punti_errori;
        public int punti_aiuti;
        public int punti_tempo;
        public int punti_achievement;
        public int punteggio;
        public bool mia;
    }
    [Serializable] class Righe { public Riga[] righe; }

    GameObject pannello;
    TextMeshProUGUI testo;
    TextMeshProUGUI stato;
    Risultato risultato;
    bool occupato;
    string accessToken;

    public void Inizializza(Button modello)
    {
        if (modello == null)
        {
            Debug.LogError("Classifica: bottone del menu non configurato.", this);
            return;
        }

        if (GameAnalytics.TuttiLivelliCompletati())
            risultato = new Risultato {
                p_errori = GameAnalytics.erroriTotali,
                p_aiuti = GameAnalytics.aiutiUsati,
                p_secondi = Mathf.Max(1, Mathf.FloorToInt(Time.time - GameAnalytics.tempoInizioPartita)),
                p_achievement = GameAnalytics.ContaAchievement(),
                p_validi = GameAnalytics.ContaAchievementValidiClassifica()
            };

        Transform canvas = modello.transform.parent;
        Button bottone = Instantiate(modello, canvas);
        bottone.name = "BottoneClassifica";
        bottone.onClick = new Button.ButtonClickedEvent();
        RectTransform rettangolo = (RectTransform)bottone.transform;
        rettangolo.anchorMin = rettangolo.anchorMax = new Vector2(0.5f, 0f);
        rettangolo.anchoredPosition = new Vector2(0f, 45f);
        TextMeshProUGUI etichetta = bottone.GetComponentInChildren<TextMeshProUGUI>(true);
        if (etichetta != null) etichetta.text = Lingua("CLASSIFICA", "LEADERBOARD");
        bottone.onClick.AddListener(Apri);

        GameObject sfondo = new GameObject("Classifica", typeof(RectTransform), typeof(Image));
        pannello = sfondo;
        sfondo.transform.SetParent(canvas, false);
        RectTransform area = (RectTransform)sfondo.transform;
        area.anchorMin = new Vector2(0.12f, 0.1f);
        area.anchorMax = new Vector2(0.88f, 0.9f);
        area.offsetMin = area.offsetMax = Vector2.zero;
        sfondo.GetComponent<Image>().color = new Color(0.03f, 0.06f, 0.1f, 0.98f);

        GameObject testoOggetto = new GameObject("Risultati", typeof(RectTransform), typeof(TextMeshProUGUI));
        testoOggetto.transform.SetParent(sfondo.transform, false);
        RectTransform areaTesto = (RectTransform)testoOggetto.transform;
        areaTesto.anchorMin = new Vector2(0.03f, 0.16f);
        areaTesto.anchorMax = new Vector2(0.97f, 0.97f);
        areaTesto.offsetMin = areaTesto.offsetMax = Vector2.zero;
        testo = testoOggetto.GetComponent<TextMeshProUGUI>();
        testo.fontSize = 25;
        testo.enableAutoSizing = true;
        testo.fontSizeMin = 14;
        testo.fontSizeMax = 25;
        testo.alignment = TextAlignmentOptions.TopLeft;
        testo.raycastTarget = false;
        MenuManager.ConfiguraTestoAccessibilitaCompatto(testo);

        Button chiudi = Instantiate(modello, sfondo.transform);
        chiudi.name = "BottoneChiudiClassifica";
        chiudi.onClick = new Button.ButtonClickedEvent();
        RectTransform areaChiudi = (RectTransform)chiudi.transform;
        areaChiudi.anchorMin = areaChiudi.anchorMax = new Vector2(0.5f, 0f);
        areaChiudi.anchoredPosition = new Vector2(0f, 45f);
        TextMeshProUGUI etichettaChiudi = chiudi.GetComponentInChildren<TextMeshProUGUI>(true);
        if (etichettaChiudi != null) etichettaChiudi.text = Lingua("CHIUDI", "CLOSE");
        chiudi.onClick.AddListener(() => pannello.SetActive(false));
        pannello.SetActive(false);

        GameObject statoOggetto = new GameObject("StatoClassifica", typeof(RectTransform), typeof(TextMeshProUGUI));
        statoOggetto.transform.SetParent(canvas, false);
        RectTransform areaStato = (RectTransform)statoOggetto.transform;
        areaStato.anchorMin = areaStato.anchorMax = new Vector2(0.5f, 0f);
        areaStato.anchoredPosition = new Vector2(0f, 100f);
        areaStato.sizeDelta = new Vector2(800f, 40f);
        stato = statoOggetto.GetComponent<TextMeshProUGUI>();
        stato.fontSize = 20;
        stato.alignment = TextAlignmentOptions.Center;
        stato.raycastTarget = false;
        MenuManager.ConfiguraTestoAccessibilitaCompatto(stato);
        if (risultato != null) StartCoroutine(Aggiorna());
        else stato.text = Lingua("Completa tutti i livelli per pubblicare il risultato.", "Complete all levels to publish your result.");
    }

    static string Lingua(string italiano, string inglese) => GameLocalization.IngleseAttivo ? inglese : italiano;

    static bool LeggiJson<T>(string contenuto, out T valore) where T : class
    {
        try
        {
            valore = JsonUtility.FromJson<T>(contenuto);
            return valore != null;
        }
        catch (ArgumentException eccezione)
        {
            Debug.LogError("Risposta classifica non valida: " + eccezione.Message);
            valore = null;
            return false;
        }
    }

    void Apri()
    {
        pannello.SetActive(true);
        if (!occupato) StartCoroutine(Aggiorna());
    }

    void MostraRighe(Righe righe)
    {
        StringBuilder contenuto = new StringBuilder(Lingua("<b>CLASSIFICA</b>   |   PUNTEGGIO / 1000\n\n", "<b>LEADERBOARD</b>   |   SCORE / 1000\n\n"));
        if (righe.righe.Length == 0)
            contenuto.AppendLine(Lingua("Nessun risultato", "No results yet"));

        foreach (Riga riga in righe.righe)
        {
            string nome = riga.nickname + (riga.mia ? Lingua("  (tu: miglior partita)", "  (you: best game)") : "");
            contenuto.AppendLine($"<b>{riga.posizione}. {nome} — {riga.punteggio}/1000</b>");
            string dettagli = Lingua(
                $"Errori {riga.errori}: {riga.punti_errori} pt   |   Aiuti {riga.aiuti}: {riga.punti_aiuti} pt   |   Tempo {riga.secondi / 60}m {riga.secondi % 60:00}s: {riga.punti_tempo} pt   |   Achievement totali {riga.achievement}/{GameAnalytics.TotaleAchievement} (validi per punteggio {riga.validi}/19): {riga.punti_achievement} pt",
                $"Errors {riga.errori}: {riga.punti_errori} pts   |   Hints {riga.aiuti}: {riga.punti_aiuti} pts   |   Time {riga.secondi / 60}m {riga.secondi % 60:00}s: {riga.punti_tempo} pts   |   Total achievements {riga.achievement}/{GameAnalytics.TotaleAchievement} (eligible for points {riga.validi}/19): {riga.punti_achievement} pts");
            contenuto.AppendLine($"<size=80%>{dettagli}</size>");
        }
        testo.text = contenuto.ToString();
    }

    IEnumerator Richiesta(string percorso, string contenuto, string token, Action<string, string> completata)
    {
        using (UnityWebRequest richiesta = new UnityWebRequest(Url + percorso, "POST"))
        {
            richiesta.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(contenuto));
            richiesta.downloadHandler = new DownloadHandlerBuffer();
            richiesta.timeout = 20;
            richiesta.SetRequestHeader("Content-Type", "application/json");
            richiesta.SetRequestHeader("apikey", ChiavePubblica);
            richiesta.SetRequestHeader("Authorization", "Bearer " + (string.IsNullOrEmpty(token) ? ChiavePubblica : token));
            yield return richiesta.SendWebRequest();
            if (richiesta.result != UnityWebRequest.Result.Success)
                completata(null, richiesta.error + " (HTTP " + richiesta.responseCode + ")");
            else
                completata(richiesta.downloadHandler.text, null);
        }
    }

    IEnumerator Aggiorna()
    {
        if (occupato) yield break;
        occupato = true;
        testo.text = Lingua("Caricamento classifica...", "Loading leaderboard...");
        stato.text = Lingua("Invio risultato in corso...", "Submitting result...");
        string risposta = null;
        string errore = null;
        string refresh = PlayerPrefs.GetString(ChiaveSessione, "");
        string percorso = string.IsNullOrEmpty(refresh) ? "/auth/v1/signup" : "/auth/v1/token?grant_type=refresh_token";
        string dati = string.IsNullOrEmpty(refresh) ? "{}" : JsonUtility.ToJson(new Credenziali { refresh_token = refresh });
        yield return Richiesta(percorso, dati, null, (r, e) => { risposta = r; errore = e; });
        if (errore != null)
        {
            MostraErrore(errore);
            yield break;
        }
        if (!LeggiJson(risposta, out Sessione sessione) || string.IsNullOrEmpty(sessione.access_token) || string.IsNullOrEmpty(sessione.refresh_token))
        {
            MostraErrore("Risposta di autenticazione non valida.");
            yield break;
        }
        accessToken = sessione.access_token;
        PlayerPrefs.SetString(ChiaveSessione, sessione.refresh_token);
        PlayerPrefs.Save();
        if (risultato != null)
        {
            yield return Richiesta("/rest/v1/rpc/salva_risultato_chrono_v3", JsonUtility.ToJson(risultato), accessToken,
                (r, e) => { risposta = r; errore = e; });
            if (errore != null) { MostraErrore(errore); yield break; }
            stato.text = Lingua("Risultato inviato. In classifica compare la tua migliore partita.", "Result submitted. The leaderboard shows your best game.");
        }
        else stato.text = Lingua("Nessuna partita completa da pubblicare.", "No completed game to publish.");

        yield return Richiesta("/rest/v1/rpc/classifica_chrono_v2", "{}", accessToken,
            (r, e) => { risposta = r; errore = e; });
        if (errore != null) { MostraErrore(errore); yield break; }
        if (!LeggiJson("{\"righe\":" + risposta + "}", out Righe righe) || righe.righe == null)
        {
            MostraErrore("Risposta classifica non valida.");
            yield break;
        }
        MostraRighe(righe);
        occupato = false;
    }

    void MostraErrore(string dettaglio)
    {
        Debug.LogError("Classifica online: " + dettaglio, this);
        stato.text = Lingua("Classifica non disponibile: apri per riprovare.", "Leaderboard unavailable: open to retry.");
        testo.text = Lingua("Impossibile aggiornare la classifica. Chiudi e riapri per riprovare.", "Unable to update the leaderboard. Close and reopen to retry.");
        occupato = false;
    }
}
