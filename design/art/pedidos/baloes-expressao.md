# Pedido de arte: balões de expressão do golem

> **Para:** GPT (gera no PixelLab e numa folha própria). **De:** Claude, 2026-12-06.
> **Origem:** roteiro de artes, item 6b (decisão de 2026-12-04), e art bible, "Balões de expressão". Se este pedido e o art bible discordarem, vale o art bible.
> **Entrega:** PixelLab em `design/art/pixellab/baloes/<tamanho>/`; a folha própria em `design/art/concepts/baloes-gpt/`. Atualize o item 6b do `roteiro-artes.md` e o cronograma quando entregar.

## 1. Para que servem

O golem mostra **o que está acontecendo na cabeça dele** com um balão pequeno sobre a cabeça, no estilo dos emotes do Stardew. Regras do art bible:

- O balão mostra o **estado real** do golem (dúvida, travado, aprendeu...). Ele não é escolhido pela rede.
- O balão **completa** a postura e a animação, nunca as substitui (travado = murcha **e** mostra o balão).
- **Nada de âmbar** (`#FFA51F`, `#FFE08A`, `#A8641E`): é a cor reservada do núcleo.
- Nenhum significado depende **só da cor** (daltonismo): o risco, a forma e o símbolo carregam o sentido.
- Sem texto e sem letras dentro do balão (o jogo é traduzido). Pontuação como "?", "!" e "..." pode.

## 2. A lista (12 balões)

| # | Nome do arquivo (`estado`) | Quando aparece | O que desenhar dentro do balão |
|---|---|---|---|
| 1 | `pensativo` | Dividido: a dúvida entre dois alvos está alta | carinha do golem olhando para cima, com um "?" pequeno ao lado |
| 2 | `sem-agua` | Travado: não tem água e não acha onde pegar | gota d'água com um risco diagonal por cima |
| 3 | `bolsa-cheia` | Travado: as mãos e a bolsa estão cheias | saquinho estufado, com uma marca de cheio (bico amarrado, transbordando) |
| 4 | `sem-bau` | Travado: precisa guardar e não acha baú permitido | baú pequeno com um "?" |
| 5 | `sem-caminho` | Travado: não consegue chegar ao alvo | duas pegadas pequenas com uma barreira (cerca curta ou risco) na frente |
| 6 | `aprendeu` | Acabou de aprender uma atividade nova ao te ver | carinha animada (olhos bem abertos, boquinha aberta), com um "!" ou duas faíscas brancas |
| 7 | `confuso` | Me perdi: desistiu do alvo e vai decidir de novo | carinha de lado, com "..." |
| 8 | `curioso` | Ainda não sabe nada (dia 0) ou quer que você ensine | carinha inclinada, olhinhos atentos, com um "?" leve |
| 9 | `chamando` | Perdido pedindo ajuda, ou ficou longe de você no Seguir | carinha com a mão levantada (acenando), ou ondas de som saindo |
| 10 | `atento` | Começou a te seguir (olhando como você faz) | carinha olhando para o lado, com os olhos bem abertos, sem "!" (o "!" é só de "aprendeu") |
| 11 | `nao-mexa` | O carimbo "Não mexa" impediu o que ele queria (opcional, teste) | o símbolo do carimbo: rostinho do golem num círculo com a barra de proibido, em miniatura |
| 12 | `sono` | Hora de ir para casa (19h) ou descansando | carinha de olhos fechados com "z" pequeno |

**A carinha** é a do próprio golem de pedra, simplificada: cabeça redonda cinza-musgo, dois olhinhos e a boquinha pequena (decisão de 2026-12-06: o golem mantém a boca). Use a paleta do tier pedra: `#4A4740`, `#8A867A`, `#B8B3A4` e musgo `#5E7A3A`.

**O balão:** branco (`#FFFFFF` ou um creme bem claro), contorno escuro de 1 pixel (`#2E2C3A` ou o marrom-escuro dos emotes do jogo), cantos arredondados e um biquinho embaixo, no centro, apontando para a cabeça do golem. É o mesmo formato dos emotes do Stardew (`TileSheets/emotes.png`), sem copiar os desenhos de dentro.

**Cores dos símbolos:** água em azul do jogo, risco em vermelho-escuro, mas o risco precisa ser lido também em cinza (forma diagonal grossa). Baú e saco em marrom-madeira.

## 3. Rodada de teste de tamanho (fazer primeiro)

Antes da lista toda, gere **só 3 balões** (`pensativo`, `sem-agua`, `aprendeu`) em **três tamanhos**:

