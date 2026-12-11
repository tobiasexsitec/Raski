# B-111: En worktree per backlog-objekt

- **Status:** Klar
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
Flera Claude Code-sessioner körs ofta samtidigt i samma mapp. Då byter de branch under
varandra, och en session kan få med en annan sessions ändringar i sin commit. Båda hände
2026-12-11 (ändringar i B-108 hamnade i en commit för B-102, och huvudmappen byttes till en
annan branch mitt i ett arbete).

Varje backlog-objekt ska därför få en egen git-worktree med en egen feature-branch. Huvudmappen
står alltid på `develop`.

## User story
Som utvecklare vill jag att varje session arbetar i en egen worktree så att jag kan köra flera
sessioner samtidigt utan att de stör varandra.

## Acceptanskriterier
- [x] Skillen `start-backlog-item` skapar `.claude/worktrees/B-XXX` med branchen
      `feature/B-XXX-slug` från `origin/develop`, utan upstream, och flyttar sessionen dit.
- [x] Skillen beskriver hur worktreen och branchen städas bort när objektet är klart, utan att
      något som saknas på `develop` går förlorat.
- [x] `CLAUDE.md` säger att arbete på backlog-objekt alltid sker i en worktree och att
      huvudmappen står på `develop`.
- [x] Copilot-instruktionerna säger att mapparna under `.claude/worktrees/` inte ska röras.
- [x] Commit-hooken fungerar i en ny worktree utan att man kör `npm install` där.
- [x] `.claude/worktrees/` är ignorerad av git.
- [x] Bygget fungerar i en worktree.

## Öppna frågor
- Inga.

## Tekniska noteringar
- Claude Codes inbyggda `claude --worktree` passar inte: det skapar branchen `worktree-<namn>`
  från `origin/main` (standardbranchen), och basen kan bara vara den eller HEAD. Därför skapas
  worktreen med `git worktree add` och sessionen flyttas dit med verktyget `EnterWorktree`
  (`path`). Sökvägar under `.claude/worktrees/` kräver ingen bekräftelse.
- Worktree-mappen heter bara `B-XXX` så att sökvägarna under `Raski/Raski/obj` håller sig
  under Windows gräns för sökvägslängd.
- `.githooks/commit-msg` letade efter `tools/commitlint/node_modules` i worktreens rot. Hooken
  faller nu tillbaka på huvudmappen via `git rev-parse --git-common-dir`.
- Bygget behöver inga ignorerade filer: `appsettings.json` är incheckad, och
  `tools/feature-request-status/generate.mjs` använder bara Nodes inbyggda moduler.
- `ExitWorktree` tar inte bort en worktree som skapats med `git worktree add`. Städningen görs
  därför med `git worktree remove` och `git branch -D` efter kontroll med `git cherry`.
- Copilot i Visual Studio arbetar som förut i huvudmappen. Varje worktree har egna `bin/` och
  `obj/`, så de krockar inte med VS.

## Beslut
- 2026-12-11: Typen Utveckling, godkänd av användaren. Inget användaren märker, så ingen
  versionshöjning.
- 2026-12-11: En session arbetar med ett objekt i taget. Ett nytt objekt startas i en ny
  session.
