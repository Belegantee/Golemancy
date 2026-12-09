# Roteiro de artes: o que pedir, para qual ferramenta e em que tamanho

> **Status**: Draft (2026-12-02)
> **Fonte das regras**: `design/art/art-bible.md` (Seções 3, 4, 5 e 8). Se este roteiro e o art bible discordarem, vale o art bible.
> **Para quê**: guiar a produção da arte, já com o tamanho certo de cada imagem: golens no **PixelLab** (desenhados a 2×), conceitos no **ChatGPT** (decisões do usuário, 2026-12-02).

## 1. A escala do Stardew Valley (a resposta curta)

- O Stardew desenha tudo em **pixels de arte pequenos** e amplia **4 vezes** na tela.
- **1 tile = 16×16 pixels.** Tudo se mede em tiles.
- **O fazendeiro tem quadros de 16×32** (1 tile de largura, 2 de altura). Os NPCs também.
- **Itens e ícones: 16×16.** **Retratos de diálogo: 64×64.** **Objetos grandes** (fornalha, barril): 16×32.
- **Prédios**: a largura é o número de tiles da base × 16; a altura é a base mais o telhado, que sobe acima dela.

**A imagem de exemplo (256×256) é muito maior que um golem do jogo.** Arte nesse tamanho, reduzida depois, vira borrão: o art bible proíbe reduzir arte grande (Seção 8.1). Cada sprite do jogo precisa ser feito **no tamanho final**.

**Tamanho dos golens (decisões de 2026-12-02, testadas no jogo):** os golens são gerados no PixelLab numa tela de **64×64** e o jogo os desenha **a 2×** (o resto do jogo é a 4×). O golem de pedra ocupa ~52×52 da tela, o que dá uma altura de ~26 pixels do mundo, um pouco abaixo do fazendeiro. Os tiers seguintes ficam mais humanoides, até o irídio na altura do fazendeiro (art bible, Seção 3.3a).

## 2. Quem faz o quê (decisões do usuário, 2026-12-02)

**Golens: PixelLab, desenhados a 2×.** O golem de pedra escolhido é o personagem `078bd59b…` do PixelLab (tela de 64×64, vista "high top-down"). O jogo desenha essa tela **a 2×**, e não a 4× como o resto: os pixels do golem ficam com metade do tamanho dos do mundo e todo o detalhe do PixelLab é mantido, sem reduzir (art bible 1.3, 3.3a e 8.1). Os originais e as animações já exportadas estão em `design/art/pixellab/golem-pedra/`.

**Para manter o mesmo golem:** todas as direções e animações saem do mesmo personagem no PixelLab, na mesma tela de 64×64 e na mesma vista. Os pés ficam na mesma linha e o núcleo no mesmo lugar em todos os quadros.

**ChatGPT: conceitos.** O teste do ChatGPT para sprites não saiu numa grade exata de pixels, então ele fica para **conceitos** (como a casa, ou ideias de forma dos tiers). Um sprite final que nasça de um conceito do ChatGPT é refeito no PixelLab ou à mão.

**O resto do mod** (ícones, retratos, casas) continua no tamanho do jogo, a 4×. Só os golens são a 2×.

## 3. A lista de artes

Os nomes de arquivo seguem o art bible: `[categoria]_[nome]_[variante]_[tamanho].png`, em minúsculas e inglês.

### 3.1 MVP (primeiro jogável)

| # | Arte | Ferramenta | Tamanho por quadro | Quadros | Arquivo |
|---|---|---|---|---|---|
| 1 | **Golem de pedra**, parado, nas 4 direções (**escolhido**: personagem `078bd59b…`, `design/art/pixellab/golem-pedra/originals/Idle/`) | PixelLab | **64×64** (desenhado a 2×) | 4 | `golem_stone_idle_64x64.png` |
| 2 | Golem de pedra, folha completa: parado (2), andar (4), regar (4), colher (3), encher água (3), sentar (2), travado (2), nas direções frente, lado e costas (o outro lado é o espelho) | PixelLab (mesmo personagem) | **64×64** | 56 | `golem_stone_sheet_64x64.png` |
| 3 | Retrato do golem de pedra (menu do golem) | PixelLab | **64×64** | 1 | `portrait_golem-stone_64x64.png` |
| 4 | Ícones de tarefa: regar, colher, guardar no baú (**aprovados**, 2026-12-04) | PixelLab | **32×32**, desenhados a 2× (decisão de 2026-12-04; os de 16×16 ficaram ilegíveis) | 3 | `icon_task-water_32x32.png`, `icon_task-harvest_32x32.png`, `icon_task-store_32x32.png` (em `design/art/pixellab/icones/`) |
| 5 | Ícone do núcleo (ingrediente raro), **apagado** | PixelLab | **16×16** | 1 | `item_core_16x16.png` |
| 6 | Paleta de referência (amostras de 1×1 pixel) | à mão (ou pedir ao Claude) | — | — | `palette_golemancy.png` |
| 6b | **Balões de expressão** (decisão de 2026-12-04; lista e prompts em `design/art/pedidos/baloes-expressao.md`, 2026-12-06): pensativo, sem água, bolsa cheia, sem baú, sem caminho, aprendeu, confuso, curioso, chamando, atento, não mexa, sono | PixelLab (e uma folha do GPT para comparar) | teste com 3 balões em 16×16 a 4×, 24×24 a 2× e 32×32 a 2×; o melhor vale para todos | 12 | `emote_golem-[estado]_[tamanho].png` |
| 6c | **Carimbo "Não mexa"** (decisão de 2026-12-04): o rostinho do golem dentro de um círculo com a barra de proibido; ícone da ferramenta e a marca que aparece no que foi carimbado (`design/quick-specs/action-risk-and-stamp.md`) | PixelLab | **32×32**, desenhado a 2× (como os ícones do menu) | 2 | `icon_tool-stamp_32x32.png`, `mark_no-touch_32x32.png` |

