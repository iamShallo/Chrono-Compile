mergeInto(LibraryManager.library, {
  ChronoScaricaEApriForm: function (dati, lunghezza, url) {
    try {
      var copia = HEAPU8.slice(dati, dati + lunghezza);
      var blob = new Blob([copia], { type: "image/png" });
      var indirizzo = URL.createObjectURL(blob);
      var link = document.createElement("a");
      link.href = indirizzo;
      link.download = "chrono-compile-statistiche.png";
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      setTimeout(function () { URL.revokeObjectURL(indirizzo); }, 60000);
      var form = window.open(UTF8ToString(url), "_blank");
      if (!form) return 2;
      form.opener = null;
      return 0;
    } catch (errore) {
      console.error("Impossibile scaricare lo screenshot o aprire il form:", errore);
      return 1;
    }
  }
});
