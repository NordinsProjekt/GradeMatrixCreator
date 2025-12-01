# Viktigt: Var config.json ligger och hur den används

## Problem: Vilken config.json används?

### Svar: Den i PROJEKT-MAPPEN, inte debug-mappen!

```
GradeMatrixCreator/
??? config.json                 ? DENNA ANVÄNDS! ?
??? Program.cs
??? bin/
    ??? Debug/
        ??? net9.0/
            ??? config.json     ? Denna är en KOPIA ?
```

## Varför?

I `Program.cs` står det:

```csharp
.SetBasePath(Directory.GetCurrentDirectory())  // ? Där du KÖR programmet från
.AddJsonFile("config.json", optional: false)
```

När du kör `dotnet run` från projektmappen, läser programmet `config.json` från **den mappen**.

## Rätt sätt att ändra konfiguration:

### ? FEL (fungerar inte):
1. Öppna `bin/Debug/net9.0/config.json`
2. Redigera den
3. Kör programmet
4. **Fungerar inte!** Filen kopieras över vid nästa build

### ? RÄTT:
1. Öppna `GradeMatrixCreator/config.json` (i projektets rot)
2. Redigera den
3. Kör `dotnet build` (valfritt, om du vill se ändringarna i debug-mappen)
4. Kör `dotnet run --project GradeMatrixCreator`
5. **Fungerar!**

## Enklaste sättet att hitta rätt fil:

I Visual Studio:
1. Högerklicka på `config.json` i Solution Explorer
2. Välj "Open Containing Folder"
3. Redigera DEN filen

Eller använd sökvägen:
```
C:\Clones\School\GradeMatrixCreator\GradeMatrixCreator\config.json
```

## Hur config.json kopieras:

Din `.csproj` innehåller (eller borde innehålla):

```xml
<ItemGroup>
  <None Update="config.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

Detta betyder:
- **Source**: `GradeMatrixCreator/config.json`
- **Destination**: `bin/Debug/net9.0/config.json`
- **När**: Vid varje build
- **Hur**: Kopiera om källfilen är nyare

## Din nuvarande config.json:

```json
{
  "StudentsFile": "TestData/students.txt",
  "OutputType": "LocalExcel",
  "OutputPath": "Output/Bedomningsmatris",
  "Courses": [
    {
      "RequirementsFile": "TestData/requirements.txt",
      "Assessments": [
        "Labb 1 - Kiosk meny",
        "Labb 2 - Villkor och loopar",
        "Labb 3 - Metoder och funktioner",
        "Projektarbete",
        "Slutprov"
      ]
    }
  ]
}
```

Detta ger:
- ? **1 kurs** (Programmering 1 från requirements.txt)
- ? **5 assessments** (Labb 1-3, Projekt, Slutprov)
- ? **Kontinuerlig numrering** (K01, K02, K03, K04, F05, F06... Ko10, Ko11, Ko12)

## Förväntat resultat i Excel:

```
Kurs | Kod  | Krav                                    | Labb 1 | Labb 2 | Labb 3 | Projekt | Slutprov
-----|------|-----------------------------------------|--------|--------|--------|---------|----------
PRRPRR01 - Programmering 1
     | K01  | Eleven kan redogöra för...              |        |        |        |         |
     | K02  | Eleven kan förklara...                  |        |        |        |         |
     | K03  | Eleven kan beskriva...                  |        |        |        |         |
     | K04  | Eleven kan redogöra för loopar...       |        |        |        |         |
     | F05  | Eleven kan skriva enkla program...      |        |        |        |         |
     | F06  | Eleven kan använda variabler...         |        |        |        |         |
     | F07  | Eleven kan implementera villkorssatser  |        |        |        |         |
     | F08  | Eleven kan implementera loopar          |        |        |        |         |
     | F09  | Eleven kan felsöka...                   |        |        |        |         |
     | Ko10 | Eleven kan självständigt planera...     |        |        |        |         |
     | Ko11 | Eleven kan bedöma och välja...          |        |        |        |         |
     | Ko12 | Eleven kan reflektera över...           |        |        |        |         |
```

Observera:
- **F05** börjar från 5 (inte F01)! ?
- **Ko10** börjar från 10 (inte Ko01)! ?

## Felsökning:

### Om du fortfarande ser två kurser:
1. Kontrollera att du redigerar rätt fil: `GradeMatrixCreator/config.json`
2. Kör `dotnet clean` och sedan `dotnet build`
3. Kör programmet igen

### Om numreringen börjar om (F01 istället för F05):
1. Du kör gammal kod
2. Kör `dotnet clean`
3. Kör `dotnet build`
4. Kör `dotnet run --project GradeMatrixCreator`

### Om svenska tecken ser konstiga ut:
1. Kontrollera att `config.json` är sparad med UTF-8 encoding
2. I VS Code: Se längst ner till höger, ska stå "UTF-8"
3. I Visual Studio: File > Advanced Save Options > Encoding: UTF-8

## Sammanfattning:

?? **Redigera alltid**: `GradeMatrixCreator/config.json`  
?? **Aldrig redigera**: `bin/Debug/net9.0/config.json`  
?? **Kör från**: Projektets rotmapp med `dotnet run`  
?? **Vid problem**: `dotnet clean && dotnet build && dotnet run`
