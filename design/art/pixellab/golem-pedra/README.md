# Golem de pedra — entrega para o projeto

**Use `entrega-com-coleta/todos-os-estados/` como ponto de partida.** Exportação do PixelLab obtida em 2026-12-02, incluindo a animação de pegar água. As folhas atuais do estado Idle estão em `entrega-com-coleta/folha-idle/`; a folha do estado com água continua em `entrega-atual/folha-agua/`. São arquivos de origem para avaliação e adaptação, ainda não integrados ao jogo.

## Decisões do usuário

- Golem escolhido: [estado Idle](https://www.pixellab.ai/create-character/078bd59b-90d2-4f1f-a863-86cf7b38ecd0), oito vistas estáticas em 64×64, high top-down.
- Estado com água aprovado: [Água nas palmas juntas](https://www.pixellab.ai/create-character/a4389e58-233d-4887-8036-fc331ec98ce3), carregando água nas mãos em concha.
- Em `Mexendo_no_chao`, a animação leste foi escolhida e espelhada para oeste; o usuário aprovou essa solução.
- Há duas ações de regar: uma para quando a água nas mãos acaba e outra para quando sobra água.

## Organização

- `entrega-com-coleta/todos-os-estados/`: exportação completa extraída, com os cinco estados, rotações, animações e `metadata.json`. Inclui estados experimentais anteriores, que não foram todos aprovados.
- `entrega-com-coleta/folha-idle/` e `entrega-atual/folha-agua/`: folhas e respectivos JSONs oficiais; os JSONs registram células, pivô, linhas, direções e ordem dos quadros.
- Os ZIPs oficiais ficam ao lado das pastas extraídas. O repositório ignora `*.zip`, portanto use os arquivos extraídos ao compartilhar via Git.
- `originals/`, `water-sheet/` e pastas `export-*` são instantâneos anteriores, mantidos para histórico; não são a entrega atual.

## Animações disponíveis

Em `entrega-com-coleta/todos-os-estados/Idle/animations/`:

- `Parado_sem_agua`, `Caminhando_sem_agua` e `Mexendo_no_chao`.
- `Pegando_agua_com_as_maos`: começa sem água, abaixa e termina com água nas mãos; para o norte foi reutilizada a agachada limpa da animação de mexer no chão. Conferir a transição para o estado com água, pois os quadros foram gerados separadamente e ainda não foram testados no jogo.

Em `entrega-com-coleta/todos-os-estados/Agua_nas_palmas_juntas/animations/`:

- `Parado_com_agua_nas_maos` e `Andando_com_agua_nas_maos`.
- `Regando_com_as_maos`: ação para esvaziar as mãos; a vista norte foi refeita no PixelLab após a versão inicial.
- `Regando_parcialmente_-_agua_nas_maos`: ação para manter parte da água.

Cada animação possui sul, leste, norte e oeste, com nove PNGs ordenados (`frame_000.png` a `frame_008.png`): pose inicial mais oito quadros gerados. As telas animadas são 76×76; as rotações paradas, 64×64. O PixelLab adicionou espaço transparente para o movimento.

## Conferências para integração

- Na revisão anterior, a vista norte da rega parcial apresentava respingos apesar da intenção de ocultar a água atrás do corpo. Conferir no jogo e corrigir se necessário.
- **Núcleo (conferido por Claude em 2026-12-02 na `entrega-com-coleta`):** o núcleo está apagado em **todos** os quadros de todas as animações e direções. Os 3 quadros acesos da `entrega-atual` (parado com água, vista sul) foram corrigidos pelo usuário.
- **Escala (decisão do usuário, 2026-12-02; substitui o alvo de ~18×15):** os golens são desenhados pelo jogo **a 2×**, com a arte do PixelLab inteira, sem reduzir (art bible 1.3, 3.3a e 8.1). As telas de 64×64 (rotações) e 76×76 (animações) entram como estão; o que falta conferir é só o alinhamento dos pés e do núcleo entre quadros e entre telas de 64 e de 76.
- **Linha dos pés por direção (conferido por Claude em 2026-12-02):** nas telas de 76×76, o pé mais baixo do golem parado fica na linha 62 (norte), 63 (sul) e 64 (leste e oeste). Ao virar, ele pularia 1 ou 2 pixels de arte; o código de desenho deve somar um ajuste por direção para os pés caírem na mesma linha. Nas animações, a linha muda de propósito quando ele agacha, e as gotas da rega aparecem abaixo dos pés.
- Origem para créditos: personagens e animações gerados no PixelLab. As vistas leste/oeste de `Mexendo_no_chao` foram ajustadas com espelhamento; demais correções manuais não foram aplicadas aos originais.
