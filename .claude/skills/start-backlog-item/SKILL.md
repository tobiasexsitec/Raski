---
name: start-backlog-item
description: Börjar arbetet på ett objekt i Raskis backlog i en egen git-worktree med feature-branch från origin/develop, och avslutar och städar worktreen när objektet är klart. Använd alltid när arbete på ett backlog-objekt (B-XXX) ska påbörjas, t.ex. "börja på B-105", "kör", "fixa buggen", "implementera", och när ett objekt är klart och pushat.
---

# Starta arbete på ett backlog-objekt

Flera Claude-sessioner körs ofta samtidigt. Varje objekt får därför en egen worktree i
`.claude/worktrees/B-XXX` med branchen `feature/B-XXX-slug`, så att sessionerna aldrig byter
branch under varandra eller får med varandras ändringar i en commit. Huvudmappen står alltid på
`develop` och används inte för feature-arbete.

## Starta

1. **Objektet måste finnas.** Finns det inget objekt för arbetet, skapa det först med skillen
   `add-backlog-item`. Slug = objektfilens namn utan `B-XXX-` och `.md`, förkortad till några
   ord om den är lång (t.ex. `feature/B-110-redigera-ingrediens-i-dialog`).

2. **En session per objekt.** Står sessionen redan i en worktree för ett annat objekt, starta
   inte ett nytt objekt i den. Be användaren öppna en ny session för det nya objektet.

3. **Finns worktreen redan?** Kör `git worktree list`. Finns `.claude/worktrees/B-XXX`, gå in i
   den med `EnterWorktree` (`path`) och fortsätt där. Hoppa över steg 4.

4. **Skapa worktreen** från huvudmappen (repots rot), i separata kommandon:
   - `git fetch origin`
   - `git worktree add .claude/worktrees/B-XXX -b feature/B-XXX-slug origin/develop`
   - `git -C .claude/worktrees/B-XXX branch --unset-upstream` (annars spårar branchen
     `origin/develop`).
   Mappen heter bara `B-XXX` för att sökvägarna under `Raski/Raski/obj` inte ska bli för långa
   för Windows.

5. **Gå in i worktreen** med `EnterWorktree` och `path` = den absoluta sökvägen till
   `.claude/worktrees/B-XXX`. Kör därefter alla kommandon från worktreens rot och `cd`:a aldrig
   tillbaka till huvudmappen.

6. **Sätt status Pågår** i objektfilen och i objektets rad i **Öppna** (hela raden, enligt
   reglerna för backlog-tabellerna). Committa det tillsammans med första ändringen.

Byggen (`dotnet build Raski/Raski/Raski.csproj`) och commit-hooken fungerar direkt i worktreen.
Hooken använder huvudmappens `tools/commitlint/node_modules`.

## Avsluta

Först när användaren uttryckligen säger att objektet är klart:

1. Markera objektet som klart och höj versionen enligt reglerna i instruktionerna, bygg,
   committa och pusha. Följ branchflödet, eller pusha direkt till `develop`
   (`git push origin HEAD:develop`) om användaren ber om det.
2. Kontrollera att inget går förlorat: `git cherry origin/develop HEAD` får inte visa några
   rader som börjar med `+`, och `git status --short` ska vara tom.
3. Lämna worktreen med `ExitWorktree` och `action: "keep"`. En worktree som skapats med
   `git worktree add` tas inte bort av verktyget.
4. Städa från huvudmappen:
   - `git worktree remove .claude/worktrees/B-XXX`
   - `git branch -D feature/B-XXX-slug` (`-D` eftersom ändringarna ligger på `develop` med
     andra commit-id:n efter rebase eller direktpush)
   - `git push origin --delete feature/B-XXX-slug` om branchen har pushats.
5. Uppdatera huvudmappens `develop` med `git pull --ff-only`, men bara om huvudmappen står på
   `develop` och `git status --short` är tom.

Avbryts arbetet utan att objektet blir klart: lämna worktreen med `action: "keep"` och låt den
ligga kvar. Ta aldrig bort en worktree eller branch med ändringar som inte finns på `develop`
utan att fråga användaren.
