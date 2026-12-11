# B-115: Registrera önskemål åt en användare

- **Status:** Klar
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
Önskemål kommer ibland in muntligt i stället för via formuläret i appen. I dag kan bara
användaren själv skapa ett önskemål, eftersom `firestore.rules` kräver att `createdByUid` är den
inloggades uid. En global admin ska kunna registrera ett önskemål åt en vald användare på
`/admin/onskemal`, så att det kopplas till backloggen som vanligt och användaren ser statusen
under "Mina önskemål" på Om Raski™.

## User story
Som admin vill jag kunna registrera ett önskemål som jag fått muntligt åt den som önskade det,
så att hen kan följa statusen i appen som om hen hade skickat in det själv.

## Acceptanskriterier
- [x] På `/admin/onskemal` finns knappen "Registrera önskemål" som öppnar en modaldialog
      (`aria-modal`, med bakgrund).
- [x] I dialogen väljer man användare bland appens användare och fyller i titel och beskrivning,
      med samma gränser som i det vanliga formuläret (titel 1–200 tecken, beskrivning högst 5000).
- [x] Önskemålet sparas med den valda användarens uid, namn och e-post som avsändare, och dyker
      upp överst i listan direkt efter att det sparats.
- [x] Dokumentet får `registeredByUid` med adminens uid, så att det syns att det registrerats åt
      någon.
- [x] Önskemålet syns under "Mina önskemål" för den valda användaren.
- [x] `firestore.rules` låter en global admin skapa önskemål med en annan användares uid; vanliga
      användare kan fortfarande bara skapa med sitt eget uid och kan inte sätta
      `registeredByUid`.

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- `IFeatureRequestService` / `FeatureRequestService`: ny metod, t.ex.
  `SubmitForUserAsync(UserProfile user, string title, string description, CancellationToken ct = default)`,
  som skriver till `featureRequests` med `registeredByUid`.
- `FeatureRequest`-modellen och `FeatureRequestDocument` får `RegisteredByUid` om det ska
  visas i adminlistan.
- Användarlistan hämtas med `IUserService.GetAllAsync` (alla inloggade får läsa `users`).
- `firestore.rules`, `match /featureRequests/{requestId}`: `create` tillåts när
  `createdByUid == request.auth.uid` och `registeredByUid` saknas, eller när `isGlobalAdmin()`
  och `registeredByUid == request.auth.uid`. Reglerna deployas av `deploy-test.yml` respektive
  `deploy-github-pages.yml`.
- UI: `Features/Admin/FeatureRequestAdmin.razor` (+ `.razor.css`).

## Beslut
- 2026-12-11: Typen Utveckling är bekräftad, eftersom bara admins ser funktionen.
- 2026-12-11: Det första önskemålet som registreras på det här sättet blir drag och släpp i
  frukosten (B-114).
- 2026-12-11: Provat i testmiljön och klart.
