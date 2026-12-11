# B-117: Bugg: Måltid tas bort utan bekräftelse

- **Status:** Klar
- **Typ:** Bugg
- **Prioritet:** Hög
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
Klickar man på "Ta bort" på en måltid under Måltider raderas den direkt, utan någon
bekräftelse. Ett felklick gör att måltiden med ingredienser, drycker och ansvariga försvinner
och inte går att få tillbaka.

## User story
Som deltagare på en resa vill jag bekräfta innan en måltid tas bort så att jag inte råkar
radera en måltid av misstag.

## Acceptanskriterier
- [x] "Ta bort" på en måltid öppnar en bekräftelsedialog (modal med bakgrund) i stället för
  att radera direkt.
- [x] Dialogen visar vilken måltid som tas bort och har knapparna "Ta bort" och "Avbryt".
- [x] "Avbryt" och klick på bakgrunden stänger dialogen utan att något raderas.
- [x] Först "Ta bort" i dialogen raderar måltiden; misslyckas det visas ett felmeddelande.
- [x] Dialogen har `role="dialog"`, `aria-modal="true"` och en rubrik kopplad med
  `aria-labelledby`.

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Features/Meals/MealList.razor`: `DeleteAsync(meal)` anropas direkt från knappen. Det är
  enda stället som anropar `MealService.DeleteAsync`.
- Följ samma mönster som bekräftelsedialogerna i `MealSuggestionsPanel.razor` och
  `OtherItemsPanel.razor` (`deleting`-fält, `backdrop` + `dialog card`).
- Ingen ändring i datamodell eller Firestore-regler.
- Relaterat: B-095 (bekräfta innan deltagare tas bort från resa).

## Beslut
- 2026-12-11: Typen bekräftad som Bugg. Fixen går den vanliga vägen via `develop`, inte som
  hotfix.
