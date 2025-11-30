# Bedömningsmatris Generator

Ett verktyg för att automatiskt skapa bedömningsmatriser baserat på elever, kunskapskrav och examinationer.

## ? Funktioner

- ? **Lokala Excel-filer** - Skapar .xlsx-filer direkt på din dator (ingen molnintegration krävs!)
- ? **Automatisk parsning** - Läser kursnamn, kurskod och krav från textfiler
- ? **Enkel konfiguration** - Kursinformation läses från requirement-filerna med `##`
- ? **Automatisk numrering** - K01, K02... F01, F02... Ko01, Ko02...
- ? **Svenska tecken** - Perfekt stöd för å, ä, ö med UTF-8
- ? **Multi-kurs support** - Flera kurser per elev i samma flik
- ? **Professionell formatering** - Färger, ramar, fryst header
- ? **Flexibel output** - Excel, LibreOffice eller Google Sheets (valfritt)
- ? **22 enhetstester** - Vältestad kod med xUnit

## ?? Snabbstart

### 1. Installera .NET 9.0

Ladda ner från: https://dotnet.microsoft.com/download/dotnet/9.0

### 2. Klona eller ladda ner projektet

```bash
git clone <repository-url>
cd GradeMatrixCreator
```

### 3. Skapa dina filer

#### Elevlista (students.txt)
Ett namn per rad:
```
Anna Andersson
Bengt Bengtsson
Cecilia Carlsson
```

#### Kunskapskrav (requirements.txt)

**Nytt format med `##` för kursnamn!**

```
## PRRPRR01 - Programmering 1

#Kunskap
Eleven kan redogöra för grundläggande programmeringskoncept
Eleven kan förklara skillnaden mellan olika datatyper

#Färdigheter
Eleven kan skriva enkla program i C#
Eleven kan använda variabler och datatyper korrekt

#Kompetenser
Eleven kan självständigt planera ett programmeringsprojekt
Eleven kan bedöma och välja lämpliga programmeringslösningar
```

**Format:**
- `##` = Kursnamn och kurskod (format: `KURSKOD - Kursnamn` eller bara `Kursnamn`)
- `#` = Kategori (Kunskap, Färdigheter, Kompetenser)
- Ett krav per rad under varje kategori

### 4. Konfigurera (config.json)

**Superenkel konfiguration!** Kursnamn läses automatiskt från filerna.

```json
{
  "StudentsFile": "TestData/students.txt",
  "OutputType": "LocalExcel",
  "OutputPath": "Output/Bedomningsmatris",
  "Courses": [
    {
      "RequirementsFile": "TestData/requirements.txt",
      "Assessments": [
        "Labb 1 - Grundläggande programmering",
        "Labb 2 - Villkor och loopar",
        "Projektarbete"
      ]
    }
  ]
}
```

### 5. Kör programmet

```bash
dotnet run --project GradeMatrixCreator
```

**Output:**
```
=== Bedömningsmatris Generator ===

Output type: LocalExcel
Output path: Output/Bedomningsmatris
Loaded 6 students
Loaded 2 courses
Created output directory: Output
Spreadsheet created successfully!
File location: C:\...\Output\Bedomningsmatris.xlsx

? Success!
```

### 6. Öppna filen

Excel-filen finns i `Output/Bedomningsmatris.xlsx` och kan öppnas med:
- **Microsoft Excel**
- **LibreOffice Calc**
- **Google Sheets** (importera via File > Import)

## ?? Resultat

Varje elevflik innehåller en formaterad matris:

| Kurs | Kod | Krav | Labb 1 | Labb 2 | Projekt | Slutprov |
|------|-----|------|--------|--------|---------|----------|
| **PRRPRR01 - Programmering 1** ||||||||
| | K01 | Eleven kan redogöra för... | | | | |
| | K02 | Eleven kan förklara... | | | | |
| | F01 | Eleven kan skriva... | | | | |
| | Ko01 | Eleven kan planera... | | | | |
| **DATDAT01 - Databasteknik** ||||||||
| | K01 | Eleven kan redogöra för... | | | | |
| | F01 | Eleven kan skapa... | | | | |

**Formatering:**
- ?? Fryst header-rad för enkel scrollning
- ?? Grå bakgrund på headers
- ?? Blå bakgrund på kursnamn
- ?? Optimerad kolumnbredd
- ?? Ramar runt alla celler

## ?? Konfiguration

### Output-alternativ

