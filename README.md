# Križanke — Fast Slovenian Crossword Generator & Solver (C# / .NET)

A fast Slovenian crossword (*križanke*) generator and constraint solver originally built in **February 2014** and revived in **2026** to run 100% offline using the **Sloleks 3.1** morphological lexicon.

---

### ✨ Key Features
* **Sub-Second Quad-Tree / Graph Dictionary Lookup:** Loads the Slovenian lexicon into an in-memory spatial/graph index (`Baza.cs`, `GraphNode.cs`, `Node.cs`), resolving multi-letter crossword intersection constraints (`Krizanka.cs`, `Kvadratek.cs`) in under a second.
* **2026 Offline Revival:** Originally fetched its dictionary from an online source in 2014; updated in 2026 to load `sloleks_words.txt` directly from disk with zero external network dependencies.

---

### 🚀 Building & Running

**Prerequisites:** .NET SDK / Visual Studio (or Mono on Linux).

```bash
dotnet run --project Krizanke.csproj
```

---

### 📚 Dictionary Attribution (Sloleks 3.1)

The bundled offline word list (`sloleks_words.txt`) is derived from the **Sloleks 3.1** Morphological Lexicon of Slovene, distributed via the **CLARIN.SI** repository under the **Creative Commons Attribution-ShareAlike 4.0 International (CC BY-SA 4.0)** license:

* **Source:** Čibej, J., Gantar, P., Dobrovoljc, K., Krek, S., Holozan, P., Erjavec, T., Romih, M., Arhar Holdt, Š., Kosem, I., & Robnik-Šikonja, M. (2022). *Morphological lexicon Sloleks 3.1*. Slovenian language resource repository CLARIN.SI.
* **License:** [CC BY-SA 4.0](https://creativecommons.org)

[![Donate with PayPal](https://img.shields.io/badge/Donate-PayPal-00457C?style=for-the-badge&logo=paypal&logoColor=white)](https://paypal.me/robertzagar)
