# CopyDefaultToAll

Ett enkelt verktyg för att kopiera första flikens innehåll till alla andra flikar i en Excel-fil.

## ?? Syfte

När du har skapat en bedömningsmatris med en mall-flik (första fliken) och vill uppdatera alla elevers flikar med samma struktur, använd detta verktyg!

## ?? Vad det gör

1. ? Hittar Excel-filer i samma mapp som .exe-filen
2. ? Läser **första flikens** innehåll (mallen)
3. ? Kopierar innehållet till **alla andra flikar**
4. ? Bevarar fliknamnen (elevernas namn)
5. ? Kopierar:
   - Cellvärden
   - Formatering (färger, ramar, teckensnitt)
   - Kolumnbredder
   - Radhöjder
6. ? Skapar automatisk backup innan ändringar

## ?? Användning

### Steg 1: Bygg programmet

```bash
cd CopyDefaultToAll
dotnet build -c Release
```

### Steg 2: Placera .exe-filen

Kopiera filen från:
```
bin/Release/net10.0/CopyDefaultToAll.exe
```

Till samma mapp som din Excel-fil, t.ex:
```
C:\Mina Dokument\Bedomningsmatris\
??? Bedomningsmatris.xlsx
??? CopyDefaultToAll.exe
```

### Steg 3: Förbered Excel-filen

**Viktigt!** Första fliken används som mall:

```
Flik 1: "Mall" eller "Anna Andersson" 
   ? (detta innehåll kopieras)
Flik 2: "Bengt Bengtsson"
Flik 3: "Cecilia Carlsson"
...
```

**Tips:** Om första fliken är en elevs flik, se till att den är korrekt ifylld först!

### Steg 4: Kör programmet

Dubbelklicka på `CopyDefaultToAll.exe` eller kör via kommandorad:

```bash
.\CopyDefaultToAll.exe
```

### Exempel på körning:

```
=== Copy Default Sheet to All ===

?? Öppnar: Bedomningsmatris.xlsx

?? Mall-flik: 'Anna Andersson'
   Antal rader: 35
   Antal kolumner: 12

?? Kopierar till 5 flikar:
   • Bengt Bengtsson... ?
   • Cecilia Carlsson... ?
   • David Davidsson... ?
   • Eva Eriksson... ?
   • Fredrik Fredriksson... ?

?? Skapar backup: Bedomningsmatris_backup_20250101_143022.xlsx... ?
?? Sparar ändringar till: Bedomningsmatris.xlsx... ?

? Klart! Alla flikar har uppdaterats med mall-innehållet.
   Backup finns på: Bedomningsmatris_backup_20250101_143022.xlsx

Tryck på valfri tangent för att avsluta...
```

## ?? Vad som händer

### Före:
```
Flik "Anna Andersson":   [Kurs A, K01, K02, F03...]  ? Mall
Flik "Bengt Bengtsson":  [Kurs B, K01, K02, F01...]  ? Gammal data
Flik "Cecilia Carlsson": [Kurs C, K01, K02, F01...]  ? Gammal data
```

### Efter:
```
Flik "Anna Andersson":   [Kurs A, K01, K02, F03...]  ? Oförändrad
Flik "Bengt Bengtsson":  [Kurs A, K01, K02, F03...]  ? Kopierad från Anna
Flik "Cecilia Carlsson": [Kurs A, K01, K02, F03...]  ? Kopierad från Anna
```

## ?? Viktigt

### Säkerhet
- ? **Backup skapas automatiskt** innan ändringar
- ? Backupfilen får timestamp: `_backup_YYYYMMDD_HHMMSS.xlsx`
- ?? Allt innehåll i andra flikar **skrivs över** (utom fliknamnet)

### Bästa praxis
1. **Testa på en kopia först** om du är osäker
2. **Stäng Excel** innan du kör programmet
3. **Kontrollera mall-fliken** (första fliken) innan körning
4. **Spara backups** någon annanstans för långtidsförvaring

## ??? Användningsfall

### 1. Uppdatera bedömningsmatriser
Du har ändrat strukturen i mall-fliken och vill att alla elevers flikar ska få samma struktur.

### 2. Ny kurskonfiguration
Du har lagt till nya assessment-kolumner och vill att alla elever ska ha dem.

### 3. Fix formatering
Du har fixat färger/ramar i mall-fliken och vill att alla flikar ska se likadana ut.

### 4. Nytt läsår
Starta nytt läsår genom att rensa alla elevers bedömningar men behålla strukturen.

## ?? Tekniska detaljer

- **Språk:** C# 13.0
- **Framework:** .NET 10.0
- **Excel-bibliotek:** ClosedXML 0.105.0
- **Plattform:** Windows, macOS, Linux

### Vad som kopieras:
- ? Cellvärden (text, nummer, formler)
- ? Textformatering (font, storlek, färg, fetstil, kursiv)
- ? Cellformatering (bakgrundsfärg, ramar, alignment)
- ? Kolumnbredder
- ? Radhöjder
- ? Freeze panes (ej implementerat än)
- ? Merged cells (kopieras men kan orsaka problem)

## ? Felsökning

### "Ingen Excel-fil hittades"
- Kontrollera att .exe-filen är i samma mapp som .xlsx-filen
- Kontrollera att filen har .xlsx-ändelse

### "Excel-filen måste ha minst 2 flikar"
- Din Excel-fil behöver minst 2 flikar (1 mall + 1 att kopiera till)

### Excel-filen går inte att öppna efter körning
- Öppna backupfilen istället (`*_backup_*.xlsx`)
- Kontrollera att Excel var stängd när du körde programmet

### Vissa formler fungerar inte efter kopiering
- Formler kopieras som värden, inte som formler
- Du kan behöva återskapa formler manuellt

## ?? Framtida förbättringar

Möjliga förbättringar:
- [ ] Kopiera freeze panes
- [ ] Kopiera merged cells säkrare
- [ ] Välj vilken flik som ska vara mall (inte bara första)
- [ ] Välj vilka flikar som ska uppdateras
- [ ] GUI istället för kommandorad
- [ ] Kopiera formler som formler (inte värden)

## ?? Licens

Detta är ett hjälpverktyg för GradeMatrixCreator-projektet.

## ?? Användning tillsammans med GradeMatrixCreator

1. **GradeMatrixCreator** - Skapar bedömningsmatrisen första gången
2. **Redigera mall-fliken** - Gör ändringar i första fliken
3. **CopyDefaultToAll** - Kopiera ändringarna till alla elevers flikar

Perfect arbetsflöde! ??