| OutputType | Beskrivning | Kräver |
|------------|-------------|--------|
| `LocalExcel` | **.xlsx-fil** (rekommenderat) | Ingenting! |
| `LocalOpenDocument` | LibreOffice-kompatibel | Ingenting! |
| `GoogleSheets` | Skapar direkt online | Google API-setup |

### Requirement-filformat

**Första raden** måste börja med `##`:

```
## KURSKOD - Kursnamn
```

Alternativt utan kurskod:
```
## Kursnamn
```

**Kategorier** börjar med `#`:
- `#Kunskap` ? K01, K02, K03...
- `#Färdigheter` ? F01, F02, F03...
- `#Kompetenser` ? Ko01, Ko02, Ko03...

Se `REQUIREMENTS_FORMAT.md` för fullständig dokumentation.

## ?? Avancerad Användning

### Flera Kurser

Lägg helt enkelt till fler kurser i config.json:

```json
{
  "Courses": [
    {
      "RequirementsFile": "requirements_programmering.txt",
      "Assessments": ["Labb 1", "Labb 2", "Projekt"]
    },
    {
      "RequirementsFile": "requirements_databas.txt",
      "Assessments": ["Labb 1", "Labb 2"]
    },
    {
      "RequirementsFile": "requirements_webbutveckling.txt",
      "Assessments": ["Projekt"]
    }
  ]
}
```

### Google Sheets (Valfritt)

Om du vill skapa dokument direkt online istället:

1. **Ändra config.json:**
```json
{
  "OutputType": "GoogleSheets",
  "GoogleCredentialsPath": "credentials.json",
  "SpreadsheetTitle": "Min Bedömningsmatris"
}
```

