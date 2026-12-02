using NUnit.Framework;

public class PromptClassifierLivello4Tests
{
    [TestCase(Livello4Manager.StatoTask.Facile, "Somma due numeri", Livello4Manager.EsitoPromptLivello4.Valido)]
    [TestCase(Livello4Manager.StatoTask.Facile, "Aggiungi 2 valori", Livello4Manager.EsitoPromptLivello4.Valido)]
    [TestCase(Livello4Manager.StatoTask.Facile, "Somma numeri", Livello4Manager.EsitoPromptLivello4.RichiestaAmbigua)]
    [TestCase(Livello4Manager.StatoTask.Facile, "La sommaia di due numeri", Livello4Manager.EsitoPromptLivello4.NonRiconosciuto)]
    [TestCase(Livello4Manager.StatoTask.Media, "Dividi per zero e gestisci l'errore", Livello4Manager.EsitoPromptLivello4.Valido)]
    [TestCase(Livello4Manager.StatoTask.Media, "Esegui una divisione", Livello4Manager.EsitoPromptLivello4.GestioneErroreMancante)]
    [TestCase(Livello4Manager.StatoTask.Media, "Una divisibilità sicura", Livello4Manager.EsitoPromptLivello4.NonRiconosciuto)]
    [TestCase(Livello4Manager.StatoTask.Difficile, "Crea un ciclo for con limite 10", Livello4Manager.EsitoPromptLivello4.Valido)]
    [TestCase(Livello4Manager.StatoTask.Difficile, "Crea un ciclo for con un limite", Livello4Manager.EsitoPromptLivello4.LimiteQuantitativoMancante)]
    [TestCase(Livello4Manager.StatoTask.Facile, "Add two numbers: 5 and 3", Livello4Manager.EsitoPromptLivello4.Valido)]
    [TestCase(Livello4Manager.StatoTask.Facile, "Add some numbers", Livello4Manager.EsitoPromptLivello4.RichiestaAmbigua)]
    [TestCase(Livello4Manager.StatoTask.Media, "Divide 10 by zero and handle the error", Livello4Manager.EsitoPromptLivello4.Valido)]
    [TestCase(Livello4Manager.StatoTask.Media, "Divide 10 by 0", Livello4Manager.EsitoPromptLivello4.Valido)]
    [TestCase(Livello4Manager.StatoTask.Difficile, "Print numbers in a loop up to 10", Livello4Manager.EsitoPromptLivello4.Valido)]
    [TestCase(Livello4Manager.StatoTask.Difficile, "Crea una forma geometrica", Livello4Manager.EsitoPromptLivello4.NonRiconosciuto)]
    [TestCase(Livello4Manager.StatoTask.Difficile, "", Livello4Manager.EsitoPromptLivello4.NonRiconosciuto)]
    public void Valuta_RiconoscePromptValidiEAmbigui(
        Livello4Manager.StatoTask task,
        string prompt,
        Livello4Manager.EsitoPromptLivello4 esitoAtteso)
    {
        Assert.That(Livello4Manager.PromptClassifierLivello4.Valuta(task, prompt), Is.EqualTo(esitoAtteso));
    }

    [Test]
    public void EseguiCodicePythonDidattico_EsegueSommaConValoriDelCodice()
    {
        const string codice = "def somma(a, b):\n    return a + b\n\n\ndef main():\n    a = 12\n    b = 5\n    risultato = somma(a, b)\n    print(\"Risultato:\", a, \"+\", b, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";

        bool esito = Livello4Manager.EseguiCodicePythonDidattico(codice, out string output, out string errore);

        Assert.That(esito, Is.True);
        Assert.That(output, Is.EqualTo("Risultato: 12 + 5 = 17"));
        Assert.That(errore, Is.Null);
    }

