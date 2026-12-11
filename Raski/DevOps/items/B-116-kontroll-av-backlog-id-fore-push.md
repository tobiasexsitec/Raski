# B-116: Kontroll av backlog-id före push

- **Status:** Klar
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
Flera sessioner skapar backlog-objekt samtidigt och tar då samma nästa id. Den 2026-12-11 fick
två olika objekt id B-113, och strax efter var B-115 nära att krocka på samma sätt. Inget
fångade det förrän någon råkade se filerna. Id:t ska kontrolleras när det väljs, före push och
i CI.

## User story
Som utvecklare vill jag att ett dubblerat backlog-id stoppas innan det hamnar på `develop` så
att backloggen och kopplingen till önskemål inte går sönder.

## Acceptanskriterier
- [x] Skriptet `tools/backlog-check/check.mjs` kontrollerar en commit: inga dubblerade id i
      `items/` eller i tabellerna, varje rad länkar till en fil som finns och har samma id, varje
      fil finns i exakt en tabell och tabellerna har rätt antal kolumner.
- [x] Med `--against origin/develop` stoppas ett id som grenen har lagt till om `develop` har
      lagt till samma id med en annan fil sedan grenen skapades. Ett objekt som bara bytt namn
      räknas inte som krock.
- [x] `--next-id` skriver ut nästa lediga id utifrån `origin/develop`, alla fjärrbrancher och
      alla lokala worktrees (även filer som inte är committade).
- [x] `.githooks/pre-push` kör kontrollen mot `origin/develop` för varje gren som pushas.
- [x] Ett GitHub-arbetsflöde kör kontrollen på pull requests mot `develop` och på push till
      `develop`.
- [x] Skillen `add-backlog-item` tar fram id:t med `--next-id`.

## Öppna frågor
- Inga.

## Tekniska noteringar
- Skriptet läser filerna från en git-ref (inte arbetskatalogen), så osparade ändringar påverkar
  inte kontrollen före push.
- Kräver `node`, liksom commitlint och `feature-request-status`. Inga npm-paket.
- Hooken aktiveras som `commit-msg` med `git config core.hooksPath .githooks`.
- Två sessioner som tar fram id i exakt samma ögonblick kan fortfarande få samma id; då stoppar
  hooken eller CI den som pushar sist.

## Beslut
- 2026-12-11: Typ Utveckling. Kontroll i tre steg: när id:t väljs, före push och i CI.
