# Roteiro de artes: o que pedir, para qual ferramenta e em que tamanho

> **Status**: Draft (2026-12-02)
> **Fonte das regras**: `design/art/art-bible.md` (Seções 3, 4, 5 e 8). Se este roteiro e o art bible discordarem, vale o art bible.
> **Para quê**: guiar a produção de **toda** a arte com o **ChatGPT**, em folhas recortadas depois (decisão do usuário, 2026-12-02), já com o tamanho certo de cada imagem.

## 1. A escala do Stardew Valley (a resposta curta)

- O Stardew desenha tudo em **pixels de arte pequenos** e amplia **4 vezes** na tela.
- **1 tile = 16×16 pixels.** Tudo se mede em tiles.
- **O fazendeiro tem quadros de 16×32** (1 tile de largura, 2 de altura). Os NPCs também.
- **Itens e ícones: 16×16.** **Retratos de diálogo: 64×64.** **Objetos grandes** (fornalha, barril): 16×32.
- **Prédios**: a largura é o número de tiles da base × 16; a altura é a base mais o telhado, que sobe acima dela.

**A imagem de exemplo (256×256) é muito maior que um golem do jogo.** Arte nesse tamanho, reduzida depois, vira borrão: o art bible proíbe reduzir arte grande (Seção 8.1). Cada sprite do jogo precisa ser feito **no tamanho final**.

**Tamanho dos golens (decisão de 2026-12-02, testado no jogo):** todos os tiers usam um **quadro de 32×32**. O golem de pedra é **pequeno**, com cerca de **18×15** pixels visíveis (metade da altura do fazendeiro), e os tiers seguintes crescem e ficam mais humanoides até o irídio, perto da altura do fazendeiro (art bible, Seção 3.3a). No pedido ao ChatGPT, isso vira: **quadro de 32×32 pixels de arte, com o golem de ~18×15 dentro, pés na última linha**.

## 2. Quem faz o quê (decisão do usuário, 2026-12-02: só o ChatGPT)

**Toda a arte é gerada pelo ChatGPT, em folhas.** Cada folha traz várias poses ou quadros alinhados numa grade. Depois a folha é recortada em quadros, e as animações saem de várias folhas. O PixelLab saiu do fluxo; fica só como alternativa se uma peça não der certo.

O passo a passo (art bible, Seção 8.1, "Fluxo com o ChatGPT"):
1. **Pedir a folha** com o tamanho do quadro em pixels de arte (32×32 para os golens), quantos quadros, a ordem deles e o fator de ampliação (16×: cada pixel de arte vira um bloco de 16×16).
2. **Conferir a grade:** cada bloco tem de ser de uma cor só, e os blocos têm de cair alinhados. Se a grade estiver certa, a folha é reduzida pelo fator exato sem perder nada. Se não estiver, a folha vira só referência e o quadro é redesenhado à mão. (Dá para pedir ao Claude um script que confere a grade, reduz e recorta.)
3. **Recortar** cada quadro no tamanho fixo, com os pés na mesma linha e o núcleo no mesmo lugar em todos.
4. **Acertar as cores** com a paleta do art bible (o ChatGPT nunca acerta o hex exato), o contorno e o núcleo.
5. **Testar no jogo** com o mod de teste (`prototypes/golemancy-sprite-scale-2026-12-02/`, tecla J).

**Para manter o mesmo golem entre folhas:** anexe a folha anterior aprovada no pedido seguinte ("mesmo personagem desta folha, agora andando"). Imagens nossas podem entrar como referência; imagens de terceiros, nunca (art bible, Seção 9).

## 3. A lista de artes

Os nomes de arquivo seguem o art bible: `[categoria]_[nome]_[variante]_[tamanho].png`, em minúsculas e inglês.

### 3.1 MVP (primeiro jogável)

| # | Arte | Ferramenta | Tamanho por quadro | Quadros | Arquivo |
|---|---|---|---|---|---|
| 1 | **Golem de pedra**, parado, de frente (o **teste**: `design/art/prompts/golem-pedra.md`) | ChatGPT (folha) | **32×32** (golem de ~18×15 dentro) | 1 | `golem_stone_test_32x32.png` |
| 2 | Golem de pedra, folha completa: parado (2), andar (4), regar (4), colher (3), encher água (3), sentar (2), travado (2), nas direções frente, lado e costas (o outro lado é o espelho) | ChatGPT (folhas) + recorte | **32×32** | 56 | `golem_stone_sheet_32x32.png` |
| 3 | Retrato do golem de pedra (menu do golem) | ChatGPT (folha) | **64×64** | 1 | `portrait_golem-stone_64x64.png` |
| 4 | Ícones de tarefa: regar, colher, guardar no baú | ChatGPT (folha) | **16×16** | 3 | `icon_task-water_16x16.png`, `icon_task-harvest_16x16.png`, `icon_task-store_16x16.png` |
| 5 | Ícone do núcleo (ingrediente raro), **apagado** | ChatGPT (folha) | **16×16** | 1 | `item_core_16x16.png` |
| 6 | Paleta de referência (amostras de 1×1 pixel) | à mão (ou pedir ao Claude) | — | — | `palette_golemancy.png` |