    [Test]
    public void EseguiCodicePythonDidattico_GestisceDivisionePerZero()
    {
        const string codice = "def dividi(a, b):\n    try:\n        return a / b\n    except ZeroDivisionError:\n        return \"Errore: divisione per zero\"\n\n\ndef main():\n    numeratore = 10\n    denominatore = 0\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";

        bool esito = Livello4Manager.EseguiCodicePythonDidattico(codice, out string output, out string errore);

        Assert.That(esito, Is.True);
        Assert.That(output, Is.EqualTo("Risultato divisione: 10 / 0 = Errore: divisione per zero"));
        Assert.That(errore, Is.Null);
    }

    [Test]
    public void EseguiCodicePythonDidattico_RifiutaDivisionePerZeroSenzaGestione()
    {
        const string codice = "def dividi(a, b):\n    return a / b\n\n\ndef main():\n    numeratore = 10\n    denominatore = 0\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";

        bool esito = Livello4Manager.EseguiCodicePythonDidattico(codice, out string output, out string errore);

        Assert.That(esito, Is.False);
        Assert.That(output, Is.Null);
        Assert.That(errore, Is.EqualTo("ZeroDivisionError: division by zero"));
    }

    [Test]
    public void EseguiCodicePythonDidattico_EsegueIlCicloConLimite()
    {
        const string codice = "def main():\n    for i in range(3):\n        print(\"Elaborazione:\", i)\n    print(\"Ciclo terminato correttamente.\")\n\n\nif __name__ == \"__main__\":\n    main()";

        bool esito = Livello4Manager.EseguiCodicePythonDidattico(codice, out string output, out string errore);

        Assert.That(esito, Is.True);
        Assert.That(output, Is.EqualTo("Elaborazione: 0\nElaborazione: 1\nElaborazione: 2\nCiclo terminato correttamente."));
        Assert.That(errore, Is.Null);
    }

    [Test]
    public void EseguiCodicePythonDidattico_StampaDivisioneConValorePython()
    {
        const string codice = "def dividi(a, b):\n    return a / b\n\n\ndef main():\n    numeratore = 10\n    denominatore = 4\n    risultato = dividi(numeratore, denominatore)\n    print(\"Risultato divisione:\", numeratore, \"/\", denominatore, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";

        bool esito = Livello4Manager.EseguiCodicePythonDidattico(codice, out string output, out string errore);

        Assert.That(esito, Is.True);
        Assert.That(output, Is.EqualTo("Risultato divisione: 10 / 4 = 2.5"));
        Assert.That(errore, Is.Null);
    }

    [Test]
    public void EseguiCodicePythonDidattico_BloccaCicloSenzaLimite()
    {
        const string codice = "def main():\n    while True:\n        print(\"Ciclo in esecuzione...\")\n\n\nif __name__ == \"__main__\":\n    main()";

        bool esito = Livello4Manager.EseguiCodicePythonDidattico(codice, out string output, out string errore);

        Assert.That(esito, Is.False);
        Assert.That(output, Is.Null);
        Assert.That(errore, Does.Contain("ciclo senza limite"));
    }

    [Test]
    public void EseguiCodicePythonDidattico_RifiutaCodiceFuoriDalSottoinsieme()
    {
        bool esito = Livello4Manager.EseguiCodicePythonDidattico("import os\nos.system('echo test')", out string output, out string errore);

        Assert.That(esito, Is.False);
        Assert.That(output, Is.Null);
        Assert.That(errore, Does.Contain("non supportato"));
    }

    [Test]
    public void EseguiCodicePythonDidattico_RifiutaCodiceIncompletoConErrore()
    {
        const string codice = "def somma(a, b):\n    return a +\n\n\ndef main():\n    a = 5\n    b = 3\n    risultato = somma(a, b)\n    print(\"Risultato:\", a, \"+\", b, \"=\", risultato)\n\n\nif __name__ == \"__main__\":\n    main()";

        bool esito = Livello4Manager.EseguiCodicePythonDidattico(codice, out string output, out string errore);

        Assert.That(esito, Is.False);
        Assert.That(output, Is.Null);
        Assert.That(errore, Does.Contain("Errore di sintassi"));
    }
}
