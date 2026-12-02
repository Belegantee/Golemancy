# Prompt de teste: golem de pedra

> **Status**: Draft (2026-12-02, revisto: só o ChatGPT, em folhas) · Item 1 do `design/art/roteiro-artes.md`
> **Decisões do usuário (2026-12-02):** o golem de pedra é **pequeno**, com cerca de **18×15** pixels visíveis dentro de um quadro de **32×32** (metade da altura do fazendeiro, dentro de 1 tile); os tiers seguintes crescem e ficam mais humanoides (art bible 3.3a). **Toda a arte sai do ChatGPT**, em folhas recortadas depois (art bible 8.1).
> **Evidência do tamanho:** `prototypes/golemancy-sprite-scale-2026-12-02/`.

## 1. Como pedir

1. Numa conversa nova do ChatGPT, cole primeiro o **briefing** (Seção 4 do `roteiro-artes.md`). Ele já explica a grade exata, a paleta e as proibições.
2. Depois, cole o pedido da Seção 2 abaixo.
3. Para as próximas folhas (andar, regar, colher), **anexe a folha parada aprovada** e peça "o mesmo personagem desta folha", para o golem não mudar entre folhas.

## 2. O pedido: folha "parado" nas 4 direções

```text
Sprite sheet: the Stone tier golem, IDLE pose, master posture (upright, head raised).

Grid and size (follow exactly):
- 4 frames in one row: facing down (front), facing right, facing up (back), facing left.
- Each frame is a 32x32 art-pixel cell. Draw every art pixel as a solid 16x16 block,
  so each cell is 512x512 and the whole sheet is 2048x512. No gaps between cells.
- Inside each cell the golem is about 18 art pixels wide and 15 tall, centered horizontally,
  feet on the bottom row of the cell. Same size and same feet row in all 4 frames.

The golem:
tiny friendly stone golem apprentice, small and stocky.
compact rounded-rectangle stone body, big rounded dome head sunk slightly into the shoulders,
short thick arms resting close to the sides of the body, short stubby legs, feet together.
lumpy irregular rocky outline with small moss tufts on top of the head and shoulders, a few 1-pixel cracks.
two 1-pixel dark eyes, no mouth, calm and curious.
a round core of 3x3 or 4x4 art pixels in the center of the chest, dark brown #5A3A1A, with a 1-pixel dark ring;
the core is visible in the front and side frames and hidden in the back frame; same spot in every frame.
stone #4A4740 shadow, #8A867A base, #B8B3A4 highlight; moss #5E7A3A; dark colored outline (not black);
light from the top-left.
no horns, no spikes, no claws, no glowing eyes, no weapon, no tools,
not a brute, no wide stance, arms not spread, not hunched, not a pile of rocks.

Background: one flat solid color (pure magenta #FF00FF if you cannot do transparency). No text.
```

**Por que magenta:** se o ChatGPT não fizer fundo transparente, uma cor que nunca aparece no golem é fácil de apagar sem tocar no contorno.

## 3. Como saber se passou

Primeiro a **grade** (sem ela, a folha não serve para recortar):
- [ ] A imagem tem 2048×512, ou um múltiplo exato de 32×4 por 32 na largura e na altura.
- [ ] Cada bloco de 16×16 é de uma cor só, sem borda suavizada.

Depois o **golem** (art bible 3.3a, 3.5 e 5.3):
- [ ] Cerca de **18 de largura × 15 de altura** em pixels de arte, pés na última linha, igual nas 4 direções.
- [ ] Braços junto ao corpo, em pé, sem cara de brutamontes nem de golem inimigo das minas.
- [ ] Cabeça em cúpula, separada do tronco mesmo afundada nos ombros.
- [ ] Núcleo de 3×3 ou 4×4 no meio do peito, com anel escuro, no mesmo lugar nas vistas de frente e de lado.
- [ ] Dois pixels de olho, sem boca. Contorno irregular com musgo no topo.
- [ ] **Teste de silhueta:** pintado de preto, ainda lê "pedra", "aprendiz de pé" e "não é inimigo".

## 4. Testar no jogo

Mande a folha. Eu confiro a grade, reduzo pelo fator exato (16), recorto os 4 quadros, troco a imagem do mod de teste e você aperta **J** no jogo (reiniciando o jogo antes, para o mod carregar a imagem nova).

**O núcleo fica apagado** no sprite. O brilho âmbar (apagado, tremulante, firme) é desenhado e animado pelo código por cima, na posição fixa do peito.

## 5. Alternativa (fora do fluxo)

Se uma peça não der certo no ChatGPT, o PixelLab continua como alternativa: tela de 32×32 (o criador de personagem desenha o golem ocupando cerca de metade da tela), a vista mais baixa ("low top-down") e a descrição do golem da Seção 2.