**Posturas (novato, intermediário, mestre)** não são desenhos novos: são o mesmo quadro com o tronco e a cabeça deslocados de 1 a 3 pixels (art bible 3.4 e 8.1). Gere a postura de **mestre** e faça as outras no editor.

### 3.2 Vertical Slice (construção pela Robin e tiers)

| # | Arte | Ferramenta | Tamanho | Arquivo |
|---|---|---|---|---|
| 7 | **Casinha do golem**, conceito (5 níveis lado a lado: pedra, cobre, ferro, ouro, irídio) | **ChatGPT** | conceito | `concept_golem-house_tiers.png` (fica em `design/art/concepts/`, não vai para o jogo) |
| 8 | Casinha de pedra (nível 1) | ChatGPT (folha) + recorte | **32×48** (proposta: base de 2×2 tiles e 1 tile de telhado) | `building_golem-house_stone_32x48.png` |
| 9 | Casinhas de cobre, ferro, ouro e irídio (as melhorias) | ChatGPT (folha) + recorte | **32×48** cada | `building_golem-house_[tier]_32x48.png` |
| 10 | Golem de cobre, de ferro e de ouro (folhas), cada um maior e mais humanoide que o anterior (art bible 3.3a) | ChatGPT (folha) | **32×32** | `golem_[tier]_sheet_32x32.png` |
| 11 | Golem de irídio (folha), o mais humanoide, perto da altura do fazendeiro | ChatGPT (folha) | **32×32** | `golem_iridium_sheet_32x32.png` |
| 12 | Retratos dos tiers | ChatGPT (folha) | **64×64** | `portrait_golem-[tier]_64x64.png` |
| 13 | Ícones das tarefas novas (limpar, arar, plantar, forragear, transportar) | ChatGPT (folha) | **16×16** | `icon_task-[nome]_16x16.png` |

> **A conferir antes da casinha final:** o tamanho de **32×48** é uma proposta (uma casinha pequena, menor que a cabana do Junimo). Antes de produzir o sprite final, conferir em `Data/Buildings` do jogo 1.6 o tamanho de um prédio vanilla parecido e decidir o tamanho da base no GDD de construção (sistema 28). Regra do projeto: conferir no jogo, não chutar.

> **Talvez saiam:** o altar do núcleo (16×32) e o ponto de descanso (16×16) do art bible são de antes da casinha. Com a casinha, os dois podem não ser mais necessários. Decidir no GDD do sistema 28 antes de produzi-los.

## 4. Briefing para o ChatGPT (cole isto antes de pedir qualquer imagem)

> Copie o bloco abaixo inteiro numa conversa nova do ChatGPT. Depois peça as imagens uma por vez, usando os prompts da Seção 5 ou do arquivo do golem.

