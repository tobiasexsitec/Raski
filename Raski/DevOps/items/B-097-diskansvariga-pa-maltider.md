# B-097: Diskansvariga på måltider

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-02

## Beskrivning
Det ska gå att sätta diskansvariga på en måltid, på samma sätt som man i dag sätter ansvariga för
själva måltiden (deltagare, hushåll eller fria namn, flera per måltid). Alla resor behöver inte
fördela disken, så funktionen slås på per resa med en inställning i resans redigeringsvy. När den är
avslagen syns ingenting om diskansvariga på resan.

## User story
Som deltagare i en resa vill jag kunna se och sätta vem som diskar efter en måltid så att disken
fördelas rättvist och ingen behöver fråga på plats.

## Acceptanskriterier
- [ ] Resans redigeringsvy har en kryssruta, t.ex. "Diskansvariga på måltider", som är avkryssad som
	  standard för nya resor.
- [ ] Befintliga resor (utan inställningen) räknas som avslagna.
- [ ] Alla som får redigera resan kan ändra inställningen.
- [ ] När inställningen är på kan man i måltidsformuläret välja en eller flera diskansvariga
	  (deltagare, hushåll och fria namn) med samma väljare som för ansvariga.
- [ ] Diskansvariga visas på måltiden i måltidslistan och i måltidsdetaljen, t.ex. "Disk: …", med
	  samma förkortning ("+N") som ansvariga.
- [ ] När inställningen är av visas varken fältet i formuläret eller diskansvariga på måltiderna.
	  Redan sparade diskansvariga ligger kvar och syns igen om inställningen slås på.
- [ ] Ändringar syns i realtid för andra deltagare, precis som övriga måltidsfält.

## Öppna frågor
- Ska diskansvariga gälla alla måltidstyper (lunch, förrätt, middag, efterrätt) eller bara vissa?
- Ska diskansvariga synas på översikten (t.ex. dagens måltider)?
- Ska man kunna filtrera på diskansvarig någonstans (inte i inköpslistan, eftersom disk inte
  påverkar inköp)?

## Tekniska noteringar
- **Resa:** nytt fält på `Trip`, t.ex. `DishResponsiblesEnabled` (`bool`, Firestore
  `dishResponsiblesEnabled`). Uppdatera `TripDocument` i `FirestoreDocuments.cs`, skrivningen i
  `TripService` och kryssrutan i `Features/Trips/TripEditor.razor`. Saknat fält tolkas som `false`.
- **Måltid:** ny lista på `Meal`, t.ex. `DishResponsibles` (`List<MealResponsible>`, Firestore
  `dishResponsibles`). Återanvänd `MealResponsible` och sammanfattningslogiken i
  `ResponsibleSummary`/`ResponsibleNames` (bryt gärna ut till en gemensam hjälpare så att båda
  listorna formateras lika). Uppdatera `Meal`, `MealDocument`, `MealDocumentPayload` **och**
  skrivningen i `MealService.SaveAsync`.
- **UI:** ansvarsväljaren i `Features/Meals/MealForm.razor` (sökfält, förslag från
  `ResponsibleOptions`, chips och fritt namn) bör brytas ut till en återanvändbar komponent så att
  den kan användas för både ansvariga och diskansvariga. Visning i `MealList.razor` och
  `MealDetail.razor`. `MealForm`/`MealList` behöver få resans inställning som parameter.
- **Firestore-regler:** kontrollera om `match /trips/{tripId}` begränsar vilka fält som får
  ändras vid uppdatering av resan, och om `match /meals/{mealId}` validerar fälten.
- Inköpslistan (`ShoppingListItem`-bidrag och filtrering per ansvarig) påverkas inte.
- Relaterat: B-088 (flera ansvariga på en måltid), B-083 (hushåll som ansvarig), B-043 (markera
  saker som saknar ansvarig).

## Beslut
- 2026-12-02: Typ bekräftad som Patch.
- 2026-12-02: Inställningen är avslagen som standard, både för nya resor och för befintliga resor
  som saknar fältet.
- 2026-12-02: Alla som får redigera resan kan ändra inställningen.
