# B-098: Aktivitetslogg på resan

- **Status:** Idé
- **Typ:** Funktion
- **Prioritet:** –
- **Skapad:** 2026-12-06

## Beskrivning
En händelselogg per resa som i en lista visar vad deltagarna har gjort, så att man snabbt ser
vad som hänt sedan man senast var inne. Exempel:

- "Emil la till köttbullar och makaroner på tisdag 24/12"
- "Hanna röstade i omröstningen Vilken dag ska vi åka skidor?"

Loggen är tillgänglig för alla deltagare på resan.

## User story
Som deltagare på en resa vill jag se en lista över vad de andra har gjort sedan jag senast var
inne så att jag hänger med i planeringen utan att behöva leta igenom alla flikar.

## Acceptanskriterier
- [ ] Varje resa har en aktivitetslogg som alla deltagare på resan kan se.
- [ ] Loggen visar händelser i omvänd tidsordning med vem, vad och när (t.ex. "för 2 timmar sedan").
- [ ] Händelser som tillkommit sedan användarens förra besök markeras som nya, och det syns
      (t.ex. med en räknare) att det finns nya händelser.
- [ ] Loggen omfattar minst: måltider (skapad, ändrad, borttagen, ansvarig), omröstningar (skapad,
      röst), "Vem tar med", inköpslistan (avbockat) och deltagare (tillagd, borttagen).
- [ ] Texterna är på svenska och läsbara, med användarens visningsnamn och t.ex. måltidens dag och
      datum.
- [ ] Egna händelser visas också, men räknas inte som nya.
- [ ] Bara deltagare på resan kan läsa och skriva loggen (Firestore-regler).
- [ ] Loggen fungerar på mobil och uppfyller tillgänglighetskraven.

## Öppna frågor
- Var ska loggen visas: egen flik på resan, ett kort på översikten ("Senaste händelser") eller båda?
- Vad betyder "sedan jag loggade in senast"? `lastLoginAt` uppdateras bara vid inloggning, och i en
  installerad PWA är man inloggad i veckor. Förslaget är i stället "sedan jag senast tittade på
  loggen" per resa.
- Ska täta ändringar slås ihop (t.ex. tio ingredienser tillagda på samma måltid inom några minuter
  → en rad)?
- Hur länge ska händelser sparas: alltid, ett visst antal per resa eller tills resan är slut?
- Ska man kunna klicka på en händelse för att komma till måltiden eller omröstningen?
- Ska borttagna saker visas med sitt gamla namn ("Emil tog bort Tacos på fredag")?
- Ska röster i omröstningar visa vad man röstade på, eller bara att man röstade?

## Tekniska noteringar
- Ny subcollection `trips/{tripId}/activity/{activityId}` med t.ex. `type`, `actorUid`,
  `actorName`, `createdAt`, `targetId` och några färdiga visningsfält (måltidsnamn, datum,
  omröstningens fråga), så att loggen kan visas utan att slå upp borttagna objekt.
- Utan egen backend skriver klienten händelsen själv i samma tjänstanrop som ändringen, helst i en
  `writeBatch` i `firebase-interop.js` så att ändring och logg skrivs atomärt. Berörda tjänster:
  `MealService`, `PollService`, `BringItemService`, `ShoppingListService`, `TripService`,
  `BreakfastService`, `TripDrinkService` m.fl. Ett alternativ är Cloud Functions med
  Firestore-triggers (kräver Blaze-planen, se [B-090](B-090-push-notiser.md)), som ger en
  manipuleringssäker logg utan att varje tjänst behöver ändras.
- Ny modell `ActivityEntry`, ny tjänst `IActivityService`/`ActivityService` (singleton i
  `Program.cs`), med DTO i `FirestoreDocuments.cs` och publik payload för realtidslyssnaren.
  Lyssnaren följer mönstret i `MealService.ObserveMeals` och ska begränsas med `orderBy` +
  `limit`, och troligen behövs ett index i `firestore.indexes.json`.
- "Senast sett" sparas per användare och resa, t.ex. som `activitySeenAt` på
  `trips/{tripId}/members/{uid}`, så att räknaren fungerar oberoende av inloggning
  (jämför `UserProfile.LastLoginAt`).
- `firestore.rules`: deltagare får läsa och skapa med `actorUid == request.auth.uid` och ska inte
  kunna ändra eller ta bort händelser. Kontrollera även vilka fält en deltagare får skriva på sitt
  eget member-dokument.
- Händelsetexterna byggs i klienten utifrån `type` och fälten, inte som färdig text i Firestore,
  så att formuleringar kan ändras i efterhand.
- Relaterat: [B-090](B-090-push-notiser.md) (samma händelser kan trigga notiser),
  [B-044](B-044-dashboard-med-nedrakning-till-resan.md) (översikten/dashboarden),
  [B-024](B-024-omrostningar-pa-en-resa.md) (omröstningar).

## Beslut
- 2026-12-06: Typ bekräftad som Funktion.
