# B-093: Ta bort svarsalternativ i omröstning

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-11-27

## Beskrivning
Den som skapat en omröstning ska kunna ta bort ett svarsalternativ, även ett som redan är sparat
eller som en annan resenär har lagt till. Följer upp B-024.

## User story
Som skapare av en omröstning vill jag kunna ta bort svarsalternativ så att omröstningen bara
innehåller relevanta alternativ.

## Acceptanskriterier
- [x] När skaparen redigerar omröstningen och tömmer texten i ett sparat alternativ tas
      alternativet bort. Ingen separat ta bort-knapp behövs för sparade alternativ.
- [x] Borttagna alternativ försvinner från omröstningen när ändringen sparas.
- [x] Röster på ett borttaget alternativ räknas inte längre. En röst som bara gällde borttagna
	  alternativ tas bort helt.
- [x] Bara skaparen kan ta bort alternativ.
- [x] Bugg: Har någon i hushållet röstat visas omröstningen inte längre som obesvarad i
      att göra-kortet på översikten.

## Öppna frågor
–

## Tekniska noteringar
- `IPollService.DeleteOptionAsync` tar bort dokumentet i `options`. Firestore-reglerna tillät redan
  att skaparen tar bort alternativ och röster.
- Bara väljaren får skriva om sin röst, så andras röster kan peka på borttagna alternativ.
  `PollService.GetAsync` filtrerar bort sådana id:n och röster som blir tomma.

## Beslut
–
