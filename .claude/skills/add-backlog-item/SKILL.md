---
name: add-backlog-item
description: Lägger till ett nytt objekt (funktion, bugg eller utvecklingsuppgift) i Raskis backlog i Raski/DevOps. Använd när användaren vill lägga till något i backloggen, t.ex. "lägg till i backloggen", en ny idé, feature request eller bugg.
---

# Lägg till backlog-objekt

Backloggen består av indexfilen `Raski/DevOps/backlog.md` (tabellerna **Öppna** och
**Klara**) och en fil per objekt i `Raski/DevOps/items/`. Mallen finns i
`Raski/DevOps/mall.md`.

## Steg

1. **Läs underlaget**
   - Läs `Raski/DevOps/backlog.md` med radnummer (båda tabellerna och avsnittet
	 "Regler för tabellerna").
   - Läs `Raski/DevOps/mall.md`.

2. **Ta fram ID**
   - Kör `node tools/backlog-check/check.mjs --next-id` från repots rot. Det ger nästa lediga
	 ID utifrån `origin/develop`, alla brancher och alla lokala worktrees (även filer som inte
	 är committade), så att två sessioner inte tar samma ID. Räkna inte fram ID:t själv från
	 tabellerna; de visar bara den egna mappen.
   - Committa och pusha objektet så snart det går, så att andra sessioner ser ID:t.
	 `.githooks/pre-push` och arbetsflödet `backlog-check.yml` stoppar ett ID som ändå krockar.

3. **Hämta dagens datum**
   - Kör `Get-Date -Format yyyy-MM-dd` (PowerShell) eller `date +%F` (bash) i terminalen.
     Gissa aldrig datumet.

4. **Bestäm typ – fråga användaren**
   - Föreslå en typ (`Funktion`, `Patch`, `Bugg` eller `Utveckling`) med kort motivering och låt
	 användaren bekräfta innan typen sätts.

5. **Skapa objektfilen**
   - Filnamn: `items/B-XXX-titel-som-slug.md` (gemener, å/ä→a, ö→o, övriga tecken → `-`,
	 inga dubbla eller avslutande `-`).
   - Utgå från mallen: Status `Idé`, Prioritet `–` (om inget annat sagts), Skapad = dagens
	 datum. Ta bort raden **Klar:**.
   - **Önskemål från appen:** innehåller underlaget ett eller flera önskemål kopierade från
	 `/admin/onskemal` (de börjar med `Önskemål <id>`), skriv deras id i raden
	 `- **Önskemål:** <id>, <id>`. Annars tar du bort raden. Skriv avsändarnas namn från
	 raden `Från:` i raden `- **Önskat av:** <namn>, <namn>`, i samma ordning som id:na. Bara
	 namn, aldrig e-post (repot är publikt). Saknas `Från:` för alla önskemål tar du bort raden.
	 Motsvarar önskemålet ett objekt som redan finns (även ett klart) skapas inget nytt
	 objekt; lägg i stället till id:t i det objektets **Önskemål**-rad och namnet i dess
	 **Önskat av**-rad (lägg till raden om den saknas). Ska önskemålet avböjas, lägg en rad i
	 `Raski/DevOps/onskemal-avbojda.md` och fråga användaren om motiveringen ska visas
	 (`ja`/`nej`).
   - Fyll i Beskrivning, User story, Acceptanskriterier, Öppna frågor, Tekniska
	 noteringar (koppla till befintliga modeller/tjänster/Firestore-regler och relaterade
	 objekt) och Beslut (t.ex. att typen bekräftats).
   - Skriv på svenska.

6. **Lägg till raden i Öppna** – se nästa avsnitt. Följ det EXAKT.

7. **Verifiera** – se checklistan nedan. Rapportera inte klart innan den är uppfylld.

## ⚠️ KRITISKT: Redigering av tabellen

Tabellen har gått sönder flera gånger för att texten som skulle ersättas (`old_string`) bara
matchade **slutet** av en rad (t.ex. `| Utveckling | Idé | – | 2026-10-22 |`), vilket raderade
ID och titel.

- `old_string` och `new_string` ska bestå av **hela rader**, från `| [B-XXX](items/...)`
  till sista `|`. Matcha ALDRIG på ett radfragment.
- Ny rad läggs sist i **Öppna** (nummerordning). Gör så här:
  - `old_string` = hela sista raden i Öppna + den tomma raden + `## Klara`.
  - `new_string` = samma sista rad oförändrad + den nya raden + tom rad + `## Klara`.
- Radformat för Öppna (sex kolumner):
  `| [B-XXX](items/B-XXX-slug.md) | Titel | Typ | Status | Prioritet | Skapad |`

## Checklista efter ändringen

Läs om tabellerna med radnummer och kontrollera:

- [ ] Varje rad börjar med `| [B-XXX](items/B-XXX-....md) |`.
- [ ] **Öppna** har exakt sex kolumner per rad och är i nummerordning.
- [ ] **Klara** är orörd (sex kolumner inkl. Released, senast klar överst).
- [ ] Inga rader har försvunnit eller dubblerats jämfört med före ändringen.
- [ ] Den nya raden länkar till den skapade filen, och typ, status och datum matchar filen.

Om något avviker: rätta med hela rader och kör checklistan igen.

## Avslutning

Sammanfatta kort för användaren: ID, titel, typ, filnamn och eventuella öppna frågor.
