# B-099: Bugg: Reducerad rörelse gäller aldrig

- **Status:** Idé
- **Typ:** Bugg
- **Prioritet:** –
- **Skapad:** 2026-12-07

## Beskrivning
Regeln som stänger av animationer och övergångar för användare som valt *reducerad rörelse* i
operativsystemet gäller aldrig. I `wwwroot/css/theme.css` står `@media (prefers-reduced-motion`
utan `: reduce) {`, så webbläsaren kastar hela regeln. Användare som är känsliga för rörelse får
därför fortfarande animationer, t.ex. konfetti, kort som lyfts och övergångar.

## User story
Som användare som har valt reducerad rörelse i mobilen eller datorn vill jag att Raski inte
animerar, så att appen inte ger mig obehag.

## Acceptanskriterier
- [ ] Media-frågan lyder `@media (prefers-reduced-motion: reduce) {`.
- [ ] Med reducerad rörelse påslaget i operativsystemet (eller emulerat i webbläsarens
      utvecklarverktyg) animeras inga övergångar eller animationer.
- [ ] Utan reducerad rörelse fungerar animationerna som tidigare.

## Öppna frågor
- Respekterar konfettin (`Shared/Confetti.razor`) reducerad rörelse på egen hand, eller behöver
  den också stängas av?

## Tekniska noteringar
- Rad 424 i `Raski/Raski/wwwroot/css/theme.css`.
- Upptäckt när CostSplit (LifeHub-sviten) utgick från Raskis `theme.css`; rättat där i CS-010.

## Beslut
- 2026-12-07: Typ bekräftad som Bugg.
