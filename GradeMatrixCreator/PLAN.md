# Plan för Bedömningsmatris Generator

## Översikt
Ett program som skapar bedömningsmatriser som **lokala Excel-filer** eller alternativt i Google Sheets, baserat på elever, kunskapskrav och examinationer.

## Steg 1: Projektstruktur och Modeller ?
- [x] Skapa datamodeller för:
  - Elev (Student)
  - Kunskap/Färdighet/Kompetens (Requirement)
  - Examination/Labb (Assessment)
  - Kurs (Course)
- [x] Skapa testfiler (txt-filer)

## Steg 2: Filhantering och Parsning ?
- [x] Implementera läsning av elevfil
- [x] Implementera parsning av kunskapskrav (med # för titlar)
- [x] Hantera kategorisering (K, F, Ko med numrering)
- [x] Skapa service-klasser för filhantering

## Steg 3: Output-hantering ?
- [x] **LocalFileService** - Skapar lokala Excel-filer (.xlsx)
- [x] Stöd för OpenDocument format (.ods kompatibel)
- [x] GoogleSheetsService - Google Sheets integration (valfritt)
- [x] Sätt upp Google Sheets API (valfritt)
- [x] Implementera autentisering (valfritt)

## Steg 4: Matrisgenerering ?
- [x] Skapa matrisstruktur (kunskap på en axel, examinationer på andra)
- [x] Implementera multi-kurs support per flik
- [x] Formatering av dokumentet (färger, ramar, fryst header)
- [x] Hantera flikar per elev
- [x] Flexibel output (lokal eller Google Sheets)

## Steg 5: Unittester ?
- [x] Tester för filparsning
- [x] Tester för numreringssystem (K01, F01, Ko01)
- [x] Tester för matrisgenerering
- [x] Integration tester

## Steg 6: Användarinterface och Körning ?
- [x] Kommandoradsinterface
- [x] Konfigurationsfil för kurser och examinationer
- [x] Felhantering och validering
- [x] README dokumentation
- [x] OutputType konfiguration (LocalExcel, LocalOpenDocument, GoogleSheets)

---
**Nuvarande steg:** Alla steg klara! ?

## Sammanfattning

Projektet är nu komplett med följande funktioner:

### ? Implementerat
1. **Datamodeller** - Student, Requirement, Assessment, Course
2. **Filhantering** - Läsning av elever och parsning av kunskapskrav
3. **Numreringssystem** - K01, F01, Ko01 med automatisk numrering
4. **Lokal fil-generering** - Skapar Excel-filer (.xlsx) - **STANDARD**
5. **OpenDocument support** - Kompatibelt med LibreOffice
6. **Google Sheets Integration** - Valfritt, skapar dokument online
7. **Multi-kurs support** - Flera kurser kan inkluderas i samma flik
8. **Formatering** - Färger, ramar, fryst header, auto-width
9. **Konfiguration** - Flexibel JSON-baserad konfiguration med OutputType
10. **Unit-tester** - 17 tester för kärnfunktionalitet
11. **Dokumentation** - Komplett README med instruktioner

### ?? Testfiler
- `students.txt` - 6 exempelelever
- `requirements.txt` - Programmering 1 krav
- `requirements_database.txt` - Databasteknik krav
- `config.json` - Exempel konfiguration (LocalExcel)
- `config.googlesheets.json` - Exempel för Google Sheets

### ?? Output-alternativ

#### LocalExcel (Standard - Rekommenderat)
- ? Skapar lokal .xlsx-fil
- ? Ingen Google API-setup krävs
- ? Fungerar offline
- ? Öppnas i Excel, LibreOffice, Google Sheets
- ? Full kontroll över filen

#### LocalOpenDocument
- ? För LibreOffice-användare
- ? Kan konverteras till .ods

#### GoogleSheets (Valfritt)
- ? Skapar dokument direkt online
- ?? Kräver Google API-setup
- ?? Kräver credentials.json

### ?? Tester
Alla 17 unit-tester passerar:
- StudentFileReader (3 tester)
- RequirementFileParser (6 tester)
- Requirement modell (8 tester)

### ?? Dependencies
- **ClosedXML** - För Excel-generering
- **Google.Apis.Sheets.v4** - För Google Sheets (valfritt)
- **Microsoft.Extensions.Configuration** - För konfiguration

### ?? Användning

```bash
# 1. Redigera config.json
# 2. Kör programmet
dotnet run --project GradeMatrixCreator

# 3. Öppna filen i Output/Bedomningsmatris.xlsx
```

### ?? Resultat
- En Excel-fil med en flik per elev
- Formaterad matris med färger och ramar
- Krav på raderna (K01, F01, Ko01)
- Examinationer på kolumnerna
- Tomma celler för bedömning
