using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class ScreenshotStatistiche
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    static extern int ChronoScaricaEApriForm(byte[] dati, int lunghezza, string url);
#endif

    public static int ScaricaEApriForm(byte[] dati, string url)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return ChronoScaricaEApriForm(dati, dati.Length, url);
#else
        throw new PlatformNotSupportedException("Il download dello screenshot richiede WebGL.");
#endif
    }

    public static byte[] Cattura(RectTransform statistiche, RectTransform achievement)
    {
        if (statistiche == null || achievement == null)
            throw new ArgumentException("Pannelli delle statistiche o degli achievement non configurati.");

        Texture2D schermo = ScreenCapture.CaptureScreenshotAsTexture();
        if (schermo == null)
            throw new UnityException("Impossibile acquisire la schermata.");

        Texture2D risultato = null;
        try
        {
            RectInt prima = Rettangolo(statistiche, schermo.width, schermo.height);
            RectInt seconda = Rettangolo(achievement, schermo.width, schermo.height);
            const int margine = 12;
            int larghezza = prima.width + seconda.width + margine * 3;
            int altezza = Mathf.Max(prima.height, seconda.height) + margine * 2;
            risultato = new Texture2D(larghezza, altezza, TextureFormat.RGB24, false);
            Color[] sfondo = new Color[larghezza * altezza];
            for (int i = 0; i < sfondo.Length; i++) sfondo[i] = new Color(0.02f, 0.04f, 0.06f);
            risultato.SetPixels(sfondo);
            risultato.SetPixels(margine, altezza - margine - prima.height, prima.width, prima.height,
                schermo.GetPixels(prima.x, prima.y, prima.width, prima.height));
            risultato.SetPixels(margine * 2 + prima.width, altezza - margine - seconda.height, seconda.width, seconda.height,
                schermo.GetPixels(seconda.x, seconda.y, seconda.width, seconda.height));
            risultato.Apply();
            byte[] png = risultato.EncodeToPNG();
            if (png == null || png.Length == 0)
                throw new UnityException("Impossibile creare il PNG delle statistiche.");
            return png;
        }
        finally
        {
            UnityEngine.Object.Destroy(schermo);
            if (risultato != null) UnityEngine.Object.Destroy(risultato);
        }
    }

    public static RectInt Rettangolo(RectTransform pannello, int larghezza, int altezza)
    {
        if (pannello == null) throw new ArgumentException("Pannello non configurato.");

        Canvas canvas = pannello.GetComponentInParent<Canvas>();
        Camera camera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        Vector3[] angoli = new Vector3[4];
        pannello.GetWorldCorners(angoli);
        Vector2 min = RectTransformUtility.WorldToScreenPoint(camera, angoli[0]);
        Vector2 max = RectTransformUtility.WorldToScreenPoint(camera, angoli[2]);
        return RitaglioSchermo(min, max, Screen.width, Screen.height, larghezza, altezza);
    }

    public static RectInt RitaglioSchermo(Vector2 min, Vector2 max, int schermoLarghezza, int schermoAltezza, int larghezza, int altezza)
    {
        if (larghezza <= 0 || altezza <= 0 || schermoLarghezza <= 0 || schermoAltezza <= 0)
            throw new ArgumentException("Dimensioni dello screenshot non valide.");
        float scalaX = (float)larghezza / schermoLarghezza;
        float scalaY = (float)altezza / schermoAltezza;
        int xMin = Mathf.FloorToInt(min.x * scalaX);
        int yMin = Mathf.FloorToInt(min.y * scalaY);
        int xMax = Mathf.CeilToInt(max.x * scalaX);
        int yMax = Mathf.CeilToInt(max.y * scalaY);
        if (xMin < 0 || yMin < 0 || xMax > larghezza || yMax > altezza || xMax <= xMin || yMax <= yMin)
            throw new ArgumentException("Un pannello delle statistiche non è interamente visibile.");
        return new RectInt(xMin, yMin, xMax - xMin, yMax - yMin);
    }
}