**Posturas (novato, intermediário, mestre)** não são desenhos novos: são o mesmo quadro com o tronco e a cabeça deslocados de 1 a 3 pixels (art bible 3.4 e 8.1). Gere a postura de **mestre** e faça as outras no editor.

### 3.2 Vertical Slice (construção pela Robin e tiers)

| # | Arte | Ferramenta | Tamanho | Arquivo |
|---|---|---|---|---|
| 7 | **Casa do golem**, conceito (5 níveis lado a lado: pedra, cobre, ferro, ouro, irídio) | **ChatGPT** | conceito | `concept_golem-house_tiers.png` (fica em `design/art/concepts/`, não vai para o jogo) |
| 8 | Casa de pedra (nível 1) | PixelLab | **128×160**, desenhada a 2× (base de 4×3 tiles no grid; decisão de 2026-12-03) | `building_golem-house_stone_128x160.png` |
| 9 | Casas de cobre, ferro, ouro e irídio (as melhorias) | PixelLab | **128×160** cada, a 2× | `building_golem-house_[tier]_128x160.png` |
| 10 | Golem de cobre, de ferro e de ouro (folhas), cada um maior e mais humanoide que o anterior (art bible 3.3a) | PixelLab | **64×64** | `golem_[tier]_sheet_64x64.png` |
| 11 | Golem de irídio (folha), o mais humanoide, perto da altura do fazendeiro | PixelLab | **64×64** | `golem_iridium_sheet_64x64.png` |
| 12 | Retratos dos tiers | PixelLab | **64×64** | `portrait_golem-[tier]_64x64.png` |
| 13 | Ícones das tarefas novas (limpar, arar, plantar, forragear, transportar) | PixelLab | **16×16** | `icon_task-[nome]_16x16.png` |

> **Casa decorativa (decisão do usuário, 2026-12-03):** a casa não tem interior. É um prédio de fazenda como a cabana dos Junimos: o golem entra pela porta no fim do dia e sai de manhã. Conceito aprovado em `design/art/concepts/concept_golem-house_tiers.png` (gerado pelo ChatGPT; não está numa grade exata, então a versão do jogo é refeita no tamanho certo, **de frente**, como os prédios do Stardew, e com as pontas de cristal do irídio suavizadas).
>
> **Tamanho da casa (decisão do usuário, 2026-12-03):** a casa do golem também é desenhada **a 2×** (decisão do usuário, 2026-12-03: "ela fica boa e bem bonita"), na mesma densidade de pixel do golem que mora nela: base de **4×3 tiles** no grid, sprite de **128×160** pixels de arte (64×80 no mundo, 4 tiles de largura e 5 de altura com o telhado), porta em arco de ~56×60 pixels de arte (~28×30 no mundo) para o golem (26×26) passar. É a segunda exceção de estilo, junto com os golens; os outros prédios, os ícones e o mundo continuam a 4×. A primeira geração no PixelLab (48×64 a 4×, em `design/art/pixellab/casinha/`) ficou bonita, mas com a porta de 10 a 12 pixels, estreita para o golem de 26. **A conferir** antes da versão do jogo: a base de 4×3 contra um prédio vanilla parecido em `Data/Buildings`, no GDD do sistema 28.

> **Talvez saiam:** o altar do núcleo (16×32) e o ponto de descanso (16×16) do art bible são de antes da casinha. Com a casa, os dois podem não ser mais necessários. Decidir no GDD do sistema 28 antes de produzi-los.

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
- SIZE AND SHAPE BY TIER: Stone is a stocky, broad golem a bit shorter than the farmer, with a low dome head
  between the shoulders; each higher tier is a little taller and more humanoid (longer legs, a neck,
  a waist), up to Iridium at the farmer's height. Never a monster: no charging pose, no claws, no angry face.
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

OUTPUT (concept sheets; I redraw the final sprites at the exact game size):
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

### 5.1 Conceito da casa (5 níveis)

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
master posture (upright, head raised). Each golem is drawn inside a 64x64 pixel frame:
Stone about 52x52 px (stocky, broad), Copper about 50x54, Iron about 48x56, Gold about 42x58 (slender),
Iridium about 46x60 (the most humanoid). Next to them, a plain human silhouette 32x64 px (the farmer at this scale) for scale.
Scaled up 12x with hard square pixels. Core unlit (#5A3A1A) on all of them.
Transparent or flat light-gray background, no text.
```

## 6. Ordem sugerida

1. **Feito (2026-12-02):** o golem de pedra parado foi escolhido no PixelLab e testado no jogo a 2×. Fazer o teste de silhueta do art bible (3.1): preencher de preto e ver se ainda dá para ler "pedra", "aprendiz" e "não é inimigo".
2. Se passar, a folha completa do golem de pedra (item 2) e o retrato (item 3).
3. Os ícones do MVP (itens 4 e 5).
4. Depois, no Vertical Slice: o conceito da casa no ChatGPT, a casa de pedra, os outros tiers.

Registre a origem de cada arte (gerada no PixelLab ou no ChatGPT, e corrigida à mão) para os créditos na página do mod (art bible 8.1).

> Item 10: arte do cobre em andamento por GPT em `design/art/pixellab/golem-cobre/entrega/`; ainda precisa de correções e aprovação. Ferro e ouro seguem pendentes.
