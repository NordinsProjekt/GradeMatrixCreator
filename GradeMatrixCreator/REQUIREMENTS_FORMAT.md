# Format för Requirement-filer

## Ny Struktur

Requirement-filer börjar nu med kursnamn och kurskod markerat med `##`:

```
## KURSKOD - Kursnamn

#Kunskap
Eleven kan...

#Färdigheter
Eleven kan...

#Kompetenser
Eleven kan...
```

## Numreringssystem

**Kontinuerlig numrering över alla kategorier!**

Numreringen fortsätter genom hela filen utan att nollställas:

```
K01, K02, K03, F04, F05, F06, Ko07, Ko08...
```

**INTE:**
```
K01, K02, K03, F01, F02, F03, Ko01, Ko02... ?
```

### Exempel:

```
## PRRPRR01 - Programmering 1

#Kunskap
Eleven kan redogöra för...         ? K01
Eleven kan förklara...              ? K02
Eleven kan beskriva...              ? K03

#Färdigheter
Eleven kan skriva...                ? F04  (fortsätter från 4!)
Eleven kan använda...               ? F05
Eleven kan implementera...          ? F06

#Kompetenser
Eleven kan planera...               ? Ko07 (fortsätter från 7!)
Eleven kan bedöma...                ? Ko08
```

## Format

### Kursnamn (Rad 1)
- Börjar med `##`
- Format: `KURSKOD - Kursnamn`
- Alternativt: Bara `Kursnamn` (kurskod blir tom)
- Exempel:
  - `## PRRPRR01 - Programmering 1`
  - `## Programmering 1`

### Kategorier
- Börjar med `#` (ett hash-tecken)
- Följande kategorier stöds:
  - `#Kunskap` ? Börjar numreringen (K01, K02, K03...)
  - `#Färdigheter` ? Fortsätter numreringen (F04, F05, F06...)
  - `#Kompetenser` ? Fortsätter numreringen (Ko07, Ko08, Ko09...)

### Krav
- Ett krav per rad under respektive kategori
- Tom rad = ignoreras
- Numrering sker automatiskt och kontinuerligt

## Exempel: requirements.txt

```
## PRRPRR01 - Programmering 1

#Kunskap
Eleven kan redogöra för grundläggande programmeringskoncept
Eleven kan förklara skillnaden mellan olika datatyper
Eleven kan beskriva hur villkorssatser fungerar
Eleven kan redogöra för loopar och iteration

#Färdigheter
Eleven kan skriva enkla program i C#
Eleven kan använda variabler och datatyper korrekt
Eleven kan implementera villkorssatser
Eleven kan implementera loopar
Eleven kan felsöka enklare program

#Kompetenser
Eleven kan självständigt planera ett programmeringsprojekt
Eleven kan bedöma och välja lämpliga programmeringslösningar
Eleven kan reflektera över sitt eget lärande inom programmering
```

**Resulterande numrering:**
- K01 ? Kunskap 1
- K02 ? Kunskap 2
- K03 ? Kunskap 3
- K04 ? Kunskap 4
- F05 ? Färdighet 5 ?
- F06 ? Färdighet 6
- F07 ? Färdighet 7
- F08 ? Färdighet 8
- F09 ? Färdighet 9
- Ko10 ? Kompetens 10 ?
- Ko11 ? Kompetens 11
- Ko12 ? Kompetens 12

## Resultat i Excel

Detta genererar:

| Kurs | Kod | Krav |
|------|-----|------|
| **PRRPRR01 - Programmering 1** | | |
| | K01 | Eleven kan redogöra för grundläggande... |
| | K02 | Eleven kan förklara skillnaden... |
| | K03 | Eleven kan beskriva hur villkorssatser... |
| | K04 | Eleven kan redogöra för loopar... |
| | F05 | Eleven kan skriva enkla program... |
| | F06 | Eleven kan använda variabler... |
| | Ko10 | Eleven kan självständigt planera... |
| | Ko11 | Eleven kan bedöma och välja... |
| | Ko12 | Eleven kan reflektera över... |

## Varför Kontinuerlig Numrering?

? **Enklare att hålla ordning** - Ett nummer per krav  
? **Undviker dubbletter** - K01 och F01 kan inte förväxlas  
? **Lättare att referera** - "Krav nummer 5" är entydigt  
? **Bättre översikt** - Man ser direkt totalt antal krav  

## config.json

Kursinformation läses nu från filen, så du behöver inte ange det i config.json:

```json
{
  "Courses": [
    {
      "RequirementsFile": "TestData/requirements.txt",
      "Assessments": [
        "Labb 1",
        "Labb 2",
        "Projektarbete"
      ]
    }
  ]
}
```

## Fördelar

? **Enklare config** - Mindre att ange i config.json  
? **Single source of truth** - Kursinformation finns på ett ställe  
? **Lättare att dela** - Requirement-filer är självständiga  
? **Mindre risk för fel** - Namn/kod matchar automatiskt  
? **Kontinuerlig numrering** - Enklare att hålla ordning på krav  

## Migration från gammalt format

1. Öppna din requirement-fil
2. Lägg till `## KURSKOD - KURSNAMN` som första rad
3. Ta bort `Name` och `Code` från config.json
4. Klart! (Numreringen ändras automatiskt till kontinuerlig)
