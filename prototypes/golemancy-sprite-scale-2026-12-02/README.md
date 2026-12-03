<!-- PROTOTYPE - NOT FOR PRODUCTION -->
# PROTOTYPE - NOT FOR PRODUCTION — teste de escala do sprite do golem

**Pergunta:** que tamanho tem, no jogo de verdade e ao lado do fazendeiro, o golem de pedra gerado no PixelLab?

**Status:** em andamento (2026-12-02).

**Entrada:** `assets/golem_stone_pixellab_south_64x64.png`, o quadro "south" do zip `small_friendly_stone_gol-Idle.zip` (PixelLab, tela de 64×64, vista "high top-down", 8 direções). O golem visível ocupa 37×30 pixels dessa tela.

## Como rodar

1. `dotnet build` nesta pasta (instala em `Mods/` pelo ModBuildConfig).
2. Abra o jogo pelo SMAPI, carregue um save e aperte **J** na fazenda.
3. À esquerda do fazendeiro: o golem como veio do PixelLab, na escala do jogo (4×). À direita: o quadro de 16×32 do art bible (contorno amarelo) com o mesmo golem a 2×, só para comparar o tamanho.

## Achados (2026-12-02, foto do usuário numa partida nova)

- **Do jogo do jeito que veio (4×):** o golem tem a mesma altura do fazendeiro e mais ou menos o dobro da largura. Não é pequeno: é grande e largo, e a pose de braços abertos lembra um brutamontes, perto do golem inimigo das minas (o art bible 3.2 proíbe isso).
- **Na metade (2×, dentro do quadro de 16×32):** fica com metade da altura do fazendeiro. Pequeno demais, e os pixels ficam com outro tamanho que os do mundo, o que denuncia a redução.
- **O alvo do art bible fica no meio:** cerca de 24 a 26 pixels de altura e no máximo 16 de largura, ou seja, uns 80% da altura do fazendeiro e a mesma largura dele.
- **Sobre o PixelLab:** o criador de personagem gerou numa tela quadrada de 64×64 com o personagem ocupando cerca de 47% da altura (30 de 64) e 58% da largura (37 de 64). Para cair em ~25 de altura, a tela precisa ter por volta de 52×52, e o prompt precisa pedir um corpo mais estreito. A vista usada foi "high top-down"; a mais próxima do Stardew é a mais baixa.

## Decisão (usuário, 2026-12-02)

Com a comparação em `comparacao-75.png` (o golem a 4×, a 2× e a 3×, montado sobre a foto), o usuário escolheu o **pequeno** (a 2×, cerca de 18×15 pixels) para o golem de pedra, e pediu que os tiers avançados sejam **mais humanoides**. Registrado no art bible (Seção 3.3a e 1.3), no `design/art/roteiro-artes.md` e no `design/art/prompts/golem-pedra.md`. Próximo passo: gerar de novo no PixelLab numa tela de 32×32 e conferir aqui com **J**.

**Status:** a decisão de tamanho está tomada; o protótipo continua para conferir a próxima geração.

## Decisão final (usuário, 2026-12-02)

Depois de comparar o golem novo do PixelLab (personagem `078bd59b…`, 52×52 numa tela de 64×64) reduzido para a escala do jogo com ele inteiro desenhado a 2×, o usuário escolheu **a 2×** ("ficou perfeito"): os golens são desenhados com pixels de metade do tamanho dos do mundo e mantêm todo o detalhe. O mod agora mostra esse golem a 2× ao lado do fazendeiro (tecla **J**), sobre o contorno de 1 tile. Registrado no art bible (1.3, 3.3a e 8.1).

**Status:** concluído. A pergunta (que tamanho fica bom no jogo) está respondida.
