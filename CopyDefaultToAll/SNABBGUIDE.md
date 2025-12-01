# CopyDefaultToAll - Snabbguide

## Vad är det?

Ett verktyg som kopierar **första flikens** innehåll till **alla andra flikar** i en Excel-fil.

## Användning i 4 steg:

### 1?? Bygg programmet
```bash
cd CopyDefaultToAll
dotnet build -c Release
```

### 2?? Hitta .exe-filen
```
CopyDefaultToAll/bin/Release/net10.0/CopyDefaultToAll.exe
```

### 3?? Placera .exe-filen
Kopiera till samma mapp som din Excel-fil:
```
C:\MinMapp\
??? Bedomningsmatris.xlsx
??? CopyDefaultToAll.exe
```

### 4?? Kör programmet
Dubbelklicka på `CopyDefaultToAll.exe`

## Vad händer?

```
Före:
Flik 1 "Mall":    [Kurs A, K01, K02, F03, F04...]  ? Din uppdaterade mall
Flik 2 "Anna":    [Kurs B, K01, K02, F01, F02...]  ? Gammal data
Flik 3 "Bengt":   [Kurs C, K01, K02, F01, F02...]  ? Gammal data

Efter:
Flik 1 "Mall":    [Kurs A, K01, K02, F03, F04...]  ? Oförändrad
Flik 2 "Anna":    [Kurs A, K01, K02, F03, F04...]  ? Kopierad från Mall!
Flik 3 "Bengt":   [Kurs A, K01, K02, F03, F04...]  ? Kopierad från Mall!
```

## ?? Viktigt!

- ? Backup skapas automatiskt
- ?? Allt innehåll i flik 2, 3, 4... skrivs över
- ? Fliknamnen bevaras
- ?? Stäng Excel innan du kör programmet

## Perfekt för:

? Du har ändrat strukturen i första fliken  
? Du vill att alla elevers flikar ska ha samma struktur  
? Du har lagt till nya assessment-kolumner  
? Du har fixat formatering och vill att alla ska få den  

## Exempel:

**Scenario:** Du har lagt till "Labb 4" i första fliken och vill att alla elever ska få den kolumnen.

1. Öppna Excel, lägg till "Labb 4" i första fliken
2. Spara och stäng Excel
3. Kör `CopyDefaultToAll.exe`
4. ? Klart! Alla elevers flikar har nu "Labb 4"

Se `README.md` för fullständig dokumentation.