2. **Setup Google API:**
   - Gå till [Google Cloud Console](https://console.cloud.google.com/)
   - Skapa projekt och aktivera Google Sheets API
   - Skapa Service Account
   - Ladda ner credentials.json

Se `config.googlesheets.json` för exempel.

## ?? Testning

Projektet innehåller 22 enhetstester med xUnit:

```bash
# Kör alla tester
dotnet test

# Kör specifika tester
dotnet test --filter "FullyQualifiedName~CourseParsingTests"

# Med detaljerad output
dotnet test --verbosity detailed
```

**Test coverage:**
- ? Filparsning (8 tester)
- ? Numreringssystem (8 tester)
- ? UTF-8 encoding (2 tester)
- ? Kursnamn-parsning (3 tester)
- ? Integration (1 test)

## ?? Projektstruktur

```
GradeMatrixCreator/
??? Models/
?   ??? Student.cs                  # Elevmodell
?   ??? Requirement.cs              # Kunskapskravmodell
?   ??? RequirementType.cs          # Enum (Kunskap, Färdighet, Kompetens)
?   ??? Assessment.cs               # Examination/Labb
?   ??? Course.cs                   # Kursmodell
??? Services/
?   ??? StudentFileReader.cs        # Läser elevfiler (UTF-8)
?   ??? RequirementFileParser.cs    # Parsar krav + kursnamn
?   ??? LocalFileService.cs         # Skapar Excel-filer
?   ??? GoogleSheetsService.cs      # Google Sheets (valfritt)
??? Configuration/
?   ??? MatrixConfiguration.cs      # Konfigurationsmodeller
??? TestData/
?   ??? students.txt                # 6 exempelelever
?   ??? requirements.txt            # Programmering 1
?   ??? requirements_database.txt   # Databasteknik
??? Output/                         # Genererade filer hamnar här
??? MatrixGenerator.cs              # Huvudlogik
??? Program.cs                      # Entry point
??? config.json                     # Konfiguration
??? README.md                       # Denna fil
??? REQUIREMENTS_FORMAT.md          # Detaljerad filformat-guide
??? SNABBGUIDE.md                   # Snabbstart

GradeMatrixCreator.Tests/          # xUnit-testprojekt
??? Models/
?   ??? RequirementTests.cs         # 8 tester
??? Services/
?   ??? StudentFileReaderTests.cs   # 3 tester
?   ??? RequirementFileParserTests.cs # 6 tester
?   ??? EncodingTests.cs            # 2 tester
?   ??? CourseParsingTests.cs       # 3 tester
??? GradeMatrixCreator.Tests.csproj
```

## ? Felsökning

| Problem | Lösning |
|---------|---------|
| "students.txt not found" | Kontrollera sökvägen i `config.json` |
| "Requirements file not found" | Kontrollera att filen finns och sökvägen är korrekt |
| Svenska tecken visas som ? | Filen är redan fixad! Om du skapar egna filer, spara med UTF-8 |
| Kan inte öppna .xlsx | Installera Excel, LibreOffice eller använd Google Sheets |
| Output-mappen skapas inte | Programmet skapar den automatiskt, kolla filrättigheter |
| Kursnamn saknas i Excel | Kontrollera att requirement-filen börjar med `##` |

## ?? Exempel på Användningsfall

### Grundskola/Gymnasium
```
## MATMAT01 - Matematik 1

#Kunskap
Eleven kan redogöra för linjära funktioner
Eleven kan förklara derivata

#Färdigheter
Eleven kan lösa andragradsekvationer
```

### Högskola/Universitet
```
## CS101 - Introduction to Computer Science

#Knowledge
The student can explain basic algorithms
The student can describe data structures

#Skills
The student can implement sorting algorithms
```

### Yrkesutbildning
```
## EL2024 - Elinstallation Grund

#Kunskap
Eleven kan redogöra för elsäkerhet

#Färdigheter
Eleven kan installera eluttag
```

## ?? Säkerhet och Integritet

- ? **Lokala filer** - Din data stannar på din dator
- ? **Ingen telemetri** - Ingen data skickas någonstans
- ? **Open source** - All kod är granskningsbar
- ? `.gitignore` - Känsliga filer (credentials.json) ignoreras automatiskt

## ?? Tips & Tricks

### 1. Snabb fildelning
Spara Output-mappen på OneDrive/Google Drive för automatisk synkning med kollegor.

### 2. Mallar
Skapa mallar för vanliga kurstyper:
- `template_programmering.txt`
- `template_matematik.txt`
- `template_spraak.txt`

### 3. Batch-generering
Skapa flera config-filer för olika klasser:
```bash
dotnet run config_klass_9a.json
dotnet run config_klass_9b.json
```

### 4. Excel-tips
Efter generering:
- Lägg till villkorsstyrd formatering för bedömning
- Skapa formler för automatisk sammanställning
- Använd Excel-kommentarer för anteckningar
- Exportera till PDF för utskrift

### 5. Importera till Google Sheets
1. Öppna Google Sheets
2. File > Import > Upload
3. Välj .xlsx-filen
4. Klart! Nu kan du dela och samarbeta online

## ?? Dokumentation

- **README.md** - Denna fil (översikt och snabbstart)
- **REQUIREMENTS_FORMAT.md** - Detaljerad guide för filformat
- **SNABBGUIDE.md** - Kortversion för snabb start
- **PLAN.md** - Utvecklingsplan och features
- **ENCODING_FIX.md** - Information om UTF-8-hantering

## ?? Teknisk Stack

- **Språk:** C# 13.0
- **Framework:** .NET 9.0
- **Excel:** ClosedXML 0.105.0
- **Google Sheets:** Google.Apis.Sheets.v4 (valfritt)
- **Konfiguration:** Microsoft.Extensions.Configuration
- **Testning:** xUnit 2.9.3

## ?? Versionshistorik

### v2.0 (Aktuell)
- ? **Nytt:** Kursnamn läses från requirement-filer med `##`
- ? **Förenklad config:** Behöver inte ange Name och Code längre
- ?? **Fix:** Svenska tecken fungerar perfekt (UTF-8)
- ? **Lokala filer som standard:** Ingen Google API-setup krävs
- ?? **22 tester:** Inkl. nya tester för kursnamn-parsning

### v1.0
- ? Grundläggande funktionalitet
- ? Google Sheets-integration
- ? Automatisk numrering
- ? Multi-kurs support

## ?? Licens

Detta är ett skolprojekt för intern användning.

## ?? Författare

Skapat för att underlätta skapandet av bedömningsmatriser i utbildningssammanhang.

## ?? Support

Vid problem:
1. Kontrollera `Felsökning`-sektionen ovan
2. Kör `dotnet test` för att verifiera installation
3. Se `REQUIREMENTS_FORMAT.md` för filformat-hjälp
4. Kontrollera att alla filer är UTF-8

## ?? Kom Igång Nu!

```bash
# 1. Klona projektet
git clone <repository-url>
cd GradeMatrixCreator

# 2. Bygg projektet
dotnet build

# 3. Kör testerna (valfritt)
dotnet test

# 4. Kör programmet
dotnet run --project GradeMatrixCreator

# 5. Öppna Output/Bedomningsmatris.xlsx
```

**Lycka till med bedömningen!** ???
