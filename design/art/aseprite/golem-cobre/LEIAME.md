# Golem de cobre — animações (Aseprite)

Base: personagem PixelLab `120da4ab` (`design/art/pixellab/golem-cobre/v2-120da4ab/`).
Pedidos: `design/art/pedidos/golem-cobre-animacoes.md` e `design/art/pedidos/golem-cobre-ajustes-1.md`. Cronograma: itens 1.24 e 1.25.

## O que tem aqui
- Um `.aseprite` por estado: `Idle`, `Com_balde`, `Com_balde_vazio`, `Carregando_itens`, mais `balde_no_chao` (16×16, cheio e vazio).
- Tags com o nome `<Animacao>_<direção>` (sul, leste, norte, oeste).
- `png/<Estado>/<tag>/frame_NNN.png`: um PNG por quadro.
- `folhas/<Estado>.png` + `.json`: uma linha por tag, com quadros e durações em ms.
- `folha-de-contato.png`: o primeiro quadro de cada tag, com o golem de pedra na primeira coluna.

## Medidas
- Cada quadro tem 76×76. **Os pés ficam na linha 64**, em todas as direções.
- Os ajustes de 2026-12-10 **não aumentaram a tela**. No sul, as mãos passam um pouco da linha dos pés.
- Balde no chão (Pegando / Largando): canto de cima à esquerda do balde 16×16, dentro do quadro 76×76:
  sul (50,54) · leste (43,49) · norte (9,46) · oeste (30,50).
  No primeiro quadro de `Largando`, o golem já está sem balde. O jogo desenha o balde nessa posição.

## De onde veio cada coisa
- **Sentar (só no sul), ajuste 1 de 2026-12-10:** o `Sentando_sul` vem do PixelLab (`Sentando_pernas_cruzadas_A`): de pé até sentado de pernas cruzadas, com as mãos no colo, como o golem de pedra. Os outros três foram montados no Aseprite a partir do último quadro dele:
  - `Sentado_sul`: 9 quadros em laço. Respira 1 px nos ombros e pisca uma vez.
  - `Cochilando_sul`: 13 quadros. O quadro 0 é acordado, do 1 ao 9 ele cochila (olhos fechados, cabeça desce 1–2 px e volta) e do 10 ao 12 acorda.
  - `Levantando_sul`: o Sentando ao contrário, terminando igual ao Parado.
  - `Sentando_leste`, `Sentando_norte` e `Sentando_oeste`: os 4 primeiros quadros são a virada (do PixelLab), e os outros 5 são os mesmos do `Sentando_sul`. Assim, venha de onde vier, ele termina sentado virado para o sul, no mesmo quadro em que o `Sentado_sul` começa.
  - **Ele não deita mais.** O `Deitando_para_dormir` e o `Dormindo_loop` foram tirados.
- **Trabalho no quadrado da frente, ajuste 1 de 2026-12-10:** Mexendo, Cavando e Plantando foram refeitos no Aseprite a partir do agachar que já existia. **Os braços não esticam**: o corpo é que se inclina.
  - Sul: os pés e as pernas ficam no lugar. Ombros, braços e cabeça descem juntos (4 a 7 px), e as mãos passam da linha dos pés.
  - Norte (de costas) e leste: poses que já estavam baixadas do PixelLab e não tinham sido usadas (`Mexendo_frente` e `Plantando_frente`), encaixadas aqui. No norte, ele dobra o corpo, a cabeça some entre os ombros, as mãos vão para frente e a terra pula por cima da cabeça. No leste, ele ajoelha e põe a mão no chão na frente. O oeste é o leste espelhado.
  - Cavando: preparação, batida e terra voando, com os tempos 180 / 110 / 120 ms.
  - Plantando: buraco, semente e montinho de terra no quadrado da frente (no norte, aparecem por cima da cabeça).
- **Ajuste 2 de 2026-12-11 (usuário):**
  - **De lado (leste e oeste), Mexendo, Cavando e Plantando:** ele não ajoelha mais. Feito como o golem de pedra mexendo no chão: a cabeça cai uns 3 px para a frente, o corpo abaixa 1 a 2 px, as pernas ficam no lugar e **o antebraço direito (o grande, do lado de perto) gira para baixo a partir do cotovelo**, levando a mão até a frente das pernas; depois bate duas vezes e volta. Montado separando o golem em partes (pernas, tronco, cabeça, antebraço com a mão) e só movendo as partes, então o desenho é o mesmo em todo quadro. Atrás do braço aparece a barriga em sombra. As 5 poses de cada lado ficam na tag `_poses_inclinar_lado` (não vai para o jogo). Por enquanto as três são iguais de lado, sem terra nem semente no chão.
  - **Plantando sul:** encurtado de 18 para 14 quadros (1,5 s). Antes ele ficava parado enquanto a semente aparecia; agora a mão direita sobe e bate, a semente entra no buraco, a mão esquerda bate o montinho e a direita bate de novo.
- **Mexendo no chão, versão final de 2026-12-11 (feita pelo usuário no PixelLab, "mexendo no chão final"):** substitui o Mexendo_no_chao das 4 direções. São 9 quadros em cada direção, nos tempos 160 / 110 / 110 / 120 / 120 / 120 / 120 / 110 / 160 ms. Sul, leste e oeste vêm como foram feitos; o oeste é o do PixelLab, não o leste espelhado. O norte veio com 5 quadros e foi completado no Aseprite repetindo os quadros na volta: 0-1-2-3-4-3-2-1-0. Cópia separada em `Mexendo_no_chao_final.aseprite`, com o GIF ao lado. No mod é a pasta `assets/cobre/dig`. Com 9 quadros, o corte de repetições do mod (feito para 16) não se aplica, então a animação toca inteira. Cavando e Plantando continuam como no ajuste 2.
- **Feitos de novo no PixelLab (antes do ajuste):** agachar de trabalho no sul (`Agachado_trabalhando`) e Comemorando com os braços para cima (`Comemorando_bracos`), com a boca acertada para ficar reta.
- **Direto do PixelLab:** Travado, Sentando (leste/norte/oeste), Andando com balde (leste/norte/oeste), Enchendo, Andando carregando (leste/oeste).
- **Espelhado (oeste = leste ao contrário):** os trabalhos no chão, Regando leste, Travado com balde leste.
- **Montado aqui a partir das poses do PixelLab:** respiração do Parado, Andando (sul e lados), Pegando / Largando com o balde no chão, Pensando, balde vazio (madeira seca no lugar da água).

## Limites conhecidos
- Paleta grande (vem do PixelLab). Se o jogo precisar, dá para reduzir depois.
- De lado, a mão chega à altura dos joelhos, não encosta no chão (como no golem de pedra).
- Plantando tem 14 quadros no sul e 15 nas outras direções.
- Regando sul despeja reto para baixo, sem varrer em arco.

## O que conferir no jogo
- Os pés não "pulam" ao trocar de animação (linha 64).
- As mãos caem no quadrado para onde o golem está virado.
- O balde no chão casa com o quadro de Pegando / Largando nas 4 direções.
- Sentar → cochilar → levantar fica natural, sempre sentado (ele não deita).
