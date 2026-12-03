# Golem de pedra: o escolhido e como gerar o resto

> **Status**: Approved pelo usuário (2026-12-02) para o golem parado; as animações estão em teste
> **Escolhido:** o personagem `078bd59b-90d2-4f1f-a863-86cf7b38ecd0` do PixelLab, estado Idle, tela de **64×64**, vista "high top-down", 8 direções. Originais em `design/art/pixellab/golem-pedra/originals/Idle/rotations/`.
> **Escala:** o jogo desenha o golem **a 2×** (o resto do jogo é a 4×), mantendo todo o detalhe do PixelLab (art bible 1.3, 3.3a e 8.1). O golem ocupa ~52×52 da tela e fica com ~26 pixels de altura na escala do mundo, um pouco abaixo do fazendeiro.
> **Evidência:** `design/art/pixellab/golem-pedra/reducao/comparacao-2x.png` (o original a 2× ao lado do fazendeiro, comparado com uma versão reduzida) e o mod de teste `prototypes/golemancy-sprite-scale-2026-12-02/`.

## 1. Regras para as próximas gerações no PixelLab

- **Sempre o mesmo personagem** (`078bd59b…`) ou um estado novo criado a partir dele, para o golem não mudar entre animações.
- **Sempre a tela de 64×64 e a vista "high top-down".** Mudar a tela muda o tamanho do golem no jogo.
- **Direções:** sul, leste, norte e oeste bastam (o jogo usa frente, lado e costas; o outro lado é o espelho). As 8 só se não custar mais.
- **Pés na mesma linha e núcleo no mesmo lugar** em todos os quadros e direções. O núcleo fica apagado no sprite; o brilho âmbar é desenhado pelo código por cima.
- **Não reduzir** nada: a escala do golem vem do jogo (2×), e não da imagem.

## 2. O que falta (art bible 5.4)

| Ação | Quadros | Estado |
|---|---|---|
| Parado | 2 | **Escolhido** (Idle) |
| Andar | 4 | a gerar |
| Regar (despejar água das mãos) | 4 | em teste: `Agua_nas_palmas_juntas` (andar com água, regar esvaziando, regar parcialmente). A vista norte da rega precisa ser refeita (o usuário quer só agachar e levantar, sem água) |
| Colher e pegar | 3 | a gerar |
| Encher água na fonte | 3 | a gerar |
| Sentar ou descansar | 2 | a gerar |
| Travado (murchar) | 2 | a gerar |

As animações do PixelLab vêm com 9 quadros (o inicial mais 8). No jogo, usamos os quadros que lerem melhor, dentro do alvo de quadros da tabela.

## 3. Conferir no jogo

O mod de teste mostra o golem parado a 2× ao lado do fazendeiro: reinicie o jogo e aperte **J**. Para testar outra imagem, troque o PNG em `prototypes/golemancy-sprite-scale-2026-12-02/assets/` e rode `dotnet build` nessa pasta.
