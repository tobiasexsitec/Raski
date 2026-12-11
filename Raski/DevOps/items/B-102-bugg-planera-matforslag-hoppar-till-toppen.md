# B-102: Bugg: Planera matförslag hoppar till toppen och går långsamt

- **Status:** Idé
- **Typ:** Bugg
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Önskemål:** s8VdUzWdJVQgS2anPYAF

## Beskrivning
Från användarfeedback: "När man ska konvertera ett matförslag till en planerad måltid måste
man scrolla högst upp på sidan när man tryckt 'planera'. Planering bör ske där man befinner
sig i listan. Det går också långsamt när man trycker 'planera'."

Formuläret för att planera öppnas högst upp i kortet "Förslag på mat", ovanför hela listan,
i stället för vid förslaget man tryckte på. Med många förslag hamnar formuläret utanför
skärmen, och det tar tid innan det går att använda.

## User story
Som deltagare vill jag planera ett matförslag där jag står i listan så att jag inte behöver
leta upp formuläret och kan planera flera förslag snabbt.

## Acceptanskriterier
- [ ] Formuläret öppnas direkt vid förslaget man tryckte "Planera" på (eller som en dialog),
      och fokus hamnar i formuläret.
- [ ] Sidan hoppar inte när formuläret öppnas eller stängs.
- [ ] Formuläret visas utan märkbar fördröjning efter att man tryckt "Planera".
- [ ] Trycker man "Avbryt" skapas ingen måltid, även om man hunnit lägga till ansvariga.

## Öppna frågor
- Inline vid förslaget eller som modaldialog?

## Tekniska noteringar
- `Features/Meals/MealSuggestionsPanel.razor`: `StartConvert` sätter `convertingMeal`, och
  `<MealForm>` renderas ovanför `<ul class="suggestion-list">` (rad ~45–52). Ingen
  `scrollIntoView`/`FocusAsync` finns i Meals.
- Långsamt: `MealForm.OnParametersSetAsync` väntar alltid på
  `HouseholdService.GetForMembersAsync` (ingen cache). Efter sparning väntar
  `OnConvertedAsync` på `DeleteAsync` och laddar om alla förslag, och måltidslyssnaren i
  `MealList.razor` renderar om hela fliken.
- `MealForm` autosparar när ansvariga läggs till eller tas bort (rad ~392–463), så måltiden
  skapas i Firestore innan "Spara". "Avbryt" lämnar då kvar måltiden, och förslaget tas inte
  bort.
- Relaterat: [B-087](B-087-forslag-pa-mat.md), [B-103](B-103-planera-matforslag-pa-befintlig-maltid.md).

## Beslut
- 2026-12-11: Skapat från önskemål i appen. Önskemålets andra del (befintlig måltid) är
  [B-103](B-103-planera-matforslag-pa-befintlig-maltid.md).
