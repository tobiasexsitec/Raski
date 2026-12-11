# B-108: Fäll ihop förslag och dagar under Måltider

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Önskemål:** RULk3aQuOCHQIAvY397z

## Beskrivning
Från användarfeedback: "Jag vill kunna dölja information i ex 'Förslag på mat' och ta fram om
jag vill se det som står under fliken. Samma gäller planerade måltider. Gör att det blir
lättare att få en överblick och går snabbare att komma ner till måltider sent under veckan."

Fliken Måltider visar först alla matförslag och sedan varje dag med alla måltider fullt
utfällda. På en lång resa blir det mycket att scrolla förbi.

## User story
Som deltagare vill jag kunna fälla ihop förslagen och dagarna under Måltider så att jag får
överblick och snabbt hittar en viss dag.

## Acceptanskriterier
- [ ] "Förslag på mat" kan fällas ihop och ut. Ihopfällt visas rubriken och antalet förslag.
- [ ] Varje dag kan fällas ihop och ut. Ihopfälld visar dagen en kort sammanfattning, t.ex.
      måltidernas typ och titel.
- [ ] Det går att fälla ihop och ut alla dagar på en gång.
- [ ] Det fungerar med tangentbord och skärmläsare.

## Öppna frågor
- Ska ihopfällt läge kommas ihåg (per enhet), eller börja utfällt varje gång?
- Ska passerade dagar vara ihopfällda från början?
- Ska man kunna hoppa direkt till en dag (t.ex. datumknappar överst)?

## Tekniska noteringar
- `Features/Meals/MealList.razor`: `MealSuggestionsPanel` överst och sedan ett `.day`-block per
  `Trip.Days()`. Ingen ihopfällning finns i dag.
- `<details>`/`<summary>` används redan i `TripPolicies.razor` och `MyFeatureRequests.razor`
  och ger tangentbordsstöd utan extra JS. "Visa mer" finns i `OtherItemsPanel.razor`.
- Relaterat: [B-076](B-076-visa-mer-for-fika-och-snacks-under-maltider.md),
  [B-109](B-109-du-lagar-x-maltider-visar-mina-maltider.md).

## Beslut
- 2026-12-11: Skapat från önskemål i appen.
