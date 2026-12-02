# B-095: Bekräfta innan deltagare tas bort från resa

- **Status:** Pågår
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-02

## Beskrivning
Knappen **Ta bort** vid en deltagare i deltagarpanelen tar i dag bort personen från resan direkt.
Ett felklick räcker alltså för att någon förlorar åtkomsten. Innan deltagaren tas bort ska en
bekräftelsedialog visas.

## User story
Som admin för en resa vill jag bekräfta innan en deltagare tas bort så att jag inte råkar ta bort
någon av misstag.

## Acceptanskriterier
- [ ] Klick på **Ta bort** vid en deltagare öppnar en modaldialog med bakgrund i stället för att ta bort direkt.
- [ ] Dialogen visar deltagarens namn och har knapparna **Ta bort** och **Avbryt**.
- [ ] **Avbryt** stänger dialogen utan att något ändras.
- [ ] **Ta bort** tar bort deltagaren och stänger dialogen; vid fel visas felmeddelandet som tidigare.
- [ ] Dialogen är tillgänglig (`role="dialog"`, `aria-modal`, `aria-labelledby`) och knappen har en `aria-label` med namnet.

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Features/Trips/MembersPanel.razor`: `memberToRemove` styr dialogen, `RemoveAsync` anropar
  `ITripService.RemoveMemberAsync` först efter bekräftelse.
- Dialogen följer samma mönster som i `Features/Profile/HouseholdSection.razor` (`backdrop` +
  `dialog card stack`), stilarna ligger i `MembersPanel.razor.css`.
- Ingen ändring i datamodell eller Firestore-regler.

## Beslut
- 2026-12-02: Typ bekräftad som Patch av användaren.