```text
You are helping me make art for "Golemancy", an original mod for Stardew Valley 1.6.
In the mod, the player teaches small friendly golems to do farm work, and the golems
learn it with a neural network. The golems are APPRENTICES, never servants, machines or monsters.

STYLE (always):
- Cozy 16-bit farm-sim pixel art that fits inside Stardew Valley: 16x16 pixel tiles, shown at 4x.
- Colored dark outlines (dark brown/gray, never pure black), 3-4 tones per material,
  light from the top-left, soft hue-shifted ramps, no gradients, no anti-aliasing, no blur.
- Original designs. Do NOT copy any existing sprite, character or UI from Stardew Valley or any other game.

THE GOLEMS (shape rules):
- Every golem: a solid rectangular torso, a separate rounded dome head (no neck),
  thick short arms and legs, two tiny dot eyes, NO mouth.
- A small round CORE in the middle of the chest, always the same place, with a dark 1px ring.
  It is the only round shape of that size on the golem.
- Never taller than the farmer (the farmer is 16x32 px); the golem looks up to the player.
- SIZE GROWS WITH THE TIER: Stone is a small stocky creature (about 18x15 px, half the farmer's height,
  head sunk into the shoulders); each higher tier is taller and more humanoid (longer legs, a neck,
  a waist), up to Iridium at almost the farmer's height. Arms stay close to the body, never a wide brute stance.
- Five tiers, each recognized by its outline:
  Stone = lumpy irregular outline with moss tufts and 1px cracks;
  Copper = barrel-shaped torso with horizontal bands and 1px rivets, green patina;
  Iron = stacked segmented blocks with stepped outline;
  Gold = pale gold (not saturated), smooth, narrow waist, ONE crest ornament on the head;
  Iridium = faceted purple crystal-cut shoulders and head.
- NEVER: horns, spikes, claws, glowing or slit eyes, jaws, weapons, tools in the hands,
  tool-shaped arms, hunched attack pose, a headless "pile of rocks" shape
  (that is the hostile Stone Golem of the mines; ours must look clearly different).

COLORS (starting points):
- Stone #4A4740 / #8A867A / #B8B3A4, moss #5E7A3A
- Copper #7A3E1E / #C0703A / #E89A5C, patina #4F8C7A
- Iron #4A5260 / #8F98A6 / #C8CED8
- Pale gold #9C8A4A / #E6D48C / #F7EDC0
- Iridium #4A2468 / #9B4FC0 / #D6A2EE
- Core: unlit #5A3A1A; lit amber #FFA51F with #FFE08A center. Amber is reserved for the core
  and must not appear anywhere else (no amber glow, gems, windows or decorations).
- No blue/cyan "magic" glow anywhere.

BUILDINGS: farm buildings built by the town carpenter, from known materials (stone, wood,
metal bars), rounded top corners, vanilla farm-building feel. Magic, not technology:
no gears, pipes, dials, runic circles or obelisks.

OUTPUT (sprite sheets I will cut into game frames):
- Every image is a SHEET on an EXACT pixel grid: each art pixel is one solid square block of NxN screen
  pixels (I will tell you N, usually 16), all blocks the same size and aligned. No anti-aliasing, no blur,
  no soft shadows, no gradients, no noise, no blocks of mixed sizes.
- Frames sit in a regular grid of equal cells (I will tell you the frame size, columns and rows),
  with the same empty gap between cells, the feet of the character on the same pixel row in every frame,
  and the core always in the same spot.
- Plain flat background of ONE color (transparent if you can), and no text or labels inside the image.
- When I attach an earlier sheet, keep exactly the same character: same proportions, colors and details.
```

## 5. Prompts para o ChatGPT

### 5.1 Conceito da casinha (5 níveis)

```text
Concept sheet: the "golem house", a tiny farm building where ONE golem sleeps at night.
Show 5 versions side by side, left to right, as upgrade levels of the same house:
1 Stone (rough fieldstone, moss, thatched or slate roof), 2 Copper (copper roof sheets with patina),
3 Iron (iron-banded stone blocks), 4 Gold (pale gold trim, one small crest over the door),
5 Iridium (faceted purple crystal accents).
Each house: footprint 2x2 tiles, total sprite 32x48 pixels (2 tiles wide, 3 tall including the roof),
a small arched doorway sized for a golem, a round window is NOT allowed (round shapes are reserved for the core).
Draw each house as 32x48 pixel art scaled up 12x with hard square pixels (384x576 each),
same 3/4 top-down view as Stardew Valley farm buildings, transparent or flat light-gray background, no text.
```

### 5.2 Folha de estudo dos 5 golens (opcional, só para escolher a direção)

```text
Model sheet: the five golem tiers standing side by side, front view, same pose, feet on the same line,
master posture (upright, head raised). Each golem is drawn inside a 32x32 pixel frame:
Stone about 18x15 px (small, stocky), Copper about 18x19, Iron about 18x22, Gold about 16x25 (slender),
Iridium about 18x28 (the most humanoid). Next to them, a plain 16x32 human silhouette for scale.
Scaled up 12x with hard square pixels. Core unlit (#5A3A1A) on all of them.
Transparent or flat light-gray background, no text.
```

## 6. Ordem sugerida

1. Testar o **golem de pedra** no ChatGPT (`design/art/prompts/golem-pedra.md`) e fazer o teste de silhueta do art bible (3.1): preencher de preto e ver se ainda dá para ler "pedra", "aprendiz" e "não é inimigo".
2. Se passar, a folha completa do golem de pedra (item 2) e o retrato (item 3).
3. Os ícones do MVP (itens 4 e 5).
4. Depois, no Vertical Slice: o conceito da casinha no ChatGPT, a casinha de pedra, os outros tiers.

Registre a origem de cada arte (gerada no ChatGPT e corrigida à mão) para os créditos na página do mod (art bible 8.1).
