# B-110: Bugg: Redigera ingrediens öppnas utom synhåll

- **Status:** Klar
- **Typ:** Bugg
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
I det globala ingrediensregistret (`/ingredienser`) öppnas formuläret högst upp på sidan
när man trycker "Redigera" på en ingrediens, men sidan scrollas inte dit. Längre ner i
listan ser det därför ut som att ingenting händer. Samma sak gäller "Slå ihop", och
"+ Ny ingrediens" om man har scrollat ner.

Formulären ska i stället visas som modaldialoger, på samma sätt som "Ta bort"-dialogerna
på sidan. Då syns de alltid där man står, och scrollpositionen i listan finns kvar när
dialogen stängs.

## User story
Som användare vill jag att redigeringen öppnas där jag är så att jag ser att något hände och
kan fortsätta i listan efteråt.

## Acceptanskriterier
- [ ] "Redigera", "Slå ihop" och "+ Ny ingrediens" öppnar en modaldialog med bakgrund som
      syns oavsett var på sidan man är.
- [ ] Fokus hamnar i dialogen (namnfältet vid redigering, sökfältet vid sammanslagning).
- [ ] Esc, "Avbryt" och klick på bakgrunden stänger dialogen utan att spara.
- [ ] Efter "Spara", "Slå ihop" eller "Avbryt" står man kvar på samma ställe i listan.
- [ ] Dialogen fungerar på mobil: den får plats på skärmen och innehållet går att scrolla
      om taggarna gör den hög.
- [ ] Felmeddelanden från sparningen syns i dialogen.

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Features/Admin/IngredientAdmin.razor`: formulären för `editing` och `merging` renderas
  som `<section class="card editor">` ovanför listan (rad ~35–121). Gör om dem till
  `backdrop` + `dialog card` med `role="dialog"`, `aria-modal="true"` och
  `aria-labelledby`, som dialogerna för `deleting` och `deletingTag` i samma fil.
- Fokus via `ElementReference` + `FocusAsync` i `OnAfterRenderAsync`, som för
  `cancelDeleteButton`. `AutoComplete` behöver kanske ett sätt att ta emot fokus.
- `.dialog` i `IngredientAdmin.razor.css` behöver `max-height` och `overflow-y: auto` för
  taggfältet. Klick på bakgrunden får inte stänga dialogen när en `AutoComplete`-lista är
  öppen.
- `errorMessage` visas i dag ovanför sökfältet och hamnar bakom bakgrunden. Det behöver
  visas i dialogen när den är öppen.
- Relaterat: [B-102](B-102-bugg-planera-matforslag-hoppar-till-toppen.md) (samma problem i
  matförslagen).

## Beslut
- 2026-12-11: Typen Bugg enligt användaren. Rekommenderad lösning är modaldialog i stället
  för att öppna formuläret inline vid raden, eftersom "+ Ny ingrediens" inte har någon rad,
  dialoger redan används på sidan och scrollpositionen då finns kvar.
- 2026-12-11: Användaren valde dialog, och samma lösning används för
  [B-102](B-102-bugg-planera-matforslag-hoppar-till-toppen.md).
