# RGB Color Library (C#)

Dieses Repository enthält eine C#-Bibliothek, die eine eigene `Color`-Klasse im Namespace `RGB` bereitstellt.  
Die Klasse speichert eine Farbe über vier Kanäle (Rot, Grün, Blau, Alpha), jeweils als `float` im Bereich `0` bis `1`.

## Projektstruktur

- `RGB/Color.cs` – Implementierung der Color-Klasse  
- `program00/Program.cs` – Beispiel zur Verwendung  
- `RGB.csproj` – Projektdatei der Bibliothek  
- `program00.csproj` – Projektdatei der Beispielanwendung  
- `workspace.sln` – Solution zum Öffnen in VS oder VS Code

## Die Color-Klasse

Die Klasse befindet sich im Namespace `RGB` und enthält vier Felder:

- `red`
- `green`
- `blue`
- `alpha`

Alle Felder sind `float` mit gültigem Wertebereich `0` bis `1`.

Der Alphakanal beschreibt die Deckkraft:

- `0` = komplett transparent  
- `1` = vollständig deckend

## Konstruktoren

Die Klasse bietet zwei Konstruktoren:

```csharp
new Color(r, g, b)
new Color(r, g, b, a)
