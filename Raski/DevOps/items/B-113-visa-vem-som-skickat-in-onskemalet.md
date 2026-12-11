# B-113: Visa vem som skickat in önskemålet

- **Status:** Klar
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
Backlog-objekt som kommer från önskemål i appen visar bara önskemålets id, inte vem som skickade
in det. Det vore bra att se avsändaren direkt i objektet. Kopiera-knappen på `/admin/onskemal`
tar inte med avsändaren i dag, så den finns inte i underlaget när objektet skapas.

## User story
Som admin vill jag se i backlog-objektet vem som kom med önskemålet så att jag vet vem jag kan
fråga om det och vem som blir glad när det släpps.

## Acceptanskriterier
- [x] Texten som kopieras på `/admin/onskemal` har en rad `Från: <namn>` med avsändarens
      fullständiga namn. Saknar avsändaren namn utelämnas raden (e-post kopieras inte).
- [x] Mallen har en rad `- **Önskat av:** <namn>, <namn>` under **Önskemål**, i samma ordning
      som id:na.
- [x] Skillen `add-backlog-item` fyller i raden från `Från:` i underlaget, även när ett
      önskemål läggs till i ett befintligt objekt.
- [x] `generate.mjs` påverkas inte (den läser bara raden **Önskemål**).

## Öppna frågor
- Ska befintliga objekt med önskemål (B-059, B-074, B-100, B-101) kompletteras med avsändare?
  Det kräver att namnen hämtas från `/admin/onskemal` för hand.

## Tekniska noteringar
- `Features/Admin/FeatureRequestAdmin.razor` (`CopyAsync`): `FeatureRequest.CreatedByName`.
- `Raski/DevOps/mall.md`, `.claude/skills/add-backlog-item/SKILL.md`.
- Repot är publikt, så namnen blir offentliga. Bara namn, aldrig e-post.

## Beslut
- 2026-12-11: Typ Utveckling (bara admin och backlogprocessen påverkas). Fullständigt namn
  visas trots att repot är publikt; e-post tas inte med.
