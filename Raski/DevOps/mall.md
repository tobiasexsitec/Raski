# Mall för backlog-objekt

Kopiera till `items/B-XXX-titel-som-slug.md` och lägg till en rad i
översiktstabellen i [backlog.md](backlog.md).

Raden **Önskemål** kopplar objektet till önskemål som användare skickat in i appen. Id:t
kopieras från `/admin/onskemal`. Vid bygget räknas önskemålets status fram från objektets
status och Released, och användaren ser den under "Mina önskemål" på Om Raski™. Ta bort
raden om objektet inte kommer från något önskemål. Önskemål som avböjs registreras i
[onskemal-avbojda.md](onskemal-avbojda.md).

```markdown
# B-XXX: Titel

- **Status:** Idé
- **Typ:** Funktion | Patch | Bugg | Utveckling
- **Prioritet:** –
- **Skapad:** ÅÅÅÅ-MM-DD
- **Klar:** ÅÅÅÅ-MM-DD (läggs till när objektet blir Klar)
- **Önskemål:** <id>, <id> (bara när objektet kommer från önskemål i appen)

## Beskrivning
Vad och varför.

## User story
Som <roll> vill jag <mål> så att <nytta>.

## Acceptanskriterier
- [ ] ...

## Öppna frågor
- ...

## Tekniska noteringar
Påverkade modeller, tjänster, Firestore-collections, regler, UI.

## Beslut
- ÅÅÅÅ-MM-DD: ...
```
