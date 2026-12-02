# B-094: Byt till Claude Code

- **Status:** Klar
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-02
- **Klar:** 2026-12-02

## Beskrivning
Utvecklingen går över från GitHub Copilot i Visual Studio till Claude Code. Claude Code läser
`CLAUDE.md` och skills i `.claude/skills/`, inte `.github/copilot-instructions.md` och
`.github/skills/`, så projektets instruktioner når inte fram. Instruktionsfilen och README har
dessutom tappat text vid tidigare redigeringar.

## User story
Som utvecklare vill jag att Claude Code får samma projektkunskap som Copilot hade, så att
ändringar följer projektets mönster, versionsregler och backlog-flöde.

## Acceptanskriterier
- [x] `CLAUDE.md` i repots rot importerar `.github/copilot-instructions.md` och beskriver det som
      skiljer för Claude Code (bygge med `dotnet build`, ingen `run_build`).
- [x] Skillen `add-backlog-item` ligger i `.claude/skills/` och fungerar med Claude Code.
- [x] Copilot-/VS-specifika regler i instruktionsfilen är märkta som sådana.
- [x] Text som tappats i instruktionsfilen (Feature, Release, Hotfix, regeln för Klar och
      tabellkolumnerna) och i README (deploy av regler) är återställd från git-historiken.

## Öppna frågor
- –

## Tekniska noteringar
- Ingen ändring av appen, Firestore-regler eller datamodellen.
- Visual Studio körs inte samtidigt som Claude Code, så `dotnet build` i terminalen krockar inte
  med VS:s `bin/` och `obj/`.

## Beslut
- 2026-12-02: Typ `Utveckling` (verktyg och dokumentation, inget användaren märker) – ingen
  versionshöjning och ingen release notes-post.
- 2026-12-02: Copilot-instruktionerna behålls som gemensam källa och importeras från `CLAUDE.md`.
