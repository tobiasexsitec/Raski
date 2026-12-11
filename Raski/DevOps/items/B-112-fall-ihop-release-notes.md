# B-112: Fäll ihop release notes

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
Release notes på Om Raski™ har blivit väldigt långa efter många releaser, så att resten av
sidan (kontakt och önskemål) hamnar långt ner. Listan ska vara hopfälld som standard med en
"Visa mer"-knapp, på samma sätt som på andra ställen i appen (t.ex. Fika och Övrigt under
Måltider).

## User story
Som användare vill jag se de senaste nyheterna utan att behöva scrolla förbi alla äldre
releaser, så att jag snabbt hittar det som är nytt och resten av sidan.

## Acceptanskriterier
- [x] De tre senaste releaserna visas som standard.
- [x] Finns fler releaser visas knappen "Visa mer (N)", där N är antalet dolda releaser.
- [x] Knappen visar alla releaser och byter text till "Visa mindre", som fäller ihop igen.
- [x] Knappen har `aria-expanded` och `aria-controls` mot listan.
- [x] Har sidan tre eller färre releaser visas ingen knapp.

## Öppna frågor
- –

## Tekniska noteringar
Bara UI: `Features/About/About.razor` och `About.razor.css`. Följer mönstret i
`Features/Meals/OtherItemsPanel.razor` (`CollapsedCount`, `isExpanded`, knapp med
`btn btn-primary btn-sm`). Release notes laddas fortsatt via `IReleaseNotesService`; ingen
ändring i datamodell eller Firestore-regler. Popupen med nyheter (`WhatsNewDialog`) påverkas
inte. Relaterat: B-066, B-076, B-108.

## Beslut
- 2026-12-11: Typ Patch bekräftad av användaren.
- 2026-12-11: Hopfällt läge visar de tre senaste releaserna (bekräftat av användaren).
