# Raski – instruktioner för Claude Code

Projektets gemensamma instruktioner (arkitektur, mönster, UI, kodstil, backlog, versioner och
branchflöde) ligger i Copilot-filen och gäller fullt ut även för Claude Code:

@.github/copilot-instructions.md

## Det här gäller specifikt för Claude Code

Det som står här går före motsvarande Copilot-/VS-regler ovan.

- **Bygg med `dotnet build Raski/Raski/Raski.csproj`** från repots rot innan du rapporterar
  något som klart, och åtgärda varningar som ändringen orsakat. Visual Studio körs inte
  samtidigt som Claude Code, så reglerna om `run_build` och om att aldrig köra `dotnet` i
  terminalen gäller bara Copilot i VS.
- **Branchbyte:** skapa feature-branchen med `git switch -c feature/B-XXX-slug origin/develop`
  och kör sedan `git branch --unset-upstream`, annars spårar branchen `origin/develop`. Pusha
  första gången med `git push -u origin HEAD`.
- **Backlog-objekt** skapas med skillen `add-backlog-item` i `.claude/skills/`.
- **Commits** valideras av commitlint (`.githooks/commit-msg`, Conventional Commits). Ämnesraden
  skrivs på svenska med typ enligt backlog-typen (Funktion/Patch → `feat`, Bugg → `fix`,
  Utveckling → `chore`/`docs`/`refactor`/`ci` …) och med `(B-XXX)` sist när det finns ett objekt.
- **Miljö:** Windows. Både PowerShell och Git Bash finns; `node`, `dotnet` och `gh` är installerade.