| Teste | Tela do PixelLab | Como o jogo vai desenhar | Por quê |
|---|---|---|---|
| **A** | 16×16 | a 4× (64 px na tela) | igual aos emotes do jogo, pixel do mesmo tamanho do mundo |
| **B** | 24×24 | a 2× (48 px na tela) | meio-termo, pixel do tamanho do golem |
| **C** | 32×32 | a 2× (64 px na tela) | igual aos ícones de tarefa aprovados e à densidade do golem |

O Claude põe os três no protótipo para comparar ao lado do golem, no jogo. O tamanho que ficar melhor vale para os 12.

## 4. Prompt para o PixelLab

Use a mesma descrição base em todos, mudando só a linha do conteúdo. Fundo transparente, sem antialiasing, sem sombra projetada, contorno de 1 px.

**Base (cole antes de cada conteúdo):**

```
Pixel art emote speech bubble for a cozy farming game, in the style of Stardew Valley emote bubbles.
Small rounded white bubble with a 1-pixel dark outline and a short tail at the bottom center pointing down.
Centered icon inside the bubble, readable at tiny size, bold simple shapes, flat colors, no gradients,
no text, no letters, no anti-aliasing, transparent background, no drop shadow. Do not use orange or amber.
The face, when used, is a cute round stone golem head: grey-moss stone (#8A867A, #B8B3A4, outline #4A4740),
two small dot eyes and a tiny mouth.
```

**Conteúdo de cada um (acrescente depois da base):**

1. `pensativo`: `Inside: the stone golem face looking up thoughtfully, with a small question mark next to it.`
2. `sem-agua`: `Inside: a blue water droplet with a thick dark red diagonal slash across it.`
3. `bolsa-cheia`: `Inside: a small brown cloth sack, bulging and overflowing, tied at the top.`
4. `sem-bau`: `Inside: a small brown wooden chest with a question mark above it.`
5. `sem-caminho`: `Inside: two small footprints facing a short wooden fence barrier.`
6. `aprendeu`: `Inside: the stone golem face excited, big round eyes and open little mouth, with an exclamation mark or two white sparkles.`
7. `confuso`: `Inside: the stone golem face tilted sideways, with three dots (ellipsis).`
8. `curioso`: `Inside: the stone golem face tilted, attentive eyes, with a light question mark.`
9. `chamando`: `Inside: the stone golem face with a small raised hand waving, and two small sound waves.`
10. `atento`: `Inside: the stone golem face looking to the side with wide attentive eyes, no punctuation.`
11. `nao-mexa`: `Inside: a tiny round stone golem face inside a circle with a diagonal prohibition bar.`
12. `sono`: `Inside: the stone golem face with closed eyes and a small letter z.`

Gere 2 ou 3 variações de cada e guarde a melhor; mantenha o mesmo balão (formato e contorno) em todos, para parecerem um conjunto.

## 5. A folha própria do GPT (alternativa)

Além do PixelLab, faça uma folha com os 12 balões gerada por você mesmo, para comparar o estilo:

```
A sprite sheet of 12 pixel art emote speech bubbles for a cozy farming game, Stardew Valley emote style,
arranged in a 4x3 grid on a flat magenta (#FF00FF) background, each bubble in its own 32x32 cell with space
between cells. Same white rounded bubble with 1-pixel dark outline and bottom-center tail in every cell.
Icons inside, in this order: (1) stone golem face thinking with question mark, (2) water drop with red slash,
(3) overflowing brown sack, (4) wooden chest with question mark, (5) footprints facing a small fence,
(6) excited golem face with exclamation mark, (7) tilted golem face with ellipsis, (8) curious tilted golem face
with light question mark, (9) golem face waving with sound waves, (10) golem face with wide attentive eyes,
(11) tiny golem face in a prohibition circle, (12) sleeping golem face with a small z.
The golem face is round grey-moss stone with two dot eyes and a tiny mouth. Flat colors, crisp pixels,
no text, no anti-aliasing, no orange or amber.
```

A folha é só para comparar e escolher o estilo. Se ela ganhar, os balões precisam ser redesenhados no tamanho final, pixel por pixel (o art bible proíbe reduzir arte grande).

## 6. Como entregar

- Arquivos: `emote_golem-<estado>_<tamanho>.png` (ex.: `emote_golem-sem-agua_32x32.png`), um por balão, fundo transparente.
- Uma prévia lado a lado do teste de tamanho (A, B, C) ao lado do golem de pedra.
- Um `README.md` na pasta com o prompt usado e a variação escolhida.
- Animação: só o quadro parado por enquanto. O "aparecer" (balão crescendo e sumindo) o Claude faz no código.
